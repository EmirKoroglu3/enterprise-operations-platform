using System.Linq.Expressions;
using EOP.BuildingBlocks.BackgroundJobs;
using Hangfire;

namespace EOP.Infrastructure.BackgroundJobs;

internal sealed class HangfireBackgroundJobScheduler : IBackgroundJobScheduler
{
    public string Enqueue(Expression<Func<Task>> methodCall) =>
        BackgroundJob.Enqueue(methodCall);

    public string Schedule(Expression<Func<Task>> methodCall, TimeSpan delay) =>
        BackgroundJob.Schedule(methodCall, delay);

    public string Schedule(Expression<Func<Task>> methodCall, DateTimeOffset enqueueAt) =>
        BackgroundJob.Schedule(methodCall, enqueueAt);

    public string AddOrUpdateRecurring(string recurringJobId, string cronExpression, Expression<Func<Task>> methodCall)
    {
        RecurringJob.AddOrUpdate(recurringJobId, methodCall, cronExpression);
        return recurringJobId;
    }

    public bool RemoveRecurring(string recurringJobId)
    {
        RecurringJob.RemoveIfExists(recurringJobId);
        return true;
    }

    public bool Delete(string jobId) =>
        BackgroundJob.Delete(jobId);
}
