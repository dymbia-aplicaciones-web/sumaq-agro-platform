using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using SumaqAgro.Platform.Profiles.Application.CommandServices;
using SumaqAgro.Platform.Profiles.Application.Internal.CommandServices;
using SumaqAgro.Platform.Profiles.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Commands;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Profiles.Domain.Repositories;
using SumaqAgro.Platform.Profiles.Interfaces.Rest;
using SumaqAgro.Platform.Profiles.Interfaces.Rest.Transform;
using SumaqAgro.Platform.Shared.Domain.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace SharedIam.Verification;

internal static class ProfilesChecks
{
    private static readonly Profile Own = CreateProfile(Fixture.AccountId);
    private static readonly Profile Other = CreateProfile(42);
    private static Profile CreateProfile(long userId)
    {
        var p = new Profile(userId, "Ana", "Perez");
        p.Update(new UpdateProfileCommand(0, "Ana", "Perez", "999888777", "photo", "EN", "12345678"));
        return p;
    }

    public static void Register(IServiceCollection services)
    {
        services.AddSingleton(Stub.For<IProfileQueryService>((_, args) => Task.FromResult<Profile?>(
            args![0] is GetProfileByIdQuery { ProfileId: 42 } ||
            args[0] is GetProfileByUserIdQuery { UserId: 42 } ? Other : Own)));
        services.AddSingleton(Stub.For<IProfileCommandService>((_, args) =>
        {
            Own.Update((UpdateProfileCommand)args![0]!);
            return Task.FromResult(SumaqAgro.Platform.Shared.Application.Model.Result<Profile>.Success(Own));
        }));
        services.AddSingleton(Stub.For<IExternalIamService>((method, _) => method.Name switch
        {
            "FetchEmailByUserId" => Task.FromResult<string?>(Fixture.Email),
            "FindFarmerUserIdByEmail" => Task.FromResult<long?>(Fixture.AccountId),
            "IsAgronomist" or "IsFarmer" => Task.FromResult(true),
            _ => throw new NotSupportedException(method.Name)
        }));
    }

    public static async Task Run(HttpClient http, string token, Action<bool, string> check)
    {
        bool Rejects(Action action)
        {
            try { action(); return false; }
            catch (ArgumentException) { return true; }
        }
        check(Rejects(() => _ = new Dni("123")) && Rejects(() => _ = new Ruc("abc12345678")),
            "Profiles rejects malformed DNI and RUC");
        check(new EmailAddress(" ANA@EXAMPLE.COM ").Address == "ana@example.com" &&
              new PersonName(" Ana ", " Perez ").FullName == "Ana Perez", "Profiles normalizes email and names");
        var p = CreateProfile(9);
        p.Update(new UpdateProfileCommand(0, "Ana", "Perez", null, null, null));
        check(p.PhoneNumber is null && p.Dni == "12345678" && p.PhotoUrl == "photo" && p.PreferredLanguage == EPreferredLanguage.En,
            "profile PATCH clears omitted phone and preserves omitted DNI/photo/language");
        p.Update(new UpdateProfileCommand(0, "Ana", "Perez", null, "", null, ""));
        check(p.Dni is null && p.PhotoUrl is null, "empty DNI and photo explicitly clear profile fields");
        var hidden = ProfileResourceFromEntityAssembler.ToResourceFromEntity(Own, Fixture.Email, false);
        check(hidden.Email is null && hidden.PhoneNumber is null && hidden.Dni is null && hidden.FullName == "Ana Perez",
            "profile assembler redacts private fields for nonowners");

        var c = new Cooperative("20123456789", "Coop", "Lima", 7);
        c.Update(new UpdateCooperativeCommand(0, new Ruc("20123456789"), "Updated", "Ica", "coop@example.com", "Ana", "Address", "123456"));
        check(c.ManagerUserId == 7 && c.InstitutionalEmail == "coop@example.com", "cooperative update preserves its director");
        var member = new CooperativeMember(1, "12345678", "Ana", "Perez", "Ica", new DateOnly(2026, 1, 1), 9);
        c.AddMember(member);
        check(Rejects(() => c.AddMember(new CooperativeMember(1, "87654321", "B", "C", "Ica", new DateOnly(2026, 1, 1), 9))),
            "cooperative rejects duplicate linked accounts even with a different DNI");
        check(c.HasActiveMember(9), "linked active member is eligible for plot assignment");
        member.Deactivate();
        check(!c.HasActiveMember(9), "inactive member is excluded from assignment eligibility");
        var invite = new AgronomistInvitation(new InviteAgronomistCommand(1, "AGR@EXAMPLE.COM", 7));
        c.Invite(invite);
        check(invite.Status == EInvitationStatus.Pending && Guid.TryParse(invite.InvitationToken, out _), "invitation starts pending with a unique token");
        check(Rejects(() => c.Invite(new AgronomistInvitation(new InviteAgronomistCommand(1, "agr@example.com", 7)))),
            "cooperative rejects duplicate pending invitations");
        invite.Accept(12);
        check(c.HasAgronomistInTeam(12), "accepted invitation records the agronomist in the technical team");
        invite.Expire();
        c.Invite(new AgronomistInvitation(new InviteAgronomistCommand(1, "agr@example.com", 7)));
        check(c.Invitations.Count == 2, "expired invitation permits reinviting the same email");
        var a = new AgronomistAssignment(new AssignAgronomistToPlotCommand(1, 12, 3), 9);
        a.Reassign(12, DateTime.UtcNow);
        check(a.History.Count == 0 && a.ProducerUserId == 9, "active reassignment to the same agronomist is a no-op and preserves producer snapshot");
        a.Deactivate();
        a.Reassign(12, DateTime.UtcNow.AddMinutes(1));
        check(a.Active && a.History.Count == 1, "inactive assignment can reactivate with the same agronomist and records history");

        var actions = new AfterCommitActions(NullLogger<AfterCommitActions>.Instance);
        var delivered = 0;
        actions.Enqueue(_ => { delivered++; return Task.CompletedTask; });
        check(delivered == 0, "notification is deferred until after commit");
        await actions.ExecuteAsync(default);
        await actions.ExecuteAsync(default);
        check(delivered == 1, "committed notification executes exactly once");
        actions.Enqueue(_ => { delivered++; return Task.CompletedTask; });
        actions.Discard();
        await actions.ExecuteAsync(default);
        check(delivered == 1, "rollback discards deferred notifications");
        actions.Enqueue(_ => throw new InvalidOperationException("provider failure"));
        actions.Enqueue(_ => { delivered++; return Task.CompletedTask; });
        await actions.ExecuteAsync(default);
        check(delivered == 2, "provider failure after commit does not abort remaining notifications");

        var lockHandle = Stub.For<IAdvisorPlotQuotaLock>((method, _) => method.Name == "DisposeAsync" ? ValueTask.CompletedTask : Task.CompletedTask);
        int? limit = null;
        var quota = Stub.For<ICooperativeMemberQuota>((method, _) => method.Name == "LockAccount" ? Task.FromResult(lockHandle) : Task.FromResult(limit));
        var repo = Stub.For<ICooperativeRepository>((method, _) => method.Name switch
        {
            "FindByIdAsync" => Task.FromResult<Cooperative?>(c),
            _ => throw new NotSupportedException(method.Name)
        });
        var iam = Stub.For<IExternalIamService>((method, _) => method.Name switch
        {
            "IsFarmer" or "IsAgronomist" => Task.FromResult(true),
            _ => Task.FromResult<long?>(null)
        });
        var writes = 0;
        var uow = Stub.For<IUnitOfWork>((_, _) => { writes++; return Task.FromResult(1); });
        var service = new CooperativeCommandService(repo, uow, iam, quota);
        var add = new AddCooperativeMemberCommand(1, new Dni("87654321"), "B", "C", "Ica", null, null, null, 7);
        var result = await service.Handle(add, default);
        check(Equals(result.Error, ProfilesError.CooperativeProRequired) && writes == 0, "member creation requires Cooperative Pro before any writes");
        limit = 1;
        result = await service.Handle(add, default);
        check(Equals(result.Error, ProfilesError.MemberQuotaExceeded) && writes == 0, "member quota includes inactive members");
        limit = 10;
        result = await service.Handle(add with { DirectorUserId = 8 }, default);
        check(Equals(result.Error, ProfilesError.CooperativeNotFound), "member writes hide cooperatives managed by another director");
        result = await service.Handle(add with { Email = "missing@example.com" }, default);
        check(Equals(result.Error, ProfilesError.MemberAccountNotFound), "member email must resolve to an existing farmer");

        member = new CooperativeMember(1, "11223344", "B", "C", "Ica", new DateOnly(2026, 1, 1), 19);
        c.AddMember(member);
        long? owner = null;
        var role = false;
        int? advisorLimit = null;
        var activeCount = 0;
        var assignmentRepo = Stub.For<IAgronomistAssignmentRepository>((method, _) => method.Name switch
        {
            "FindActiveByPlotIdAsync" => Task.FromResult<AgronomistAssignment?>(null),
            "CountActiveByAgronomistUserIdAsync" => Task.FromResult(activeCount),
            "AddAsync" => Task.CompletedTask,
            _ => throw new NotSupportedException(method.Name)
        });
        var farming = Stub.For<IExternalFarmingService>((_, _) => Task.FromResult(owner));
        var advisorQuota = Stub.For<IAdvisorPlotQuota>((method, _) => method.Name == "LockAccountAsync"
            ? Task.FromResult(lockHandle) : Task.FromResult(advisorLimit));
        var advisorIam = Stub.For<IExternalIamService>((_, _) => Task.FromResult(role));
        var assignmentService = new AgronomistAssignmentCommandService(assignmentRepo, repo, farming,
            advisorIam, advisorQuota, uow, TimeProvider.System);
        var assign = new AssignAgronomistToPlotCommand(1, 22, 3);
        var assigned = await assignmentService.Handle(assign, default);
        check(Equals(assigned.Error, ProfilesError.FieldPlotNotFound), "assignment requires an existing plot owner");
        owner = 9;
        assigned = await assignmentService.Handle(assign, default);
        check(Equals(assigned.Error, ProfilesError.PlotOwnerNotMember), "assignment rejects an inactive producer membership");
        owner = 19;
        assigned = await assignmentService.Handle(assign, default);
        check(Equals(assigned.Error, ProfilesError.InvalidAgronomist), "assignment requires IAM agronomist role");
        role = true;
        assigned = await assignmentService.Handle(assign, default);
        check(Equals(assigned.Error, ProfilesError.AgronomistNotInTeam), "assignment requires membership in the cooperative technical team");
        var accepted = new AgronomistInvitation(new InviteAgronomistCommand(1, "new@example.com", 7));
        accepted.Accept(22);
        c.Invite(accepted);
        assigned = await assignmentService.Handle(assign, default);
        check(Equals(assigned.Error, ProfilesError.AdvisorPlanRequired), "assignment requires an active advisor plan");
        advisorLimit = activeCount = 1;
        assigned = await assignmentService.Handle(assign, default);
        check(Equals(assigned.Error, ProfilesError.AdvisorPlotQuotaExceeded), "assignment enforces advisor plot quota");
        advisorLimit = 2;
        assigned = await assignmentService.Handle(assign, default);
        check(assigned.IsSuccess && assigned.Value!.ProducerUserId == 19 && writes == 1,
            "valid assignment stores plot owner and commits exactly one write");
        check(Rejects(() => _ = new AssignmentHistoryEntry(22, DateTime.UtcNow, DateTime.UtcNow.AddDays(-1))),
            "assignment history rejects a period ending before its start");

        http.DefaultRequestHeaders.Authorization = new("Bearer", token);
        var response = await http.GetAsync("/api/v1/profiles");
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.StatusCode == HttpStatusCode.OK && json[0].GetProperty("email").GetString() == Fixture.Email,
            "HTTP profile without userId returns caller profile with owner data");
        response = await http.GetAsync("/api/v1/profiles/42");
        json = await response.Content.ReadFromJsonAsync<JsonElement>();
        check(response.StatusCode == HttpStatusCode.OK && json.GetProperty("email").ValueKind == JsonValueKind.Null &&
              json.GetProperty("dni").ValueKind == JsonValueKind.Null && json.GetProperty("phoneNumber").ValueKind == JsonValueKind.Null,
            "HTTP profile of another account hides email, DNI and phone");
        response = await http.PatchAsJsonAsync("/api/v1/profiles/42", new { firstName = "Ana", lastName = "Perez" });
        check(response.StatusCode == HttpStatusCode.Forbidden, "HTTP profile update enforces ownership by profile identifier");
        response = await http.PatchAsJsonAsync("/api/v1/profiles/1", new { firstName = "Ana", lastName = "Perez", dni = "bad" });
        check(response.StatusCode == HttpStatusCode.BadRequest, "HTTP profile rejects invalid DNI before executing command");
        response = await http.PostAsJsonAsync("/api/v1/agronomist-assignments", new { cooperativeId = 1, agronomistUserId = 2, plotId = 3 });
        check(response.StatusCode == HttpStatusCode.Forbidden, "HTTP assignment creation requires director role");
        var api = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var operations = api.GetProperty("paths").EnumerateObject().Where(path =>
            path.Name.StartsWith("/api/v1/profiles") || path.Name.StartsWith("/api/v1/cooperatives") ||
            path.Name.StartsWith("/api/v1/cooperative-members") || path.Name.StartsWith("/api/v1/agronomist-assignments"))
            .Sum(path => path.Value.EnumerateObject().Count(op => new[] { "get", "post", "put", "patch", "delete" }.Contains(op.Name)));
        check(operations == 18, "OpenAPI exposes the 18 Spring Profiles operations");
    }
}
