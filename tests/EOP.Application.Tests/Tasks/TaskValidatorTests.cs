using EOP.Application.Administration.Common;
using EOP.Application.Tasks;
using EOP.Application.Tasks.Models;
using EOP.Domain.Tasks.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Tasks;

public class TaskValidatorTests
{
    [Fact]
    public void SearchTasksQueryValidator_Should_Fail_When_Page_Is_Zero()
    {
        var validator = new SearchTasksQueryValidator();
        var result = validator.Validate(new SearchTasksQuery(
            new PaginationRequest(0, 20),
            new TaskSearchFilter()));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateTaskCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new CreateTaskCommandValidator();
        var result = validator.Validate(new CreateTaskCommand(
            new CreateTaskRequest("")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateTaskCommandValidator_Should_Fail_When_Progress_Out_Of_Range()
    {
        var validator = new UpdateTaskCommandValidator();
        var result = validator.Validate(new UpdateTaskCommand(
            Guid.NewGuid(),
            new UpdateTaskRequest(
                "Title",
                null,
                WorkTaskPriority.Medium,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                150)));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CancelTaskCommandValidator_Should_Fail_When_Reason_Empty()
    {
        var validator = new CancelTaskCommandValidator();
        var result = validator.Validate(new CancelTaskCommand(Guid.NewGuid(), ""));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddTaskCommentCommandValidator_Should_Fail_When_Content_Empty()
    {
        var validator = new AddTaskCommentCommandValidator();
        var result = validator.Validate(new AddTaskCommentCommand(
            Guid.NewGuid(),
            new AddTaskCommentRequest("")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateTaskTypeCommandValidator_Should_Fail_When_Name_Empty()
    {
        var validator = new CreateTaskTypeCommandValidator();
        var result = validator.Validate(new CreateTaskTypeCommand(
            new CreateTaskTypeRequest("")));
        result.IsValid.Should().BeFalse();
    }
}
