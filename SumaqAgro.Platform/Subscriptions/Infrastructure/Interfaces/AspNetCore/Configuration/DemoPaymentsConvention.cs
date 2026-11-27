using Microsoft.AspNetCore.Mvc.ApplicationModels;
using SumaqAgro.Platform.Subscriptions.Interfaces.Rest;

namespace SumaqAgro.Platform.Subscriptions.Infrastructure.Interfaces.AspNetCore.Configuration;

/// <summary>Mirrors Spring's conditional demo controller, including endpoint discovery.</summary>
public class DemoPaymentsConvention(bool enabled) : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        if (enabled) return;
        var controller = application.Controllers.SingleOrDefault(c => c.ControllerType.AsType() == typeof(DemoPaymentsController));
        if (controller is not null) application.Controllers.Remove(controller);
    }
}
