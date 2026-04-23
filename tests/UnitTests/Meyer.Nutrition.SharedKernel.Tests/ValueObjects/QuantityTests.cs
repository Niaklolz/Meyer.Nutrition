using FluentAssertions;
using Meyer.Nutrition.SharedKernel.ValueObjects;

namespace Meyer.Nutrition.SharedKernel.Tests.ValueObjects;

public sealed class QuantityTests
{
    [Fact]
    public void Of_WithValidValues_ShouldCreateQuantity()
    {
        var q = Quantity.Of(100m, "g");

        q.Value.Should().Be(100m);
        q.Unit.Should().Be("g");
    }

    [Fact]
    public void Of_WithNegativeValue_ShouldThrowArgumentException()
    {
        var act = () => Quantity.Of(-1m, "g");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*negative*");
    }

    [Fact]
    public void Of_WithEmptyUnit_ShouldThrowArgumentException()
    {
        var act = () => Quantity.Of(100m, "");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*empty*");
    }

    [Fact]
    public void Grams_ShouldCreateQuantityWithGUnit()
    {
        var q = Quantity.Grams(50m);

        q.Value.Should().Be(50m);
        q.Unit.Should().Be("g");
    }

    [Fact]
    public void Milliliters_ShouldCreateQuantityWithMlUnit()
    {
        var q = Quantity.Milliliters(250m);

        q.Value.Should().Be(250m);
        q.Unit.Should().Be("ml");
    }

    [Fact]
    public void EqualityByValue_ShouldBeTrue_WhenSameValueAndUnit()
    {
        var q1 = Quantity.Grams(100m);
        var q2 = Quantity.Grams(100m);

        q1.Should().Be(q2);
    }

    [Fact]
    public void EqualityByValue_ShouldBeFalse_WhenDifferentUnit()
    {
        var q1 = Quantity.Of(100m, "g");
        var q2 = Quantity.Of(100m, "ml");

        q1.Should().NotBe(q2);
    }
}
