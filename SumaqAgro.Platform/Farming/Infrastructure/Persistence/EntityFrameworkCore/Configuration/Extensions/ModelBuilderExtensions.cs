using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SumaqAgro.Platform.Farming.Domain.Model.Aggregates;
using SumaqAgro.Platform.Farming.Domain.Model.Entities;
using SumaqAgro.Platform.Farming.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
namespace SumaqAgro.Platform.Farming.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
public static class ModelBuilderExtensions
{
    public static void ApplyFarmingConfiguration(this ModelBuilder builder)
    {
        var plots = builder.Entity<FieldPlot>(); plots.HasKey(p => p.Id);
        plots.Property(p => p.Id).HasConversion(new StronglyTypedIdConverter<FieldPlotId, long>(v => v.Value, v => new(v))).ValueGeneratedOnAdd();
        plots.Ignore(p => p.DomainEvents);
        plots.Property(p => p.Name).HasMaxLength(100); plots.Property(p => p.Region).HasMaxLength(150);
        plots.Property(p => p.AreaHectares).HasPrecision(10, 2);
        plots.HasIndex(p => new { p.OwnerUserId, p.Name }).IsUnique();
        plots.Property(p => p.AgroMonitoringPolygonId).IsConcurrencyToken();
        plots.Property(p => p.Boundary).HasConversion(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<GeoCoordinate[]>(v, (JsonSerializerOptions?)null),
            new ValueComparer<GeoCoordinate[]?>((a,b) => a == b || (a != null && b != null && a.SequenceEqual(b)),
                v => v == null ? 0 : v.Aggregate(0, (h,p) => HashCode.Combine(h,p)), v => v == null ? null : v.ToArray()));
        plots.OwnsOne(p => p.SoilBaseline, soil =>
        {
            soil.WithOwner().HasForeignKey("FieldPlotId");
            soil.Property<FieldPlotId>("FieldPlotId").HasColumnName("id").HasConversion(new StronglyTypedIdConverter<FieldPlotId,long>(v => v.Value, v => new(v)));
            soil.Property(s => s.Ph).HasPrecision(4,2); soil.Property(s => s.Texture).HasMaxLength(16);
            soil.Property(s => s.OrganicMatterPercentage).HasPrecision(5,2);
        });
        var campaigns = builder.Entity<CropCampaign>(); campaigns.HasKey(c => c.Id);
        campaigns.Property(c => c.Id).HasConversion(new StronglyTypedIdConverter<CropCampaignId,long>(v => v.Value, v => new(v))).ValueGeneratedOnAdd();
        campaigns.Property(c => c.FieldPlotId).HasConversion(new StronglyTypedIdConverter<FieldPlotId,long>(v => v.Value, v => new(v)));
        campaigns.Ignore(c => c.DomainEvents);
        campaigns.HasOne<FieldPlot>().WithMany().HasForeignKey(c => c.FieldPlotId);
        campaigns.Property(c => c.Status).IsConcurrencyToken().HasMaxLength(16);
        campaigns.Property<long?>("ActiveFieldPlotId").HasComputedColumnSql("CASE WHEN status = 'IN_PROGRESS' THEN field_plot_id ELSE NULL END", true);
        campaigns.HasIndex("ActiveFieldPlotId").IsUnique();
        var ledgers = builder.Entity<CampaignLedger>(); ledgers.HasKey(l => l.Id);
        ledgers.Property(l => l.Id).ValueGeneratedOnAdd();
        ledgers.Property(l => l.CropCampaignId).HasConversion(new StronglyTypedIdConverter<CropCampaignId,long>(v => v.Value, v => new(v)));
        ledgers.HasIndex(l => l.CropCampaignId).IsUnique();
        ledgers.HasOne<CropCampaign>().WithOne().HasForeignKey<CampaignLedger>(l => l.CropCampaignId);
        ledgers.Property(l => l.YieldUnit).HasMaxLength(20); ledgers.Property(l => l.Currency).HasMaxLength(3);
        ledgers.Property(l => l.ExpectedYield).HasPrecision(12,2); ledgers.Property(l => l.ActualYield).HasPrecision(12,2);
        ledgers.Property(l => l.Version).IsConcurrencyToken();
        ledgers.Ignore(l => l.DomainEvents); ledgers.Ignore(l => l.TotalInvestment); ledgers.Ignore(l => l.BreakevenPrice);
        ledgers.HasMany(l => l.Entries).WithOne().HasForeignKey("CampaignLedgerId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        ledgers.Navigation(l => l.Entries).HasField("_entries").UsePropertyAccessMode(PropertyAccessMode.Field);
        var entries = builder.Entity<ExpenseEntry>(); entries.HasKey(e => e.Id); entries.Property(e => e.Id).ValueGeneratedOnAdd();
        entries.Property(e => e.Category).HasMaxLength(20); entries.Property(e => e.Description).HasMaxLength(120);
        entries.Property(e => e.Quantity).HasPrecision(12,2); entries.Property(e => e.UnitPrice).HasPrecision(12,2);
        entries.Property(e => e.ClientSyncId).HasMaxLength(64); entries.Ignore(e => e.Total);
    }
}
