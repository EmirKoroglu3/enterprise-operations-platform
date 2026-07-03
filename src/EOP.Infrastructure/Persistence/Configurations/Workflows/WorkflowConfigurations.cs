using EOP.Domain.Workflows.Entities;
using EOP.Domain.Workflows.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Workflows;

public sealed class WorkflowCategoryConfiguration : TenantEntityConfiguration<WorkflowCategory>
{
    public override void Configure(EntityTypeBuilder<WorkflowCategory> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_categories");
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Color).HasMaxLength(16);
        builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
    }
}

public sealed class WorkflowTemplateConfiguration : TenantEntityConfiguration<WorkflowTemplate>
{
    public override void Configure(EntityTypeBuilder<WorkflowTemplate> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_templates");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(4000);
        builder.Property(t => t.DefinitionJson).HasMaxLength(16000);
        builder.Property(t => t.GraphJson).HasMaxLength(32000);
        builder.Property(t => t.Scope).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(t => new { t.TenantId, t.Scope });
        builder.HasIndex(t => new { t.TenantId, t.CategoryId });
        builder.HasIndex(t => new { t.TenantId, t.IsActive });
    }
}

public sealed class WorkflowDefinitionConfiguration : TenantEntityConfiguration<WorkflowDefinition>
{
    public override void Configure(EntityTypeBuilder<WorkflowDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_definitions");
        builder.Property(w => w.Name).HasMaxLength(200).IsRequired();
        builder.Property(w => w.Code).HasMaxLength(50).IsRequired();
        builder.Property(w => w.Description).HasMaxLength(4000);

        builder.Navigation(w => w.Versions).HasField("_versions").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(w => w.Versions).WithOne().HasForeignKey(v => v.WorkflowDefinitionId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(w => new { w.TenantId, w.Code }).IsUnique();
        builder.HasIndex(w => new { w.TenantId, w.CategoryId });
        builder.HasIndex(w => new { w.TenantId, w.IsActive });
        builder.HasIndex(w => new { w.TenantId, w.PublishedVersionId });
    }
}

public sealed class WorkflowVersionConfiguration : TenantEntityConfiguration<WorkflowVersion>
{
    public override void Configure(EntityTypeBuilder<WorkflowVersion> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_versions");
        builder.Property(v => v.State).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(v => v.Changelog).HasMaxLength(2000);

        builder.Navigation(v => v.Nodes).HasField("_nodes").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(v => v.Edges).HasField("_edges").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(v => v.Nodes).WithOne().HasForeignKey(n => n.WorkflowVersionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(v => v.Edges).WithOne().HasForeignKey(e => e.WorkflowVersionId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => new { v.TenantId, v.WorkflowDefinitionId, v.VersionNumber }).IsUnique();
        builder.HasIndex(v => new { v.TenantId, v.State });
        builder.HasIndex(v => new { v.TenantId, v.IsActive });
    }
}

public sealed class WorkflowNodeConfiguration : TenantEntityConfiguration<WorkflowNode>
{
    public override void Configure(EntityTypeBuilder<WorkflowNode> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_nodes");
        builder.Property(n => n.NodeType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(n => n.Name).HasMaxLength(200).IsRequired();
        builder.Property(n => n.ConfigJson).HasMaxLength(16000);
        builder.Property(n => n.PositionX);
        builder.Property(n => n.PositionY);
        builder.Property(n => n.Width);
        builder.Property(n => n.Height);
        builder.HasIndex(n => new { n.TenantId, n.WorkflowVersionId, n.NodeType });
        builder.HasIndex(n => new { n.TenantId, n.WorkflowVersionId, n.IsActive });
    }
}

public sealed class WorkflowEdgeConfiguration : TenantEntityConfiguration<WorkflowEdge>
{
    public override void Configure(EntityTypeBuilder<WorkflowEdge> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_edges");
        builder.Property(e => e.EdgeType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.ConditionExpression).HasMaxLength(4000);
        builder.HasIndex(e => new { e.TenantId, e.WorkflowVersionId, e.FromNodeId });
        builder.HasIndex(e => new { e.TenantId, e.WorkflowVersionId, e.ToNodeId });
    }
}

public sealed class WorkflowInstanceConfiguration : TenantEntityConfiguration<WorkflowInstance>
{
    public override void Configure(EntityTypeBuilder<WorkflowInstance> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_instances");
        builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(i => i.VariablesJson).HasMaxLength(16000);

        builder.Navigation(i => i.LinkedObjects).HasField("_linkedObjects").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.Events).HasField("_events").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.Steps).HasField("_steps").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.Approvals).HasField("_approvals").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(i => i.LinkedObjects).WithOne().HasForeignKey(l => l.WorkflowInstanceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(i => i.Events).WithOne().HasForeignKey(e => e.WorkflowInstanceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(i => i.Steps).WithOne().HasForeignKey(s => s.WorkflowInstanceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(i => i.Approvals).WithOne().HasForeignKey(a => a.WorkflowInstanceId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => new { i.TenantId, i.WorkflowDefinitionId });
        builder.HasIndex(i => new { i.TenantId, i.WorkflowVersionId });
        builder.HasIndex(i => new { i.TenantId, i.Status });
        builder.HasIndex(i => new { i.TenantId, i.CreatedAt });
    }
}

public sealed class WorkflowLinkedObjectConfiguration : TenantEntityConfiguration<WorkflowLinkedObject>
{
    public override void Configure(EntityTypeBuilder<WorkflowLinkedObject> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_linked_objects");
        builder.Property(l => l.ObjectType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(l => l.ExternalReference).HasMaxLength(200);
        builder.HasIndex(l => new { l.TenantId, l.WorkflowInstanceId });
        builder.HasIndex(l => new { l.TenantId, l.ObjectType, l.ObjectId });
    }
}

public sealed class WorkflowExecutionEventConfiguration : TenantEntityConfiguration<WorkflowExecutionEvent>
{
    public override void Configure(EntityTypeBuilder<WorkflowExecutionEvent> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_execution_events");
        builder.Property(e => e.EventType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.Message).HasMaxLength(2000).IsRequired();
        builder.HasIndex(e => new { e.TenantId, e.WorkflowInstanceId, e.OccurredAt });
        builder.HasIndex(e => new { e.TenantId, e.ActorUserId });
    }
}

public sealed class WorkflowStepExecutionConfiguration : TenantEntityConfiguration<WorkflowStepExecution>
{
    public override void Configure(EntityTypeBuilder<WorkflowStepExecution> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_step_executions");
        builder.Property(s => s.Note).HasMaxLength(2000);
        builder.HasIndex(s => new { s.TenantId, s.WorkflowInstanceId, s.EnteredAt });
        builder.HasIndex(s => new { s.TenantId, s.NodeId });
    }
}

public sealed class WorkflowApprovalRequestConfiguration : TenantEntityConfiguration<WorkflowApprovalRequest>
{
    public override void Configure(EntityTypeBuilder<WorkflowApprovalRequest> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_approval_requests");
        builder.Property(r => r.Mode).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(r => r.Decision).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.Navigation(r => r.Assignees).HasField("_assignees").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(r => r.Records).HasField("_records").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(r => r.Assignees).WithOne().HasForeignKey(a => a.WorkflowApprovalRequestId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(r => r.Records).WithOne().HasForeignKey(a => a.WorkflowApprovalRequestId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.TenantId, r.WorkflowInstanceId, r.NodeId });
        builder.HasIndex(r => new { r.TenantId, r.Decision });
        builder.HasIndex(r => new { r.TenantId, r.DueAt });
    }
}

public sealed class WorkflowApprovalAssigneeConfiguration : TenantEntityConfiguration<WorkflowApprovalAssignee>
{
    public override void Configure(EntityTypeBuilder<WorkflowApprovalAssignee> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_approval_assignees");
        builder.HasIndex(a => new { a.WorkflowApprovalRequestId, a.UserId }).IsUnique();
        builder.HasIndex(a => new { a.TenantId, a.UserId });
    }
}

public sealed class WorkflowApprovalRecordConfiguration : TenantEntityConfiguration<WorkflowApprovalRecord>
{
    public override void Configure(EntityTypeBuilder<WorkflowApprovalRecord> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_approval_records");
        builder.Property(r => r.Note).HasMaxLength(2000);
        builder.HasIndex(r => new { r.TenantId, r.WorkflowApprovalRequestId, r.OccurredAt });
        builder.HasIndex(r => new { r.TenantId, r.ApproverUserId });
    }
}

public sealed class WorkflowDesignerSnapshotConfiguration : TenantEntityConfiguration<WorkflowDesignerSnapshot>
{
    public override void Configure(EntityTypeBuilder<WorkflowDesignerSnapshot> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_designer_snapshots");
        builder.Property(s => s.GraphJson).HasMaxLength(64000).IsRequired();
        builder.Property(s => s.ChangeSummary).HasMaxLength(500);
        builder.HasIndex(s => new { s.TenantId, s.WorkflowVersionId, s.RevisionNumber }).IsUnique();
    }
}

public sealed class WorkflowSimulationSessionConfiguration : TenantEntityConfiguration<WorkflowSimulationSession>
{
    public override void Configure(EntityTypeBuilder<WorkflowSimulationSession> builder)
    {
        base.Configure(builder);
        builder.ToTable("workflow_simulation_sessions");
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(s => s.TimelineJson).HasMaxLength(32000).IsRequired();
        builder.HasIndex(s => new { s.TenantId, s.WorkflowVersionId, s.Status });
    }
}
