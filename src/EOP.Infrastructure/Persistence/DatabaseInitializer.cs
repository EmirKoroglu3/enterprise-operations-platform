using EOP.Domain.Identity.Entities;
using EOP.Domain.Identity.Enums;
using EOP.Domain.Organization.Entities;
using EOP.Domain.Platform.Entities;
using EOP.Domain.Platform.Enums;
using EOP.Infrastructure.Identity;
using EOP.Infrastructure.Identity.Entities;
using EOP.SharedKernel.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EOP.Infrastructure.Persistence;

public sealed class DatabaseInitializer
{
    private const int MaxRetries = 10;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(3);

    private readonly ApplicationDbContext _dbContext;
    private readonly DatabaseSeeder _databaseSeeder;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(
        ApplicationDbContext dbContext,
        DatabaseSeeder databaseSeeder,
        ILogger<DatabaseInitializer> logger)
    {
        _dbContext = dbContext;
        _databaseSeeder = databaseSeeder;
        _logger = logger;
    }

    public async Task InitializeAsync(
        bool applyMigrations = true,
        bool applySeed = true,
        CancellationToken cancellationToken = default)
    {
        if (applyMigrations)
        {
            await ApplyMigrationsWithRetryAsync(cancellationToken);
        }

        if (applySeed)
        {
            await _databaseSeeder.SeedAsync(cancellationToken);
        }
    }

    private async Task ApplyMigrationsWithRetryAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                if (await _dbContext.Database.CanConnectAsync(cancellationToken))
                {
                    _logger.LogInformation("Database connection established.");
                }

                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(cancellationToken);
                var pending = pendingMigrations.ToList();

                if (pending.Count > 0)
                {
                    _logger.LogInformation("Applying {Count} pending migrations.", pending.Count);
                    await _dbContext.Database.MigrateAsync(cancellationToken);
                }
                else
                {
                    _logger.LogInformation("Database schema is up to date.");
                }

                return;
            }
            catch (Exception exception) when (attempt < MaxRetries)
            {
                _logger.LogWarning(
                    exception,
                    "Database migration attempt {Attempt}/{MaxRetries} failed. Retrying in {DelaySeconds}s.",
                    attempt,
                    MaxRetries,
                    RetryDelay.TotalSeconds);

                await Task.Delay(RetryDelay, cancellationToken);
            }
        }
    }
}

public sealed class DatabaseSeeder
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        ILogger<DatabaseSeeder> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedPermissionsAsync(cancellationToken);
        await SeedTenantAsync(cancellationToken);
        await SeedOrganizationPlaceholderAsync(cancellationToken);
        await SeedAdminUserAsync(cancellationToken);
        await SeedSuperAdminRoleAsync(cancellationToken);
        await SyncSuperAdminPermissionsAsync(cancellationToken);

        _logger.LogInformation("Database seed completed.");
    }

    private async Task SeedPermissionsAsync(CancellationToken cancellationToken)
    {
        var existingIds = await _dbContext.Permissions
            .Select(permission => permission.Id)
            .ToListAsync(cancellationToken);

        foreach (var definition in Identity.PermissionCatalog.All)
        {
            if (existingIds.Contains(definition.PermissionId))
            {
                continue;
            }

            await _dbContext.Permissions.AddAsync(
                Permission.Create(
                    definition.PermissionId,
                    definition.Code,
                    definition.Module,
                    definition.Resource,
                    definition.Action,
                    definition.Description),
                cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedTenantAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.Tenants.IgnoreQueryFilters().AnyAsync(tenant => tenant.Id == SeedIds.DefaultTenantId, cancellationToken))
        {
            return;
        }

        var tenant = Tenant.Create(
            "Default Tenant",
            SeedIds.DefaultTenantSlug,
            TenantPlanType.Enterprise,
            SeedIds.AdminUserId,
            DateTimeOffset.UtcNow);

        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!
            .SetValue(tenant, SeedIds.DefaultTenantId);

        tenant.Activate(SeedIds.AdminUserId, DateTimeOffset.UtcNow);

        await _dbContext.Tenants.AddAsync(tenant, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedOrganizationPlaceholderAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.Companies.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        var timestamp = DateTimeOffset.UtcNow;
        var company = Company.Create(
            SeedIds.DefaultTenantId,
            "Headquarters",
            "HQ",
            SeedIds.AdminUserId,
            timestamp);
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(company, SeedIds.DefaultCompanyId);

        var branch = Branch.Create(
            SeedIds.DefaultTenantId,
            SeedIds.DefaultCompanyId,
            "Main Office",
            "MAIN",
            SeedIds.AdminUserId,
            timestamp,
            "Default Address");
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(branch, SeedIds.DefaultBranchId);

        var department = Department.Create(
            SeedIds.DefaultTenantId,
            SeedIds.DefaultBranchId,
            "Administration",
            "ADMIN",
            SeedIds.AdminUserId,
            timestamp);
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(department, SeedIds.DefaultDepartmentId);

        await _dbContext.Companies.AddAsync(company, cancellationToken);
        await _dbContext.Branches.AddAsync(branch, cancellationToken);
        await _dbContext.Departments.AddAsync(department, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedAdminUserAsync(CancellationToken cancellationToken)
    {
        if (await _userManager.FindByIdAsync(SeedIds.AdminUserId.ToString()) is not null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            Id = SeedIds.AdminUserId,
            Email = SeedIds.AdminEmail,
            UserName = SeedIds.AdminEmail,
            NormalizedEmail = SeedIds.AdminEmail.ToUpperInvariant(),
            NormalizedUserName = SeedIds.AdminEmail.ToUpperInvariant(),
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "Administrator",
            Status = UserStatus.Active
        };

        var result = await _userManager.CreateAsync(user, SeedIds.AdminPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to seed admin user: {errors}");
        }

        if (!await _dbContext.UserTenantMemberships.AnyAsync(
                membership => membership.UserId == SeedIds.AdminUserId,
                cancellationToken))
        {
            await _dbContext.UserTenantMemberships.AddAsync(
                UserTenantMembership.Create(SeedIds.AdminUserId, SeedIds.DefaultTenantId, true, DateTimeOffset.UtcNow),
                cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedSuperAdminRoleAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.AuthorizationRoles.IgnoreQueryFilters().AnyAsync(role => role.Id == SeedIds.SuperAdminRoleId, cancellationToken))
        {
            return;
        }

        var timestamp = DateTimeOffset.UtcNow;
        var role = Role.Create(
            SeedIds.SuperAdminRoleId,
            SeedIds.DefaultTenantId,
            "SuperAdmin",
            "Platform super administrator",
            true,
            RoleScope.TenantWide,
            SeedIds.AdminUserId,
            timestamp);

        foreach (var permission in Identity.PermissionCatalog.All)
        {
            role.AssignPermission(permission.PermissionId, SeedIds.AdminUserId, timestamp);
        }

        await _dbContext.AuthorizationRoles.AddAsync(role, cancellationToken);

        if (!await _dbContext.UserRoleAssignments.AnyAsync(
                assignment => assignment.UserId == SeedIds.AdminUserId && assignment.RoleId == SeedIds.SuperAdminRoleId,
                cancellationToken))
        {
            await _dbContext.UserRoleAssignments.AddAsync(
                UserRoleAssignment.Create(SeedIds.AdminUserId, SeedIds.SuperAdminRoleId, SeedIds.DefaultTenantId),
                cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SyncSuperAdminPermissionsAsync(CancellationToken cancellationToken)
    {
        var role = await _dbContext.AuthorizationRoles
            .IgnoreQueryFilters()
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == SeedIds.SuperAdminRoleId, cancellationToken);

        if (role is null)
        {
            return;
        }

        var assigned = role.Permissions.Select(a => a.PermissionId).ToHashSet();
        var timestamp = DateTimeOffset.UtcNow;
        var changed = false;

        foreach (var permission in Identity.PermissionCatalog.All)
        {
            if (assigned.Contains(permission.PermissionId))
            {
                continue;
            }

            role.AssignPermission(permission.PermissionId, SeedIds.AdminUserId, timestamp);
            changed = true;
        }

        if (changed)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Synced new permissions to SuperAdmin role.");
        }
    }
}
