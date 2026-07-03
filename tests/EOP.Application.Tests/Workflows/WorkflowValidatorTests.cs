using EOP.Application.Administration.Common;
using EOP.Application.Workflows;
using EOP.Application.Workflows.Models;
using EOP.Domain.Workflows.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Workflows;

public class WorkflowValidatorTests
{
    [Fact]
    public void SearchWorkflowDefinitionsQueryValidator_Should_Fail_When_Page_Is_Zero()
    {
        var validator = new SearchWorkflowDefinitionsQueryValidator();
        var result = validator.Validate(new SearchWorkflowDefinitionsQuery(
            new PaginationRequest(0, 20),
            new WorkflowSearchFilter()));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateWorkflowDefinitionCommandValidator_Should_Fail_When_Code_Empty()
    {
        var validator = new CreateWorkflowDefinitionCommandValidator();
        var result = validator.Validate(new CreateWorkflowDefinitionCommand(
            new CreateWorkflowDefinitionRequest("WF", "")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AddWorkflowNodeCommandValidator_Should_Fail_When_Name_Empty()
    {
        var validator = new AddWorkflowNodeCommandValidator();
        var result = validator.Validate(new AddWorkflowNodeCommand(
            Guid.NewGuid(),
            new AddWorkflowNodeRequest(WorkflowNodeType.Start, "")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void StartWorkflowInstanceCommandValidator_Should_Fail_When_PrimaryLink_ObjectType_Empty()
    {
        var validator = new StartWorkflowInstanceCommandValidator();
        var result = validator.Validate(new StartWorkflowInstanceCommand(
            new StartWorkflowInstanceRequest(
                Guid.NewGuid(),
                null,
                new WorkflowAttachedObjectLinkDto("", Guid.NewGuid()))));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void RejectWorkflowApprovalCommandValidator_Should_Fail_When_Reason_Empty()
    {
        var validator = new RejectWorkflowApprovalCommandValidator();
        var result = validator.Validate(new RejectWorkflowApprovalCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new RejectWorkflowRequest(Guid.NewGuid(), "")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateWorkflowCategoryCommandValidator_Should_Fail_When_Name_Empty()
    {
        var validator = new CreateWorkflowCategoryCommandValidator();
        var result = validator.Validate(new CreateWorkflowCategoryCommand("", "WF", null));
        result.IsValid.Should().BeFalse();
    }
}

