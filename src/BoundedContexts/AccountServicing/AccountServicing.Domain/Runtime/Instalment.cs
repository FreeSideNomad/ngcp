namespace AccountServicing.Domain.Runtime;

/// <summary>
/// An instalment payment on an account.
/// </summary>
public sealed class Instalment
{
    public decimal Amount { get; set; }
    public bool IsFixed { get; set; }

    public Instalment(decimal amount, bool isFixed)
    {
        Amount = amount;
        IsFixed = isFixed;
    }
}
