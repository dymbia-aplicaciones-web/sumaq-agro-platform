using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
using SumaqAgro.Platform.Certification.Domain.Model.Commands;
using SumaqAgro.Platform.Shared.Application.Model;
namespace SumaqAgro.Platform.Certification.Application.CommandServices;

public interface IQualityCertificateCommandService
{
    Task<Result<QualityCertificate>> Handle(IssueQualityCertificateCommand command, CancellationToken ct);
    Task<Result<QualityCertificate>> Handle(RevokeQualityCertificateCommand command, CancellationToken ct);
}
