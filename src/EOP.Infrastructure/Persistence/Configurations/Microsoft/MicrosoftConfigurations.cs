using EOP.Domain.Microsoft.Entities;
using EOP.Domain.Microsoft.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Microsoft;

public sealed class MicrosoftTenantRegistrationConfiguration : TenantEntityConfiguration<MicrosoftTenantRegistration>
{
    public override void Configure(EntityTypeBuilder<MicrosoftTenantRegistration> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_tenant_registrations");
        builder.Property(x => x.MicrosoftTenantId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ClientId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.EncryptedClientSecret).HasMaxLength(4000);
        builder.Property(x => x.RedirectUri).HasMaxLength(500).IsRequired();
        builder.Property(x => x.GraphScopes).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.SharePointSiteUrl).HasMaxLength(500);
        builder.Property(x => x.OneDriveDriveId).HasMaxLength(200);
        builder.HasIndex(x => x.TenantId).IsUnique();
    }
}

public sealed class MicrosoftUserConnectionConfiguration : TenantEntityConfiguration<MicrosoftUserConnection>
{
    public override void Configure(EntityTypeBuilder<MicrosoftUserConnection> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_user_connections");
        builder.Property(x => x.MicrosoftUserId).HasMaxLength(200).IsRequired();
        builder.Property(x => x.MicrosoftUserPrincipalName).HasMaxLength(320).IsRequired();
        builder.Property(x => x.EncryptedAccessToken).HasMaxLength(8000);
        builder.Property(x => x.EncryptedRefreshToken).HasMaxLength(8000);
        builder.Property(x => x.Scopes).HasMaxLength(2000);
        builder.Property(x => x.LastError).HasMaxLength(2000);
        builder.HasIndex(x => new { x.TenantId, x.UserId, x.MicrosoftUserId });
    }
}

public sealed class MicrosoftSyncJobConfiguration : TenantEntityConfiguration<MicrosoftSyncJob>
{
    public override void Configure(EntityTypeBuilder<MicrosoftSyncJob> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_sync_jobs");
        builder.Property(x => x.PayloadJson).HasMaxLength(4000);
        builder.Property(x => x.ResultJson).HasMaxLength(4000);
        builder.Property(x => x.ErrorMessage).HasMaxLength(2000);
        builder.HasIndex(x => new { x.TenantId, x.Provider, x.Status });
    }
}

public sealed class MicrosoftApiCallLogConfiguration : TenantEntityConfiguration<MicrosoftApiCallLog>
{
    public override void Configure(EntityTypeBuilder<MicrosoftApiCallLog> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_api_call_logs");
        builder.Property(x => x.Operation).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ErrorMessage).HasMaxLength(2000);
        builder.HasIndex(x => new { x.TenantId, x.CalledAt });
    }
}

public sealed class MicrosoftProviderHealthRecordConfiguration : TenantEntityConfiguration<MicrosoftProviderHealthRecord>
{
    public override void Configure(EntityTypeBuilder<MicrosoftProviderHealthRecord> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_provider_health");
        builder.Property(x => x.Message).HasMaxLength(2000);
        builder.HasIndex(x => new { x.TenantId, x.Provider }).IsUnique();
    }
}

public sealed class MicrosoftOutlookEventLinkConfiguration : TenantEntityConfiguration<MicrosoftOutlookEventLink>
{
    public override void Configure(EntityTypeBuilder<MicrosoftOutlookEventLink> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_outlook_event_links");
        builder.Property(x => x.OutlookEventId).HasMaxLength(200).IsRequired();
        builder.Property(x => x.OutlookCalendarId).HasMaxLength(200);
        builder.HasIndex(x => new { x.TenantId, x.MeetingId }).IsUnique();
    }
}

public sealed class MicrosoftSharePointItemLinkConfiguration : TenantEntityConfiguration<MicrosoftSharePointItemLink>
{
    public override void Configure(EntityTypeBuilder<MicrosoftSharePointItemLink> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_sharepoint_item_links");
        builder.Property(x => x.SharePointItemId).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => new { x.TenantId, x.StoredFileId }).IsUnique();
    }
}

public sealed class MicrosoftOneDriveFolderLinkConfiguration : TenantEntityConfiguration<MicrosoftOneDriveFolderLink>
{
    public override void Configure(EntityTypeBuilder<MicrosoftOneDriveFolderLink> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_onedrive_folder_links");
        builder.Property(x => x.OneDriveItemId).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Path).HasMaxLength(1000).IsRequired();
        builder.HasIndex(x => new { x.TenantId, x.EopFolderId });
    }
}

public sealed class MicrosoftMailQueueItemConfiguration : TenantEntityConfiguration<MicrosoftMailQueueItem>
{
    public override void Configure(EntityTypeBuilder<MicrosoftMailQueueItem> builder)
    {
        base.Configure(builder);
        builder.ToTable("microsoft_mail_queue");
        builder.Property(x => x.ToAddress).HasMaxLength(320).IsRequired();
        builder.Property(x => x.CcAddresses).HasMaxLength(1000);
        builder.Property(x => x.Subject).HasMaxLength(500).IsRequired();
        builder.Property(x => x.TemplateCode).HasMaxLength(100);
        builder.Property(x => x.ErrorMessage).HasMaxLength(2000);
        builder.HasIndex(x => new { x.TenantId, x.Status });
    }
}
