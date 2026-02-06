using AccountServicing.Domain.Configuration;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace AccountServicing.Domain.Tests.Helpers;

/// <summary>
/// Loads AccountType configuration from YAML files.
/// </summary>
public static class AccountTypeLoader
{
    private static readonly IDeserializer _deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    /// <summary>
    /// Loads an AccountType from a YAML file.
    /// </summary>
    public static AccountType LoadFromFile(string filePath)
    {
        var yaml = File.ReadAllText(filePath);
        return LoadFromYaml(yaml);
    }

    /// <summary>
    /// Loads an AccountType from a YAML string.
    /// </summary>
    public static AccountType LoadFromYaml(string yaml)
    {
        var wrapper = _deserializer.Deserialize<AccountTypeWrapper>(yaml);
        return wrapper.AccountType;
    }

    /// <summary>
    /// Gets the path to an AccountType YAML file by name.
    /// </summary>
    public static string GetFilePath(string fileName)
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "Helpers", "AccountTypes");
        return Path.Combine(directory, fileName);
    }

    /// <summary>
    /// Loads an AccountType by file name (e.g., "loan-given.yaml").
    /// </summary>
    public static AccountType Load(string fileName)
    {
        var filePath = GetFilePath(fileName);
        return LoadFromFile(filePath);
    }

    /// <summary>
    /// Gets all available AccountType YAML files.
    /// </summary>
    public static IEnumerable<string> GetAvailableFiles()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "Helpers", "AccountTypes");
        if (!Directory.Exists(directory))
            return [];

        return Directory.GetFiles(directory, "*.yaml")
            .Select(Path.GetFileName)
            .Where(f => f != null)
            .Cast<string>();
    }

    /// <summary>
    /// Wrapper class for YAML root element.
    /// </summary>
    private sealed class AccountTypeWrapper
    {
        public AccountType AccountType { get; set; } = new();
    }
}
