using Microsoft.EntityFrameworkCore;
using SumaqAgro.Platform.Profiles.Domain.Model.Aggregates;
using SumaqAgro.Platform.Profiles.Domain.Model.Entities;
using SumaqAgro.Platform.Profiles.Domain.Model.ValueObjects;
using SumaqAgro.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;

namespace SumaqAgro.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Model builder extensions for the Profiles bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies the Profiles configuration to the database model.
    /// </summary>
    /// <param name="builder">The model builder of the database context.</param>
    public static void ApplyProfilesConfiguration(this ModelBuilder builder)
    {
        // Profile aggregate
        builder.Entity<Profile>().HasKey(profile => profile.Id);
        builder.Entity<Profile>().Property(profile => profile.Id)
            .HasConversion(new StronglyTypedIdConverter<ProfileId, long>(id => id.Value,
                value => new ProfileId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Profile>().Property(profile => profile.UserId).IsRequired();
        // No foreign key to the IAM context: bounded contexts reference each other by identifier only
        builder.Entity<Profile>().HasIndex(profile => profile.UserId).IsUnique();
        builder.Entity<Profile>().OwnsOne(profile => profile.Name, name =>
        {
            name.WithOwner().HasForeignKey("Id");
            name.Property(value => value.FirstName).HasColumnName("first_name").IsRequired().HasMaxLength(100);
            name.Property(value => value.LastName).HasColumnName("last_name").IsRequired().HasMaxLength(100);
        });
        builder.Entity<Profile>().Ignore(profile => profile.FirstName);
        builder.Entity<Profile>().Ignore(profile => profile.LastName);
        builder.Entity<Profile>().Property(profile => profile.PhoneNumber).HasMaxLength(15);
        builder.Entity<Profile>().Property(profile => profile.PreferredLanguage)
            .HasConversion(
                language => language.ToString().ToUpperInvariant(),
                value => Enum.Parse<EPreferredLanguage>(value, true))
            .IsRequired()
            .HasMaxLength(2);

        // Cooperative aggregate
        builder.Entity<Cooperative>().HasKey(cooperative => cooperative.Id);
        builder.Entity<Cooperative>().Property(cooperative => cooperative.Id)
            .HasConversion(new StronglyTypedIdConverter<CooperativeId, long>(id => id.Value,
                value => new CooperativeId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Cooperative>().Property(cooperative => cooperative.Ruc).IsRequired().HasMaxLength(11);
        builder.Entity<Cooperative>().HasIndex(cooperative => cooperative.Ruc).IsUnique();
        builder.Entity<Cooperative>().Property(cooperative => cooperative.BusinessName).IsRequired()
            .HasMaxLength(255);
        builder.Entity<Cooperative>().Property(cooperative => cooperative.Region).IsRequired().HasMaxLength(255);
        builder.Entity<Cooperative>().Property(cooperative => cooperative.ManagerUserId).IsRequired();

        // CooperativeMember entity
        builder.Entity<CooperativeMember>().HasKey(member => member.Id);
        builder.Entity<CooperativeMember>().Property(member => member.Id)
            .HasConversion(new StronglyTypedIdConverter<CooperativeMemberId, long>(id => id.Value,
                value => new CooperativeMemberId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<CooperativeMember>().Property(member => member.CooperativeId)
            .HasConversion(new StronglyTypedIdConverter<CooperativeId, long>(id => id.Value,
                value => new CooperativeId(value)))
            .IsRequired();
        builder.Entity<CooperativeMember>().Property(member => member.Dni).IsRequired().HasMaxLength(8);
        builder.Entity<CooperativeMember>().OwnsOne(member => member.Name, name =>
        {
            name.WithOwner().HasForeignKey("Id");
            name.Property(value => value.FirstName).HasColumnName("first_name").IsRequired().HasMaxLength(100);
            name.Property(value => value.LastName).HasColumnName("last_name").IsRequired().HasMaxLength(100);
        });
        builder.Entity<CooperativeMember>().Ignore(member => member.FirstName);
        builder.Entity<CooperativeMember>().Ignore(member => member.LastName);
        builder.Entity<CooperativeMember>().Property(member => member.Community).IsRequired().HasMaxLength(100);
        builder.Entity<CooperativeMember>().HasIndex(member => member.UserId);
        builder.Entity<CooperativeMember>().HasIndex(member => new { member.CooperativeId, member.Dni }).IsUnique();
        builder.Entity<Cooperative>()
            .HasMany(cooperative => cooperative.Members)
            .WithOne()
            .HasForeignKey(member => member.CooperativeId)
            .IsRequired();

        builder.Entity<Profile>().Property(p => p.Dni).HasMaxLength(8);
        builder.Entity<Profile>().Ignore(p => p.DomainEvents);
        builder.Entity<Cooperative>().Property(c => c.InstitutionalEmail).HasMaxLength(150);
        builder.Entity<Cooperative>().Property(c => c.LegalRepresentative).HasMaxLength(150);
        builder.Entity<Cooperative>().Property(c => c.HeadquartersAddress).HasMaxLength(255);
        builder.Entity<Cooperative>().Property(c => c.SwitchboardPhone).HasMaxLength(15);
        builder.Entity<CooperativeMember>().Property(m => m.Active).HasDefaultValue(true);
        // AgronomistInvitation entity
        builder.Entity<AgronomistInvitation>().HasKey(invitation => invitation.Id);
        builder.Entity<AgronomistInvitation>().Property(invitation => invitation.Id)
            .HasConversion(new StronglyTypedIdConverter<AgronomistInvitationId, long>(id => id.Value,
                value => new AgronomistInvitationId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<AgronomistInvitation>().Property(invitation => invitation.CooperativeId)
            .HasConversion(new StronglyTypedIdConverter<CooperativeId, long>(id => id.Value,
                value => new CooperativeId(value)))
            .IsRequired();
        builder.Entity<AgronomistInvitation>().Property(invitation => invitation.Email).IsRequired()
            .HasMaxLength(255);
        builder.Entity<AgronomistInvitation>().Property(invitation => invitation.Status)
            .HasConversion(
                status => status.ToString().ToUpperInvariant(),
                value => Enum.Parse<EInvitationStatus>(value, true))
            .IsRequired()
            .HasMaxLength(16);
        builder.Entity<Cooperative>()
            .HasMany(cooperative => cooperative.Invitations)
            .WithOne()
            .HasForeignKey(invitation => invitation.CooperativeId)
            .IsRequired();

        builder.Entity<AgronomistInvitation>().Property(i => i.InvitationToken).IsRequired().HasMaxLength(36);
        builder.Entity<AgronomistInvitation>().HasIndex(i => i.InvitationToken).IsUnique();
        builder.Entity<AgronomistInvitation>().Property(i => i.AgronomistUserId);
        // AgronomistAssignment aggregate
        builder.Entity<AgronomistAssignment>().HasKey(assignment => assignment.Id);
        builder.Entity<AgronomistAssignment>().Property(assignment => assignment.Id)
            .HasConversion(new StronglyTypedIdConverter<AgronomistAssignmentId, long>(id => id.Value,
                value => new AgronomistAssignmentId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<AgronomistAssignment>().Property(assignment => assignment.CooperativeId).IsRequired();
        builder.Entity<AgronomistAssignment>().Property(assignment => assignment.AgronomistUserId)
            .IsRequired()
            .IsConcurrencyToken();
        builder.Entity<AgronomistAssignment>().Property(assignment => assignment.PlotId).IsRequired();
        builder.Entity<AgronomistAssignment>().HasIndex(assignment => assignment.CooperativeId);

        builder.Entity<AgronomistAssignment>().Property(a => a.ProducerUserId);
        // A plot can only carry one active assignment at a time
        builder.Entity<AgronomistAssignment>().Property<long?>("ActivePlotId")
            .HasComputedColumnSql("CASE WHEN active THEN plot_id ELSE NULL END", true);
        builder.Entity<AgronomistAssignment>().HasIndex("ActivePlotId").IsUnique();

        builder.Entity<AgronomistAssignment>().OwnsMany(assignment => assignment.History, history =>
        {
            history.ToTable("assignment_history");
            history.WithOwner().HasForeignKey("AssignmentId");
            history.Property<long>("Id").ValueGeneratedOnAdd();
            history.HasKey("Id");
            history.Property(entry => entry.AgronomistUserId);
            history.Property(entry => entry.AssignedAt);
            history.Property(entry => entry.EndedAt);
        });
    }
}
