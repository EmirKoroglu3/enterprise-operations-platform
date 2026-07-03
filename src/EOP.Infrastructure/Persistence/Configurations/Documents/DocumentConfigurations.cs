using EOP.Domain.Documents.Entities;
using EOP.Domain.Documents.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Documents;

public sealed class DocumentCategoryDefinitionConfiguration : TenantEntityConfiguration<DocumentCategoryDefinition>
{
    public override void Configure(EntityTypeBuilder<DocumentCategoryDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_categories");
        builder.Property(c => c.Code).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(2000);
        builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
        builder.HasIndex(c => new { c.TenantId, c.IsActive });
    }
}

public sealed class DocumentTypeDefinitionConfiguration : TenantEntityConfiguration<DocumentTypeDefinition>
{
    public override void Configure(EntityTypeBuilder<DocumentTypeDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_types");
        builder.Property(t => t.Code).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.AllowedExtensions).HasMaxLength(500);
        builder.HasIndex(t => new { t.TenantId, t.Code }).IsUnique();
        builder.HasIndex(t => new { t.TenantId, t.IsActive });
    }
}

public sealed class DocumentTemplateDefinitionConfiguration : TenantEntityConfiguration<DocumentTemplateDefinition>
{
    public override void Configure(EntityTypeBuilder<DocumentTemplateDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_templates");
        builder.Property(t => t.Code).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.HasIndex(t => new { t.TenantId, t.Code }).IsUnique();
        builder.HasIndex(t => new { t.TenantId, t.IsActive });
    }
}

public sealed class DocumentTagDefinitionConfiguration : TenantEntityConfiguration<DocumentTagDefinition>
{
    public override void Configure(EntityTypeBuilder<DocumentTagDefinition> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_tags");
        builder.Property(t => t.Name).HasMaxLength(100).IsRequired();
        builder.Property(t => t.NormalizedName).HasMaxLength(100).IsRequired();
        builder.HasIndex(t => new { t.TenantId, t.NormalizedName }).IsUnique();
    }
}

public sealed class DocumentTagAssignmentConfiguration : TenantEntityConfiguration<DocumentTagAssignment>
{
    public override void Configure(EntityTypeBuilder<DocumentTagAssignment> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_tag_assignments");
        builder.HasIndex(a => new { a.TenantId, a.StoredFileId, a.TagId }).IsUnique();
        builder.HasIndex(a => new { a.TenantId, a.TagId });
    }
}

public sealed class DocumentMetadataConfiguration : TenantEntityConfiguration<DocumentMetadata>
{
    public override void Configure(EntityTypeBuilder<DocumentMetadata> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_metadata");
        builder.Property(m => m.RelatedModule).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(m => m.RelatedEntityType).HasMaxLength(200);
        builder.Property(m => m.Keywords).HasMaxLength(2000);
        builder.Property(m => m.CustomMetadataJson).HasColumnType("jsonb");
        builder.Property(m => m.Description).HasMaxLength(4000);
        builder.HasIndex(m => new { m.TenantId, m.StoredFileId }).IsUnique();
        builder.HasIndex(m => new { m.TenantId, m.OwnerUserId });
        builder.HasIndex(m => new { m.TenantId, m.OwnerDepartmentId });
        builder.HasIndex(m => new { m.TenantId, m.CategoryId });
        builder.HasIndex(m => new { m.TenantId, m.TypeId });
        builder.HasIndex(m => new { m.TenantId, m.RelatedModule, m.RelatedEntityId });
    }
}

public sealed class DocumentFavoriteConfiguration : TenantEntityConfiguration<DocumentFavorite>
{
    public override void Configure(EntityTypeBuilder<DocumentFavorite> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_favorites");
        builder.HasIndex(f => new { f.TenantId, f.UserId, f.StoredFileId }).IsUnique();
        builder.HasIndex(f => new { f.TenantId, f.UserId });
    }
}

public sealed class DocumentRecentAccessConfiguration : TenantEntityConfiguration<DocumentRecentAccess>
{
    public override void Configure(EntityTypeBuilder<DocumentRecentAccess> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_recent_access");
        builder.HasIndex(r => new { r.TenantId, r.UserId, r.StoredFileId }).IsUnique();
        builder.HasIndex(r => new { r.TenantId, r.UserId, r.AccessedAt });
    }
}

public sealed class DocumentShareLinkConfiguration : TenantEntityConfiguration<DocumentShareLink>
{
    public override void Configure(EntityTypeBuilder<DocumentShareLink> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_share_links");
        builder.Property(s => s.Token).HasMaxLength(128).IsRequired();
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(s => new { s.TenantId, s.Token }).IsUnique();
        builder.HasIndex(s => new { s.TenantId, s.StoredFileId });
        builder.HasIndex(s => new { s.TenantId, s.SharedWithUserId });
        builder.HasIndex(s => new { s.TenantId, s.Status });
    }
}

public sealed class DocumentCheckoutConfiguration : TenantEntityConfiguration<DocumentCheckout>
{
    public override void Configure(EntityTypeBuilder<DocumentCheckout> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_checkouts");
        builder.Property(c => c.State).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(c => c.LockReason).HasMaxLength(500);
        builder.HasIndex(c => new { c.TenantId, c.StoredFileId }).IsUnique();
        builder.HasIndex(c => new { c.TenantId, c.State });
    }
}

public sealed class DocumentDepartmentGrantConfiguration : TenantEntityConfiguration<DocumentDepartmentGrant>
{
    public override void Configure(EntityTypeBuilder<DocumentDepartmentGrant> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_department_grants");
        builder.Property(g => g.PermissionLevel).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(g => new { g.TenantId, g.StoredFileId, g.DepartmentId }).IsUnique();
    }
}

public sealed class DocumentAuditEntryConfiguration : TenantEntityConfiguration<DocumentAuditEntry>
{
    public override void Configure(EntityTypeBuilder<DocumentAuditEntry> builder)
    {
        base.Configure(builder);
        builder.ToTable("document_audit_entries");
        builder.Property(a => a.Action).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(a => a.DetailsJson).HasColumnType("jsonb");
        builder.HasIndex(a => new { a.TenantId, a.StoredFileId });
        builder.HasIndex(a => new { a.TenantId, a.PerformedAt });
        builder.HasIndex(a => new { a.TenantId, a.Action });
    }
}
