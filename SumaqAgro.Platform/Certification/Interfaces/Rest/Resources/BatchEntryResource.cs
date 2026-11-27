namespace SumaqAgro.Platform.Certification.Interfaces.Rest.Resources;

public sealed record BatchEntryResource(HarvestBatchResource Batch, QualityCertificateResource? Certificate);
