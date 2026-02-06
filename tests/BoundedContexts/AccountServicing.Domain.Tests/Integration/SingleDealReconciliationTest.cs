using System.Globalization;
using System.Text;
using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using AccountServicing.Domain.Tests.Helpers;

namespace AccountServicing.Domain.Tests.Integration;

/// <summary>
/// Debug test for a single deal to identify missing position rules.
/// </summary>
public class SingleDealReconciliationTest
{
    [Fact]
    public void Debug_Deal_800010513961737_PositionCalculation()
    {
        var output = new StringBuilder();

        // Arrange
        var accountTypes = AccountLoader.LoadAllAccountTypes();
        var accountsDir = AccountLoader.GetAccountsDirectory();
        var accountFilePath = Path.Combine(accountsDir, "funding-taken(syndicated)_800010513961737.yaml");
        var transactionsFilePath = AccountLoader.GetTransactionsFilePath(accountFilePath);

        var accountData = AccountLoader.LoadFromFile(accountFilePath);
        var accountType = accountTypes[accountData.AccountTypeName];

        // Track original positions
        var originalPositions = accountData.Positions.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.Amount);

        // Create account with zero positions
        var account = new Account(accountData.StartDate, accountData.AccountTypeName);
        foreach (var positionName in accountData.Positions.Keys)
        {
            account.Positions[positionName] = new Position { Amount = 0m };
        }

        // Load transactions
        var transactionDataList = AccountLoader.LoadTransactionsFromFile(transactionsFilePath);

        // Track transaction types and their counts
        var transactionTypeCounts = new Dictionary<string, (int count, decimal total)>();
        var missingTransactionTypes = new HashSet<string>();

        // Apply transactions and track what happens
        foreach (var txData in transactionDataList.OrderBy(t => t.ValueDate).ThenBy(t => t.ActionDate))
        {
            // Count transaction types
            if (!transactionTypeCounts.ContainsKey(txData.TransactionType))
                transactionTypeCounts[txData.TransactionType] = (0, 0m);
            var current = transactionTypeCounts[txData.TransactionType];
            transactionTypeCounts[txData.TransactionType] = (current.count + 1, current.total + txData.Amount);

            // Find transaction type in account type
            var transactionType = accountType.TransactionTypes
                .FirstOrDefault(t => t.Name.Equals(txData.TransactionType, StringComparison.OrdinalIgnoreCase));

            if (transactionType == null)
            {
                missingTransactionTypes.Add(txData.TransactionType);
                continue;
            }

            // Apply transaction
            var transaction = new Transaction(
                txData.ActionDate,
                txData.ValueDate,
                txData.TransactionType,
                txData.Amount,
                txData.SystemGenerated);

            account.AddTransaction(transaction, transactionType);
        }

        // Output results
        output.AppendLine("=== Transaction Type Summary ===");
        foreach (var kvp in transactionTypeCounts.OrderBy(k => k.Key))
        {
            var status = missingTransactionTypes.Contains(kvp.Key) ? "MISSING" : "OK";
            output.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "  {0}: {1} transactions, total={2:F2} [{3}]",
                kvp.Key, kvp.Value.count, kvp.Value.total, status));
        }

        output.AppendLine();
        output.AppendLine("=== Missing Transaction Types ===");
        if (missingTransactionTypes.Count == 0)
        {
            output.AppendLine("  None");
        }
        else
        {
            foreach (var tt in missingTransactionTypes.OrderBy(t => t))
            {
                output.AppendLine("  " + tt);
            }
        }

        output.AppendLine();
        output.AppendLine("=== Account Type Transaction Types & Position Rules ===");
        foreach (var tt in accountType.TransactionTypes.OrderBy(t => t.Name))
        {
            output.AppendLine("  " + tt.Name + ":");
            foreach (var rule in tt.PositionRules)
            {
                output.AppendLine("    " + rule.Operation + " " + rule.PositionTypeName);
            }
        }

        output.AppendLine();
        output.AppendLine("=== Position Comparison ===");
        output.AppendLine("Position                       Original      Calculated            Diff");
        output.AppendLine(new string('-', 75));

        var mismatches = new List<string>();
        foreach (var (positionName, originalAmount) in originalPositions.OrderBy(k => k.Key))
        {
            var calculatedAmount = account.Positions.TryGetValue(positionName, out var pos)
                ? pos.Amount
                : 0m;

            var diff = calculatedAmount - originalAmount;
            output.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "{0,-25} {1,15:F4} {2,15:F4} {3,15:F4}",
                positionName, originalAmount, calculatedAmount, diff));

            if (Math.Abs(diff) > 0.01m)
            {
                mismatches.Add(string.Format(CultureInfo.InvariantCulture,
                    "{0}: expected {1}, got {2}, diff={3}",
                    positionName, originalAmount, calculatedAmount, diff));
            }
        }

        output.AppendLine();
        output.AppendLine("=== Mismatches ===");
        if (mismatches.Count == 0)
        {
            output.AppendLine("  None - all positions match!");
        }
        else
        {
            foreach (var m in mismatches)
            {
                output.AppendLine("  " + m);
            }
        }

        // Always output debug info via Assert.Fail if there are issues
        if (missingTransactionTypes.Count > 0 || mismatches.Count > 0)
        {
            Assert.Fail(output.ToString());
        }
    }
}
