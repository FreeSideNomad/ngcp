namespace NGCP.SharedKernel.Primitives;

/// <summary>
/// Represents a percentage value. Stored as decimal (e.g., 5.5 for 5.5%).
/// </summary>
public readonly record struct Percentage : IComparable<Percentage>
{
    /// <summary>
    /// The percentage value (e.g., 5.5 means 5.5%).
    /// </summary>
    public decimal Value { get; }

    public Percentage(decimal value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a percentage from a decimal fraction (e.g., 0.055 becomes 5.5%).
    /// </summary>
    public static Percentage FromFraction(decimal fraction) => new(fraction * 100m);

    /// <summary>
    /// Returns the percentage as a decimal fraction (e.g., 5.5% becomes 0.055).
    /// </summary>
    public decimal ToFraction() => Value / 100m;

    public static Percentage Zero => new(0m);

    public static Percentage operator +(Percentage left, Percentage right) =>
        new(left.Value + right.Value);

    public static Percentage operator -(Percentage left, Percentage right) =>
        new(left.Value - right.Value);

    public static Percentage operator *(Percentage percentage, decimal multiplier) =>
        new(percentage.Value * multiplier);

    public static Percentage operator /(Percentage percentage, decimal divisor) =>
        new(percentage.Value / divisor);

    /// <summary>
    /// Applies this percentage to an amount.
    /// </summary>
    public decimal ApplyTo(decimal amount) => amount * ToFraction();

    public int CompareTo(Percentage other) => Value.CompareTo(other.Value);

    public static bool operator <(Percentage left, Percentage right) => left.Value < right.Value;
    public static bool operator >(Percentage left, Percentage right) => left.Value > right.Value;
    public static bool operator <=(Percentage left, Percentage right) => left.Value <= right.Value;
    public static bool operator >=(Percentage left, Percentage right) => left.Value >= right.Value;

    public override string ToString() => $"{Value}%";
}
