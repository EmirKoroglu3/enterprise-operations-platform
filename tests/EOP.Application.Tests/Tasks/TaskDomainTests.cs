using EOP.Domain.Meetings.Entities;
using EOP.Domain.Tasks.Entities;
using EOP.Domain.Tasks.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Tasks;

public class TaskDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid UserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid OtherUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void Create_Should_Throw_When_Title_Is_Empty()
    {
        var act = () => WorkTask.Create(TenantId, " ", UserId, Now);
        act.Should().Throw<DomainException>().WithMessage("*title*");
    }

    [Fact]
    public void Create_Should_Set_Default_Status_To_Todo()
    {
        var task = WorkTask.Create(TenantId, "Task A", UserId, Now);
        task.Status.Should().Be(WorkTaskStatus.Todo);
        task.ActivityEvents.Should().Contain(e => e.ActivityType == WorkTaskActivityType.Created);
    }

    [Fact]
    public void SetStatus_Done_Should_Mark_Completed()
    {
        var task = WorkTask.Create(TenantId, "Task A", UserId, Now);
        task.SetStatus(WorkTaskStatus.Done, UserId, Now);
        task.Status.Should().Be(WorkTaskStatus.Done);
        task.CompletedAt.Should().NotBeNull();
        task.ProgressPercent.Should().Be(100);
    }

    [Fact]
    public void Reopen_From_Done_Should_Clear_CompletedAt()
    {
        var task = WorkTask.Create(TenantId, "Task A", UserId, Now);
        task.SetStatus(WorkTaskStatus.Done, UserId, Now);
        task.SetStatus(WorkTaskStatus.InProgress, UserId, Now);
        task.CompletedAt.Should().BeNull();
        task.ActivityEvents.Should().Contain(e => e.ActivityType == WorkTaskActivityType.Reopened);
    }

    [Fact]
    public void AddDependency_Should_Throw_When_Self_Reference()
    {
        var task = WorkTask.Create(TenantId, "Task A", UserId, Now);
        var act = () => task.AddDependency(task.Id, WorkTaskDependencyType.Blocks, UserId, Now);
        act.Should().Throw<DomainException>().WithMessage("*itself*");
    }

    [Fact]
    public void AssignUser_Should_Add_Assignee()
    {
        var task = WorkTask.Create(TenantId, "Task A", UserId, Now);
        task.AssignUser(OtherUserId, WorkTaskAssigneeRole.Assignee, UserId, Now);
        task.Assignees.Should().Contain(a => a.UserId == OtherUserId && a.Role == WorkTaskAssigneeRole.Assignee);
    }

    [Fact]
    public void PendingActionItem_MarkConverted_Should_Set_TaskId()
    {
        var taskId = Guid.NewGuid();
        var item = PendingActionItem.Create(TenantId, Guid.NewGuid(), "Action", UserId, Now);
        item.MarkConverted(taskId, UserId, Now);
        item.TaskId.Should().Be(taskId);
    }

    [Fact]
    public void EvaluateSla_Should_Flag_Overdue_When_Past_Due()
    {
        var task = WorkTask.Create(TenantId, "Task A", UserId, Now, dueDate: Now.AddDays(-1));
        task.EvaluateSla(Now, UserId);
        task.IsOverdue.Should().BeTrue();
        task.EscalationLevel.Should().Be(SlaEscalationLevel.Escalated);
    }
}
