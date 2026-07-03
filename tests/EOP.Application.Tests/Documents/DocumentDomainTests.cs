using EOP.Domain.Administration.Entities;
using EOP.Domain.Documents.Entities;
using EOP.Domain.Documents.Enums;
using EOP.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace EOP.Application.Tests.Documents;

public class DocumentDomainTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid UserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;

    [Fact]
    public void CreateCategory_Should_Throw_When_Code_Empty()
    {
        var act = () => DocumentCategoryDefinition.Create(TenantId, " ", "Name", UserId, Now);
        act.Should().Throw<DomainException>().WithMessage("*code*");
    }

    [Fact]
    public void Checkout_CheckOut_Should_Set_State_And_User()
    {
        var checkout = DocumentCheckout.Create(TenantId, Guid.NewGuid(), UserId, Now);
        checkout.CheckOut(UserId, Now, UserId);
        checkout.State.Should().Be(DocumentCheckoutState.CheckedOut);
        checkout.CheckedOutByUserId.Should().Be(UserId);
    }

    [Fact]
    public void ShareLink_IsValid_Should_Be_False_When_Revoked()
    {
        var link = DocumentShareLink.CreateTemporary(TenantId, Guid.NewGuid(), UserId, UserId, Now, Now.AddDays(1));
        link.Revoke(UserId, Now);
        link.IsValid(Now.AddHours(1)).Should().BeFalse();
    }

    [Fact]
    public void StoredFile_AddVersion_Should_Increment_Minor_By_Default()
    {
        var file = StoredFile.Create(TenantId, "doc.pdf", "application/pdf", 100, "key1", UserId, Now);
        var version = file.AddVersion("key2", 200, UserId, Now);
        version.MajorVersion.Should().Be(1);
        version.MinorVersion.Should().Be(1);
        version.IsMajorVersion.Should().BeFalse();
    }

    [Fact]
    public void Tag_Create_Should_Normalize_Name()
    {
        var tag = DocumentTagDefinition.Create(TenantId, "  Important  ", UserId, Now);
        tag.NormalizedName.Should().Be("important");
        tag.Name.Should().Be("Important");
    }
}
