using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using AccountServicing.Domain.Tests.Helpers;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Integration;

/// <summary>
/// Reconciliation tests that verify CreditPlus extracted accounts.
/// For each account:
/// 1. Load account from YAML
/// 2. Reset positions to zero
/// 3. Apply all transactions from transactions YAML
/// 4. Compare calculated positions to original positions in account YAML
/// </summary>
public class CreditPlusReconciliationTests
{
    private readonly Dictionary<string, AccountType> _accountTypes;

    public CreditPlusReconciliationTests()
    {
        _accountTypes = AccountLoader.LoadAllAccountTypes();
    }

    /// <summary>
    /// Gets test data for all available account files.
    /// </summary>
    public static IEnumerable<object[]> GetAccountFiles()
    {
        foreach (var fileName in AccountLoader.GetAvailableAccountFiles())
        {
            yield return new object[] { fileName };
        }
    }

    [Theory]
    [MemberData(nameof(GetAccountFiles))]
    public void ReconcileAccount_PositionsMatchAfterApplyingTransactions(string accountFileName)
    {
        // Arrange
        var accountsDir = AccountLoader.GetAccountsDirectory();
        var accountFilePath = Path.Combine(accountsDir, accountFileName);
        var transactionsFilePath = AccountLoader.GetTransactionsFilePath(accountFilePath);

        // Load account data from YAML
        var accountData = AccountLoader.LoadFromFile(accountFilePath);

        // Find the account type - skip if not found
        if (!_accountTypes.TryGetValue(accountData.AccountTypeName, out var accountType))
        {
            // Skip this test if account type not found
            Assert.Fail($"Account type '{accountData.AccountTypeName}' not found for {accountFileName}");
            return;
        }

        // Store original positions for comparison
        var originalPositions = accountData.Positions.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.Amount);

        // Create account with positions reset to zero
        var account = CreateAccountWithZeroPositions(accountData, accountType);

        // Load and apply transactions
        var transactionDataList = AccountLoader.LoadTransactionsFromFile(transactionsFilePath);

        if (transactionDataList.Count == 0)
        {
            Assert.Fail($"No transactions found for {accountFileName}");
            return;
        }

        // Sort transactions by value date and apply
        foreach (var txData in transactionDataList.OrderBy(t => t.ValueDate).ThenBy(t => t.ActionDate))
        {
            var transactionType = accountType.TransactionTypes
                .FirstOrDefault(t => t.Name.Equals(txData.TransactionType, StringComparison.OrdinalIgnoreCase));

            if (transactionType == null)
                continue;

            var transaction = new Transaction(
                txData.ActionDate,
                txData.ValueDate,
                txData.TransactionType,
                txData.Amount,
                txData.SystemGenerated);

            account.AddTransaction(transaction, transactionType);
        }

        // Assert - Compare positions
        var mismatches = new List<string>();
        foreach (var (positionName, originalAmount) in originalPositions)
        {
            var calculatedAmount = account.Positions.TryGetValue(positionName, out var pos)
                ? pos.Amount
                : 0m;

            // Round to 2 decimal places for comparison (accounting precision)
            var originalRounded = Math.Round(originalAmount, 2);
            var calculatedRounded = Math.Round(calculatedAmount, 2);

            if (originalRounded != calculatedRounded)
            {
                mismatches.Add($"{positionName}: expected {originalRounded}, got {calculatedRounded}, diff={calculatedRounded - originalRounded}");
            }
        }

        mismatches.Should().BeEmpty(
            $"All positions should match after applying transactions.\n" +
            $"Account: {accountFileName}\n" +
            $"Mismatches: {string.Join("; ", mismatches)}");
    }

    [Fact]
    public void LoadAllAccountTypes_ReturnsExpectedTypes()
    {
        _accountTypes.Should().NotBeEmpty("Account types should be loaded from YAML files");
    }

    [Fact]
    public void GetAvailableAccountFiles_ReturnsExpectedFiles()
    {
        var files = AccountLoader.GetAvailableAccountFiles().ToList();
        files.Should().NotBeEmpty("Account files should be present in the Accounts directory");
    }

    /// <summary>
    /// Summary test that validates all accounts can be loaded and have matching account types.
    /// </summary>
    [Fact]
    public void AllAccounts_HaveMatchingAccountTypes()
    {
        var accountFiles = AccountLoader.GetAvailableAccountFiles().ToList();
        var accountsDir = AccountLoader.GetAccountsDirectory();
        var missingTypes = new List<string>();

        foreach (var accountFileName in accountFiles)
        {
            var accountFilePath = Path.Combine(accountsDir, accountFileName);
            var accountData = AccountLoader.LoadFromFile(accountFilePath);

            if (!_accountTypes.ContainsKey(accountData.AccountTypeName))
            {
                missingTypes.Add($"{accountFileName} -> {accountData.AccountTypeName}");
            }
        }

        missingTypes.Should().BeEmpty(
            $"All accounts should have matching account types.\n" +
            $"Missing: {string.Join(", ", missingTypes)}");
    }

    private static Account CreateAccountWithZeroPositions(AccountData data, AccountType accountType)
    {
        var account = new Account(data.StartDate, data.AccountTypeName);

        // Initialize all positions to zero
        foreach (var positionName in data.Positions.Keys)
        {
            account.Positions[positionName] = new Position { Amount = 0m };
        }

        // Also initialize any positions from account type that might not be in the data
        foreach (var positionType in accountType.PositionTypes)
        {
            if (!account.Positions.ContainsKey(positionType.Name))
            {
                account.Positions[positionType.Name] = new Position { Amount = 0m };
            }
        }

        // Initialize dates
        foreach (var (name, date) in data.Dates)
        {
            account.Dates[name] = date;
        }

        // Initialize properties
        foreach (var (name, value) in data.Properties)
        {
            account.Properties[name] = value;
        }

        // Initialize value-dated properties
        foreach (var (name, values) in data.ValueDatedProperties)
        {
            var propertyValue = new PropertyValue();
            foreach (var (date, value) in values)
            {
                propertyValue[date] = value;
            }
            account.ValueDatedProperties[name] = propertyValue;
        }

        return account;
    }
}
