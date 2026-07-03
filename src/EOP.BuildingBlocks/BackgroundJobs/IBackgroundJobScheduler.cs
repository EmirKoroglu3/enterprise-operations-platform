using System.Linq.Expressions;

namespace EOP.BuildingBlocks.BackgroundJobs;

public interface IBackgroundJobScheduler
{
    string Enqueue(Expression<Func<Task>> methodCall);

    string Schedule(Expression<Func<Task>> methodCall, TimeSpan delay);

    string Schedule(Expression<Func<Task>> methodCall, DateTimeOffset enqueueAt);

    string AddOrUpdateRecurring(string recurringJobId, string cronExpression, Expression<Func<Task>> methodCall);

    bool RemoveRecurring(string recurringJobId);

    bool Delete(string jobId);
}
