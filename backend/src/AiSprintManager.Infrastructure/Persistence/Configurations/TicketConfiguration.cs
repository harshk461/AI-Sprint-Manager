using AiSprintManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiSprintManager.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("tickets");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).HasMaxLength(4000);
        builder.Property(t => t.Priority).HasConversion<string>().HasMaxLength(32);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(32);

        builder.HasIndex(t => t.ProjectId);
        builder.HasIndex(t => t.SprintId);
        builder.HasIndex(t => t.AssignedTo);
        builder.HasIndex(t => t.Status);

        builder.HasOne(t => t.Assignee)
            .WithMany(u => u.AssignedTickets)
            .HasForeignKey(t => t.AssignedTo)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.Sprint)
            .WithMany(s => s.Tickets)
            .HasForeignKey(t => t.SprintId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.RequiredSkills)
            .WithOne(rs => rs.Ticket!)
            .HasForeignKey(rs => rs.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.AcceptanceCriteria)
            .WithOne(ac => ac.Ticket!)
            .HasForeignKey(ac => ac.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Comments)
            .WithOne(c => c.Ticket!)
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Activities)
            .WithOne(a => a.Ticket!)
            .HasForeignKey(a => a.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // Dependencies: this ticket depends on others.
        builder.HasMany(t => t.Dependencies)
            .WithOne(d => d.Ticket!)
            .HasForeignKey(d => d.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // Dependents: other tickets that depend on this one. Restrict to avoid multiple cascade paths.
        builder.HasMany(t => t.Dependents)
            .WithOne(d => d.DependsOnTicket!)
            .HasForeignKey(d => d.DependsOnTicketId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class TicketRequiredSkillConfiguration : IEntityTypeConfiguration<TicketRequiredSkill>
{
    public void Configure(EntityTypeBuilder<TicketRequiredSkill> builder)
    {
        builder.ToTable("ticket_required_skills");
        builder.HasKey(rs => new { rs.TicketId, rs.SkillId });

        builder.HasOne(rs => rs.Skill)
            .WithMany(s => s.TicketRequiredSkills)
            .HasForeignKey(rs => rs.SkillId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TicketDependencyConfiguration : IEntityTypeConfiguration<TicketDependency>
{
    public void Configure(EntityTypeBuilder<TicketDependency> builder)
    {
        builder.ToTable("ticket_dependencies");
        builder.HasKey(d => d.Id);

        builder.HasIndex(d => new { d.TicketId, d.DependsOnTicketId }).IsUnique();
    }
}

public class AcceptanceCriterionConfiguration : IEntityTypeConfiguration<AcceptanceCriterion>
{
    public void Configure(EntityTypeBuilder<AcceptanceCriterion> builder)
    {
        builder.ToTable("acceptance_criteria");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Text).IsRequired().HasMaxLength(1000);
        builder.Property(a => a.Kind).HasConversion<string>().HasMaxLength(32);
    }
}
