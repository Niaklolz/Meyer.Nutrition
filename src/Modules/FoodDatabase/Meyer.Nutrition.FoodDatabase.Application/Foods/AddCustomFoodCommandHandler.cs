namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public sealed class AddCustomFoodCommandHandler(IFoodRepository foods)
    : ICommandHandler<AddCustomFoodCommand, Guid>
{
    public async Task<Guid> Handle(AddCustomFoodCommand request, CancellationToken cancellationToken)
    {
        if (await foods.ExistsWithNameAsync(request.Name, cancellationToken))
            throw new InvalidOperationException($"A food named '{request.Name}' already exists.");

        var nutrition = NutritionalValues.Per100Grams(
            request.Calories,
            request.ProteinsG,
            request.CarbsG,
            request.FatsG,
            request.FiberG);

        var serving = Serving.Grams(request.ServingGrams);
        var food = Food.CreateCustom(request.Name, nutrition, serving);
        await foods.AddAsync(food, cancellationToken);
        return food.Id.Value;
    }
}
