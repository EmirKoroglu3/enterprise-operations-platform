using EOP.Domain.Workflows.Entities;
using EOP.Domain.Workflows.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Workflows;

public class WorkflowDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid UserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void CreateDefinition_Should_Throw_When_Name_Empty()
    {
        var act = () => WorkflowDefinition.Create(TenantId, " ", "WF-1", null, null, UserId, Now);
        act.Should().Throw<DomainException>().WithMessage("*name*");
    }

    [Fact]
    public void CreateDraftVersion_Should_Increment_VersionNumber()
    {
        var def = WorkflowDefinition.Create(TenantId, "WF", "WF-1", null, null, UserId, Now);
        var v1 = def.CreateDraftVersion(null, UserId, Now);
        var v2 = def.CreateDraftVersion(null, UserId, Now);
        v1.VersionNumber.Should().Be(1);
        v2.VersionNumber.Should().Be(2);
    }

    [Fact]
    public void PublishVersion_Should_Require_Start_And_End_Nodes()
    {
        var def = WorkflowDefinition.Create(TenantId, "WF", "WF-1", null, null, UserId, Now);
        var v = def.CreateDraftVersion(null, UserId, Now);
        v.AddNode(WorkflowNodeType.Start, "Start", null, null, null, null, null, UserId, Now);

        var act = () => v.Publish(UserId, Now);
        act.Should().Throw<DomainException>().WithMessage("*End*");
    }

    [Fact]
    public void Approval_Majority_Should_Approve_When_More_Than_Half()
    {
        var instanceId = Guid.NewGuid();
        var nodeId = Guid.NewGuid();
        var approver1 = Guid.NewGuid();
        var approver2 = Guid.NewGuid();
        var approver3 = Guid.NewGuid();

        var req = WorkflowApprovalRequest.Create(
            TenantId,
            instanceId,
            nodeId,
            WorkflowApprovalMode.Majority,
            [approver1, approver2, approver3],
            departmentId: null,
            roleId: null,
            dueAt: null,
            createdByUserId: UserId,
            timestamp: Now);

        req.Approve(approver1, null, UserId, Now);
        req.Decision.Should().Be(WorkflowApprovalDecision.Pending);
        req.Approve(approver2, null, UserId, Now);
        req.Decision.Should().Be(WorkflowApprovalDecision.Approved);
    }

    [Fact]
    public void Approval_Unanimous_Should_Reject_When_Any_Rejection()
    {
        var instanceId = Guid.NewGuid();
        var nodeId = Guid.NewGuid();
        var approver1 = Guid.NewGuid();
        var approver2 = Guid.NewGuid();

        var req = WorkflowApprovalRequest.Create(
            TenantId,
            instanceId,
            nodeId,
            WorkflowApprovalMode.Unanimous,
            [approver1, approver2],
            departmentId: null,
            roleId: null,
            dueAt: null,
            createdByUserId: UserId,
            timestamp: Now);

        req.Reject(approver1, "no", UserId, Now);
        req.Decision.Should().Be(WorkflowApprovalDecision.Rejected);
    }
}

