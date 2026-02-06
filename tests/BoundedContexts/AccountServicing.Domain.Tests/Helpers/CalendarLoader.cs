using System.Reflection;
using AccountServicing.Domain.Runtime;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace AccountServicing.Domain.Tests.Helpers;

/// <summary>
/// Loads calendar configurations from YAML files.
/// </summary>
public static class CalendarLoader
{
    private static readonly IDeserializer _deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    private static string GetCalendarsDirectory()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var assemblyDir = Path.GetDirectoryName(assembly.Location)!;

        // Navigate from bin/Debug/net10.0 to project root, then to Helpers/Calendars
        var projectRoot = Path.GetFullPath(Path.Combine(assemblyDir, "..", "..", ".."));
        return Path.Combine(projectRoot, "Helpers", "Calendars");
    }

    /// <summary>
    /// Loads all calendars from the calendars.yaml file.
    /// </summary>
    public static List<Calendar> LoadAll()
    {
        var filePath = Path.Combine(GetCalendarsDirectory(), "calendars.yaml");
        return LoadFromFile(filePath);
    }

    /// <summary>
    /// Loads calendars from a specific file path.
    /// </summary>
    public static List<Calendar> LoadFromFile(string filePath)
    {
        var yaml = File.ReadAllText(filePath);
        return LoadFromYaml(yaml);
    }

    /// <summary>
    /// Loads calendars from a YAML string.
    /// </summary>
    public static List<Calendar> LoadFromYaml(string yaml)
    {
        var wrapper = _deserializer.Deserialize<CalendarsWrapper>(yaml);

        if (wrapper?.Calendars == null)
        {
            return [];
        }

        return wrapper.Calendars.Select(ToCalendar).ToList();
    }

    private static Calendar ToCalendar(CalendarDto dto)
    {
        var calendar = new Calendar(dto.Name, dto.IsDefault);

        if (dto.Holidays != null)
        {
            foreach (var holiday in dto.Holidays)
            {
                if (DateOnly.TryParse(holiday.Date, out var date))
                {
                    calendar.Add(holiday.Description, date);
                }
            }
        }

        return calendar;
    }

    /// <summary>
    /// Gets the list of available calendar files.
    /// </summary>
    public static IEnumerable<string> GetAvailableFiles()
    {
        var directory = GetCalendarsDirectory();
        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Directory.GetFiles(directory, "*.yaml")
            .Select(Path.GetFileName)
            .Where(f => f != null)
            .Cast<string>();
    }
}

// DTOs for YAML deserialization
internal sealed class CalendarsWrapper
{
    public List<CalendarDto>? Calendars { get; set; }
}

internal sealed class CalendarDto
{
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public List<HolidayDto>? Holidays { get; set; }
}

internal sealed class HolidayDto
{
    public string Description { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}
