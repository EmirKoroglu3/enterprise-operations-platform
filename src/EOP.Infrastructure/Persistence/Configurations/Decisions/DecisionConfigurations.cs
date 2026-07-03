using EOP.Domain.Decisions.Entities;
using EOP.Domain.Decisions.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Decisions;

public sealed class DecisionConfiguration : TenantEntityConfiguration<Decision>
{
    public override void Configure(EntityTypeBuilder<Decision> builder)
    {
        base.Configure(builder);
        builder.ToTable("decisions");
        builder.Property(d => d.Title).HasMaxLength(500).IsRequired();
        builder.Property(d => d.Summary).HasMaxLength(4000);
        builder.Property(d => d.BusinessJustification).HasMaxLength(8000);
        builder.Property(d => d.ExpectedBenefits).HasMaxLength(8000);
        builder.Property(d => d.Risks).HasMaxLength(8000);
        builder.Property(d => d.BusinessImpact).HasMaxLength(8000);
        builder.Property(d => d.TechnicalImpact).HasMaxLength(8000);

        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(d => d.Priority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(d => d.ApprovalMode).HasConversion<string>().HasMaxLength(48).IsRequired();

        builder.Navigation(d => d.Stakeholders).HasField("_stakeholders").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(d => d.ReviewCommittee).HasField("_reviewCommittee").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(d => d.Links).HasField("_links").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(d => d.Documents).HasField("_documents").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(d => d.StateTransitions).HasField("_transitions").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(d => d.ApprovalSteps).HasField("_approvalSteps").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(d => d.Approvals).HasField("_approvals").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(d => d.AuditEvents).HasField("_auditEvents").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(d => d.StateTransitions).WithOne().HasForeignKey(t => t.DecisionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(d => d.ApprovalSteps).WithOne().HasForeignKey(s => s.DecisionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(d => d.Approvals).WithOne().HasForeignKey(a => a.DecisionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(d => d.AuditEvents).WithOne().HasForeignKey(e => e.DecisionId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => new { d.TenantId, d.Status });
        builder.HasIndex(d => new { d.TenantId, d.OwnerUserId });
        builder.HasIndex(d => new { d.TenantId, d.ResponsibleDepartmentId });
        builder.HasIndex(d => new { d.TenantId, d.RelatedMeetingId });
        builder.HasIndex(d => new { d.TenantId, d.ReviewDate });
    }
}

public sealed class DecisionTypeConfiguration : TenantEntityConfiguration<DecisionType>
{
    public override void Configure(EntityTypeBuilder<DecisionType> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_types");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(t => new { t.TenantId, t.Code }).IsUnique();
    }
}

public sealed class DecisionCategoryConfiguration : TenantEntityConfiguration<DecisionCategory>
{
    public override void Configure(EntityTypeBuilder<DecisionCategory> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_categories");
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Color).HasMaxLength(16);
        builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
    }
}

public sealed class DecisionStakeholderConfiguration : BaseEntityConfiguration<DecisionStakeholder>
{
    public override void Configure(EntityTypeBuilder<DecisionStakeholder> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_stakeholders");
        builder.Property(s => s.TenantId).IsRequired();
        builder.HasIndex(s => new { s.DecisionId, s.UserId }).IsUnique();
    }
}

public sealed class DecisionReviewCommitteeMemberConfiguration : BaseEntityConfiguration<DecisionReviewCommitteeMember>
{
    public override void Configure(EntityTypeBuilder<DecisionReviewCommitteeMember> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_review_committee_members");
        builder.Property(s => s.TenantId).IsRequired();
        builder.HasIndex(s => new { s.DecisionId, s.UserId }).IsUnique();
    }
}

public sealed class DecisionLinkedObjectConfiguration : BaseEntityConfiguration<DecisionLinkedObject>
{
    public override void Configure(EntityTypeBuilder<DecisionLinkedObject> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_linked_objects");
        builder.Property(l => l.TenantId).IsRequired();
        builder.Property(l => l.ObjectType).HasMaxLength(64).IsRequired();
        builder.HasIndex(l => new { l.DecisionId, l.ObjectType, l.ObjectId }).IsUnique();
    }
}

public sealed class DecisionDocumentLinkConfiguration : BaseEntityConfiguration<DecisionDocumentLink>
{
    public override void Configure(EntityTypeBuilder<DecisionDocumentLink> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_document_links");
        builder.Property(l => l.TenantId).IsRequired();
        builder.HasIndex(l => new { l.DecisionId, l.MeetingDocumentId }).IsUnique();
    }
}

public sealed class DecisionStateTransitionConfiguration : BaseEntityConfiguration<DecisionStateTransition>
{
    public override void Configure(EntityTypeBuilder<DecisionStateTransition> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_state_transitions");
        builder.Property(t => t.TenantId).IsRequired();
        builder.Property(t => t.FromStatus).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.ToStatus).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.Reason).HasMaxLength(1000).IsRequired();
        builder.HasIndex(t => new { t.TenantId, t.DecisionId, t.OccurredAt });
    }
}

public sealed class DecisionApprovalStepConfiguration : BaseEntityConfiguration<DecisionApprovalStep>
{
    public override void Configure(EntityTypeBuilder<DecisionApprovalStep> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_approval_steps");
        builder.Property(s => s.TenantId).IsRequired();
        builder.HasIndex(s => new { s.DecisionId, s.Level, s.ParallelGroup, s.ApproverUserId }).IsUnique();
    }
}

public sealed class DecisionApprovalRecordConfiguration : BaseEntityConfiguration<DecisionApprovalRecord>
{
    public override void Configure(EntityTypeBuilder<DecisionApprovalRecord> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_approval_records");
        builder.Property(a => a.TenantId).IsRequired();
        builder.Property(a => a.Note).HasMaxLength(2000);
        builder.HasIndex(a => new { a.TenantId, a.DecisionId, a.OccurredAt });
        builder.HasIndex(a => new { a.TenantId, a.ApproverUserId });
    }
}

public sealed class DecisionAuditEventConfiguration : BaseEntityConfiguration<DecisionAuditEvent>
{
    public override void Configure(EntityTypeBuilder<DecisionAuditEvent> builder)
    {
        base.Configure(builder);
        builder.ToTable("decision_audit_events");
        builder.Property(a => a.TenantId).IsRequired();
        builder.Property(a => a.Action).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(a => a.Message).HasMaxLength(2000).IsRequired();
        builder.HasIndex(a => new { a.TenantId, a.DecisionId, a.OccurredAt });
    }
}

