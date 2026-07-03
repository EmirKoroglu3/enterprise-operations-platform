using EOP.Application.Workflows;
using EOP.Domain.Workflows.Entities;
using EOP.Domain.Workflows.Enums;
using EOP.Application.Workflows.Designer;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace EOP.Application.Tests.Workflows;

public class WorkflowDesignerValidatorTests
{
    private static readonly Guid VersionId = Guid.NewGuid();

    [Fact]
    public void SaveCanvasCommand_Should_Require_VersionId()
    {
        var validator = new SaveWorkflowDesignerCanvasCommandValidator();
        var result = validator.TestValidate(new SaveWorkflowDesignerCanvasCommand(Guid.Empty, new([], [], null)));
        result.ShouldHaveValidationErrorFor(x => x.WorkflowVersionId);
    }

    [Fact]
    public void GraphValidator_Should_Detect_Missing_Start()
    {
        var nodes = new List<WorkflowNode>
        {
            WorkflowNode.Create(Guid.NewGuid(), VersionId, WorkflowNodeType.End, "End", null, 0, 0, 180, 56, Guid.NewGuid(), DateTimeOffset.UtcNow)
        };

        var result = WorkflowDesignerGraphValidator.Validate(nodes, []);
        result.IsValid.Should().BeFalse();
        result.Issues.Should().Contain(i => i.Code == "MissingStart");
    }

    [Fact]
    public void GraphValidator_Should_Detect_Loop()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var n1 = WorkflowNode.Create(tenant, VersionId, WorkflowNodeType.Start, "A", null, 0, 0, 180, 56, user, now);
        var n2 = WorkflowNode.Create(tenant, VersionId, WorkflowNodeType.Task, "B", null, 200, 0, 180, 56, user, now);
        var e1 = WorkflowEdge.Create(tenant, VersionId, n1.Id, n2.Id, WorkflowEdgeType.Default, null, user, now);
        var e2 = WorkflowEdge.Create(tenant, VersionId, n2.Id, n1.Id, WorkflowEdgeType.Default, null, user, now);

        var result = WorkflowDesignerGraphValidator.Validate([n1, n2], [e1, e2]);
        result.Issues.Should().Contain(i => i.Code == "LoopDetected");
    }
}
