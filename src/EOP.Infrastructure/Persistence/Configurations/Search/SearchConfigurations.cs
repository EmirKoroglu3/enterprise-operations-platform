using EOP.Domain.Search.Entities;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Search;

public sealed class SearchIndexEntryConfiguration : TenantEntityConfiguration<SearchIndexEntry>
{
    public override void Configure(EntityTypeBuilder<SearchIndexEntry> builder)
    {
        base.Configure(builder);
        builder.ToTable("search_index_entries");
        builder.Property(e => e.Title).HasMaxLength(500).IsRequired();
        builder.Property(e => e.RequiredPermission).HasMaxLength(128).IsRequired();
        builder.Property(e => e.UrlPath).HasMaxLength(512);
        builder.Property(e => e.Status).HasMaxLength(64);
        builder.Property(e => e.Priority).HasMaxLength(64);
        builder.Property(e => e.Tags).HasMaxLength(512);
        builder.HasIndex(e => new { e.TenantId, e.EntityType, e.EntityId }).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.IsDeleted });
    }
}

public sealed class SearchHistoryEntryConfiguration : TenantEntityConfiguration<SearchHistoryEntry>
{
    public override void Configure(EntityTypeBuilder<SearchHistoryEntry> builder)
    {
        base.Configure(builder);
        builder.ToTable("search_history_entries");
        builder.Property(e => e.Query).HasMaxLength(500).IsRequired();
        builder.Property(e => e.FilterJson).HasColumnType("jsonb");
        builder.HasIndex(e => new { e.TenantId, e.UserId, e.SearchedAt });
    }
}

public sealed class SavedSearchConfiguration : TenantEntityConfiguration<SavedSearch>
{
    public override void Configure(EntityTypeBuilder<SavedSearch> builder)
    {
        base.Configure(builder);
        builder.ToTable("saved_searches");
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Query).HasMaxLength(500).IsRequired();
        builder.Property(e => e.FilterJson).HasColumnType("jsonb");
        builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}

public sealed class SearchIndexStateConfiguration : TenantEntityConfiguration<SearchIndexState>
{
    public override void Configure(EntityTypeBuilder<SearchIndexState> builder)
    {
        base.Configure(builder);
        builder.ToTable("search_index_states");
        builder.HasIndex(e => e.TenantId).IsUnique();
    }
}
