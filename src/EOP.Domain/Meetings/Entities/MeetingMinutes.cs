using EOP.Domain.Meetings.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.Meetings.Entities;

public class MeetingMinutes : TenantEntity
{
    private readonly List<MinutesSection> _sections = [];
    private readonly List<MinutesVersion> _versions = [];

    private MeetingMinutes()
    {
    }

    public Guid MeetingId { get; private set; }
    public MinutesStatus Status { get; private set; } = MinutesStatus.Draft;
    public DateTimeOffset? PublishedAt { get; private set; }
    public int VersionNumber { get; private set; } = 1;

    public IReadOnlyCollection<MinutesSection> Sections => _sections.AsReadOnly();
    public IReadOnlyCollection<MinutesVersion> Versions => _versions.AsReadOnly();

    public static MeetingMinutes Create(Guid tenantId, Guid meetingId, Guid createdById, DateTimeOffset createdAt)
    {
        var minutes = new MeetingMinutes
        {
            Id = Guid.NewGuid(),
            MeetingId = meetingId
        };
        minutes.AssignTenant(tenantId);
        minutes.MarkAsCreated(createdById, createdAt);
        return minutes;
    }

    public MinutesSection AddSection(
        string title,
        string contentHtml,
        int orderIndex,
        Guid? agendaItemId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();
        var section = MinutesSection.Create(TenantId, Id, title, contentHtml, orderIndex, agendaItemId, userId, timestamp);
        _sections.Add(section);
        MarkAsUpdated(userId, timestamp);
        return section;
    }

    public void UpdateSection(
        Guid sectionId,
        string title,
        string contentHtml,
        Guid? agendaItemId,
        Guid userId,
        DateTimeOffset timestamp)
    {
        EnsureEditable();
        var section = _sections.FirstOrDefault(s => s.Id == sectionId)
            ?? throw new DomainException("Minutes section not found.");
        section.Update(title, contentHtml, agendaItemId, userId, timestamp);
        MarkAsUpdated(userId, timestamp);
    }

    public void RemoveSection(Guid sectionId, Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();
        var section = _sections.FirstOrDefault(s => s.Id == sectionId)
            ?? throw new DomainException("Minutes section not found.");
        section.SoftDelete(userId, timestamp);
        MarkAsUpdated(userId, timestamp);
    }

    public void AutoSave(Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();
        MarkAsUpdated(userId, timestamp);
    }

    public MinutesVersion Publish(Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();
        var snapshot = CreateVersionSnapshot(userId, timestamp);
        Status = MinutesStatus.Published;
        PublishedAt = timestamp;
        VersionNumber++;
        MarkAsUpdated(userId, timestamp);
        return snapshot;
    }

    public void RevertToDraft(Guid userId, DateTimeOffset timestamp)
    {
        Status = MinutesStatus.Draft;
        PublishedAt = null;
        MarkAsUpdated(userId, timestamp);
    }

    public void RestoreVersion(IReadOnlyList<MinutesSectionSnapshot> snapshots, Guid userId, DateTimeOffset timestamp)
    {
        EnsureEditable();

        foreach (var section in _sections.ToList())
        {
            _sections.Remove(section);
        }

        foreach (var snapshot in snapshots.OrderBy(s => s.OrderIndex))
        {
            var restored = MinutesSection.RestoreFromSnapshot(TenantId, Id, snapshot, userId, timestamp);
            _sections.Add(restored);
        }

        MarkAsUpdated(userId, timestamp);
    }

    private MinutesVersion CreateVersionSnapshot(Guid userId, DateTimeOffset timestamp)
    {
        var snapshots = _sections.Select(s => s.CreateSnapshot()).ToList();
        var version = MinutesVersion.Create(
            TenantId,
            Id,
            VersionNumber,
            snapshots,
            userId,
            timestamp);
        _versions.Add(version);
        return version;
    }

    private void EnsureEditable()
    {
        if (Status == MinutesStatus.Published)
        {
            throw new DomainException("Published minutes must be reverted to draft before editing.");
        }
    }
}

public class MinutesSection : TenantEntity
{
    private readonly List<MinutesSpeakerEntry> _speakerEntries = [];
    private readonly List<MinutesSectionComment> _comments = [];
    private readonly List<MinutesSectionAttachment> _attachments = [];

    private MinutesSection()
    {
    }

    public Guid MinutesId { get; private set; }
    public Guid? AgendaItemId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string ContentHtml { get; private set; } = string.Empty;
    public int OrderIndex { get; private set; }

    public IReadOnlyCollection<MinutesSpeakerEntry> SpeakerEntries => _speakerEntries.AsReadOnly();
    public IReadOnlyCollection<MinutesSectionComment> Comments => _comments.AsReadOnly();
    public IReadOnlyCollection<MinutesSectionAttachment> Attachments => _attachments.AsReadOnly();

    public static MinutesSection Create(
        Guid tenantId,
        Guid minutesId,
        string title,
        string contentHtml,
        int orderIndex,
        Guid? agendaItemId,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var section = new MinutesSection
        {
            Id = Guid.NewGuid(),
            MinutesId = minutesId,
            Title = title.Trim(),
            ContentHtml = contentHtml,
            OrderIndex = orderIndex,
            AgendaItemId = agendaItemId
        };
        section.AssignTenant(tenantId);
        section.MarkAsCreated(createdById, createdAt);
        return section;
    }

    public static MinutesSection RestoreFromSnapshot(
        Guid tenantId,
        Guid minutesId,
        MinutesSectionSnapshot snapshot,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var section = new MinutesSection
        {
            Id = Guid.NewGuid(),
            MinutesId = minutesId,
            Title = snapshot.Title,
            ContentHtml = snapshot.ContentHtml,
            OrderIndex = snapshot.OrderIndex,
            AgendaItemId = snapshot.AgendaItemId
        };
        section.AssignTenant(tenantId);
        section.MarkAsCreated(createdById, createdAt);
        return section;
    }

    public void Update(string title, string contentHtml, Guid? agendaItemId, Guid userId, DateTimeOffset timestamp)
    {
        Title = title.Trim();
        ContentHtml = contentHtml;
        AgendaItemId = agendaItemId;
        MarkAsUpdated(userId, timestamp);
    }

    public MinutesSpeakerEntry AddSpeakerNote(
        Guid speakerUserId,
        string note,
        DateTimeOffset notedAt,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var entry = MinutesSpeakerEntry.Create(TenantId, Id, speakerUserId, note, notedAt, userId, timestamp);
        _speakerEntries.Add(entry);
        MarkAsUpdated(userId, timestamp);
        return entry;
    }

    public MinutesSectionComment AddComment(string content, Guid? mentionedUserId, Guid userId, DateTimeOffset timestamp)
    {
        var comment = MinutesSectionComment.Create(TenantId, Id, content, mentionedUserId, userId, timestamp);
        _comments.Add(comment);
        MarkAsUpdated(userId, timestamp);
        return comment;
    }

    public MinutesSectionAttachment AddAttachment(
        AttachmentKind kind,
        string name,
        string? url,
        string? storageKey,
        Guid userId,
        DateTimeOffset timestamp)
    {
        var attachment = MinutesSectionAttachment.Create(TenantId, Id, kind, name, url, storageKey, userId, timestamp);
        _attachments.Add(attachment);
        MarkAsUpdated(userId, timestamp);
        return attachment;
    }

    public MinutesSectionSnapshot CreateSnapshot() =>
        new(Id, Title, ContentHtml, OrderIndex, AgendaItemId);
}

public sealed record MinutesSectionSnapshot(
    Guid OriginalSectionId,
    string Title,
    string ContentHtml,
    int OrderIndex,
    Guid? AgendaItemId);

public class MinutesVersion : TenantEntity
{
    private MinutesVersion()
    {
    }

    public Guid MinutesId { get; private set; }
    public int VersionNumber { get; private set; }
    public string SnapshotJson { get; private set; } = "[]";

    public static MinutesVersion Create(
        Guid tenantId,
        Guid minutesId,
        int versionNumber,
        IReadOnlyList<MinutesSectionSnapshot> snapshots,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var version = new MinutesVersion
        {
            Id = Guid.NewGuid(),
            MinutesId = minutesId,
            VersionNumber = versionNumber,
            SnapshotJson = System.Text.Json.JsonSerializer.Serialize(snapshots)
        };
        version.AssignTenant(tenantId);
        version.MarkAsCreated(createdById, createdAt);
        return version;
    }
}

public class MinutesSpeakerEntry : TenantEntity
{
    private MinutesSpeakerEntry()
    {
    }

    public Guid SectionId { get; private set; }
    public Guid SpeakerUserId { get; private set; }
    public string Note { get; private set; } = string.Empty;
    public DateTimeOffset NotedAt { get; private set; }

    public static MinutesSpeakerEntry Create(
        Guid tenantId,
        Guid sectionId,
        Guid speakerUserId,
        string note,
        DateTimeOffset notedAt,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var entry = new MinutesSpeakerEntry
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            SpeakerUserId = speakerUserId,
            Note = note.Trim(),
            NotedAt = notedAt
        };
        entry.AssignTenant(tenantId);
        entry.MarkAsCreated(createdById, createdAt);
        return entry;
    }
}

public class MinutesSectionComment : TenantEntity
{
    private MinutesSectionComment()
    {
    }

    public Guid SectionId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public Guid? MentionedUserId { get; private set; }

    public static MinutesSectionComment Create(
        Guid tenantId,
        Guid sectionId,
        string content,
        Guid? mentionedUserId,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var comment = new MinutesSectionComment
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            Content = content.Trim(),
            MentionedUserId = mentionedUserId
        };
        comment.AssignTenant(tenantId);
        comment.MarkAsCreated(createdById, createdAt);
        return comment;
    }
}

public class MinutesSectionAttachment : TenantEntity
{
    private MinutesSectionAttachment()
    {
    }

    public Guid SectionId { get; private set; }
    public AttachmentKind Kind { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Url { get; private set; }
    public string? StorageKey { get; private set; }

    public static MinutesSectionAttachment Create(
        Guid tenantId,
        Guid sectionId,
        AttachmentKind kind,
        string name,
        string? url,
        string? storageKey,
        Guid createdById,
        DateTimeOffset createdAt)
    {
        var attachment = new MinutesSectionAttachment
        {
            Id = Guid.NewGuid(),
            SectionId = sectionId,
            Kind = kind,
            Name = name.Trim(),
            Url = url?.Trim(),
            StorageKey = storageKey?.Trim()
        };
        attachment.AssignTenant(tenantId);
        attachment.MarkAsCreated(createdById, createdAt);
        return attachment;
    }
}
