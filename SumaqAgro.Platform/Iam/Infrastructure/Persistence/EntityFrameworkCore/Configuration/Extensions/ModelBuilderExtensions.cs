using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Iam.Domain.Model.Aggregates;
using SumaqAgro.Platform.Iam.Domain.Model.Entities;
using SumaqAgro.Platform.Iam.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;

namespace SumaqAgro.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Model builder extensions for the IAM bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies the IAM configuration to the database model.
    /// </summary>
    /// <param name="builder">The model builder of the database context.</param>
    public static void ApplyIamConfiguration(this ModelBuilder builder)
    {
        // User aggregate
        builder.Entity<User>().HasKey(user => user.Id);
        builder.Entity<User>().Property(user => user.Id)
            .HasConversion(new StronglyTypedIdConverter<UserId, long>(id => id.Value, value => new UserId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<User>().Property(user => user.Email).IsRequired().HasMaxLength(254);
        builder.Entity<User>().HasIndex(user => user.Email).IsUnique();
        builder.Entity<User>().Property(user => user.PasswordHash).IsRequired().HasMaxLength(60);

        // Role entity and the roles granted to each user
        builder.Entity<Role>().HasKey(role => role.Id);
        builder.Entity<Role>().Property(role => role.Id)
            .HasConversion(new StronglyTypedIdConverter<RoleId, long>(id => id.Value, value => new RoleId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Role>().Property(role => role.Name).IsRequired().HasConversion<string>().HasMaxLength(32);
        builder.Entity<Role>().HasIndex(role => role.Name).IsUnique();

        builder.Entity<User>()
            .HasMany(user => user.Roles)
            .WithMany(role => role.Users)
            .UsingEntity("user_roles");

        // PasswordResetToken aggregate
        builder.Entity<PasswordResetToken>().HasKey(token => token.Digest);
        builder.Entity<PasswordResetToken>().Property(token => token.Digest).IsRequired().HasMaxLength(64);
        builder.Entity<PasswordResetToken>().Property(token => token.UserId)
            .HasConversion(new StronglyTypedIdConverter<UserId, long>(id => id.Value, value => new UserId(value)))
            .IsRequired();
        builder.Entity<PasswordResetToken>().Property(token => token.ExpiresAt).IsRequired();
        builder.Entity<PasswordResetToken>().Property(token => token.Used).IsConcurrencyToken();
        builder.Entity<PasswordResetToken>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(token => token.UserId)
            .HasConstraintName("f_k_password_reset_tokens__user_user_id");
    }
}
