using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class CompositeCalendarTests
{
    [Fact]
    public void Constructor_WithNoCalendars_ThrowsArgumentException()
    {
        var act = () => new CompositeCalendar(Array.Empty<ICalendar>());

        act.Should().Throw<ArgumentException>()
            .WithMessage("*At least one calendar*");
    }

    [Fact]
    public void SingleCalendar_BehavesLikeDirectCalendar()
    {
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("Christmas", new DateOnly(2024, 12, 25));

        var composite = new CompositeCalendar(calendar);

        // Test IsBusinessDay
        composite.IsBusinessDay(new DateOnly(2024, 12, 24)).Should().BeTrue(); // Tuesday
        composite.IsBusinessDay(new DateOnly(2024, 12, 25)).Should().BeFalse(); // Holiday
        composite.IsBusinessDay(new DateOnly(2024, 12, 28)).Should().BeFalse(); // Saturday
    }

    [Fact]
    public void TwoCalendars_DifferentHolidays_IsBusinessDayReturnsFalseForEither()
    {
        var usCalendar = new Calendar("US", isDefault: false)
            .Add("Independence Day", new DateOnly(2024, 7, 4));

        var ukCalendar = new Calendar("UK", isDefault: false)
            .Add("Boxing Day", new DateOnly(2024, 12, 26));

        var composite = new CompositeCalendar(usCalendar, ukCalendar);

        // July 4th is a holiday in US only
        composite.IsBusinessDay(new DateOnly(2024, 7, 4)).Should().BeFalse();
        // December 26th is a holiday in UK only
        composite.IsBusinessDay(new DateOnly(2024, 12, 26)).Should().BeFalse();
        // Regular weekday should be business day in both
        composite.IsBusinessDay(new DateOnly(2024, 7, 5)).Should().BeTrue();
    }

    [Fact]
    public void AndLogic_DayWorkingInOneCalendarButHolidayInAnother_NotBusinessDay()
    {
        var calendarA = new Calendar("A", isDefault: false);
        var calendarB = new Calendar("B", isDefault: false)
            .Add("Special Holiday", new DateOnly(2024, 3, 15)); // Friday

        var composite = new CompositeCalendar(calendarA, calendarB);

        // March 15 is working in A but holiday in B - should not be business day
        composite.IsBusinessDay(new DateOnly(2024, 3, 15)).Should().BeFalse();
    }

    [Fact]
    public void GetNextBusinessDay_SkipsAllHolidaysFromAllCalendars()
    {
        var calendarA = new Calendar("A", isDefault: false)
            .Add("Holiday A", new DateOnly(2024, 1, 2)); // Tuesday

        var calendarB = new Calendar("B", isDefault: false)
            .Add("Holiday B", new DateOnly(2024, 1, 3)); // Wednesday

        var composite = new CompositeCalendar(calendarA, calendarB);

        // Jan 1 is Monday (New Year not in these calendars but let's start there for clarity)
        // Jan 2 is holiday in A, Jan 3 is holiday in B
        // Next business day after Jan 1 should be Jan 4
        var result = composite.GetNextBusinessDay(new DateOnly(2024, 1, 2));
        result.Should().Be(new DateOnly(2024, 1, 4));
    }

    [Fact]
    public void GetPreviousBusinessDay_SkipsAllHolidaysFromAllCalendars()
    {
        var calendarA = new Calendar("A", isDefault: false)
            .Add("Holiday A", new DateOnly(2024, 1, 4)); // Thursday

        var calendarB = new Calendar("B", isDefault: false)
            .Add("Holiday B", new DateOnly(2024, 1, 3)); // Wednesday

        var composite = new CompositeCalendar(calendarA, calendarB);

        // Starting from Jan 4 (Thursday, holiday in A)
        // Jan 4 is holiday in A, Jan 3 is holiday in B
        // Previous business day should be Jan 2 (Tuesday)
        var result = composite.GetPreviousBusinessDay(new DateOnly(2024, 1, 4));
        result.Should().Be(new DateOnly(2024, 1, 2));
    }

    [Fact]
    public void GetNextBusinessDay_OnBusinessDay_ReturnsSameDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        var monday = new DateOnly(2024, 1, 8);
        composite.GetNextBusinessDay(monday).Should().Be(monday);
    }

    [Fact]
    public void GetPreviousBusinessDay_OnBusinessDay_ReturnsSameDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        var friday = new DateOnly(2024, 1, 5);
        composite.GetPreviousBusinessDay(friday).Should().Be(friday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_AnyDay_ReturnsUnchanged()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        var saturday = new DateOnly(2024, 1, 6);
        composite.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.AnyDay)
            .Should().Be(saturday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_NextBusinessDay_ReturnsNextBusinessDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        var saturday = new DateOnly(2024, 1, 6);
        var monday = new DateOnly(2024, 1, 8);

        composite.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.NextBusinessDay)
            .Should().Be(monday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_PreviousBusinessDay_ReturnsPreviousBusinessDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        var saturday = new DateOnly(2024, 1, 6);
        var friday = new DateOnly(2024, 1, 5);

        composite.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.PreviousBusinessDay)
            .Should().Be(friday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_ClosestBusinessDayOrNext_WhenCloserToPrevious_ReturnsPrevious()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        // Saturday is 1 day from Friday, 2 days from Monday
        var saturday = new DateOnly(2024, 1, 6);
        var friday = new DateOnly(2024, 1, 5);

        composite.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.ClosestBusinessDayOrNext)
            .Should().Be(friday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_ClosestBusinessDayOrNext_WhenCloserToNext_ReturnsNext()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        // Sunday is 2 days from Friday, 1 day from Monday
        var sunday = new DateOnly(2024, 1, 7);
        var monday = new DateOnly(2024, 1, 8);

        composite.GetCalculatedBusinessDay(sunday, BusinessDayCalculation.ClosestBusinessDayOrNext)
            .Should().Be(monday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_NextBusinessDayThisMonthOrPrevious_NextInSameMonth_ReturnsNext()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        var saturday = new DateOnly(2024, 1, 6);
        var monday = new DateOnly(2024, 1, 8);

        composite.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious)
            .Should().Be(monday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_NextBusinessDayThisMonthOrPrevious_NextInDifferentMonth_ReturnsPrevious()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var composite = new CompositeCalendar(calendar);

        // January 31, 2026 is a Saturday, Feb 2 is Monday (next business day is in different month)
        var saturdayEndOfMonth = new DateOnly(2026, 1, 31);
        var fridayEndOfMonth = new DateOnly(2026, 1, 30);

        composite.GetCalculatedBusinessDay(saturdayEndOfMonth, BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious)
            .Should().Be(fridayEndOfMonth);
    }

    [Fact]
    public void ModifiedFollowing_NewYearsDay_MovesToNextBusinessDay()
    {
        // This is the actual scenario from CreditPlus:
        // New Year's Day 2003 (Jan 1) falls on a Wednesday, it's a holiday
        // Next business day is Jan 2 (still in January) -> use it
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("New Year", new DateOnly(2003, 1, 1));

        var composite = new CompositeCalendar(calendar);

        var result = composite.GetCalculatedBusinessDay(
            new DateOnly(2003, 1, 1),
            BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious);

        result.Should().Be(new DateOnly(2003, 1, 2));
    }

    [Fact]
    public void CompositeCalendar_WithMultipleCalendars_ModifiedFollowingRespectsAllHolidays()
    {
        // Jan 1 is New Year (Calendar A)
        // Jan 2 is special holiday (Calendar B)
        // Next business day that works for both is Jan 3
        var calendarA = new Calendar("A", isDefault: false)
            .Add("New Year", new DateOnly(2024, 1, 1));

        var calendarB = new Calendar("B", isDefault: false)
            .Add("Special Holiday", new DateOnly(2024, 1, 2));

        var composite = new CompositeCalendar(calendarA, calendarB);

        var result = composite.GetCalculatedBusinessDay(
            new DateOnly(2024, 1, 1),
            BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious);

        result.Should().Be(new DateOnly(2024, 1, 3));
    }

    [Fact]
    public void CompositeCalendar_EndOfMonthWithMultipleHolidays_UsesPreviousBusinessDay()
    {
        // Scenario: End of January, next business days are holidays in one or more calendars
        // Should fall back to previous business day
        var calendarA = new Calendar("A", isDefault: false)
            .Add("Holiday Feb 1", new DateOnly(2024, 2, 1));

        var calendarB = new Calendar("B", isDefault: false)
            .Add("Holiday Feb 2", new DateOnly(2024, 2, 2));

        var composite = new CompositeCalendar(calendarA, calendarB);

        // January 27, 2024 is Saturday, Jan 28 is Sunday
        // Jan 29 is Monday (business day in both calendars)
        var saturday = new DateOnly(2024, 1, 27);
        var monday = new DateOnly(2024, 1, 29);

        var result = composite.GetCalculatedBusinessDay(
            saturday,
            BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious);

        result.Should().Be(monday);
    }
}
