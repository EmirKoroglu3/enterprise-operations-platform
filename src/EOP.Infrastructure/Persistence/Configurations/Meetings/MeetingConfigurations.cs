using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Meetings;

public sealed class MeetingConfiguration : TenantEntityConfiguration<Meeting>
{
    public override void Configure(EntityTypeBuilder<Meeting> builder)
    {
        base.Configure(builder);
        builder.ToTable("meetings");
        builder.Property(m => m.Title).HasMaxLength(300).IsRequired();
        builder.Property(m => m.Description).HasMaxLength(4000);
        builder.Property(m => m.TimeZone).HasMaxLength(64).IsRequired();
        builder.Property(m => m.OnlineMeetingUrl).HasMaxLength(2048);
        builder.Property(m => m.CancellationReason).HasMaxLength(1000);
        builder.Property(m => m.RecurrenceDaysOfWeek).HasMaxLength(64);
        builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(m => m.Priority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(m => m.Format).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(m => m.Scope).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(m => m.RecurrenceFrequency).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Navigation(m => m.Participants).HasField("_participants").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(m => m.Documents).HasField("_documents").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(m => m.Labels).HasField("_labels").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(m => m.Participants).WithOne().HasForeignKey(p => p.MeetingId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(m => m.Documents).WithOne().HasForeignKey(d => d.MeetingId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(m => m.Labels).WithOne().HasForeignKey(l => l.MeetingId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(m => new { m.TenantId, m.Status, m.StartAt });
        builder.HasIndex(m => new { m.TenantId, m.MeetingRoomId, m.StartAt });
        builder.HasIndex(m => new { m.TenantId, m.OrganizerUserId });
        builder.HasIndex(m => new { m.TenantId, m.DepartmentId });
    }
}

public sealed class MeetingParticipantConfiguration : TenantEntityConfiguration<MeetingParticipant>
{
    public override void Configure(EntityTypeBuilder<MeetingParticipant> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_participants");
        builder.Property(p => p.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(p => p.Source).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(p => p.AttendanceRequirement).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(p => p.InvitationStatus).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(p => p.ExternalEmail).HasMaxLength(320);
        builder.Property(p => p.ExternalName).HasMaxLength(200);
        builder.HasIndex(p => new { p.TenantId, p.MeetingId });
        builder.HasIndex(p => new { p.TenantId, p.UserId });
        builder.HasIndex(p => new { p.MeetingId, p.Source, p.UserId });
        builder.HasIndex(p => new { p.MeetingId, p.Source, p.DepartmentId });
        builder.HasIndex(p => new { p.MeetingId, p.Source, p.AuthorizationRoleId });
    }
}

public sealed class MeetingAttendanceRecordConfiguration : TenantEntityConfiguration<MeetingAttendanceRecord>
{
    public override void Configure(EntityTypeBuilder<MeetingAttendanceRecord> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_attendance_records");
        builder.HasIndex(r => new { r.TenantId, r.MeetingId, r.ParticipantId }).IsUnique();
    }
}

public sealed class MeetingDocumentConfiguration : TenantEntityConfiguration<MeetingDocument>
{
    public override void Configure(EntityTypeBuilder<MeetingDocument> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_documents");
        builder.Property(d => d.DocumentType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(d => d.FileName).HasMaxLength(500).IsRequired();
        builder.Property(d => d.ContentType).HasMaxLength(200).IsRequired();
        builder.Property(d => d.StorageKey).HasMaxLength(1000).IsRequired();
        builder.HasIndex(d => new { d.TenantId, d.MeetingId });
    }
}

public sealed class MeetingLabelAssignmentConfiguration : BaseEntityConfiguration<MeetingLabelAssignment>
{
    public override void Configure(EntityTypeBuilder<MeetingLabelAssignment> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_label_assignments");
        builder.Property(a => a.TenantId).IsRequired();
        builder.HasIndex(a => new { a.MeetingId, a.LabelId }).IsUnique();
    }
}

public sealed class MeetingTypeConfiguration : TenantEntityConfiguration<MeetingType>
{
    public override void Configure(EntityTypeBuilder<MeetingType> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_types");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Code).HasMaxLength(50).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(1000);
        builder.HasIndex(t => new { t.TenantId, t.Code }).IsUnique();
    }
}

public sealed class MeetingCategoryConfiguration : TenantEntityConfiguration<MeetingCategory>
{
    public override void Configure(EntityTypeBuilder<MeetingCategory> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_categories");
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Color).HasMaxLength(16);
        builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
    }
}

public sealed class MeetingLabelConfiguration : TenantEntityConfiguration<MeetingLabel>
{
    public override void Configure(EntityTypeBuilder<MeetingLabel> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_labels");
        builder.Property(l => l.Name).HasMaxLength(200).IsRequired();
        builder.Property(l => l.Color).HasMaxLength(16).IsRequired();
        builder.HasIndex(l => new { l.TenantId, l.Name }).IsUnique();
    }
}

public sealed class MeetingTemplateConfiguration : TenantEntityConfiguration<MeetingTemplate>
{
    public override void Configure(EntityTypeBuilder<MeetingTemplate> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_templates");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.DefaultFormat).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.DefaultScope).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(t => t.DefaultPriority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(t => new { t.TenantId, t.Name });
    }
}

public sealed class MeetingRoomConfiguration : TenantEntityConfiguration<MeetingRoom>
{
    public override void Configure(EntityTypeBuilder<MeetingRoom> builder)
    {
        base.Configure(builder);
        builder.ToTable("meeting_rooms");
        builder.Property(r => r.Name).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Code).HasMaxLength(50).IsRequired();
        builder.Property(r => r.Location).HasMaxLength(500);
        builder.HasIndex(r => new { r.TenantId, r.Code }).IsUnique();
    }
}
