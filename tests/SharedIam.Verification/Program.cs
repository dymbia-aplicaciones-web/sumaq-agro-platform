using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Cortex.Mediator;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SharedIam.Verification;
using SumaqAgro.Platform.Iam.Application.CommandServices;
using SumaqAgro.Platform.Iam.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Iam.Application.QueryServices;
using SumaqAgro.Platform.Iam.Domain.Model.Commands;
using SumaqAgro.Platform.Iam.Domain.Model.Events;
using SumaqAgro.Platform.Iam.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Components;
using SumaqAgro.Platform.Iam.Infrastructure.Email.Brevo.Services;
using SumaqAgro.Platform.Iam.Infrastructure.Email.Configuration;
using SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using SumaqAgro.Platform.Iam.Interfaces.Rest;
using SumaqAgro.Platform.Iam.Resources;
using SumaqAgro.Platform.Profiles.Interfaces.Acl;
using SumaqAgro.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Interfaces.AspNetCore.OpenApi;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using SumaqAgro.Platform.Shared.Infrastructure.Pipeline.Middleware.Components;
using SumaqAgro.Platform.Shared.Resources;
using SumaqAgro.Platform.Shared.Resources.Errors;
using AuthorizeAttribute = SumaqAgro.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes.AuthorizeAttribute;
using Problems = SumaqAgro.Platform.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    passed++;
}

var f = new Fixture();
var signed = await f.Commands.Handle(new SignInCommand(Fixture.Email, Fixture.Password), default);
Check(signed.IsSuccess && signed.Value.user.Id.Value == Fixture.AccountId, "sign-in preserves IDs above Int32.MaxValue");
var token = signed.Value.token;
var parsed = new JsonWebToken(token);
Check(parsed.Subject == Fixture.Email && parsed.Alg == SecurityAlgorithms.HmacSha512 &&
      !parsed.Claims.Any(c => c.Type == ClaimTypes.Sid), "JWT uses Spring email subject and Base64 HMAC key");
Check(await f.Jwt.ValidateToken(token) == Fixture.Email, "JWT signature, subject and expiration validate");
Check(await f.Jwt.ValidateToken(token[..^8] + "tampered") is null, "tampered JWT rejected");
var expired = new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(new SecurityTokenDescriptor
{
    Subject = new ClaimsIdentity([new Claim("sub", Fixture.Email)]),
    IssuedAt = DateTime.UtcNow.AddHours(-1), Expires = DateTime.UtcNow.AddMinutes(-1),
    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(Fixture.Key)), SecurityAlgorithms.HmacSha512)
});
Check(await f.Jwt.ValidateToken(expired) is null, "expired JWT rejected without clock-skew extension");
Check((await f.Commands.Handle(new SignInCommand(Fixture.Email, new string('á', 37)), default)).IsFailure,
    "sign-in rejects passwords longer than 72 UTF-8 bytes");
f.DuplicateEmail = true;
Check((await f.Commands.Handle(new SignUpCommand(Fixture.Email, Fixture.Password, ERoles.Farmer, "Ana", "Perez"), default)).IsFailure && f.Saves == 0,
    "duplicate registration rejected before writes");
f.DuplicateEmail = false;
Check((await f.Commands.Handle(new SignUpCommand("new@example.com", "short", ERoles.Farmer, "Ana", "Perez"), default)).IsFailure,
    "registration enforces password length in the service");
var registration = await f.Commands.Handle(new SignUpCommand("agronomist@example.com", Fixture.Password, ERoles.Agronomist, "Ana", "Perez"), default);
Check(registration.IsSuccess && f.RegistrationCommitted && f.InvitationsAccepted && f.AddedUser!.DomainEvents.Count == 1,
    "agronomist registration records profile event and accepts invitations before commit");

f = new Fixture { EmailEnabled = false };
await f.Recovery.Handle(new RequestPasswordResetCommand(Fixture.Email), default);
Check(f.Token is null && f.Saves == 0, "disabled recovery email does not create tokens");
f.EmailEnabled = true;
await f.Recovery.Handle(new RequestPasswordResetCommand("missing@example.com"), default);
Check(f.Token is null, "unknown account does not create a token");
var beforeIssue = DateTime.UtcNow;
await f.Recovery.Handle(new RequestPasswordResetCommand(Fixture.Email), default);
Check(f.RawToken!.Length == 43 && f.Token!.Digest.Length == 64 && f.Token.Digest != f.RawToken &&
      f.Token.ExpiresAt >= beforeIssue.AddMinutes(30) && f.Token.ExpiresAt <= DateTime.UtcNow.AddMinutes(30),
    "recovery stores only SHA-256 digest and expires after 30 minutes");
var reset = await f.Recovery.Handle(new ResetPasswordCommand(f.RawToken, "changed-password"), default);
Check(reset.IsSuccess && f.Token!.Used && f.Hashing.VerifyPassword("changed-password", f.User.PasswordHash),
    "valid recovery token changes password and is consumed");
Check((await f.Recovery.Handle(new ResetPasswordCommand(f.RawToken, "second-password"), default)).IsFailure,
    "consumed token cannot reset another password");
f.SetToken(DateTime.UtcNow.AddSeconds(-1));
Check((await f.Recovery.Handle(new ResetPasswordCommand(f.RawToken!, "changed-password"), default)).IsFailure,
    "expired recovery token rejected");
f.SetToken(DateTime.UtcNow.AddMinutes(30));
Check((await f.Recovery.Handle(new ResetPasswordCommand(f.RawToken! + "\n", "changed-password"), default)).IsFailure,
    "token validation requires exactly 43 characters even for direct service callers");
Check((await f.Recovery.Handle(new ResetPasswordCommand(f.RawToken!, new string('á', 37)), default)).IsFailure && !f.Token!.Used,
    "UTF-8 password violation does not consume recovery token");
f.ConcurrentReset = true;
Check((await f.Recovery.Handle(new ResetPasswordCommand(f.RawToken!, "changed-password"), default)).IsFailure,
    "EF concurrency conflict returns invalid recovery link");
using (var handler = new CaptureHttpHandler())
using (var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.brevo.com/") })
{
    var brevo = new BrevoPasswordResetEmail(client, Options.Create(new PasswordRecoverySettings
    {
        Enabled = true,
        ResetUrl = "http://localhost/reset?source=verification",
        Brevo = new BrevoPasswordRecoverySettings { ApiKey = "verification-key", SenderEmail = "sender@example.com" }
    }));
    await brevo.SendAsync(Fixture.Email, new string('a', 43), default);
    using var payload = JsonDocument.Parse(handler.Payload!);
    Check(handler.Uri!.AbsolutePath == "/v3/smtp/email" && handler.ApiKey == "verification-key" &&
          payload.RootElement.GetProperty("htmlContent").GetString()!.Contains("&amp;token=") &&
          payload.RootElement.GetProperty("subject").GetString() == "Restablece tu contraseña de SumaqAgro",
        "Brevo adapter builds the Spring-compatible email and escaped reset link without network");
}

// Build the production EF model and translations without opening a database connection.
await using (var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
    .UseMySQL("Server=127.0.0.1;Database=verification_only;User=unused;Password=unused").Options))
{
    var userType = db.Model.FindEntityType(typeof(SumaqAgro.Platform.Iam.Domain.Model.Aggregates.User))!;
    Check(userType.FindProperty("Id")!.GetTypeMapping().Converter!.ProviderClrType == typeof(long),
        "EF user identifier is mapped to long");
    Check(db.Set<SumaqAgro.Platform.Iam.Domain.Model.Aggregates.User>().Where(u => u.Id == new UserId(Fixture.AccountId))
        .ToQueryString().Contains("users"), "MySQL translates strongly typed user-ID query");
    var repo = new ProbeRepository<SumaqAgro.Platform.Iam.Domain.Model.Aggregates.User>(db);
    db.Attach(f.User);
    Check(await repo.FindByIdAsync(Fixture.AccountId) == f.User,
        "base repository resolves a tracked strongly typed long ID without opening a connection");
    var dispatched = 0;
    var handler = new UserRegisteredEventHandler(Microsoft.Extensions.Logging.Abstractions.NullLogger<UserRegisteredEventHandler>.Instance);
    var mediator = Stub.For<IMediator>((method, args) =>
    {
        if (method.Name != "PublishAsync" || method.GetGenericArguments().Single() != typeof(UserRegisteredEvent))
            throw new InvalidOperationException("Domain event lost its concrete notification type.");
        dispatched++;
        return handler.Handle((UserRegisteredEvent)args![0]!, default);
    });
    f.User.RecordRegistration("Ana", "Perez");
    var interceptor = new DispatchDomainEventsInterceptor(mediator);
    await interceptor.SavingChangesAsync(new DbContextEventData(null!, (_, _) => "verification", db), default);
    Check(dispatched == 1 && f.User.DomainEvents.Count == 0,
        "real event interceptor dispatches concrete UserRegisteredEvent to the profile handler once");
    var snapshot = db.GetService<IMigrationsAssembly>().ModelSnapshot!;
    var storedModel = db.GetService<IModelRuntimeInitializer>().Initialize(snapshot.Model);
    var changes = db.GetService<IMigrationsModelDiffer>().GetDifferences(storedModel.GetRelationalModel(),
        db.GetService<IDesignTimeModel>().Model.GetRelationalModel());
    Console.WriteLine("Pending EF schema operations: " + changes.Count);
    foreach (var change in changes)
    {
        var table = change.GetType().GetProperty("Table")?.GetValue(change);
        var name = change.GetType().GetProperty("Name")?.GetValue(change);
        var type = change.GetType().GetProperty("ColumnType")?.GetValue(change);
        Console.WriteLine($"  {change.GetType().Name}: {table}.{name} {type}");
    }
    Check(changes.Count == 0, "all context models match the latest migration snapshot");
    var cropMigration = new SumaqAgro.Platform.Migrations.CropParityAlignment();
    Check(cropMigration.UpOperations.Count == 1 && cropMigration.UpOperations[0] is Microsoft.EntityFrameworkCore.Migrations.Operations.AlterColumnOperation { Table: "regional_bulletins", Name: "content", IsNullable: true },
        "Crop migration only aligns optional bulletin content and preserves existing tables");
    var farmingMigration = new SumaqAgro.Platform.Migrations.FarmingParityAlignment();
    Check(!farmingMigration.UpOperations.Any(operation => operation is Microsoft.EntityFrameworkCore.Migrations.Operations.DropColumnOperation or Microsoft.EntityFrameworkCore.Migrations.Operations.DropTableOperation) &&
        farmingMigration.UpOperations.OfType<Microsoft.EntityFrameworkCore.Migrations.Operations.RenameTableOperation>().Any(o => o.NewName == "campaign_ledger_legacy_backups"),
        "Farming migration archives legacy JSON rather than dropping its data");
    Check(db.Model.FindEntityType(typeof(SumaqAgro.Platform.Farming.Domain.Model.Aggregates.FieldPlot))!.FindProperty("Id")!.GetTypeMapping().Converter!.ProviderClrType == typeof(long) &&
        db.Model.FindEntityType(typeof(SumaqAgro.Platform.Farming.Domain.Model.Entities.ExpenseEntry))!.FindProperty("CampaignLedgerId")!.IsNullable == false,
        "Farming maps strong long identifiers and requires every expense to belong to a ledger");
    Check(db.Set<SumaqAgro.Platform.Farming.Domain.Model.Aggregates.CropCampaign>().Where(c => c.FieldPlotId == new SumaqAgro.Platform.Farming.Domain.Model.ValueObjects.FieldPlotId(1)).ToQueryString().Contains("field_plot_id"),
        "MySQL translates strongly typed campaign plot references");
    var subscriptionsMigration = new SumaqAgro.Platform.Migrations.SubscriptionsParityAlignment();
    Check(subscriptionsMigration.UpOperations.All(operation =>
        operation is Microsoft.EntityFrameworkCore.Migrations.Operations.SqlOperation ||
        new[] { "subscriptions", "plans", "payments" }.Contains(operation.GetType().GetProperty("Table")?.GetValue(operation) as string)) &&
        !subscriptionsMigration.UpOperations.Any(operation => operation is Microsoft.EntityFrameworkCore.Migrations.Operations.UpdateDataOperation),
        "Subscriptions migration is scoped and does not overwrite catalog prices");
    var paymentType = db.Model.FindEntityType(typeof(SumaqAgro.Platform.Subscriptions.Domain.Model.Entities.Payment))!;
    Check(Equals(paymentType.FindProperty("Status")!.GetTypeMapping().Converter!.ConvertFromProvider("FAILED"),
            SumaqAgro.Platform.Subscriptions.Domain.Model.ValueObjects.EPaymentStatus.Rejected),
        "legacy FAILED payment rows remain readable as rejected");
    var profilesMigration = new SumaqAgro.Platform.Migrations.ProfilesParityAlignment();
    Check(profilesMigration.UpOperations.All(operation =>
        operation is Microsoft.EntityFrameworkCore.Migrations.Operations.SqlOperation ||
        new[] { "profiles", "cooperatives", "cooperative_members", "agronomist_invitations", "agronomist_assignments" }
            .Contains(operation.GetType().GetProperty("Table")?.GetValue(operation) as string)),
        "Profiles migration excludes pending Subscriptions operations");
    var operations = profilesMigration.UpOperations.ToList();
    Check(operations.FindIndex(operation => operation is Microsoft.EntityFrameworkCore.Migrations.Operations.SqlOperation sql &&
              sql.Sql.Contains("UUID()")) < operations.FindIndex(operation => operation is Microsoft.EntityFrameworkCore.Migrations.Operations.CreateIndexOperation),
        "Profiles migration backfills unique invitation tokens before creating their index");
}

// Exercise real MVC controllers, middleware, localizers and OpenAPI in memory with test doubles.
f = new Fixture();
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
var transport = new InProcessServer();
builder.Services.AddSingleton<IServer>(transport);
builder.Logging.ClearProviders();
builder.Logging.AddConsole().SetMinimumLevel(LogLevel.Error);
builder.Services.AddRouting();
builder.Services.AddLocalization();
builder.Services.AddControllers(o =>
{
    o.Conventions.Add(new KebabCaseRouteNamingConvention());
    o.Filters.Add(new AuthorizeAttribute());
    o.Conventions.Add(new SumaqAgro.Platform.Subscriptions.Infrastructure.Interfaces.AspNetCore.Configuration.DemoPaymentsConvention(false));
}).AddApplicationPart(typeof(UsersController).Assembly).AddApplicationPart(typeof(AuthorizationProbeController).Assembly)
  .AddDataAnnotationsLocalization(o => o.DataAnnotationLocalizerProvider = (type, factory) =>
      type.Namespace?.Contains("Subscriptions.Interfaces.Rest.Resources") == true
        ? factory.Create(typeof(SumaqAgro.Platform.Subscriptions.Resources.SubscriptionsMessages))
        : type.Namespace?.Contains("Profiles.Interfaces.Rest.Resources") == true
            ? factory.Create(typeof(SumaqAgro.Platform.Profiles.Resources.ProfilesMessages))
            : type.Namespace?.Contains("Farming.Interfaces.Rest.Resources") == true
                ? factory.Create(typeof(SumaqAgro.Platform.Farming.Resources.FarmingMessages))
                : type.Namespace?.Contains("Crop.Interfaces.Rest.Resources") == true
                    ? factory.Create(typeof(SumaqAgro.Platform.Crop.Resources.CropMessages))
                    : type.Namespace?.Contains("Certification.Interfaces.Rest") == true
                            ? factory.Create(typeof(SumaqAgro.Platform.Certification.Resources.CertificationMessages))
                            : factory.Create(typeof(IamMessages)));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton<Problems>();
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<IStringLocalizer<IamMessages>, StringLocalizer<IamMessages>>();
builder.Services.AddSingleton<IUserCommandService>(f.Commands);
builder.Services.AddSingleton<IUserQueryService>(f.Queries);
builder.Services.AddSingleton<ITokenService>(f.Jwt);
builder.Services.AddSingleton<IPasswordRecoveryService>(f.Recovery);
builder.Services.AddSingleton(Stub.For<IProfilesContextFacade>((method, _) => method.Name == "FetchFullNameByUserId"
    ? Task.FromResult<string?>("Ana Perez") : throw new NotSupportedException(method.Name)));
builder.Services.AddOpenApi(o =>
{
    o.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    o.AddOperationTransformer<BearerOperationTransformer>();
});
ProfilesChecks.Register(builder.Services);
SubscriptionsChecks.Register(builder.Services);
FarmingChecks.Register(builder.Services);
CropChecks.Register(builder.Services);
CertificationChecks.Register(builder.Services);
await using var app = builder.Build();
app.UseExceptionHandler();
app.UseRequestLocalization(new RequestLocalizationOptions().SetDefaultCulture("en").AddSupportedCultures("en", "es").AddSupportedUICultures("en", "es"));
app.UseRequestAuthorization();
app.MapControllers();
app.MapOpenApi();
await app.StartAsync();
using var http = transport.CreateClient();

var response = await http.GetAsync("/api/v1/field-plots?ownerUserId=1");
Check(response.StatusCode == HttpStatusCode.Unauthorized, "global custom authorization protects controllers without a local Authorize attribute");
http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
response = await http.GetAsync("/verification/authorization/account");
Check(response.StatusCode == HttpStatusCode.OK && (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt64() == Fixture.AccountId,
    "middleware resolves the email subject to the authenticated account and its long ID");
response = await http.GetAsync("/verification/authorization/director");
Check(response.StatusCode == HttpStatusCode.Forbidden, "custom role authorization denies a farmer access to director actions");
http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", token);
response = await http.GetAsync("/verification/authorization/account");
Check(response.StatusCode == HttpStatusCode.Unauthorized, "middleware does not treat Basic credentials as a Bearer token");
http.DefaultRequestHeaders.Authorization = null;
response = await http.GetAsync("/verification/authorization/public");
Check(response.StatusCode == HttpStatusCode.OK, "built-in AllowAnonymous is honored by the custom authorization filter");
response = await http.PostAsJsonAsync("/api/v1/tokens", new { email = Fixture.Email, password = Fixture.Password });
var auth = await response.Content.ReadFromJsonAsync<JsonElement>();
Check(response.StatusCode == HttpStatusCode.OK && auth.GetProperty("id").GetInt64() == Fixture.AccountId &&
      auth.GetProperty("fullName").GetString() == "Ana Perez" && auth.GetProperty("roles")[0].GetString() == "ROLE_FARMER",
    "POST tokens returns Spring payload including fullName, roles and long ID");
http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("es");
response = await http.PostAsJsonAsync("/api/v1/tokens", new { email = Fixture.Email, password = "incorrect" });
var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
Check(response.StatusCode == HttpStatusCode.Unauthorized && problem.GetProperty("detail").GetString() == "Correo o contraseña incorrectos.",
    "IAM ProblemDetails detail is localized to Spanish");
response = await http.PostAsJsonAsync("/api/v1/users", new { email = "invalid", password = Fixture.Password, roles = new[] { "ROLE_FARMER" }, profile = new { firstName = "Ana", lastName = "Perez" } });
Check(response.StatusCode == HttpStatusCode.BadRequest && (await response.Content.ReadAsStringAsync()).Contains("correo válido"),
    "record parameter validation is applied and localized");
response = await http.PostAsJsonAsync("/api/v1/users", new { email = "other@example.com", password = Fixture.Password, roles = (string[]?)null, profile = (object?)null });
Check(response.StatusCode == HttpStatusCode.BadRequest, "null registration roles/profile produce 400 rather than a server exception");
response = await http.PostAsJsonAsync("/api/v1/users", new { email = "other@example.com", password = Fixture.Password, roles = new[] { "ROLE_FARMER" }, profile = new { firstName = "Ana", lastName = "Perez" } });
Check(response.StatusCode == HttpStatusCode.Created, "POST users stays anonymous and creates an account");
response = await http.PostAsJsonAsync("/api/v1/password-recovery-requests", new { email = "missing@example.com" });
Check(response.StatusCode == HttpStatusCode.Accepted, "corrected recovery-request route returns 202 for unknown email");
f.ProviderFails = true;
response = await http.PostAsJsonAsync("/api/v1/password-recovery-requests", new { email = Fixture.Email });
Check(response.StatusCode == HttpStatusCode.Accepted, "provider failure does not disclose registered email");
f.RepositoryFails = true;
response = await http.PostAsJsonAsync("/api/v1/password-recovery-requests", new { email = Fixture.Email });
Check(response.StatusCode == HttpStatusCode.Accepted, "database failure does not disclose registered email");
f.RepositoryFails = f.ProviderFails = false;
f.SetToken(DateTime.UtcNow.AddMinutes(30));
response = await http.PostAsJsonAsync("/api/v1/password-resets", new { token = f.RawToken, newPassword = "changed-password" });
Check(response.StatusCode == HttpStatusCode.NoContent, "corrected password-reset route returns 204");
response = await http.PostAsJsonAsync("/api/v1/password-resets", new { token = f.RawToken, newPassword = "another-password" });
Check(response.StatusCode == HttpStatusCode.BadRequest, "HTTP reset rejects a reused link");
response = await http.PostAsJsonAsync("/api/v1/authentication/password-recovery/request", new { email = Fixture.Email });
Check(response.StatusCode == HttpStatusCode.NotFound, "old recovery verb route is removed");
var api = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
Check(api.GetProperty("components").GetProperty("securitySchemes").TryGetProperty("Bearer", out _) &&
      !api.GetProperty("paths").GetProperty("/api/v1/tokens").GetProperty("post").TryGetProperty("security", out _),
    "OpenAPI declares Bearer without AddJwtBearer and keeps anonymous token endpoint public");
Check(api.GetProperty("paths").GetProperty("/api/v1/field-plots").GetProperty("get").GetProperty("security").GetArrayLength() > 0,
    "OpenAPI marks protected operations as requiring Bearer");
await ProfilesChecks.Run(http, token, Check);
await SubscriptionsChecks.Run(http, token, Check);
await FarmingChecks.Run(http, token, Check);
await CropChecks.Run(http, token, Check);
await CertificationChecks.Run(http, token, f.User, Check);
await app.StopAsync();
var integrationOpenApi = System.Text.Json.Nodes.JsonNode.Parse(await http.GetStringAsync("/openapi/v1.json"))!;
var bodylessOperations = new HashSet<string>
{
    "post /api/v1/payment-notifications",
    "post /api/v1/password-recovery-requests",
    "post /api/v1/password-resets"
};
var apiOperations = integrationOpenApi["paths"]!.AsObject()
    .Where(path => path.Key.StartsWith("/api/v1/", StringComparison.Ordinal))
    .SelectMany(path => path.Value!.AsObject()
        .Where(operation => operation.Key is "get" or "post" or "put" or "patch" or "delete")
        .Select(operation => (Key: operation.Key + " " + path.Key, Operation: operation.Value!)))
    .ToArray();
Check(apiOperations.Where(operation => !bodylessOperations.Contains(operation.Key)).All(operation =>
        operation.Operation["responses"]!.AsObject().Any(response => response.Key.StartsWith('2') &&
            response.Value?["content"]?.AsObject().Any(media => media.Value?["schema"] is not null) == true)),
    "OpenAPI describes successful response bodies for every API operation returning data");
Check(integrationOpenApi["paths"]!["/api/v1/harvest-batches"]!["get"]!["responses"]!["200"]!["content"]!["application/json"]!["schema"]!["type"]!.GetValue<string>() == "array",
    "OpenAPI harvest workspace response is an array of batch-certificate entries");
Check(integrationOpenApi["components"]!["schemas"]!["CampaignLedgerResource"]!["properties"]!["cropCampaignId"] is not null,
    "OpenAPI ledger resource preserves cropCampaignId for frontend adapters");

if (args.Length == 2 && args[0] == "--export-openapi")
{
    var document = integrationOpenApi;
    var paths = document["paths"]!.AsObject();
    foreach (var route in paths.Select(entry => entry.Key).Where(route => !route.StartsWith("/api/v1/", StringComparison.Ordinal)).ToArray())
        paths.Remove(route);
    document.AsObject().Remove("servers");
    var destination = Path.GetFullPath(args[1]);
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    await File.WriteAllTextAsync(destination, document.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine("Exported API contracts without verification-only routes.");
}

Console.WriteLine($"Verified {passed} Shared/IAM/Profiles/Subscriptions/Farming/Crop/Certification checks. No database or external provider was contacted.");

internal sealed class ProbeRepository<T>(AppDbContext context) : BaseRepository<T>(context) where T : class
;
