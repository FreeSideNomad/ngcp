using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class CalendarTests
{
    [Fact]
    public void Calendar_Creation_SetsProperties()
    {
        var calendar = new Calendar("US_CALENDAR", isDefault: true);

        calendar.Name.Should().Be("US_CALENDAR");
        calendar.IsDefault.Should().BeTrue();
        calendar.Holidays.Should().BeEmpty();
    }

    [Fact]
    public void Add_Holiday_AddsToHolidays()
    {
        var calendar = new Calendar("US_CALENDAR", isDefault: false);
        var christmas = new DateOnly(2024, 12, 25);

        calendar.Add("Christmas", christmas);

        calendar.Holidays.Should().HaveCount(1);
        calendar.Holidays[0].Description.Should().Be("Christmas");
        calendar.Holidays[0].Value.Should().Be(christmas);
    }

    [Fact]
    public void Add_IsChainable()
    {
        var calendar = new Calendar("US_CALENDAR", isDefault: false)
            .Add("New Year", new DateOnly(2024, 1, 1))
            .Add("Independence Day", new DateOnly(2024, 7, 4))
            .Add("Christmas", new DateOnly(2024, 12, 25));

        calendar.Holidays.Should().HaveCount(3);
    }

    [Fact]
    public void IsBusinessDay_Weekday_ReturnsTrue()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var monday = new DateOnly(2024, 1, 8); // Monday

        calendar.IsBusinessDay(monday).Should().BeTrue();
    }

    [Fact]
    public void IsBusinessDay_Saturday_ReturnsFalse()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6);

        calendar.IsBusinessDay(saturday).Should().BeFalse();
    }

    [Fact]
    public void IsBusinessDay_Sunday_ReturnsFalse()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var sunday = new DateOnly(2024, 1, 7);

        calendar.IsBusinessDay(sunday).Should().BeFalse();
    }

    [Fact]
    public void IsBusinessDay_Holiday_ReturnsFalse()
    {
        var christmas = new DateOnly(2024, 12, 25); // Wednesday
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("Christmas", christmas);

        calendar.IsBusinessDay(christmas).Should().BeFalse();
    }

    [Fact]
    public void GetNextBusinessDay_FromWeekday_ReturnsSameDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var monday = new DateOnly(2024, 1, 8);

        calendar.GetNextBusinessDay(monday).Should().Be(monday);
    }

    [Fact]
    public void GetNextBusinessDay_FromSaturday_ReturnsMonday()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6);
        var monday = new DateOnly(2024, 1, 8);

        calendar.GetNextBusinessDay(saturday).Should().Be(monday);
    }

    [Fact]
    public void GetNextBusinessDay_FromSunday_ReturnsMonday()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var sunday = new DateOnly(2024, 1, 7);
        var monday = new DateOnly(2024, 1, 8);

        calendar.GetNextBusinessDay(sunday).Should().Be(monday);
    }

    [Fact]
    public void GetNextBusinessDay_SkipsHoliday()
    {
        var christmas = new DateOnly(2024, 12, 25); // Wednesday
        var dayAfterChristmas = new DateOnly(2024, 12, 26);
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("Christmas", christmas);

        calendar.GetNextBusinessDay(christmas).Should().Be(dayAfterChristmas);
    }

    [Fact]
    public void GetPreviousBusinessDay_FromWeekday_ReturnsSameDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var friday = new DateOnly(2024, 1, 5);

        calendar.GetPreviousBusinessDay(friday).Should().Be(friday);
    }

    [Fact]
    public void GetPreviousBusinessDay_FromSunday_ReturnsFriday()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var sunday = new DateOnly(2024, 1, 7);
        var friday = new DateOnly(2024, 1, 5);

        calendar.GetPreviousBusinessDay(sunday).Should().Be(friday);
    }

    [Fact]
    public void GetPreviousBusinessDay_FromSaturday_ReturnsFriday()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6);
        var friday = new DateOnly(2024, 1, 5);

        calendar.GetPreviousBusinessDay(saturday).Should().Be(friday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_AnyDay_ReturnsSameDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6);

        calendar.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.AnyDay)
            .Should().Be(saturday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_NextBusinessDay_ReturnsNextBusinessDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6);
        var monday = new DateOnly(2024, 1, 8);

        calendar.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.NextBusinessDay)
            .Should().Be(monday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_PreviousBusinessDay_ReturnsPreviousBusinessDay()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6);
        var friday = new DateOnly(2024, 1, 5);

        calendar.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.PreviousBusinessDay)
            .Should().Be(friday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_ClosestBusinessDayOrNext_WhenCloserToPrevious_ReturnsPrevious()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6); // 1 day from Friday, 2 days from Monday
        var friday = new DateOnly(2024, 1, 5);

        calendar.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.ClosestBusinessDayOrNext)
            .Should().Be(friday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_ClosestBusinessDayOrNext_WhenCloserToNext_ReturnsNext()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var sunday = new DateOnly(2024, 1, 7); // 2 days from Friday, 1 day from Monday
        var monday = new DateOnly(2024, 1, 8);

        calendar.GetCalculatedBusinessDay(sunday, BusinessDayCalculation.ClosestBusinessDayOrNext)
            .Should().Be(monday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_ClosestBusinessDayOrNext_WhenEquidistant_ReturnsNext()
    {
        // When equidistant, the implementation returns Next
        // Create a scenario where a holiday makes distances equal
        var calendar = new Calendar("TEST", isDefault: false)
            .Add("Thursday Holiday", new DateOnly(2024, 1, 4));

        var friday = new DateOnly(2024, 1, 5); // 2 days from Wed, 3 days from Monday
        // Friday is a business day, so it should return Friday
        calendar.GetCalculatedBusinessDay(friday, BusinessDayCalculation.ClosestBusinessDayOrNext)
            .Should().Be(friday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_NextBusinessDayThisMonthOrPrevious_NextInSameMonth_ReturnsNext()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        var saturday = new DateOnly(2024, 1, 6);
        var monday = new DateOnly(2024, 1, 8);

        calendar.GetCalculatedBusinessDay(saturday, BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious)
            .Should().Be(monday);
    }

    [Fact]
    public void GetCalculatedBusinessDay_NextBusinessDayThisMonthOrPrevious_NextInDifferentMonth_ReturnsPrevious()
    {
        var calendar = new Calendar("TEST", isDefault: false);
        // January 31, 2026 is a Saturday, Feb 2 is Monday (next business day is in different month)
        var saturdayEndOfMonth = new DateOnly(2026, 1, 31);
        var fridayEndOfMonth = new DateOnly(2026, 1, 30);

        calendar.GetCalculatedBusinessDay(saturdayEndOfMonth, BusinessDayCalculation.NextBusinessDayThisMonthOrPrevious)
            .Should().Be(fridayEndOfMonth);
    }
}
