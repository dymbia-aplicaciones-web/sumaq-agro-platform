using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Crop.Domain.Model.Aggregates;
namespace SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
public static class ModelBuilderExtensions
{
    public static void ApplyCropConfiguration(this ModelBuilder modelBuilder)
    {
        ConfigurePestReport(modelBuilder);
        ConfigureFieldInspection(modelBuilder);
        ConfigureTechnicalPrescription(modelBuilder);
        ConfigureRegionalBulletin(modelBuilder);
        ConfigureSatelliteObservation(modelBuilder);
        ConfigureClimateForecast(modelBuilder);
        ConfigureAgroclimaticAlert(modelBuilder);
    }
    private static void ConfigurePestReport(ModelBuilder model)
    {
        var builder = model.Entity<PestReport>();
        builder.Ignore(e => e.DomainEvents);
        builder.HasIndex(report => report.PlotId);
        builder.Property(report => report.Status).HasMaxLength(16).IsConcurrencyToken();
    }
    private static void ConfigureFieldInspection(ModelBuilder model)
    {
        var builder = model.Entity<FieldInspection>();
        builder.Ignore(e => e.DomainEvents);
        builder.HasIndex(inspection => inspection.PestReportId).IsUnique();
        builder.HasIndex(inspection => inspection.PlotId);
        builder.Property(inspection => inspection.Status).HasMaxLength(16).IsConcurrencyToken();
    }
    private static void ConfigureTechnicalPrescription(ModelBuilder model)
    {
        var builder = model.Entity<TechnicalPrescription>();
        builder.Ignore(e => e.DomainEvents);
        builder.HasIndex(prescription => prescription.PestReportId).IsUnique();
        builder.HasIndex(prescription => prescription.PlotId);
        builder.Property(prescription => prescription.Status).HasMaxLength(16).IsConcurrencyToken();
    }
    private static void ConfigureRegionalBulletin(ModelBuilder model)
    {
        var builder = model.Entity<RegionalBulletin>();
        builder.Ignore(e => e.DomainEvents);
        builder.Property(bulletin => bulletin.Region).HasMaxLength(255);
        builder.HasIndex(bulletin => new { bulletin.Region, bulletin.PublishedAt });
    }
    private static void ConfigureSatelliteObservation(ModelBuilder model)
    {
        var builder = model.Entity<SatelliteObservation>();
        builder.Ignore(e => e.DomainEvents);
        builder.Property(observation => observation.ImportKey).HasMaxLength(64);
        builder.HasIndex(observation => observation.ImportKey).IsUnique();
        builder.HasIndex(observation => new { observation.PlotId, observation.CapturedAt });
    }
    private static void ConfigureClimateForecast(ModelBuilder model)
    {
        var builder = model.Entity<ClimateForecast>();
        builder.Ignore(e => e.DomainEvents);
        builder.Property(forecast => forecast.Region).HasMaxLength(255);
        builder.HasIndex(forecast => new { forecast.Region, forecast.ForecastDate });
    }
    private static void ConfigureAgroclimaticAlert(ModelBuilder model)
    {
        var builder = model.Entity<AgroclimaticAlert>();
        builder.Ignore(e => e.DomainEvents);
        builder.Property(alert => alert.Region).HasMaxLength(255);
        builder.HasIndex(alert => new { alert.Region, alert.IssuedAt });
    }
}
