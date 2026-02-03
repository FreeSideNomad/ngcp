namespace AccountServicing.Application.Commands;

/// <summary>
/// Command to create a new account.
/// </summary>
public record CreateAccountCommand
{
    public required string AccountTypeCode { get; init; }
    public required string CustomerId { get; init; }
    public DateOnly? StartDate { get; init; }
    public Dictionary<string, object> Properties { get; init; } = [];
}
