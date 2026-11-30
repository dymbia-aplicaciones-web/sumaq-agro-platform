using Cortex.Mediator.Notifications;

namespace SumaqAgro.Platform.Farming.Interfaces.Events;

/// <summary>Notifies other contexts that a plot has been linked to a monitoring polygon.</summary>
public sealed record FieldPlotPolygonLinkedIntegrationEvent(long FieldPlotId, string PolygonId) : INotification;
