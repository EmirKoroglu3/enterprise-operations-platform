using EOP.Application.Administration.Common;
using EOP.Application.Decisions;
using EOP.Application.Decisions.Models;
using EOP.Domain.Decisions.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Decisions;

public class DecisionValidatorTests
{
    [Fact]
    public void SearchDecisionsQueryValidator_Should_Fail_When_Page_Is_Zero()
    {
        var validator = new SearchDecisionsQueryValidator();
        var result = validator.Validate(new SearchDecisionsQuery(
            new PaginationRequest(0, 20),
            new DecisionSearchFilter()));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateDecisionCommandValidator_Should_Fail_When_Title_Is_Empty()
    {
        var validator = new CreateDecisionCommandValidator();
        var result = validator.Validate(new CreateDecisionCommand(
            new CreateDecisionRequest("", Guid.NewGuid())));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ConfigureDecisionApprovalCommandValidator_Should_Fail_When_Level_Invalid()
    {
        var validator = new ConfigureDecisionApprovalCommandValidator();
        var result = validator.Validate(new ConfigureDecisionApprovalCommand(
            Guid.NewGuid(),
            new ConfigureDecisionApprovalRequest(
                DecisionApprovalMode.MultiLevelSequential,
                [new DecisionApprovalStepDto(0, 0, Guid.NewGuid())])));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void RejectDecisionCommandValidator_Should_Fail_When_Reason_Empty()
    {
        var validator = new RejectDecisionCommandValidator();
        var result = validator.Validate(new RejectDecisionCommand(Guid.NewGuid(), ""));
        result.IsValid.Should().BeFalse();
    }
}

