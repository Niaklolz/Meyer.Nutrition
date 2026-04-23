namespace Meyer.Nutrition.SharedKernel.ValueObjects;

public sealed record Quantity
{
    public decimal Value { get; }
    public string Unit { get; }

    private Quantity(decimal value, string unit)
    {
        if (value < 0)
            throw new ArgumentException("Quantity cannot be negative.", nameof(value));
        if (string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Unit cannot be empty.", nameof(unit));

        Value = value;
        Unit = unit;
    }

    public static Quantity Of(decimal value, string unit) => new(value, unit);
    public static Quantity Grams(decimal value) => new(value, "g");
    public static Quantity Milliliters(decimal value) => new(value, "ml");
}
