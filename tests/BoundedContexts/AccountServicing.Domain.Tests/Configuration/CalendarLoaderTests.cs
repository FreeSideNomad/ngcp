using AccountServicing.Domain.Runtime;
using AccountServicing.Domain.Tests.Helpers;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Configuration;

/// <summary>
/// Tests for loading calendars from YAML files.
/// </summary>
public class CalendarLoaderTests
{
    [Fact]
    public void LoadFromYaml_ValidYaml_ReturnsCalendars()
    {
        // Arrange
        var yaml = """
            calendars:
              - name: Test Calendar
                isDefault: true
                holidays:
                  - description: New Year
                    date: "2024-01-01"
                  - description: Christmas
                    date: "2024-12-25"
            """;

        // Act
        var calendars = CalendarLoader.LoadFromYaml(yaml);

        // Assert
        calendars.Should().HaveCount(1);
        calendars[0].Name.Should().Be("Test Calendar");
        calendars[0].IsDefault.Should().BeTrue();
        calendars[0].Holidays.Should().HaveCount(2);
    }

    [Fact]
    public void LoadFromYaml_MultipleCalendars_ReturnsAll()
    {
        // Arrange
        var yaml = """
            calendars:
              - name: US Calendar
                isDefault: true
                holidays:
                  - description: Independence Day
                    date: "2024-07-04"
              - name: UK Calendar
                isDefault: false
                holidays:
                  - description: Boxing Day
                    date: "2024-12-26"
            """;

        // Act
        var calendars = CalendarLoader.LoadFromYaml(yaml);

        // Assert
        calendars.Should().HaveCount(2);
        calendars[0].Name.Should().Be("US Calendar");
        calendars[0].IsDefault.Should().BeTrue();
        calendars[1].Name.Should().Be("UK Calendar");
        calendars[1].IsDefault.Should().BeFalse();
    }

    [Fact]
    public void LoadFromYaml_HolidaysHaveCorrectDates()
    {
        // Arrange
        var yaml = """
            calendars:
              - name: Test Calendar
                isDefault: false
                holidays:
                  - description: Good Friday
                    date: "2019-04-19"
                  - description: Easter Monday
                    date: "2019-04-22"
            """;

        // Act
        var calendars = CalendarLoader.LoadFromYaml(yaml);

        // Assert
        var calendar = calendars[0];
        calendar.Holidays.Should().HaveCount(2);
        calendar.Holidays[0].Description.Should().Be("Good Friday");
        calendar.Holidays[0].Value.Should().Be(new DateOnly(2019, 4, 19));
        calendar.Holidays[1].Description.Should().Be("Easter Monday");
        calendar.Holidays[1].Value.Should().Be(new DateOnly(2019, 4, 22));
    }

    [Fact]
    public void LoadFromYaml_EmptyHolidays_ReturnsCalendarWithNoHolidays()
    {
        // Arrange
        var yaml = """
            calendars:
              - name: Empty Calendar
                isDefault: false
                holidays: []
            """;

        // Act
        var calendars = CalendarLoader.LoadFromYaml(yaml);

        // Assert
        calendars[0].Holidays.Should().BeEmpty();
    }

    [Fact]
    public void LoadFromYaml_NoHolidaysField_ReturnsCalendarWithNoHolidays()
    {
        // Arrange
        var yaml = """
            calendars:
              - name: Minimal Calendar
                isDefault: false
            """;

        // Act
        var calendars = CalendarLoader.LoadFromYaml(yaml);

        // Assert
        calendars[0].Name.Should().Be("Minimal Calendar");
        calendars[0].Holidays.Should().BeEmpty();
    }

    [Fact]
    public void LoadAll_LoadsCalendarsFromFile()
    {
        // Act
        var calendars = CalendarLoader.LoadAll();

        // Assert
        calendars.Should().NotBeEmpty();

        // Verify Euro Calendar from sample file
        var euroCalendar = calendars.FirstOrDefault(c => c.Name == "Euro Calendar");
        euroCalendar.Should().NotBeNull();
        euroCalendar!.IsDefault.Should().BeTrue();
        euroCalendar.Holidays.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void LoadAll_EuroCalendar_HasCorrectHolidays()
    {
        // Act
        var calendars = CalendarLoader.LoadAll();
        var euroCalendar = calendars.First(c => c.Name == "Euro Calendar");

        // Assert - verify specific holidays from the sample file
        euroCalendar.Holidays.Should().Contain(h =>
            h.Description == "GOOD FRIDAY" && h.Value == new DateOnly(2019, 4, 19));
        euroCalendar.Holidays.Should().Contain(h =>
            h.Description == "EASTER MONDAY" && h.Value == new DateOnly(2019, 4, 22));
    }

    [Fact]
    public void LoadAll_CalendarIsBusinessDay_WorksCorrectly()
    {
        // Act
        var calendars = CalendarLoader.LoadAll();
        var euroCalendar = calendars.First(c => c.Name == "Euro Calendar");

        // Assert - Good Friday 2019 should not be a business day
        euroCalendar.IsBusinessDay(new DateOnly(2019, 4, 19)).Should().BeFalse();

        // Thursday before Easter should be a business day
        euroCalendar.IsBusinessDay(new DateOnly(2019, 4, 18)).Should().BeTrue();

        // Regular weekday should be a business day
        euroCalendar.IsBusinessDay(new DateOnly(2019, 4, 23)).Should().BeTrue();
    }

    [Fact]
    public void LoadAll_CalendarGetNextBusinessDay_WorksCorrectly()
    {
        // Act
        var calendars = CalendarLoader.LoadAll();
        var euroCalendar = calendars.First(c => c.Name == "Euro Calendar");

        // Assert - Next business day after Good Friday (2019-04-19) should be Tuesday (2019-04-23)
        // because Saturday, Sunday, and Easter Monday are non-business days
        euroCalendar.GetNextBusinessDay(new DateOnly(2019, 4, 19))
            .Should().Be(new DateOnly(2019, 4, 23));
    }

    [Fact]
    public void GetAvailableFiles_ReturnsYamlFiles()
    {
        // Act
        var files = CalendarLoader.GetAvailableFiles().ToList();

        // Assert
        files.Should().Contain("calendars.yaml");
    }
}
