namespace Meyer.Nutrition.FoodDatabase.Domain.Foods;

public sealed record Serving
{
    public Quantity Portion { get; }

    public Serving(Quantity portion) => Portion = portion;

    public static Serving Grams(decimal grams) => new(Quantity.Grams(grams));
}
