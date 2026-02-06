using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;

namespace AccountServicing.Domain.Tests.Helpers;

/// <summary>
/// Helper class to create loan account types matching the reference implementation.
/// Based on: https://github.com/igormusic/transaction-accounts/blob/main/tests/test_config.py
/// </summary>
public static class LoanAccountHelper
{
    /// <summary>
    /// Creates a loan account type matching the reference implementation's create_loan_given_account.
    /// </summary>
    public static AccountType CreateLoanAccountType()
    {
        var loanGiven = new AccountType("Loan", "Loan");

        // Position types
        var conversionInterestPosition = loanGiven.AddPositionType("conversion_interest", "Conversion Interest");
        var earlyRedemptionFeePosition = loanGiven.AddPositionType("early_redemption_fee", "Early Redemption Fee");
        var interestAccruedPosition = loanGiven.AddPositionType("accrued", "Interest Accrued");
        var interestCapitalizedPosition = loanGiven.AddPositionType("interest_capitalized", "Interest Capitalized");
        var principalPosition = loanGiven.AddPositionType("principal", "Principal");

        // Date types
        loanGiven.AddDateType("accrual_start", "Accrual Start Date");
        loanGiven.AddDateType("end_date", "End Date");

        // Schedule types
        // Original: account.start_date
        var accrualSchedule = new ScheduleType(
            "accrual",
            "Accrual Schedule",
            ScheduleFrequency.Daily,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NoAdjustment,
            "1",
            "startDate");

        // Original: account.start_date, account.end_date
        var interestSchedule = new ScheduleType(
            "interest",
            "Interest Schedule",
            ScheduleFrequency.Monthly,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NoAdjustment,
            "1",
            "startDate",
            "end_date");

        // Original: account.start_date + relativedelta(months=+1), account.end_date
        var redemptionSchedule = new ScheduleType(
            "redemption",
            "Redemption Schedule",
            ScheduleFrequency.Monthly,
            ScheduleEndType.NoEnd,
            BusinessDayAdjustment.NoAdjustment,
            "1",
            "startDate.AddMonths(1)",
            "end_date");

        // Original: account.start_date, account.start_date
        var advanceSchedule = new ScheduleType(
            "advance",
            "Advance Schedule",
            ScheduleFrequency.Daily,
            ScheduleEndType.EndDate,
            BusinessDayAdjustment.NoAdjustment,
            "1",
            "startDate",
            "startDate");

        loanGiven.AddScheduleType(accrualSchedule);
        loanGiven.AddScheduleType(interestSchedule);
        loanGiven.AddScheduleType(redemptionSchedule);
        loanGiven.AddScheduleType(advanceSchedule);

        // Transaction types
        var interestAccrued = loanGiven.AddTransactionType("interestAccrued", "Interest Accrued", maximumPrecision: true)
            .AddPositionRule(TransactionOperation.Credit, interestAccruedPosition);

        var interestCapitalized = loanGiven.AddTransactionType("interestCapitalized", "Interest Capitalized")
            .AddPositionRule(TransactionOperation.Credit, interestCapitalizedPosition)
            .AddPositionRule(TransactionOperation.Debit, interestAccruedPosition)
            .AddPositionRule(TransactionOperation.Credit, principalPosition);

        var earlyRedemptionFee = loanGiven.AddTransactionType("earlyRedemptionFee", "Early Redemption Fee")
            .AddPositionRule(TransactionOperation.Credit, earlyRedemptionFeePosition);

        var conversionInterest = loanGiven.AddTransactionType("conversionInterest", "Conversion Interest")
            .AddPositionRule(TransactionOperation.Credit, conversionInterestPosition);

        var redemption = loanGiven.AddTransactionType("redemption", "Redemption")
            .AddPositionRule(TransactionOperation.Debit, principalPosition);

        var advanceTransaction = loanGiven.AddTransactionType("advance", "Advance")
            .AddPositionRule(TransactionOperation.Credit, principalPosition);

        var additionalAdvanceTransaction = loanGiven.AddTransactionType("additionalAdvance", "Additional Advance")
            .AddPositionRule(TransactionOperation.Credit, principalPosition);

        var interestPaymentTransaction = loanGiven.AddTransactionType("interestPayment", "Interest Payment")
            .AddPositionRule(TransactionOperation.Debit, interestAccruedPosition);

        // Scheduled transactions
        // Original: account.principal * accountType.interest.get_rate(value_date, account.principal) / Decimal(365)
        loanGiven.AddScheduledTransaction(accrualSchedule, ScheduledTransactionTiming.EndOfDay,
            interestAccrued,
            "principal * interest.GetRate(valueDate, principal) / 365");

        // Original: account.accrued
        loanGiven.AddScheduledTransaction(interestSchedule, ScheduledTransactionTiming.EndOfDay,
            interestCapitalized,
            "accrued");

        // Original: account.advance
        loanGiven.AddScheduledTransaction(advanceSchedule, ScheduledTransactionTiming.StartOfDay,
            advanceTransaction,
            "advance");

        // Instalment type
        loanGiven.AddInstalmentType(
            name: "payments",
            label: "Payments",
            timing: ScheduledTransactionTiming.StartOfDay,
            transactionType: redemption.Name,
            propertyName: "payment",
            solveForZeroPosition: "principal",
            solveForDate: "end_date",
            scheduleName: redemptionSchedule.Name);

        // Property types
        loanGiven.AddPropertyType("advance", "Advance Amount", DataType.Number, required: true);
        loanGiven.AddPropertyType("payment", "Payment Amount", DataType.Number, required: true);

        // Rate table
        var interestRate = loanGiven.AddRateType("interest", "Interest Rate");
        interestRate.AddTier(new DateOnly(2000, 1, 1), 2000000m, 0.0304m);
        interestRate.AddTier(new DateOnly(2000, 1, 1), 10000000m, 0.025m);
        interestRate.AddTier(new DateOnly(2000, 1, 1), 1000000000m, 0.02m);

        return loanGiven;
    }

    /// <summary>
    /// Creates a loan account with the given parameters.
    /// Matches reference implementation's create_loan_account.
    /// </summary>
    public static (Account Account, DateOnly EndDate) CreateLoanAccount(
        AccountType accountType,
        DateOnly startDate,
        decimal advanceAmount)
    {
        var endDate = startDate.AddYears(25);

        var account = new Account(startDate, accountType.Name);

        // Initialize positions
        account.Positions["conversion_interest"] = new Position();
        account.Positions["early_redemption_fee"] = new Position();
        account.Positions["accrued"] = new Position();
        account.Positions["interest_capitalized"] = new Position();
        account.Positions["principal"] = new Position();

        // Set dates
        account.Dates["accrual_start"] = startDate;
        account.Dates["end_date"] = endDate;

        // Set properties
        account.Properties["advance"] = advanceAmount;
        account.Properties["payment"] = 0m;

        // Set up schedules
        var interestStart = new DateOnly(startDate.Year, startDate.Month, 1).AddMonths(1).AddDays(-1);
        if (interestStart < startDate)
        {
            interestStart = interestStart.AddMonths(1);
        }

        // Accrual schedule (daily)
        account.Schedules["accrual"] = new Schedule(
            startDate,
            ScheduleEndType.NoEnd,
            ScheduleFrequency.Daily,
            1);

        // Interest schedule (monthly) - for capitalization
        var interestSchedule = new Schedule(
            interestStart,
            ScheduleEndType.EndDate,
            ScheduleFrequency.Monthly,
            1,
            endDate: endDate);
        interestSchedule.IncludeDates.Add(endDate);
        account.Schedules["interest"] = interestSchedule;

        // Redemption schedule (monthly) - for instalments
        var redemptionSchedule = new Schedule(
            interestStart,
            ScheduleEndType.EndDate,
            ScheduleFrequency.Monthly,
            1,
            endDate: endDate);
        redemptionSchedule.IncludeDates.Add(endDate);
        account.Schedules["redemption"] = redemptionSchedule;

        // Advance schedule (single day)
        account.Schedules["advance"] = new Schedule(
            startDate,
            ScheduleEndType.EndDate,
            ScheduleFrequency.Daily,
            1,
            endDate: startDate);

        // Initialize instalments from redemption schedule
        var instalmentDates = redemptionSchedule.GetAllDates(endDate);
        foreach (var instalmentDate in instalmentDates)
        {
            var key = instalmentDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            account.Instalments[key] = new Instalment(0m, false);
        }

        // Initialize scheduled transactions from account type
        account.InitializeScheduledTransactions(accountType);

        return (account, endDate);
    }
}
