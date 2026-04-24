namespace Meyer.Nutrition.FoodDatabase.Domain.Foods;

public readonly record struct FoodId(Guid Value)
{
    public static FoodId New() => new(Guid.NewGuid());
    public static FoodId From(Guid value) => new(value);
}
