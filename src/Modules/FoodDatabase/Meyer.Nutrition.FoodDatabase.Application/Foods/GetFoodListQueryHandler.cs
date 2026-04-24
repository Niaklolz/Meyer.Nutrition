namespace Meyer.Nutrition.FoodDatabase.Application.Foods;

public sealed class GetFoodListQueryHandler(IFoodRepository foods)
    : IQueryHandler<GetFoodListQuery, IReadOnlyList<FoodListItemDto>>
{
    public async Task<IReadOnlyList<FoodListItemDto>> Handle(
        GetFoodListQuery request,
        CancellationToken cancellationToken)
    {
        var list = await foods.ListOrderedByNameAsync(cancellationToken);
        return list.Select(f => new FoodListItemDto(
            f.Id.Value,
            f.Name,
            f.Source,
            f.NutritionPerServing.Calories,
            f.NutritionPerServing.ProteinsG,
            f.NutritionPerServing.CarbsG,
            f.NutritionPerServing.FatsG,
            f.NutritionPerServing.FiberG,
            f.ReferenceServing.Portion.Value)).ToList();
    }
}
