using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Certification.Domain.Model.Aggregates;
namespace SumaqAgro.Platform.Certification.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyCertificationConfiguration(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HarvestBatch>(builder =>
        {
            builder.Ignore(x => x.DomainEvents);

            builder.HasIndex(batch => batch.BatchCode).IsUnique();
            builder.Ignore(batch => batch.RepresentativeSample);
            builder.Property(batch => batch.BatchCode).HasMaxLength(40);
            builder.Property(batch => batch.Status).IsConcurrencyToken();
            builder.Property(batch => batch.NetWeightKg).HasPrecision(12, 3).IsConcurrencyToken();
            builder.Property(batch => batch.SampleIdentifier).HasMaxLength(40).IsConcurrencyToken();
            builder.Property(batch => batch.SampleWeightKg).HasPrecision(12, 3);
            builder.Ignore(x => x.IsReadyForCertification);
        });
        modelBuilder.Entity<QualityCertificate>(builder =>
        {
            builder.Ignore(x => x.DomainEvents);

            builder.HasOne<HarvestBatch>().WithOne().HasForeignKey<QualityCertificate>(certificate => certificate.HarvestBatchId);
            builder.HasIndex(certificate => certificate.CertificateNumber).IsUnique();
            builder.Property(certificate => certificate.CertificateNumber).HasMaxLength(40);
            builder.Property(certificate => certificate.CertificateHash).HasMaxLength(64);
            builder.Property(certificate => certificate.Status).IsConcurrencyToken();

        });
    }
}
