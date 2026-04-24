using FluentAssertions;
using Meyer.Nutrition.UserManagement.Domain.Profiles;

namespace Meyer.Nutrition.UserManagement.Tests.Domain;

public sealed class EnergyNeedsTests
{
    [Fact]
    public void EstimateTdee_ShouldReturnPositiveValue()
    {
        var body = new BodyMetrics(75m, 180m);
        var tdee = EnergyNeeds.EstimateTdee(body, TrainingIntensity.Moderate, true, 30);

        tdee.KcalPerDay.Should().BeGreaterThan(1500m);
    }

    [Fact]
    public void EstimateTdee_WithInvalidAge_ShouldThrow()
    {
        var body = new BodyMetrics(75m, 180m);
        var act = () => EnergyNeeds.EstimateTdee(body, TrainingIntensity.Low, false, 0);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
