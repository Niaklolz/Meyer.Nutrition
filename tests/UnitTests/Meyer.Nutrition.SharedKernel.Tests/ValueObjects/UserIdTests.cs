using FluentAssertions;
using Meyer.Nutrition.SharedKernel.ValueObjects;

namespace Meyer.Nutrition.SharedKernel.Tests.ValueObjects;

public sealed class UserIdTests
{
    [Fact]
    public void New_ShouldCreateNonEmptyId()
    {
        var id = UserId.New();

        id.Value.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void New_CalledTwice_ShouldReturnDifferentIds()
    {
        var id1 = UserId.New();
        var id2 = UserId.New();

        id1.Should().NotBe(id2);
    }

    [Fact]
    public void From_ShouldPreserveGuidValue()
    {
        var guid = Guid.NewGuid();
        var id = UserId.From(guid);

        id.Value.Should().Be(guid);
    }

    [Fact]
    public void ToString_ShouldReturnGuidString()
    {
        var guid = Guid.NewGuid();
        var id = UserId.From(guid);

        id.ToString().Should().Be(guid.ToString());
    }

    [Fact]
    public void EqualityByValue_ShouldBeTrue_WhenSameGuid()
    {
        var guid = Guid.NewGuid();
        var id1 = UserId.From(guid);
        var id2 = UserId.From(guid);

        id1.Should().Be(id2);
    }
}
