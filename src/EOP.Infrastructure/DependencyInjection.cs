using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.BackgroundJobs;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Correlation;
using EOP.BuildingBlocks.Messaging;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Platform;
using EOP.BuildingBlocks.Time;
using EOP.Application.Administration.Overview;
using EOP.Application.Administration.Audit;
using EOP.Application.Administration.Dashboards;
using EOP.Application.Administration.Files;
using EOP.Application.Administration.NotificationTemplates;
using EOP.Application.Administration.Organization;
using EOP.Application.Administration.Permissions;
using EOP.Application.Administration.Roles;
using EOP.Application.Administration.Settings;
using EOP.Application.Administration.Tenants;
using EOP.Application.Administration.Users;
using EOP.Application.Decisions;
using EOP.Application.Tasks;
using EOP.Application.Workflows;
using EOP.Application.BackgroundJobs;
using EOP.Application.Notifications;
using EOP.Application.Documents;
using EOP.Application.Microsoft;
using EOP.Application.Analytics;
using EOP.Application.Search;
using EOP.Application.Meetings;
using EOP.Application.Meetings.AgendaMinutes;
using EOP.Application.Identity.Interfaces;
using EOP.Domain.Platform.Repositories;
using EOP.BuildingBlocks.Storage;
using EOP.BuildingBlocks.Documents;
using EOP.BuildingBlocks.Microsoft;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Meetings;
using EOP.Infrastructure.BackgroundJobs;
using EOP.Infrastructure.BackgroundJobs.Processors;
using EOP.Infrastructure.Common;
using EOP.Infrastructure.Decisions;
using EOP.Infrastructure.Tasks;
using EOP.Infrastructure.Workflows;
using EOP.Infrastructure.Notifications;
using EOP.Infrastructure.Documents;
using EOP.Infrastructure.Documents.Storage;
using EOP.Infrastructure.Microsoft;
using EOP.BuildingBlocks.Search;
using EOP.Infrastructure.Analytics;
using EOP.Infrastructure.Analytics.Processors;
using EOP.Infrastructure.Search;
using EOP.Infrastructure.Search.Processors;
using EOP.Infrastructure.Search.Providers;
using EOP.Infrastructure.Microsoft.Providers;
using EOP.Infrastructure.Microsoft.Security;
using EOP.Infrastructure.Notifications.Handlers;
using EOP.Infrastructure.Notifications.Hubs;
using EOP.Infrastructure.Notifications.Senders;
using EOP.Application.Notifications.Events;
using EOP.BuildingBlocks.Notifications;
using MediatR;
using EOP.Infrastructure.Identity;
using EOP.Infrastructure.Identity.Authorization;
using EOP.Infrastructure.Identity.Entities;
using EOP.Infrastructure.Messaging;
using EOP.Infrastructure.Persistence;
using EOP.Infrastructure.Persistence.Interceptors;
using EOP.Infrastructure.Persistence.Repositories;
using EOP.Infrastructure.Platform;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace EOP.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IDateTimeProvider, DateTimeProvider>();
        services.AddMemoryCache();
        services.AddScoped<ICorrelationIdProvider, CorrelationIdProvider>();
        services.AddScoped<ITenantContext, TenantContext>();
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IEventPublisher, EventPublisher>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITenantResolver, TenantResolver>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddSingleton<IBackgroundJobScheduler, HangfireBackgroundJobScheduler>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IUserAdministrationService, UserAdministrationService>();
        services.AddScoped<IOrganizationAdministrationService, OrganizationAdministrationService>();
        services.AddScoped<IRoleAdministrationService, RoleAdministrationService>();
        services.AddScoped<IPermissionAdministrationService, PermissionAdministrationService>();
        services.AddScoped<ITenantAdministrationService, TenantAdministrationService>();
        services.AddScoped<IAuditQueryService, AuditQueryService>();
        services.AddScoped<ISettingsAdministrationService, SettingsAdministrationService>();
        services.AddScoped<IFileAdministrationService, FileAdministrationService>();
        services.AddScoped<INotificationTemplateService, NotificationTemplateAdministrationService>();
        services.AddScoped<IDashboardAdministrationService, DashboardAdministrationService>();
        services.AddScoped<IAdminOverviewService, AdminOverviewService>();
        services.AddScoped<IMeetingService, MeetingService>();
        services.AddScoped<IAgendaMinutesService, AgendaMinutesService>();
        services.AddScoped<IDecisionService, DecisionService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IWorkflowService, WorkflowService>();
        services.AddScoped<IWorkflowDesignerService, WorkflowDesignerService>();
        services.AddScoped<IBackgroundJobService, BackgroundJobService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<IMicrosoft365Service, Microsoft365Service>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<IAnalyticsCache, AnalyticsCacheService>();
        services.AddScoped<IAnalyticsLivePublisher, AnalyticsLivePublisher>();
        services.AddScoped<AnalyticsBackgroundJobDispatcher>();
        services.AddSingleton<AnalyticsReportJobRunner>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<SearchIndexer>();
        services.AddScoped<SearchBackgroundJobDispatcher>();
        services.AddSingleton<SearchJobRunner>();
        services.AddScoped<ISearchProvider, PostgreSqlSearchProvider>();
        services.AddScoped<ISearchProvider, ElasticSearchProvider>();
        services.AddScoped<ISearchProvider, AzureAiSearchProvider>();
        services.AddScoped<ISearchProvider, OpenSearchProvider>();
        services.AddScoped<ISearchProvider, MeilisearchProvider>();
        services.AddScoped<ISearchProviderFactory, SearchProviderFactory>();
        services.AddScoped<MicrosoftBackgroundJobDispatcher>();
        services.AddScoped<IMicrosoftGraphProvider, MicrosoftGraphProvider>();
        services.AddScoped<ITeamsProvider, TeamsProvider>();
        services.AddScoped<IOutlookProvider, OutlookProvider>();
        services.AddScoped<IExchangeProvider, ExchangeProvider>();
        services.AddScoped<ISharePointProvider, SharePointProvider>();
        services.AddScoped<IOneDriveProvider, OneDriveProvider>();
        services.AddSingleton<IMicrosoftTokenEncryptionService, MicrosoftTokenEncryptionService>();
        services.AddSingleton<IMicrosoftTokenCache, MicrosoftTokenCache>();
        services.Configure<Microsoft365Options>(configuration.GetSection(Microsoft365Options.SectionName));
        services.AddHttpClient("MicrosoftOAuth");
        services.AddScoped<IDocumentStorageProvider, LocalDocumentStorageProvider>();
        services.AddScoped<IDocumentPreviewService, DocumentPreviewService>();
        services.AddScoped<MinioDocumentStorageProvider>();
        services.AddScoped<AzureBlobDocumentStorageProvider>();
        services.AddScoped<AwsS3DocumentStorageProvider>();
        services.AddScoped<SharePointDocumentStorageProvider>();
        services.AddScoped<INotificationTriggerPublisher, NotificationTriggerPublisher>();
        services.AddScoped<NotificationDeliveryEngine>();
        services.AddScoped<InAppNotificationSender>();
        services.AddScoped<SignalRNotificationSender>();
        services.AddScoped<IEmailNotificationSender, StubEmailNotificationSender>();
        services.AddScoped<ITeamsNotificationSender, StubTeamsNotificationSender>();
        services.AddScoped<ISmsNotificationSender, StubSmsNotificationSender>();
        services.AddScoped<IWebhookNotificationSender, StubWebhookNotificationSender>();
        services.AddScoped<IPushNotificationSender, StubPushNotificationSender>();
        services.AddScoped<ISignalRNotificationSender>(sp => sp.GetRequiredService<SignalRNotificationSender>());
        services.AddScoped<IIntegrationEventHandler<NotificationTriggerIntegrationEvent>, NotificationTriggerIntegrationEventHandler>();
        services.AddScoped<INotificationHandler<NotificationTriggerIntegrationEvent>, NotificationTriggerIntegrationEventHandler>();
        services.AddSingleton<BackgroundJobExecutor>();
        services.AddScoped<IBackgroundJobProcessor, WorkflowBackgroundJobProcessor>();
        services.AddScoped<IBackgroundJobProcessor, SlaBackgroundJobProcessor>();
        services.AddScoped<IBackgroundJobProcessor, NotificationBackgroundJobProcessor>();
        services.AddScoped<IBackgroundJobProcessor, MicrosoftBackgroundJobProcessor>();
        services.AddScoped<IBackgroundJobProcessor, AnalyticsBackgroundJobProcessor>();
        services.AddScoped<IBackgroundJobProcessor, SearchBackgroundJobProcessor>();
        services.AddScoped<MeetingAuthorizationHelper>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<DatabaseInitializer>();

        services.AddScoped<AuditInterceptor>();
        services.AddScoped<SoftDeleteInterceptor>();
        services.AddScoped<AuditLogInterceptor>();

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders()
            .AddSignInManager<SignInManager<ApplicationUser>>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var secretKey = configuration["Jwt:SecretKey"]
                    ?? throw new InvalidOperationException("Jwt:SecretKey is not configured.");

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken)
                            && (path.StartsWithSegments("/hubs/notifications")
                                || path.StartsWithSegments("/hubs/analytics")))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddScoped<IAuthorizationHandler, TenantMembershipAuthorizationHandler>();

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new global::Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy("TenantMembership", policy =>
                policy.Requirements.Add(new TenantMembershipRequirement()));

            foreach (var permission in PermissionCatalog.All)
            {
                options.AddPolicy(
                    $"{EopPolicies.PermissionPrefix}{permission.Code}",
                    policy => policy.Requirements.Add(new PermissionRequirement(permission.Code)));
            }
        });

        var migrationsAssembly = configuration["Persistence:MigrationsAssembly"]
            ?? typeof(ApplicationDbContext).Assembly.GetName().Name;

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly(migrationsAssembly);
                npgsqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
            });

            options.UseSnakeCaseNamingConvention();
            options.AddInterceptors(
                serviceProvider.GetRequiredService<AuditInterceptor>(),
                serviceProvider.GetRequiredService<SoftDeleteInterceptor>(),
                serviceProvider.GetRequiredService<AuditLogInterceptor>());
        });

        var redisConnectionString = configuration.GetConnectionString("Redis");

        if (!string.IsNullOrWhiteSpace(redisConnectionString))
        {
            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect($"{redisConnectionString},abortConnect=false"));

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = configuration["Redis:InstanceName"] ?? "eop:";
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.AddHangfire(config =>
        {
            config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(storageOptions =>
                {
                    storageOptions.UseNpgsqlConnection(configuration.GetConnectionString("DefaultConnection"));
                });
        });

        services.AddHangfireServer(options =>
        {
            options.ServerName = $"eop-{Environment.MachineName}";
            options.WorkerCount = configuration.GetValue("Hangfire:WorkerCount", 5);
        });

        return services;
    }
}
