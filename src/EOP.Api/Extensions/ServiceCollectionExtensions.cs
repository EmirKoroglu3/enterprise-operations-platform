using System.Threading.RateLimiting;
using EOP.Api.Health;
using EOP.Application;
using EOP.BuildingBlocks.Configuration;
using EOP.Infrastructure;
using EOP.Infrastructure.Notifications.Hubs;
using EOP.Infrastructure.Analytics.Hubs;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi;
using StackExchange.Redis;

namespace EOP.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEopSecretConfiguration(configuration);
        services.AddApplication();
        services.AddInfrastructure(configuration);

        services.AddHttpContextAccessor();

        services.AddControllers();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var redisConnectionString = configuration.GetConnectionString("Redis");

        var healthChecks = services.AddHealthChecks();
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            healthChecks.AddNpgSql(connectionString, name: "postgresql", tags: ["ready", "db"]);
        }

        if (!string.IsNullOrWhiteSpace(redisConnectionString))
        {
            healthChecks.AddRedis(redisConnectionString, name: "redis", tags: ["ready", "cache"]);
        }

        healthChecks
            .AddCheck<HangfireHealthCheck>("hangfire", tags: ["ready", "jobs"])
            .AddCheck<SignalRHealthCheck>("signalr", tags: ["ready", "realtime"])
            .AddCheck<StorageHealthCheck>("storage", tags: ["ready", "storage"])
            .AddCheck<SearchProviderHealthCheck>("search", tags: ["ready", "search"])
            .AddCheck<MicrosoftProviderHealthCheck>("microsoft", tags: ["ready", "integrations"]);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddFixedWindowLimiter("auth", limiter =>
            {
                limiter.Window = TimeSpan.FromMinutes(1);
                limiter.PermitLimit = 30;
                limiter.QueueLimit = 0;
            });
        });

        var signalRBuilder = services.AddSignalR();
        var useRedisBackplane = configuration.GetValue("SignalR:UseRedisBackplane", true);
        if (useRedisBackplane && !string.IsNullOrWhiteSpace(redisConnectionString))
        {
            signalRBuilder.AddStackExchangeRedis(redisConnectionString, options =>
            {
                options.Configuration.ChannelPrefix = RedisChannel.Literal(
                    configuration["SignalR:RedisChannelPrefix"] ?? "eop:signalr:");
            });
        }

        services.AddCors(options =>
        {
            options.AddPolicy("DefaultCorsPolicy", policy =>
            {
                var allowedOrigins = configuration
                    .GetSection("Cors:AllowedOrigins")
                    .Get<string[]>() ?? ["http://localhost:3000"];

                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Enterprise Operations Platform API",
                Version = "v1",
                Description = "EOP modular monolith API. Meeting Management endpoints are grouped under Meetings tags."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });

            options.CustomSchemaIds(type => type.FullName?.Replace("+", ".", StringComparison.Ordinal));
        });

        return services;
    }
}
