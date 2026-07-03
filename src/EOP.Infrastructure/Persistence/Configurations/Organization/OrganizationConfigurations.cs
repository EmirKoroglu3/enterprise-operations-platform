using EOP.Domain.Organization.Entities;
using EOP.Domain.Organization.Enums;
using EOP.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EOP.Infrastructure.Persistence.Configurations.Organization;

public sealed class CompanyConfiguration : TenantEntityConfiguration<Company>
{
    public override void Configure(EntityTypeBuilder<Company> builder)
    {
        base.Configure(builder);

        builder.ToTable("companies");

        builder.Property(company => company.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(company => company.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(company => company.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(company => new { company.TenantId, company.Code })
            .IsUnique();
    }
}

public sealed class BranchConfiguration : TenantEntityConfiguration<Branch>
{
    public override void Configure(EntityTypeBuilder<Branch> builder)
    {
        base.Configure(builder);

        builder.ToTable("branches");

        builder.Property(branch => branch.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(branch => branch.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(branch => branch.Address)
            .HasMaxLength(500);

        builder.Property(branch => branch.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(branch => new { branch.TenantId, branch.CompanyId, branch.Code })
            .IsUnique();

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(branch => branch.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class DepartmentConfiguration : TenantEntityConfiguration<Department>
{
    public override void Configure(EntityTypeBuilder<Department> builder)
    {
        base.Configure(builder);

        builder.ToTable("departments");

        builder.Property(department => department.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(department => department.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(department => department.Path)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(department => department.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(department => new { department.TenantId, department.BranchId, department.Code })
            .IsUnique();

        builder.HasIndex(department => department.ParentDepartmentId);

        builder.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(department => department.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(department => department.ParentDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TeamConfiguration : TenantEntityConfiguration<Team>
{
    public override void Configure(EntityTypeBuilder<Team> builder)
    {
        base.Configure(builder);

        builder.ToTable("teams");

        builder.Property(team => team.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(team => team.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(team => team.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(team => new { team.TenantId, team.DepartmentId, team.Code })
            .IsUnique();

        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(team => team.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class PositionConfiguration : TenantEntityConfiguration<Position>
{
    public override void Configure(EntityTypeBuilder<Position> builder)
    {
        base.Configure(builder);

        builder.ToTable("positions");

        builder.Property(position => position.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(position => position.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(position => position.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(position => new { position.TenantId, position.Code })
            .IsUnique();

        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(position => position.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
