using EOP.Application.Administration.Users.Commands;
using EOP.Application.Administration.Users.Queries;
using EOP.Application.Administration.Organization.Commands;
using EOP.Application.Administration.Roles.Commands;
using EOP.Application.Administration.Settings.Commands;
using EOP.Domain.Administration.Enums;
using EOP.Domain.Identity.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Administration;

public class ValidatorTests
{
    [Fact]
    public void GetUsersQueryValidator_Should_Fail_When_PageNumber_Is_Zero()
    {
        var validator = new GetUsersQueryValidator();
        var result = validator.Validate(new GetUsersQuery(0, 20, null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateUserCommandValidator_Should_Fail_When_Email_Is_Invalid()
    {
        var validator = new CreateUserCommandValidator();
        var result = validator.Validate(new CreateUserCommand("invalid", "John", "Doe", "Password123!", UserStatus.Active));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateBusinessUnitCommandValidator_Should_Fail_When_Name_Is_Empty()
    {
        var validator = new CreateBusinessUnitCommandValidator();
        var result = validator.Validate(new CreateBusinessUnitCommand(string.Empty, "BU01", null));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateRoleCommandValidator_Should_Fail_When_Name_Is_Empty()
    {
        var validator = new CreateRoleCommandValidator();
        var result = validator.Validate(new CreateRoleCommand(string.Empty, null, RoleScope.TenantWide));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateSettingCommandValidator_Should_Fail_When_Key_Is_Empty()
    {
        var validator = new CreateSettingCommandValidator();
        var result = validator.Validate(new CreateSettingCommand(SettingCategory.Security, string.Empty, "value"));
        result.IsValid.Should().BeFalse();
    }
}
