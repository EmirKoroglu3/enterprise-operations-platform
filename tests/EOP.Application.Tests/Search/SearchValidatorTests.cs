using EOP.Application.Search;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Search;

public class SearchValidatorTests
{
    [Fact]
    public void GlobalSearchQueryValidator_Should_Fail_When_Query_Too_Short()
    {
        var validator = new GlobalSearchQueryValidator();
        var result = validator.Validate(new GlobalSearchQuery(new("a")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void SaveSearchCommandValidator_Should_Fail_When_Name_Empty()
    {
        var validator = new SaveSearchCommandValidator();
        var result = validator.Validate(new SaveSearchCommand(new("", "valid query")));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void GetSearchSuggestionsQueryValidator_Should_Pass_With_Prefix()
    {
        var validator = new GetSearchSuggestionsQueryValidator();
        var result = validator.Validate(new GetSearchSuggestionsQuery("ab"));
        result.IsValid.Should().BeTrue();
    }
}
