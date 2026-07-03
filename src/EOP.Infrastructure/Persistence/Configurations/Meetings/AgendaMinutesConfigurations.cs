using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Meetings;

public sealed class AgendaItemConfiguration : TenantEntityConfiguration<AgendaItem>
{
    public override void Configure(EntityTypeBuilder<AgendaItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_items");
        builder.Property(i => i.Title).HasMaxLength(500).IsRequired();
        builder.Property(i => i.Notes).HasMaxLength(4000);
        builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Navigation(i => i.Attachments).HasField("_attachments").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.Tags).HasField("_tags").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.PrivateViewers).HasField("_privateViewers").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(i => i.Attachments).WithOne().HasForeignKey(a => a.AgendaItemId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(i => new { i.TenantId, i.MeetingId, i.OrderIndex });
        builder.HasIndex(i => new { i.TenantId, i.MeetingId, i.Status });
    }
}

public sealed class AgendaItemTagAssignmentConfiguration : BaseEntityConfiguration<AgendaItemTagAssignment>
{
    public override void Configure(EntityTypeBuilder<AgendaItemTagAssignment> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_item_tag_assignments");
        builder.Property(a => a.TenantId).IsRequired();
        builder.HasIndex(a => new { a.AgendaItemId, a.TagId }).IsUnique();
    }
}

public sealed class AgendaItemPrivateViewerConfiguration : BaseEntityConfiguration<AgendaItemPrivateViewer>
{
    public override void Configure(EntityTypeBuilder<AgendaItemPrivateViewer> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_item_private_viewers");
        builder.Property(v => v.TenantId).IsRequired();
        builder.HasIndex(v => new { v.AgendaItemId, v.UserId }).IsUnique();
    }
}

public sealed class AgendaItemAttachmentConfiguration : TenantEntityConfiguration<AgendaItemAttachment>
{
    public override void Configure(EntityTypeBuilder<AgendaItemAttachment> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_item_attachments");
        builder.Property(a => a.Name).HasMaxLength(500).IsRequired();
        builder.Property(a => a.Kind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(a => a.Url).HasMaxLength(2048);
        builder.Property(a => a.StorageKey).HasMaxLength(1000);
        builder.Property(a => a.ContentType).HasMaxLength(200);
        builder.HasIndex(a => new { a.TenantId, a.AgendaItemId });
    }
}

public sealed class AgendaCategoryConfiguration : TenantEntityConfiguration<AgendaCategory>
{
    public override void Configure(EntityTypeBuilder<AgendaCategory> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_categories");
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Color).HasMaxLength(16);
        builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
    }
}

public sealed class AgendaTagConfiguration : TenantEntityConfiguration<AgendaTag>
{
    public override void Configure(EntityTypeBuilder<AgendaTag> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_tags");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Color).HasMaxLength(16).IsRequired();
        builder.HasIndex(t => new { t.TenantId, t.Name }).IsUnique();
    }
}

public sealed class AgendaTemplateConfiguration : TenantEntityConfiguration<AgendaTemplate>
{
    public override void Configure(EntityTypeBuilder<AgendaTemplate> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_templates");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Navigation(t => t.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(t => t.Items).WithOne().HasForeignKey(i => i.TemplateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(t => new { t.TenantId, t.Name });
    }
}

public sealed class AgendaTemplateItemConfiguration : TenantEntityConfiguration<AgendaTemplateItem>
{
    public override void Configure(EntityTypeBuilder<AgendaTemplateItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("agenda_template_items");
        builder.Property(i => i.Title).HasMaxLength(500).IsRequired();
        builder.HasIndex(i => new { i.TenantId, i.TemplateId, i.OrderIndex });
    }
}

public sealed class MeetingLiveSessionConfiguration : TenantEntityConfiguration<MeetingLiveSession>
{
    public override void Configure(EntityTypeBuilder<MeetingLiveSession> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_live_sessions");
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(s => new { s.TenantId, s.MeetingId }).IsUnique();
    }
}

public sealed class MeetingMinutesConfiguration : TenantEntityConfiguration<MeetingMinutes>
{
    public override void Configure(EntityTypeBuilder<MeetingMinutes> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_minutes");
        builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Navigation(m => m.Sections).HasField("_sections").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(m => m.Versions).HasField("_versions").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(m => m.Sections).WithOne().HasForeignKey(s => s.MinutesId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(m => m.Versions).WithOne().HasForeignKey(v => v.MinutesId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(m => new { m.TenantId, m.MeetingId }).IsUnique();
    }
}

public sealed class MinutesSectionConfiguration : TenantEntityConfiguration<MinutesSection>
{
    public override void Configure(EntityTypeBuilder<MinutesSection> builder)
    {
        base.Configure(builder);
        builder.ToTable("minutes_sections");
        builder.Property(s => s.Title).HasMaxLength(500).IsRequired();
        builder.Property(s => s.ContentHtml).IsRequired();
        builder.Navigation(s => s.SpeakerEntries).HasField("_speakerEntries").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(s => s.Comments).HasField("_comments").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(s => s.Attachments).HasField("_attachments").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(s => s.SpeakerEntries).WithOne().HasForeignKey(e => e.SectionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(s => s.Comments).WithOne().HasForeignKey(c => c.SectionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(s => s.Attachments).WithOne().HasForeignKey(a => a.SectionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(s => new { s.TenantId, s.MinutesId, s.OrderIndex });
    }
}

public sealed class MinutesVersionConfiguration : TenantEntityConfiguration<MinutesVersion>
{
    public override void Configure(EntityTypeBuilder<MinutesVersion> builder)
    {
        base.Configure(builder);
        builder.ToTable("minutes_versions");
        builder.Property(v => v.SnapshotJson).IsRequired();
        builder.HasIndex(v => new { v.TenantId, v.MinutesId, v.VersionNumber });
    }
}

public sealed class MinutesSpeakerEntryConfiguration : TenantEntityConfiguration<MinutesSpeakerEntry>
{
    public override void Configure(EntityTypeBuilder<MinutesSpeakerEntry> builder)
    {
        base.Configure(builder);
        builder.ToTable("minutes_speaker_entries");
        builder.Property(e => e.Note).HasMaxLength(4000).IsRequired();
        builder.HasIndex(e => new { e.TenantId, e.SectionId });
    }
}

public sealed class MinutesSectionCommentConfiguration : TenantEntityConfiguration<MinutesSectionComment>
{
    public override void Configure(EntityTypeBuilder<MinutesSectionComment> builder)
    {
        base.Configure(builder);
        builder.ToTable("minutes_section_comments");
        builder.Property(c => c.Content).HasMaxLength(4000).IsRequired();
        builder.HasIndex(c => new { c.TenantId, c.SectionId });
    }
}

public sealed class MinutesSectionAttachmentConfiguration : TenantEntityConfiguration<MinutesSectionAttachment>
{
    public override void Configure(EntityTypeBuilder<MinutesSectionAttachment> builder)
    {
        base.Configure(builder);
        builder.ToTable("minutes_section_attachments");
        builder.Property(a => a.Name).HasMaxLength(500).IsRequired();
        builder.Property(a => a.Kind).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(a => a.Url).HasMaxLength(2048);
        builder.Property(a => a.StorageKey).HasMaxLength(1000);
        builder.HasIndex(a => new { a.TenantId, a.SectionId });
    }
}

public sealed class DiscussionItemConfiguration : TenantEntityConfiguration<DiscussionItem>
{
    public override void Configure(EntityTypeBuilder<DiscussionItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("discussion_items");
        builder.Property(d => d.Title).HasMaxLength(500).IsRequired();
        builder.Property(d => d.Summary).HasMaxLength(4000);
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Navigation(d => d.Participants).HasField("_participants").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(d => new { d.TenantId, d.MeetingId });
    }
}

public sealed class DiscussionParticipantConfiguration : BaseEntityConfiguration<DiscussionParticipant>
{
    public override void Configure(EntityTypeBuilder<DiscussionParticipant> builder)
    {
        base.Configure(builder);
        builder.ToTable("discussion_participants");
        builder.Property(p => p.TenantId).IsRequired();
        builder.HasIndex(p => new { p.DiscussionItemId, p.UserId }).IsUnique();
    }
}

public sealed class PendingDecisionConfiguration : TenantEntityConfiguration<PendingDecision>
{
    public override void Configure(EntityTypeBuilder<PendingDecision> builder)
    {
        base.Configure(builder);
        builder.ToTable("pending_decisions");
        builder.Property(d => d.Title).HasMaxLength(500).IsRequired();
        builder.Property(d => d.Description).HasMaxLength(4000);
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(d => new { d.TenantId, d.MeetingId });
        builder.HasIndex(d => new { d.TenantId, d.DecisionId });
    }
}

public sealed class PendingActionItemConfiguration : TenantEntityConfiguration<PendingActionItem>
{
    public override void Configure(EntityTypeBuilder<PendingActionItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("pending_action_items");
        builder.Property(a => a.Title).HasMaxLength(500).IsRequired();
        builder.Property(a => a.Description).HasMaxLength(4000);
        builder.Property(a => a.Priority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(a => new { a.TenantId, a.MeetingId });
        builder.HasIndex(a => new { a.TenantId, a.DecisionId });
        builder.HasIndex(a => new { a.TenantId, a.TaskId });
    }
}

public sealed class MeetingTimelineEventConfiguration : TenantEntityConfiguration<MeetingTimelineEvent>
{
    public override void Configure(EntityTypeBuilder<MeetingTimelineEvent> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_timeline_events");
        builder.Property(e => e.EventType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        builder.HasIndex(e => new { e.TenantId, e.MeetingId, e.OccurredAt });
    }
}
