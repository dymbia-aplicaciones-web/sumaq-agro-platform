namespace SumaqAgro.Platform.Crop.Domain.Model.Commands;
public record RecordPestReportCommand(long PlotId,long ReporterId,string Description,string Severity);
