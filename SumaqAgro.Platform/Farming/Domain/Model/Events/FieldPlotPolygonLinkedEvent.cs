using SumaqAgro.Platform.Shared.Domain.Model.Events;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Farming.Domain.Model.Events;
public record FieldPlotPolygonLinkedEvent(long FieldPlotId, string PolygonId) : IEvent;
