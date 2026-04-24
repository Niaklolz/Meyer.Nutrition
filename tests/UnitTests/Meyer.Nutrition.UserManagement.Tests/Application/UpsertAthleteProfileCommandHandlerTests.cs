using FluentAssertions;
using Meyer.Nutrition.UserManagement.Application.Profiles;
using Meyer.Nutrition.UserManagement.Domain.Profiles;

namespace Meyer.Nutrition.UserManagement.Tests.Application;

public sealed class UpsertAthleteProfileCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenNew_ShouldCreate()
    {
        var repo = new FakeAthleteProfileRepository();
        var handler = new UpsertAthleteProfileCommandHandler(repo);

        var id = await handler.Handle(
            new UpsertAthleteProfileCommand(
                "user-1",
                SportType.Endurance,
                TrainingIntensity.Moderate,
                NutritionObjective.Maintenance,
                70m,
                175m,
                true,
                30),
            CancellationToken.None);

        id.Should().NotBeEmpty();
    }
}
