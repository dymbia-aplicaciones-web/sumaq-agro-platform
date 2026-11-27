using System.Security.Cryptography;
using System.Text;
using SumaqAgro.Platform.Shared.Domain.Model.Aggregates.Internal;
using SumaqAgro.Platform.Certification.Domain.Model.ValueObjects;
namespace SumaqAgro.Platform.Certification.Domain.Model.Aggregates;

public sealed class QualityCertificate : AggregateRoot
{
    private QualityCertificate() { }
    public QualityCertificate(string certificateNumber,long harvestBatchId,string qualityCategory,string certificateHash,long issuedByUserId,DateTimeOffset issuedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(certificateNumber);
        if(harvestBatchId <= 0 || issuedByUserId <= 0) throw new ArgumentException("Identifiers must be positive.");
        if(!Enum.TryParse<QualityCategory>(qualityCategory,out var category) || !Enum.IsDefined(category) || category.ToString() != qualityCategory) throw new ArgumentException("Invalid category.");
        CertificateNumber=certificateNumber.Trim(); HarvestBatchId=harvestBatchId; QualityCategory=qualityCategory;
        CertificateHash=new CertificateHash(certificateHash).Value; IssuedByUserId=issuedByUserId; IssuedAt=issuedAt.ToUniversalTime();
    }
    public bool Verify(string? hash)
    {
        if(Status != "ACTIVE" || hash is null) return false;
        try { return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(CertificateHash),Encoding.ASCII.GetBytes(new CertificateHash(hash).Value)); }
        catch(ArgumentException) { return false; }
    }
    public long Id { get; private set; }
    public string CertificateNumber { get; private set; } = "";
    public long HarvestBatchId { get; private set; }
    public string QualityCategory { get; private set; } = "";
    public string CertificateHash { get; private set; } = "";
    public long IssuedByUserId { get; private set; }
    public DateTimeOffset IssuedAt { get; private set; }
    public string Status { get; private set; } = "ACTIVE";

    public void Revoke()
    {
        if (Status == "REVOKED") throw new InvalidOperationException("The certificate is already revoked.");
        Status = "REVOKED";
    }
}
