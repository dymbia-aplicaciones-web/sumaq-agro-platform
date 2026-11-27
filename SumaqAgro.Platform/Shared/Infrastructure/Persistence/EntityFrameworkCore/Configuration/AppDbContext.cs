using SumaqAgro.Platform.Certification.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using SumaqAgro.Platform.Crop.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using SumaqAgro.Platform.Farming.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using SumaqAgro.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using SumaqAgro.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configuration)
    {
        configuration.Properties<DateOnly>().HaveConversion<DateOnlyConverter>().HaveColumnType("date");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.AddInterceptors(new AuditableEntityInterceptor());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // IAM Context
        modelBuilder.ApplyIamConfiguration();

        // Profiles Context
        modelBuilder.ApplyProfilesConfiguration();

        // Subscriptions Context
        modelBuilder.ApplySubscriptionsConfiguration();

        modelBuilder.ApplyFarmingConfiguration();
        modelBuilder.ApplyCropConfiguration();
        modelBuilder.ApplyCertificationConfiguration();
        modelBuilder.ApplyCertificationConfiguration();

        // General Naming Convention for the database objects
        modelBuilder.UseSnakeCaseNamingConvention();
    }
}
