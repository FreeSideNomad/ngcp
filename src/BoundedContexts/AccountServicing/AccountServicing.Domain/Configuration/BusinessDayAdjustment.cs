namespace AccountServicing.Domain.Configuration;

/// <summary>
/// Defines how to adjust dates that fall on non-business days.
/// </summary>
public enum BusinessDayAdjustment
{
    /// <summary>
    /// No adjustment - use the date as-is.
    /// </summary>
    NoAdjustment,

    /// <summary>
    /// Move to the next working day.
    /// </summary>
    NextWorkingDay,

    /// <summary>
    /// Move to the previous working day.
    /// </summary>
    PreviousWorkingDay,

    /// <summary>
    /// Move to the closest working day.
    /// </summary>
    ClosestWorkingDay,

    /// <summary>
    /// Move to the next working day if it's in the same month, otherwise move to the previous working day.
    /// Also known as "Modified Following" in financial conventions.
    /// </summary>
    ModifiedFollowing
}
