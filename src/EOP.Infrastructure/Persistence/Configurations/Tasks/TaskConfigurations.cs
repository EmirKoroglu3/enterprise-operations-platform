using EOP.Domain.Tasks.Entities;
using EOP.Domain.Tasks.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Tasks;

public sealed class WorkTaskConfiguration : TenantEntityConfiguration<WorkTask>
{
    public override void Configure(EntityTypeBuilder<WorkTask> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_tasks");
        builder.Property(t => t.Title).HasMaxLength(500).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(8000);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.Priority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.Source).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.EscalationLevel).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.PlannedHours).HasPrecision(10, 2);
        builder.Property(t => t.EstimatedHours).HasPrecision(10, 2);
        builder.Property(t => t.ActualHours).HasPrecision(10, 2);
        builder.Property(t => t.RemainingHours).HasPrecision(10, 2);

        builder.Navigation(t => t.Assignees).HasField("_assignees").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Tags).HasField("_tags").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.ChecklistItems).HasField("_checklistItems").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Dependencies).HasField("_dependencies").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Comments).HasField("_comments").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Attachments).HasField("_attachments").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Links).HasField("_links").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.Documents).HasField("_documents").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(t => t.ActivityEvents).HasField("_activityEvents").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(t => t.Assignees).WithOne().HasForeignKey(a => a.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Tags).WithOne().HasForeignKey(a => a.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.ChecklistItems).WithOne().HasForeignKey(c => c.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Dependencies).WithOne().HasForeignKey(d => d.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Comments).WithOne().HasForeignKey(c => c.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Attachments).WithOne().HasForeignKey(a => a.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Links).WithOne().HasForeignKey(l => l.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Documents).WithOne().HasForeignKey(d => d.TaskId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.ActivityEvents).WithOne().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => new { t.TenantId, t.Status });
        builder.HasIndex(t => new { t.TenantId, t.ResponsibleUserId });
        builder.HasIndex(t => new { t.TenantId, t.ResponsibleDepartmentId });
        builder.HasIndex(t => new { t.TenantId, t.ResponsibleTeamId });
        builder.HasIndex(t => new { t.TenantId, t.DueDate });
        builder.HasIndex(t => new { t.TenantId, t.KanbanColumnId, t.KanbanOrderIndex });
        builder.HasIndex(t => new { t.TenantId, t.RelatedMeetingId });
        builder.HasIndex(t => new { t.TenantId, t.PendingActionItemId });
        builder.HasIndex(t => new { t.TenantId, t.ParentTaskId });
    }
}

public sealed class WorkTaskTypeConfiguration : TenantEntityConfiguration<WorkTaskType>
{
    public override void Configure(EntityTypeBuilder<WorkTaskType> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_types");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.HasIndex(t => new { t.TenantId, t.Name }).IsUnique();
    }
}

public sealed class WorkTaskCategoryConfiguration : TenantEntityConfiguration<WorkTaskCategory>
{
    public override void Configure(EntityTypeBuilder<WorkTaskCategory> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_categories");
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(2000);
        builder.Property(c => c.Color).HasMaxLength(16);
        builder.HasIndex(c => new { c.TenantId, c.Name }).IsUnique();
    }
}

public sealed class WorkTaskTagConfiguration : TenantEntityConfiguration<WorkTaskTag>
{
    public override void Configure(EntityTypeBuilder<WorkTaskTag> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_tags");
        builder.Property(t => t.Name).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Color).HasMaxLength(16);
        builder.HasIndex(t => new { t.TenantId, t.Name }).IsUnique();
    }
}

public sealed class WorkTaskTemplateConfiguration : TenantEntityConfiguration<WorkTaskTemplate>
{
    public override void Configure(EntityTypeBuilder<WorkTaskTemplate> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_templates");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.DefaultPriority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.DefaultEstimatedHours).HasPrecision(10, 2);
        builder.Property(t => t.ChecklistJson).HasMaxLength(8000);
        builder.HasIndex(t => new { t.TenantId, t.Name }).IsUnique();
    }
}

public sealed class WorkTaskSlaPolicyConfiguration : TenantEntityConfiguration<WorkTaskSlaPolicy>
{
    public override void Configure(EntityTypeBuilder<WorkTaskSlaPolicy> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_sla_policies");
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.HasIndex(p => new { p.TenantId, p.Name }).IsUnique();
    }
}

public sealed class WorkTaskKanbanColumnConfiguration : TenantEntityConfiguration<WorkTaskKanbanColumn>
{
    public override void Configure(EntityTypeBuilder<WorkTaskKanbanColumn> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_kanban_columns");
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.MappedStatus).HasConversion<string>().HasMaxLength(32);
        builder.Property(c => c.SwimlaneKey).HasMaxLength(64);
        builder.HasIndex(c => new { c.TenantId, c.OrderIndex });
        builder.HasIndex(c => new { c.TenantId, c.SwimlaneKey, c.OrderIndex });
    }
}

public sealed class WorkTaskAssigneeConfiguration : TenantEntityConfiguration<WorkTaskAssignee>
{
    public override void Configure(EntityTypeBuilder<WorkTaskAssignee> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_assignees");
        builder.Property(a => a.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(a => new { a.TaskId, a.UserId, a.Role }).IsUnique();
        builder.HasIndex(a => new { a.TenantId, a.UserId });
    }
}

public sealed class WorkTaskTagAssignmentConfiguration : TenantEntityConfiguration<WorkTaskTagAssignment>
{
    public override void Configure(EntityTypeBuilder<WorkTaskTagAssignment> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_tag_assignments");
        builder.HasIndex(a => new { a.TaskId, a.TagId }).IsUnique();
    }
}

public sealed class WorkTaskChecklistItemConfiguration : TenantEntityConfiguration<WorkTaskChecklistItem>
{
    public override void Configure(EntityTypeBuilder<WorkTaskChecklistItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_checklist_items");
        builder.Property(c => c.Title).HasMaxLength(500).IsRequired();
        builder.HasIndex(c => new { c.TaskId, c.OrderIndex });
    }
}

public sealed class WorkTaskDependencyConfiguration : TenantEntityConfiguration<WorkTaskDependency>
{
    public override void Configure(EntityTypeBuilder<WorkTaskDependency> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_dependencies");
        builder.Property(d => d.DependencyType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(d => new { d.TaskId, d.RelatedTaskId, d.DependencyType }).IsUnique();
        builder.HasIndex(d => new { d.TenantId, d.RelatedTaskId });
    }
}

public sealed class WorkTaskCommentConfiguration : TenantEntityConfiguration<WorkTaskComment>
{
    public override void Configure(EntityTypeBuilder<WorkTaskComment> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_comments");
        builder.Property(c => c.Content).HasMaxLength(4000).IsRequired();
        builder.HasIndex(c => new { c.TenantId, c.TaskId, c.CreatedAt });
    }
}

public sealed class WorkTaskAttachmentConfiguration : TenantEntityConfiguration<WorkTaskAttachment>
{
    public override void Configure(EntityTypeBuilder<WorkTaskAttachment> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_attachments");
        builder.Property(a => a.Name).HasMaxLength(500).IsRequired();
        builder.Property(a => a.Url).HasMaxLength(2000);
        builder.Property(a => a.StorageKey).HasMaxLength(500);
        builder.HasIndex(a => new { a.TenantId, a.TaskId });
    }
}

public sealed class WorkTaskLinkedObjectConfiguration : TenantEntityConfiguration<WorkTaskLinkedObject>
{
    public override void Configure(EntityTypeBuilder<WorkTaskLinkedObject> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_linked_objects");
        builder.Property(l => l.ObjectType).HasMaxLength(64).IsRequired();
        builder.HasIndex(l => new { l.TaskId, l.ObjectType, l.ObjectId }).IsUnique();
    }
}

public sealed class WorkTaskDocumentLinkConfiguration : TenantEntityConfiguration<WorkTaskDocumentLink>
{
    public override void Configure(EntityTypeBuilder<WorkTaskDocumentLink> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_document_links");
        builder.HasIndex(l => new { l.TaskId, l.MeetingDocumentId }).IsUnique();
    }
}

public sealed class WorkTaskActivityEventConfiguration : TenantEntityConfiguration<WorkTaskActivityEvent>
{
    public override void Configure(EntityTypeBuilder<WorkTaskActivityEvent> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_activity_events");
        builder.Property(e => e.ActivityType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.Message).HasMaxLength(2000).IsRequired();
        builder.HasIndex(e => new { e.TenantId, e.TaskId, e.OccurredAt });
    }
}

public sealed class WorkTaskChangeHistoryConfiguration : TenantEntityConfiguration<WorkTaskChangeHistory>
{
    public override void Configure(EntityTypeBuilder<WorkTaskChangeHistory> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_change_history");
        builder.Property(h => h.FieldName).HasMaxLength(128).IsRequired();
        builder.Property(h => h.OldValue).HasMaxLength(4000);
        builder.Property(h => h.NewValue).HasMaxLength(4000);
        builder.HasIndex(h => new { h.TenantId, h.TaskId, h.ChangedAt });
    }
}

public sealed class WorkTaskWorkflowIntegrationPointConfiguration : TenantEntityConfiguration<WorkTaskWorkflowIntegrationPoint>
{
    public override void Configure(EntityTypeBuilder<WorkTaskWorkflowIntegrationPoint> builder)
    {
        base.Configure(builder);
        builder.ToTable("work_task_workflow_integration_points");
        builder.Property(p => p.IntegrationKey).HasMaxLength(128).IsRequired();
        builder.Property(p => p.PayloadJson).HasMaxLength(8000);
        builder.HasIndex(p => new { p.TenantId, p.TaskId, p.IntegrationKey }).IsUnique();
    }
}
