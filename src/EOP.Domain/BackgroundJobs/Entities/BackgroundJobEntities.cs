using EOP.Domain.BackgroundJobs.Enums;
using EOP.SharedKernel.Entities;
using EOP.SharedKernel.Exceptions;

namespace EOP.Domain.BackgroundJobs.Entities;

public class BackgroundJobDefinition : TenantEntity
{
    private readonly List<BackgroundJobSchedule> _schedules = [];

    private BackgroundJobDefinition()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string HandlerKey { get; private set; } = string.Empty;
    public string? DefaultPayloadJson { get; private set; }
    public BackgroundJobDefinitionStatus Status { get; private set; } = BackgroundJobDefinitionStatus.Draft;
    public BackgroundJobScheduleType DefaultScheduleType { get; private set; } = BackgroundJobScheduleType.OneTime;
    public Guid? DefaultRetryPolicyId { get; private set; }
    public bool IsActive { get; private set; }

    public IReadOnlyCollection<BackgroundJobSchedule> Schedules => _schedules.AsReadOnly();

    public static BackgroundJobDefinition Create(
        Guid tenantId,
        string name,
        string code,
        string handlerKey,
        Guid createdById,
        DateTimeOffset createdAt,
        string? description = null,
        string? defaultPayloadJson = null,
        BackgroundJobScheduleType defaultScheduleType = BackgroundJobScheduleType.OneTime,
        Guid? defaultRetryPolicyId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Background job definition name is required.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Background job definition code is required.");
        }

        if (string.IsNullOrWhiteSpace(handlerKey))
        {
            throw new DomainException("Background job handler key is required.");
        }

        var definition = new BackgroundJobDefinition
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Code = code.Trim(),
            HandlerKey = handlerKey.Trim(),
            Description = description?.Trim(),
            DefaultPayloadJson = defaultPayloadJson,
            DefaultScheduleType = defaultScheduleType,
            DefaultRetryPolicyId = defaultRetryPolicyId,
            Status = BackgroundJobDefinitionStatus.Draft,
            IsActive = false
        };

        definition.AssignTenant(tenantId);
        definition.ApplyCreation(createdById, createdAt);
        return definition;
    }

    public void Update(
        string name,
        string code,
        string handlerKey,
        string? description,
        string? defaultPayloadJson,
        BackgroundJobScheduleType defaultScheduleType,
        Guid? defaultRetryPolicyId,
        bool isActive,
        Guid updatedById,
        DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Background job definition name is required.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Background job definition code is required.");
        }

        if (string.IsNullOrWhiteSpace(handlerKey))
        {
            throw new DomainException("Background job handler key is required.");
        }

        Name = name.Trim();
        Code = code.Trim();
        HandlerKey = handlerKey.Trim();
        Description = description?.Trim();
        DefaultPayloadJson = defaultPayloadJson;
        DefaultScheduleType = defaultScheduleType;
        DefaultRetryPolicyId = defaultRetryPolicyId;
        IsActive = isActive;
        Status = isActive ? BackgroundJobDefinitionStatus.Active : BackgroundJobDefinitionStatus.Inactive;
        ApplyUpdate(updatedById, updatedAt);
    }

    public void Activate(Guid updatedById, DateTimeOffset updatedAt)
    {
        IsActive = true;
        Status = BackgroundJobDefinitionStatus.Active;
        ApplyUpdate(updatedById, updatedAt);
    }

    public void Deactivate(Guid updatedById, DateTimeOffset updatedAt)
    {
        IsActive = false;
        Status = BackgroundJobDefinitionStatus.Inactive;
        ApplyUpdate(updatedById, updatedAt);
    }

    public BackgroundJobSchedule AddSchedule(
        BackgroundJobScheduleType scheduleType,
        Guid createdById,
        DateTimeOffset createdAt,
        TimeSpan? interval = null,
        string? cronExpression = null,
        string? timeZoneId = null,
        DateTimeOffset? startAt = null,
        DateTimeOffset? endAt = null,
        string? payloadJson = null,
        DateTimeOffset? nextRunAt = null)
    {
        var schedule = BackgroundJobSchedule.Create(
            TenantId,
            Id,
            scheduleType,
            createdById,
            createdAt,
            interval,
            cronExpression,
            timeZoneId,
            startAt,
            endAt,
            payloadJson,
            nextRunAt);

        _schedules.Add(schedule);
        return schedule;
    }
}

public class BackgroundJobSchedule : TenantEntity
{
    private BackgroundJobSchedule()
    {
    }

    public Guid JobDefinitionId { get; private set; }
    public BackgroundJobScheduleType ScheduleType { get; private set; }
    public TimeSpan? Interval { get; private set; }
    public string? CronExpression { get; private set; }
    public string? TimeZoneId { get; private set; }
    public DateTimeOffset? StartAt { get; private set; }
    public DateTimeOffset? EndAt { get; private set; }
    public DateTimeOffset? NextRunAt { get; private set; }
    public bool IsActive { get; private set; }
    public string? ExternalRecurringJobId { get; private set; }
    public string? PayloadJson { get; private set; }

    public static BackgroundJobSchedule Create(
        Guid tenantId,
        Guid jobDefinitionId,
        BackgroundJobScheduleType scheduleType,
        Guid createdById,
        DateTimeOffset createdAt,
        TimeSpan? interval = null,
        string? cronExpression = null,
        string? timeZoneId = null,
        DateTimeOffset? startAt = null,
        DateTimeOffset? endAt = null,
        string? payloadJson = null,
        DateTimeOffset? nextRunAt = null)
    {
        var schedule = new BackgroundJobSchedule
        {
            Id = Guid.NewGuid(),
            JobDefinitionId = jobDefinitionId,
            ScheduleType = scheduleType,
            Interval = interval,
            CronExpression = cronExpression?.Trim(),
            TimeZoneId = timeZoneId?.Trim(),
            StartAt = startAt,
            EndAt = endAt,
            NextRunAt = nextRunAt,
            PayloadJson = payloadJson,
            IsActive = true
        };

        schedule.AssignTenant(tenantId);
        schedule.ApplyCreation(createdById, createdAt);
        return schedule;
    }

    public void SetExternalRecurringJobId(string externalRecurringJobId, Guid updatedById, DateTimeOffset updatedAt)
    {
        ExternalRecurringJobId = externalRecurringJobId;
        ApplyUpdate(updatedById, updatedAt);
    }

    public void UpdateNextRunAt(DateTimeOffset? nextRunAt, Guid updatedById, DateTimeOffset updatedAt)
    {
        NextRunAt = nextRunAt;
        ApplyUpdate(updatedById, updatedAt);
    }

    public void Deactivate(Guid updatedById, DateTimeOffset updatedAt)
    {
        IsActive = false;
        ApplyUpdate(updatedById, updatedAt);
    }
}

public class BackgroundJobRetryPolicy : TenantEntity
{
    private BackgroundJobRetryPolicy()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int MaxAttempts { get; private set; }
    public BackgroundJobRetryBackoffType BackoffType { get; private set; }
    public int InitialDelaySeconds { get; private set; }
    public int MaxDelaySeconds { get; private set; }
    public double BackoffMultiplier { get; private set; }
    public bool IsActive { get; private set; }

    public static BackgroundJobRetryPolicy Create(
        Guid tenantId,
        string name,
        Guid createdById,
        DateTimeOffset createdAt,
        string? description = null,
        int maxAttempts = 3,
        BackgroundJobRetryBackoffType backoffType = BackgroundJobRetryBackoffType.Exponential,
        int initialDelaySeconds = 30,
        int maxDelaySeconds = 3600,
        double backoffMultiplier = 2.0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Retry policy name is required.");
        }

        if (maxAttempts < 1)
        {
            throw new DomainException("Max attempts must be at least 1.");
        }

        var policy = new BackgroundJobRetryPolicy
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            MaxAttempts = maxAttempts,
            BackoffType = backoffType,
            InitialDelaySeconds = initialDelaySeconds,
            MaxDelaySeconds = maxDelaySeconds,
            BackoffMultiplier = backoffMultiplier,
            IsActive = true
        };

        policy.AssignTenant(tenantId);
        policy.ApplyCreation(createdById, createdAt);
        return policy;
    }

    public void Update(
        string name,
        string? description,
        int maxAttempts,
        BackgroundJobRetryBackoffType backoffType,
        int initialDelaySeconds,
        int maxDelaySeconds,
        double backoffMultiplier,
        bool isActive,
        Guid updatedById,
        DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Retry policy name is required.");
        }

        if (maxAttempts < 1)
        {
            throw new DomainException("Max attempts must be at least 1.");
        }

        Name = name.Trim();
        Description = description?.Trim();
        MaxAttempts = maxAttempts;
        BackoffType = backoffType;
        InitialDelaySeconds = initialDelaySeconds;
        MaxDelaySeconds = maxDelaySeconds;
        BackoffMultiplier = backoffMultiplier;
        IsActive = isActive;
        ApplyUpdate(updatedById, updatedAt);
    }

    public TimeSpan CalculateRetryDelay(int attemptNumber)
    {
        if (attemptNumber < 1)
        {
            attemptNumber = 1;
        }

        var delaySeconds = BackoffType switch
        {
            BackgroundJobRetryBackoffType.Fixed => InitialDelaySeconds,
            BackgroundJobRetryBackoffType.Linear => InitialDelaySeconds * attemptNumber,
            BackgroundJobRetryBackoffType.Exponential => (int)Math.Min(
                MaxDelaySeconds,
                InitialDelaySeconds * Math.Pow(BackoffMultiplier, attemptNumber - 1)),
            _ => InitialDelaySeconds
        };

        return TimeSpan.FromSeconds(Math.Max(1, delaySeconds));
    }
}

public class BackgroundJobExecution : TenantEntity
{
    private readonly List<BackgroundJobExecutionAttempt> _attempts = [];

    private BackgroundJobExecution()
    {
    }

    public Guid? JobDefinitionId { get; private set; }
    public Guid? ScheduleId { get; private set; }
    public string HandlerKey { get; private set; } = string.Empty;
    public string? PayloadJson { get; private set; }
    public BackgroundJobExecutionState State { get; private set; } = BackgroundJobExecutionState.Pending;
    public BackgroundJobScheduleType ScheduleType { get; private set; }
    public BackgroundJobSourceType SourceType { get; private set; }
    public Guid? RetryPolicyId { get; private set; }
    public int AttemptCount { get; private set; }
    public int MaxAttempts { get; private set; }
    public string? CorrelationId { get; private set; }
    public string? ExternalJobId { get; private set; }
    public string? LastErrorMessage { get; private set; }
    public string? LastErrorDetailsJson { get; private set; }
    public DateTimeOffset? ScheduledAt { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public DateTimeOffset? NextRetryAt { get; private set; }

    public IReadOnlyCollection<BackgroundJobExecutionAttempt> Attempts => _attempts.AsReadOnly();

    public static BackgroundJobExecution Create(
        Guid tenantId,
        string handlerKey,
        BackgroundJobScheduleType scheduleType,
        BackgroundJobSourceType sourceType,
        Guid createdById,
        DateTimeOffset createdAt,
        int maxAttempts,
        Guid? jobDefinitionId = null,
        Guid? scheduleId = null,
        string? payloadJson = null,
        Guid? retryPolicyId = null,
        string? correlationId = null,
        DateTimeOffset? scheduledAt = null)
    {
        if (string.IsNullOrWhiteSpace(handlerKey))
        {
            throw new DomainException("Background job handler key is required.");
        }

        if (maxAttempts < 1)
        {
            throw new DomainException("Max attempts must be at least 1.");
        }

        var execution = new BackgroundJobExecution
        {
            Id = Guid.NewGuid(),
            JobDefinitionId = jobDefinitionId,
            ScheduleId = scheduleId,
            HandlerKey = handlerKey.Trim(),
            PayloadJson = payloadJson,
            ScheduleType = scheduleType,
            SourceType = sourceType,
            RetryPolicyId = retryPolicyId,
            AttemptCount = 0,
            MaxAttempts = maxAttempts,
            CorrelationId = correlationId?.Trim(),
            ScheduledAt = scheduledAt,
            State = BackgroundJobExecutionState.Pending
        };

        execution.AssignTenant(tenantId);
        execution.ApplyCreation(createdById, createdAt);
        return execution;
    }

    public void SetExternalJobId(string externalJobId, Guid updatedById, DateTimeOffset updatedAt)
    {
        ExternalJobId = externalJobId;
        State = BackgroundJobExecutionState.Queued;
        ApplyUpdate(updatedById, updatedAt);
    }

    public BackgroundJobExecutionAttempt BeginAttempt(DateTimeOffset startedAt, Guid updatedById)
    {
        AttemptCount++;
        State = BackgroundJobExecutionState.Running;
        StartedAt = startedAt;
        NextRetryAt = null;
        ApplyUpdate(updatedById, startedAt);

        var attempt = BackgroundJobExecutionAttempt.Create(
            TenantId,
            Id,
            AttemptCount,
            startedAt,
            updatedById);

        _attempts.Add(attempt);
        return attempt;
    }

    public void MarkSucceeded(DateTimeOffset completedAt, Guid updatedById)
    {
        State = BackgroundJobExecutionState.Succeeded;
        CompletedAt = completedAt;
        LastErrorMessage = null;
        LastErrorDetailsJson = null;
        NextRetryAt = null;

        if (_attempts.Count > 0)
        {
            _attempts[^1].Complete(BackgroundJobExecutionState.Succeeded, completedAt, null);
        }

        ApplyUpdate(updatedById, completedAt);
    }

    public void MarkFailed(
        string errorMessage,
        string? errorDetailsJson,
        DateTimeOffset failedAt,
        Guid updatedById,
        DateTimeOffset? nextRetryAt,
        bool willRetry)
    {
        LastErrorMessage = errorMessage;
        LastErrorDetailsJson = errorDetailsJson;
        NextRetryAt = nextRetryAt;
        State = willRetry ? BackgroundJobExecutionState.Retrying : BackgroundJobExecutionState.Failed;
        CompletedAt = willRetry ? null : failedAt;

        if (_attempts.Count > 0)
        {
            _attempts[^1].Complete(
                willRetry ? BackgroundJobExecutionState.Failed : BackgroundJobExecutionState.Failed,
                failedAt,
                errorMessage);
        }

        ApplyUpdate(updatedById, failedAt);
    }

    public void MarkDeadLettered(DateTimeOffset deadLetteredAt, Guid updatedById)
    {
        State = BackgroundJobExecutionState.DeadLettered;
        CompletedAt = deadLetteredAt;
        NextRetryAt = null;
        ApplyUpdate(updatedById, deadLetteredAt);
    }

    public void MarkCancelled(string? reason, DateTimeOffset cancelledAt, Guid updatedById)
    {
        State = BackgroundJobExecutionState.Cancelled;
        CompletedAt = cancelledAt;
        LastErrorMessage = reason;
        NextRetryAt = null;
        ApplyUpdate(updatedById, cancelledAt);
    }

    public void PrepareForManualRetry(DateTimeOffset retryAt, Guid updatedById)
    {
        State = BackgroundJobExecutionState.Pending;
        CompletedAt = null;
        StartedAt = null;
        ScheduledAt = retryAt;
        NextRetryAt = null;
        ApplyUpdate(updatedById, retryAt);
    }

    public bool CanRetry() => AttemptCount < MaxAttempts;
}

public class BackgroundJobExecutionAttempt : TenantEntity
{
    private BackgroundJobExecutionAttempt()
    {
    }

    public Guid ExecutionId { get; private set; }
    public int AttemptNumber { get; private set; }
    public BackgroundJobExecutionState State { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTimeOffset StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public static BackgroundJobExecutionAttempt Create(
        Guid tenantId,
        Guid executionId,
        int attemptNumber,
        DateTimeOffset startedAt,
        Guid createdById)
    {
        var attempt = new BackgroundJobExecutionAttempt
        {
            Id = Guid.NewGuid(),
            ExecutionId = executionId,
            AttemptNumber = attemptNumber,
            State = BackgroundJobExecutionState.Running,
            StartedAt = startedAt
        };

        attempt.AssignTenant(tenantId);
        attempt.ApplyCreation(createdById, startedAt);
        return attempt;
    }

    public void Complete(BackgroundJobExecutionState state, DateTimeOffset completedAt, string? errorMessage)
    {
        State = state;
        CompletedAt = completedAt;
        ErrorMessage = errorMessage;
    }
}

public class BackgroundJobDeadLetterItem : TenantEntity
{
    private BackgroundJobDeadLetterItem()
    {
    }

    public Guid ExecutionId { get; private set; }
    public string HandlerKey { get; private set; } = string.Empty;
    public string? PayloadJson { get; private set; }
    public string? CorrelationId { get; private set; }
    public string ErrorMessage { get; private set; } = string.Empty;
    public string? ErrorDetailsJson { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTimeOffset DeadLetteredAt { get; private set; }
    public DateTimeOffset OriginalScheduledAt { get; private set; }

    public static BackgroundJobDeadLetterItem Create(
        Guid tenantId,
        Guid executionId,
        string handlerKey,
        string? payloadJson,
        string? correlationId,
        string errorMessage,
        string? errorDetailsJson,
        int attemptCount,
        DateTimeOffset deadLetteredAt,
        DateTimeOffset originalScheduledAt,
        Guid createdById)
    {
        var item = new BackgroundJobDeadLetterItem
        {
            Id = Guid.NewGuid(),
            ExecutionId = executionId,
            HandlerKey = handlerKey,
            PayloadJson = payloadJson,
            CorrelationId = correlationId,
            ErrorMessage = errorMessage,
            ErrorDetailsJson = errorDetailsJson,
            AttemptCount = attemptCount,
            DeadLetteredAt = deadLetteredAt,
            OriginalScheduledAt = originalScheduledAt
        };

        item.AssignTenant(tenantId);
        item.ApplyCreation(createdById, deadLetteredAt);
        return item;
    }
}
