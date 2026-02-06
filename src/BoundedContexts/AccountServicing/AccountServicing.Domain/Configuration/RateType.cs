using System.Globalization;

namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines a rate table with tiered rates by date.
/// </summary>
public sealed class RateType
{
    public string Name { get; }
    public string Label { get; }
    public Dictionary<string, List<RateTier>> RateTiers { get; } = new();

    public RateType(string name, string label)
    {
        Name = name;
        Label = label;
    }

    private static string GetKey(DateOnly valueDate) => valueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public void AddTier(DateOnly valueDate, decimal toAmount, decimal rate)
    {
        var key = GetKey(valueDate);
        if (!RateTiers.TryGetValue(key, out var tiers))
        {
            tiers = [];
            RateTiers[key] = tiers;
        }

        var rateTier = new RateTier(GetMaxToAmount(valueDate), toAmount, rate);
        tiers.Add(rateTier);
    }

    public decimal GetMaxToAmount(DateOnly valueDate)
    {
        var key = GetKey(valueDate);
        if (!RateTiers.TryGetValue(key, out var tiers) || tiers.Count == 0)
        {
            return 0m;
        }

        return tiers.Max(tier => tier.ToAmount);
    }

    private List<RateTier> GetTiers(DateOnly valueDate)
    {
        var key = GetKey(valueDate);
        var dates = RateTiers.Keys.Where(d => string.CompareOrdinal(d, key) <= 0).ToList();

        if (dates.Count == 0)
        {
            throw new InvalidOperationException(
                $"No rate tiers found for date {valueDate} in rate table {Name}");
        }

        var indexDate = dates.Max()!;
        return RateTiers[indexDate];
    }

    public decimal GetRate(DateOnly valueDate, decimal amount)
    {
        var tiers = GetTiers(valueDate);
        var applicableTier = tiers.FirstOrDefault(rt => rt.FromAmount <= amount && amount <= rt.ToAmount);

        if (applicableTier == null)
        {
            if (amount < 0m)
            {
                return 0m;
            }

            throw new InvalidOperationException(
                $"No rate tiers found for amount {amount} on date {valueDate} in rate table {Name}");
        }

        return applicableTier.Rate;
    }

    public decimal GetDailyFee(decimal users, DateOnly valueDate)
    {
        var daysInMonth = DateTime.DaysInMonth(valueDate.Year, valueDate.Month);
        var monthlyFee = GetFee(valueDate, 0m, users);
        return monthlyFee / daysInMonth;
    }

    public decimal GetFee(DateOnly valueDate, decimal fromAmount, decimal toAmount)
    {
        var processed = fromAmount;
        var fee = 0m;
        var exitLoop = false;

        foreach (var rateTier in GetTiers(valueDate))
        {
            if (rateTier.FromAmount <= processed && processed < rateTier.ToAmount)
            {
                var partProcessed = rateTier.ToAmount - processed;

                if (toAmount < rateTier.ToAmount)
                {
                    partProcessed = toAmount - processed;
                    exitLoop = true;
                }

                fee += partProcessed * rateTier.Rate;
                processed += partProcessed;

                if (exitLoop)
                {
                    break;
                }
            }
        }

        return fee;
    }
}
