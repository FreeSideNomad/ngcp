namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a rate tier with amount range.
/// </summary>
public sealed record RateTier
{
    public decimal FromAmount { get; init; }
    public decimal ToAmount { get; init; }
    public decimal Rate { get; init; }

    public RateTier(decimal fromAmount, decimal toAmount, decimal rate)
    {
        FromAmount = fromAmount;
        ToAmount = toAmount;
        Rate = rate;
    }
}
