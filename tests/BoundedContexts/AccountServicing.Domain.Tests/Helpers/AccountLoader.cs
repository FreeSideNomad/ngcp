using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace AccountServicing.Domain.Tests.Helpers;

/// <summary>
/// Loads Account data from YAML files extracted from CreditPlus.
/// </summary>
public static class AccountLoader
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    /// <summary>
    /// Gets the path to the Accounts directory.
    /// </summary>
    public static string GetAccountsDirectory()
    {
        return Path.Combine(AppContext.BaseDirectory, "Helpers", "Accounts");
    }

    /// <summary>
    /// Gets all available account YAML files (excluding transaction files).
    /// </summary>
    public static IEnumerable<string> GetAvailableAccountFiles()
    {
        var directory = GetAccountsDirectory();
        if (!Directory.Exists(directory))
            return [];

        return Directory.GetFiles(directory, "*.yaml")
            .Where(f => !f.EndsWith("_transactions.yaml", StringComparison.OrdinalIgnoreCase))
            .Select(Path.GetFileName)
            .Where(f => f != null)
            .Cast<string>();
    }

    /// <summary>
    /// Loads an account from a YAML file.
    /// </summary>
    public static AccountData LoadFromFile(string filePath)
    {
        var yaml = File.ReadAllText(filePath);
        return LoadFromYaml(yaml);
    }

    /// <summary>
    /// Loads an account from a YAML string.
    /// </summary>
    public static AccountData LoadFromYaml(string yaml)
    {
        var wrapper = Deserializer.Deserialize<AccountWrapper>(yaml);
        return wrapper.Account;
    }

    /// <summary>
    /// Loads transactions from a YAML file.
    /// </summary>
    public static List<TransactionData> LoadTransactionsFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            return [];

        var yaml = File.ReadAllText(filePath);
        return LoadTransactionsFromYaml(yaml);
    }

    /// <summary>
    /// Loads transactions from a YAML string.
    /// </summary>
    public static List<TransactionData> LoadTransactionsFromYaml(string yaml)
    {
        var wrapper = Deserializer.Deserialize<TransactionsWrapper>(yaml);
        return wrapper.Transactions ?? [];
    }

    /// <summary>
    /// Gets the transactions file path for an account file.
    /// </summary>
    public static string GetTransactionsFilePath(string accountFilePath)
    {
        return accountFilePath.Replace(".yaml", "_transactions.yaml");
    }

    /// <summary>
    /// Loads all account types from the AccountTypes directory, indexed by name.
    /// </summary>
    public static Dictionary<string, AccountType> LoadAllAccountTypes()
    {
        var accountTypes = new Dictionary<string, AccountType>(StringComparer.OrdinalIgnoreCase);

        foreach (var fileName in AccountTypeLoader.GetAvailableFiles())
        {
            var accountType = AccountTypeLoader.Load(fileName);
            accountTypes[accountType.Name] = accountType;
        }

        return accountTypes;
    }

    /// <summary>
    /// Creates an Account runtime object from AccountData.
    /// </summary>
    public static Account CreateAccount(AccountData data, AccountType accountType, ICalendar? calendar = null)
    {
        var account = new Account(data.StartDate, data.AccountTypeName);

        // Initialize positions
        foreach (var (name, positionData) in data.Positions)
        {
            account.Positions[name] = new Position { Amount = positionData.Amount };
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

        // Initialize schedules
        foreach (var (name, scheduleData) in data.Schedules)
        {
            var schedule = new Schedule(
                scheduleData.StartDate,
                Enum.Parse<ScheduleEndType>(scheduleData.EndType, ignoreCase: true),
                Enum.Parse<ScheduleFrequency>(scheduleData.Frequency, ignoreCase: true),
                scheduleData.Interval,
                Enum.Parse<BusinessDayAdjustment>(scheduleData.Adjustment, ignoreCase: true),
                scheduleData.EndDate,
                scheduleData.NumberOfRepeats ?? 0,
                scheduleData.DayOfMonth);

            // Set calendar for business day adjustments
            if (calendar != null)
                schedule.Calendar = calendar;

            account.Schedules[name] = schedule;
        }

        // Initialize scheduled transactions (list format to support multiple rules with same name)
        foreach (var stData in data.ScheduledTransactions)
        {
            account.ScheduledTransactions.Add(new AccountScheduledTransaction
            {
                Name = stData.Name,
                ScheduleName = stData.ScheduleName,
                Timing = Enum.Parse<ScheduledTransactionTiming>(stData.Timing, ignoreCase: true),
                GeneratedTransactionType = stData.GeneratedTransactionType,
                AmountExpression = stData.AmountExpression,
                Enabled = stData.Enabled,
                StartDate = stData.StartDate,
                EndDate = stData.EndDate,
                ConditionExpression = stData.ConditionExpression
            });
        }

        // Initialize instalments
        foreach (var (dateStr, instalmentData) in data.Instalments)
        {
            account.Instalments[dateStr] = new Instalment(instalmentData.Amount, instalmentData.IsFixed);
        }

        return account;
    }

    /// <summary>
    /// Creates Transaction objects from TransactionData list.
    /// </summary>
    public static List<Transaction> CreateTransactions(List<TransactionData> data)
    {
        return data.Select(t => new Transaction(
            t.ActionDate,
            t.ValueDate,
            t.TransactionType,
            t.Amount,
            t.SystemGenerated)).ToList();
    }

    /// <summary>
    /// Wrapper class for YAML root element.
    /// </summary>
    private sealed class AccountWrapper
    {
        public AccountData Account { get; set; } = new();
    }

    /// <summary>
    /// Wrapper class for transactions YAML root element.
    /// </summary>
    private sealed class TransactionsWrapper
    {
        public List<TransactionData>? Transactions { get; set; }
    }
}

/// <summary>
/// Data transfer object for account YAML.
/// </summary>
public sealed class AccountData
{
    public string AccountTypeName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public Dictionary<string, PositionData> Positions { get; set; } = new();
    public Dictionary<string, DateOnly> Dates { get; set; } = new();
    public Dictionary<string, decimal> Properties { get; set; } = new();
    public Dictionary<string, Dictionary<DateOnly, decimal>> ValueDatedProperties { get; set; } = new();
    public Dictionary<string, ScheduleData> Schedules { get; set; } = new();
    public List<ScheduledTransactionData> ScheduledTransactions { get; set; } = [];
    public Dictionary<string, InstalmentData> Instalments { get; set; } = new();
    public List<string> CalendarNames { get; set; } = [];
}

/// <summary>
/// Data transfer object for position YAML.
/// </summary>
public sealed class PositionData
{
    public decimal Amount { get; set; }
}

/// <summary>
/// Data transfer object for schedule YAML.
/// </summary>
public sealed class ScheduleData
{
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Frequency { get; set; } = "Daily";
    public int Interval { get; set; } = 1;
    public string Adjustment { get; set; } = "NoAdjustment";
    public string EndType { get; set; } = "NoEnd";
    public int? NumberOfRepeats { get; set; }
    public int? DayOfMonth { get; set; }
    public string? Description { get; set; }
    public List<DateOnly>? IncludeDates { get; set; }
    public List<DateOnly>? ExcludeDates { get; set; }
}

/// <summary>
/// Data transfer object for scheduled transaction YAML.
/// </summary>
public sealed class ScheduledTransactionData
{
    public string Name { get; set; } = string.Empty;
    public string ScheduleName { get; set; } = string.Empty;
    public string Timing { get; set; } = "EndOfDay";
    public string GeneratedTransactionType { get; set; } = string.Empty;
    public string AmountExpression { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public string? ParmDesc { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? ConditionExpression { get; set; }
}

/// <summary>
/// Data transfer object for instalment YAML.
/// </summary>
public sealed class InstalmentData
{
    public decimal Amount { get; set; }
    public bool IsFixed { get; set; }
}

/// <summary>
/// Data transfer object for transaction YAML.
/// </summary>
public sealed class TransactionData
{
    public string TransactionType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly ActionDate { get; set; }
    public DateOnly ValueDate { get; set; }
    public bool SystemGenerated { get; set; }
}
