using EOP.Application.Administration.Common;
using EOP.Application.Documents;
using EOP.Application.Documents.Models;
using EOP.Domain.Documents.Enums;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Documents;

public class DocumentValidatorTests
{
    [Fact]
    public void SearchDocumentsQueryValidator_Should_Fail_When_Page_Is_Zero()
    {
        var validator = new SearchDocumentsQueryValidator();
        var result = validator.Validate(new SearchDocumentsQuery(
            new PaginationRequest(0, 20),
            new DocumentSearchFilter()));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateDocumentCategoryCommandValidator_Should_Fail_When_Name_Empty()
    {
        var validator = new CreateDocumentCategoryCommandValidator();
        var result = validator.Validate(new CreateDocumentCategoryCommand(
            new CreateDocumentCategoryRequest("code", "")));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UploadDocumentCommandValidator_Should_Fail_When_FileName_Empty()
    {
        var validator = new UploadDocumentCommandValidator();
        var result = validator.Validate(new UploadDocumentCommand(
            new UploadDocumentRequest("", "application/pdf", Stream.Null)));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShareDocumentInternalCommandValidator_Should_Fail_When_SharedWithUserId_Empty()
    {
        var validator = new ShareDocumentInternalCommandValidator();
        var result = validator.Validate(new ShareDocumentInternalCommand(
            Guid.NewGuid(),
            new ShareDocumentInternalRequest(Guid.Empty)));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CompareDocumentVersionsQueryValidator_Should_Fail_When_Versions_Are_Equal()
    {
        var validator = new CompareDocumentVersionsQueryValidator();
        var result = validator.Validate(new CompareDocumentVersionsQuery(
            Guid.NewGuid(),
            new CompareDocumentVersionsRequest(1, 1)));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void RestoreDocumentVersionCommandValidator_Should_Fail_When_Version_Is_Zero()
    {
        var validator = new RestoreDocumentVersionCommandValidator();
        var result = validator.Validate(new RestoreDocumentVersionCommand(
            Guid.NewGuid(),
            new RestoreDocumentVersionRequest(0)));

        result.IsValid.Should().BeFalse();
    }
}
