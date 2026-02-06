using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

/// <summary>
/// Tests for Schedule integration with Calendar for business day adjustments.
/// </summary>
public class ScheduleCalendarTests
{
    [Fact]
    public void Schedule_WithoutCalendar_ReturnsUnadjustedDates()
    {
        // Monthly schedule on 1st, without calendar set
        var schedule = new Schedule(
            startDate: new DateOnly(2024, 1, 1),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NextWorkingDay,
            endDate: new DateOnly(2024, 3, 1));

        // Calendar is null, so dates should be unadjusted
        var dates = schedule.GetAllDates(new DateOnly(2024, 12, 31)).ToList();

        dates.Should().Contain(new DateOnly(2024, 1, 1)); // Monday - OK
        dates.Should().Contain(new DateOnly(2024, 2, 1)); // Thursday - OK
        dates.Should().Contain(new DateOnly(2024, 3, 1)); // Friday - OK
    }

    [Fact]
    public void Schedule_WithNoAdjustment_ReturnsUnadjustedDates()
    {
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("New Year", new DateOnly(2025, 1, 1));

        var schedule = new Schedule(
            startDate: new DateOnly(2025, 1, 1),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NoAdjustment,
            endDate: new DateOnly(2025, 2, 1))
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // Even with calendar, NoAdjustment means no change
        dates.Should().Contain(new DateOnly(2025, 1, 1)); // Holiday but not adjusted
    }

    [Fact]
    public void Schedule_WithNextWorkingDay_AdjustsWeekendToMonday()
    {
        var calendar = new Calendar("TEST", isDefault: false);

        // March 1, 2025 is Saturday
        // EndDate must accommodate the adjusted date (Monday March 3)
        var schedule = new Schedule(
            startDate: new DateOnly(2025, 3, 1),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NextWorkingDay,
            endDate: new DateOnly(2025, 3, 5)) // Extended to include adjusted date
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // Saturday March 1 should adjust to Monday March 3
        dates.Should().Contain(new DateOnly(2025, 3, 3));
        dates.Should().NotContain(new DateOnly(2025, 3, 1));
    }

    [Fact]
    public void Schedule_WithPreviousWorkingDay_AdjustsWeekendToFriday()
    {
        var calendar = new Calendar("TEST", isDefault: false);

        // March 1, 2025 is Saturday
        var schedule = new Schedule(
            startDate: new DateOnly(2025, 3, 1),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.PreviousWorkingDay,
            endDate: new DateOnly(2025, 3, 1))
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // Saturday March 1 should adjust to Friday Feb 28
        dates.Should().Contain(new DateOnly(2025, 2, 28));
        dates.Should().NotContain(new DateOnly(2025, 3, 1));
    }

    [Fact]
    public void Schedule_WithClosestWorkingDay_PicksClosest()
    {
        var calendar = new Calendar("TEST", isDefault: false);

        // Saturday is 1 day from Friday (previous), 2 days from Monday (next)
        // Should pick Friday
        var schedule = new Schedule(
            startDate: new DateOnly(2025, 3, 1), // Saturday
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.ClosestWorkingDay,
            endDate: new DateOnly(2025, 3, 1))
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // Saturday March 1 should adjust to Friday Feb 28 (closer)
        dates.Should().Contain(new DateOnly(2025, 2, 28));
    }

    [Fact]
    public void Schedule_WithModifiedFollowing_MidMonthWeekend_MovesToNextMonday()
    {
        var calendar = new Calendar("TEST", isDefault: false);

        // January 11, 2025 is Saturday (mid-month)
        // Next business day is January 13 (Monday), still in January
        var schedule = new Schedule(
            startDate: new DateOnly(2025, 1, 11),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.ModifiedFollowing,
            endDate: new DateOnly(2025, 1, 15)) // Extended to include adjusted date
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // Saturday should adjust to Monday (same month)
        dates.Should().Contain(new DateOnly(2025, 1, 13));
    }

    [Fact]
    public void Schedule_WithModifiedFollowing_EndOfMonthWeekend_MovesToPreviousFriday()
    {
        var calendar = new Calendar("TEST", isDefault: false);

        // January 31, 2026 is Saturday
        // Next business day is February 2 (Monday), different month
        // So use previous business day: January 30 (Friday)
        var schedule = new Schedule(
            startDate: new DateOnly(2026, 1, 31),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.ModifiedFollowing,
            endDate: new DateOnly(2026, 1, 31))
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2026, 12, 31)).ToList();

        // Saturday should adjust to Friday (previous, since next is different month)
        dates.Should().Contain(new DateOnly(2026, 1, 30));
    }

    [Fact]
    public void Schedule_MonthlyOnFirst_WithNewYearHoliday_ModifiedFollowing_MovesToSecond()
    {
        // This is the actual CreditPlus scenario:
        // Schedule fires on 1st of each month with ModifiedFollowing
        // January 1, 2025 is New Year's Day (holiday) - it's a Wednesday
        // Next business day is January 2 (still in January) -> use it
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("New Year", new DateOnly(2025, 1, 1));

        var schedule = new Schedule(
            startDate: new DateOnly(2024, 10, 1), // Start in October 2024
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 3, // Quarterly
            adjustment: BusinessDayAdjustment.ModifiedFollowing,
            endDate: new DateOnly(2025, 1, 2))
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // October 1, 2024 is Tuesday - OK
        dates.Should().Contain(new DateOnly(2024, 10, 1));

        // January 1, 2025 is holiday, should move to January 2
        dates.Should().Contain(new DateOnly(2025, 1, 2));
        dates.Should().NotContain(new DateOnly(2025, 1, 1));
    }

    [Fact]
    public void Schedule_WithCompositeCalendar_RespectsAllHolidays()
    {
        var usCalendar = new Calendar("US", isDefault: false)
            .Add("US Holiday", new DateOnly(2024, 7, 3)); // Wednesday

        var ukCalendar = new Calendar("UK", isDefault: false)
            .Add("UK Holiday", new DateOnly(2024, 7, 4)); // Thursday

        var composite = new CompositeCalendar(usCalendar, ukCalendar);

        // Schedule on July 3 (holiday in US)
        var schedule = new Schedule(
            startDate: new DateOnly(2024, 7, 3),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NextWorkingDay,
            endDate: new DateOnly(2024, 7, 7)) // Extended to include adjusted date
        {
            Calendar = composite
        };

        var dates = schedule.GetAllDates(new DateOnly(2024, 12, 31)).ToList();

        // July 3 is holiday in US, July 4 is holiday in UK
        // Next business day in both is July 5 (Friday)
        dates.Should().Contain(new DateOnly(2024, 7, 5));
    }

    [Fact]
    public void Schedule_SettingCalendar_InvalidatesCache()
    {
        var schedule = new Schedule(
            startDate: new DateOnly(2025, 3, 1), // Saturday
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NextWorkingDay,
            endDate: new DateOnly(2025, 3, 5)); // Extended to include adjusted date

        // First call without calendar - should return unadjusted (Saturday March 1)
        var dates1 = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();
        dates1.Should().Contain(new DateOnly(2025, 3, 1)); // Saturday, unadjusted

        // Set calendar and call again - cache should be invalidated
        schedule.Calendar = new Calendar("TEST", isDefault: false);
        var dates2 = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // Now should be adjusted to Monday
        dates2.Should().Contain(new DateOnly(2025, 3, 3));
        dates2.Should().NotContain(new DateOnly(2025, 3, 1));
    }

    [Fact]
    public void Schedule_IsDue_UsesCalendarForAdjustment()
    {
        var calendar = new Calendar("TEST", isDefault: false);

        // March 1, 2025 is Saturday, will adjust to Monday March 3
        var schedule = new Schedule(
            startDate: new DateOnly(2025, 3, 1),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NextWorkingDay,
            endDate: new DateOnly(2025, 3, 5)) // Extended to include adjusted date
        {
            Calendar = calendar
        };

        schedule.IsDue(new DateOnly(2025, 3, 1)).Should().BeFalse(); // Original date (adjusted away)
        schedule.IsDue(new DateOnly(2025, 3, 3)).Should().BeTrue();  // Adjusted date
    }

    [Fact]
    public void Schedule_MonthlyWithHoliday_AdjustsToNextBusinessDay()
    {
        // Simpler test: Monthly schedule on the 1st with a holiday on January 1
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("New Year", new DateOnly(2025, 1, 1)); // Wednesday

        var schedule = new Schedule(
            startDate: new DateOnly(2025, 1, 1),
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NextWorkingDay,
            endDate: new DateOnly(2025, 2, 5))
        {
            Calendar = calendar
        };

        var dates = schedule.GetAllDates(new DateOnly(2025, 12, 31)).ToList();

        // January 1 (holiday) should adjust to January 2
        dates.Should().Contain(new DateOnly(2025, 1, 2));
        dates.Should().NotContain(new DateOnly(2025, 1, 1));
        // February 1 is Saturday, should adjust to Monday February 3
        dates.Should().Contain(new DateOnly(2025, 2, 3));
    }
}
