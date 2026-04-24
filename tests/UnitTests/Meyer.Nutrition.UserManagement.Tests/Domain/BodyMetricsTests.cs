using FluentAssertions;
using Meyer.Nutrition.UserManagement.Domain.Profiles;

namespace Meyer.Nutrition.UserManagement.Tests.Domain;

public sealed class BodyMetricsTests
{
    [Fact]
    public void Bmi_ShouldComputeExpectedValue()
    {
        var body = new BodyMetrics(80m, 180m);

        body.Bmi.Should().BeApproximately(24.69m, 0.05m);
    }

    [Fact]
    public void Constructor_WithInvalidWeight_ShouldThrow()
    {
        var act = () => new BodyMetrics(0m, 180m);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
