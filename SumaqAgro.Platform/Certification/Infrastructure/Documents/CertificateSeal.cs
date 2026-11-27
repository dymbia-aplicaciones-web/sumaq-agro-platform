using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
namespace SumaqAgro.Platform.Certification.Infrastructure.Documents;

public static class CertificateSeal
{
    public static string Create(HarvestBatch batch, string number, long issuer, DateTimeOffset issuedAt)
    {
        // java.time.Instant prints fractions in groups of three digits.
        var utc = issuedAt.UtcDateTime;
        var fraction = utc.Ticks % TimeSpan.TicksPerSecond;
        var timestamp = utc.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
        if (fraction != 0) timestamp += "." + utc.ToString(fraction % 10000 == 0 ? "fff" : fraction % 10 == 0 ? "ffffff" : "fffffff00", CultureInfo.InvariantCulture);
        timestamp += "Z";
        var canonical = string.Join("|", number.Trim(), batch.BatchCode, batch.Id.ToString(CultureInfo.InvariantCulture), batch.CropType, batch.QualityCategory, batch.QualityScore?.ToString(CultureInfo.InvariantCulture), issuer.ToString(CultureInfo.InvariantCulture), timestamp);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }
}
