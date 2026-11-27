using System.Net;
using SumaqAgro.Platform.Crop.Domain.Model.Events;
using SumaqAgro.Platform.Crop.Application.Internal.OutboundServices;
using SumaqAgro.Platform.Shared.Application.Internal.EventHandlers;
using SumaqAgro.Platform.Shared.Application.Internal.OutboundServices;
namespace SumaqAgro.Platform.Crop.Application.Internal.EventHandlers;
public class AgroclimaticAlertIssuedEventHandler(IExternalFarmingService farming,IExternalIamService iam,
    IEmailSender sender,IAfterCommitActions actions,ILogger<AgroclimaticAlertIssuedEventHandler> logger) : IEventHandler<AgroclimaticAlertIssuedEvent>
{
    public Task Handle(AgroclimaticAlertIssuedEvent e,CancellationToken ct)
    {
        if(!sender.IsEnabled || e.Severity is not ("HIGH" or "CRITICAL")) return Task.CompletedTask;
        actions.Enqueue(async token =>
        {
            foreach(var userId in (await farming.FetchOwnersByRegion(e.Region,token)).Distinct())
            {
                var email=await iam.FetchEmail(userId,token); if(string.IsNullOrWhiteSpace(email)) continue;
                try
                {
                    var html=$"<h2>{WebUtility.HtmlEncode(e.Title)}</h2><p><strong>Región:</strong> {WebUtility.HtmlEncode(e.Region)}<br><strong>Severidad:</strong> {WebUtility.HtmlEncode(e.Severity)}</p><p>{WebUtility.HtmlEncode(e.Description)}</p><p>Revisa tus parcelas en SumaqAgro y consulta a tu agrónomo si necesitas apoyo.</p><p>Fuente: {WebUtility.HtmlEncode(e.Source)}</p>";
                    await sender.SendAsync(email,$"SumaqAgro: {e.Title} en {e.Region}",html,token);
                }
                catch(Exception) { logger.LogWarning("An alert notification could not be delivered for account {AccountId}.",userId); }
            }
        });
        return Task.CompletedTask;
    }
}
