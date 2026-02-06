namespace AccountServicing.Domain.Runtime;

/// <summary>
/// Interface for business calendars used in date calculations.
/// </summary>
public interface ICalendar
{
    /// <summary>
    /// Determines if the given date is a business day.
    /// </summary>
    /// <param name="value">The date to check.</param>
    /// <returns>True if the date is a business day; false otherwise.</returns>
    bool IsBusinessDay(DateOnly value);

    /// <summary>
    /// Gets the next business day from the given date.
    /// If the date is already a business day, returns the same date.
    /// </summary>
    /// <param name="value">The starting date.</param>
    /// <returns>The next business day.</returns>
    DateOnly GetNextBusinessDay(DateOnly value);

    /// <summary>
    /// Gets the previous business day from the given date.
    /// If the date is already a business day, returns the same date.
    /// </summary>
    /// <param name="value">The starting date.</param>
    /// <returns>The previous business day.</returns>
    DateOnly GetPreviousBusinessDay(DateOnly value);

    /// <summary>
    /// Gets the calculated business day based on the adjustment type.
    /// </summary>
    /// <param name="value">The date to adjust.</param>
    /// <param name="adjustment">The type of adjustment to apply.</param>
    /// <returns>The adjusted business day.</returns>
    DateOnly GetCalculatedBusinessDay(DateOnly value, BusinessDayCalculation adjustment);
}
