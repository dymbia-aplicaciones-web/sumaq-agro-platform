using System.Net;
using Microsoft.AspNetCore.WebUtilities;
using SumaqAgro.Platform.Profiles.Application.QueryServices;
using SumaqAgro.Platform.Profiles.Domain.Model.Events;
using SumaqAgro.Platform.Profiles.Domain.Model.Queries;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
namespace SumaqAgro.Platform.Profiles.Application.Internal.EventHandlers;
public class AgronomistInvitedEventHandler(IEmailSender sender, ICooperativeQueryService cooperatives,
    IAfterCommitActions actions, IConfiguration configuration) : IEventHandler<AgronomistInvitedEvent>
{
    public Task Handle(AgronomistInvitedEvent domainEvent, CancellationToken ct)
    {
        if (sender.IsEnabled) actions.Enqueue(token => Send(domainEvent, token));
        return Task.CompletedTask;
    }
    private async Task Send(AgronomistInvitedEvent e, CancellationToken ct)
    {
        var name = WebUtility.HtmlEncode((await cooperatives.Handle(new GetCooperativeByIdQuery(e.CooperativeId), ct))?.BusinessName ?? "una cooperativa");
        var url = configuration["Profiles:AgronomistInvitation:FrontendUrl"] ?? "http://localhost:4200/iam/sign-up";
        var link = e.AccountExists ? new Uri(new Uri(url), "/iam/sign-in").AbsoluteUri : QueryHelpers.AddQueryString(url, new Dictionary<string, string?> { ["invitationToken"] = e.InvitationToken, ["email"] = e.Email });
        var subject = e.AccountExists ? "Te agregaron al equipo técnico de una cooperativa en SumaqAgro" : "Te invitaron a SumaqAgro como agrónomo";
        var html = e.AccountExists ? $"<p><strong>{name}</strong> te agregó a su equipo técnico en SumaqAgro.</p><p><a href=\"{WebUtility.HtmlEncode(link)}\">Ingresar a SumaqAgro</a></p>" : $"<p><strong>{name}</strong> te invitó a SumaqAgro para asesorar las parcelas de sus socios.</p><p><a href=\"{WebUtility.HtmlEncode(link)}\">Aceptar la invitación y crear mi cuenta</a></p><p>Si no esperabas esta invitación, puedes ignorar este correo.</p>";
        await sender.SendAsync(e.Email, subject, html, ct);
    }
}
