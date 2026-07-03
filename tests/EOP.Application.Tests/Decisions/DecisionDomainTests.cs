using EOP.Domain.Decisions.Entities;
using EOP.Domain.Decisions.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Decisions;

public class DecisionDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid OwnerId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid ApproverId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void CreateDraft_Should_Throw_When_Title_Is_Empty()
    {
        var act = () => Decision.CreateDraft(TenantId, " ", OwnerId, OwnerId, Now);
        act.Should().Throw<DomainException>().WithMessage("*title*");
    }

    [Fact]
    public void Propose_Should_Change_Status_To_Proposed()
    {
        var d = Decision.CreateDraft(TenantId, "Decision A", OwnerId, OwnerId, Now);
        d.Propose(OwnerId, Now);
        d.Status.Should().Be(DecisionStatus.Proposed);
        d.StateTransitions.Should().NotBeEmpty();
    }

    [Fact]
    public void Approve_Should_Require_Proposed_Status()
    {
        var d = Decision.CreateDraft(TenantId, "Decision A", OwnerId, OwnerId, Now);
        var act = () => d.Approve(ApproverId, Now);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void SingleApproval_Approve_Should_Transition_To_Approved()
    {
        var d = Decision.CreateDraft(TenantId, "Decision A", OwnerId, OwnerId, Now, approvalMode: DecisionApprovalMode.Single);
        d.Propose(OwnerId, Now);
        d.Approve(ApproverId, Now, "ok");
        d.Status.Should().Be(DecisionStatus.Approved);
        d.Approvals.Should().Contain(a => a.ApproverUserId == ApproverId && a.IsApproved);
    }

    [Fact]
    public void MultiLevelSequential_Should_Require_All_Steps()
    {
        var d = Decision.CreateDraft(TenantId, "Decision A", OwnerId, OwnerId, Now, approvalMode: DecisionApprovalMode.MultiLevelSequential);
        d.ConfigureApprovalMode(
            DecisionApprovalMode.MultiLevelSequential,
            [
                new DecisionApprovalStepDefinition(1, 0, ApproverId),
                new DecisionApprovalStepDefinition(2, 0, Guid.NewGuid())
            ],
            OwnerId,
            Now);

        d.Propose(OwnerId, Now);
        d.Approve(ApproverId, Now);
        d.Status.Should().Be(DecisionStatus.Proposed);
    }

    [Fact]
    public void Reject_Should_Transition_To_Rejected()
    {
        var d = Decision.CreateDraft(TenantId, "Decision A", OwnerId, OwnerId, Now);
        d.Propose(OwnerId, Now);
        d.Reject(ApproverId, Now, "no");
        d.Status.Should().Be(DecisionStatus.Rejected);
    }
}

