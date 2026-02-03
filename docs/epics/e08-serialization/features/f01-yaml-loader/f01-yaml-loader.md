# F01: YAML Loader

> **Status**: Not Started
> **Priority**: P0
> **Parent Epic**: [E08: Serialization](../../e08-serialization.md)

## Overview

Implement `YamlConfigurationLoader` for loading AccountType configurations from YAML.

## User Stories

| Story | Description | Priority | Status |
|-------|-------------|----------|--------|
| [US01: YAML Loading](us01-yaml-loading.md) | Load AccountType from YAML | P0 | Not Started |

## Technical Design

```csharp
namespace AccountServicing.Domain.Serialization;

public sealed class YamlConfigurationLoader
{
    private readonly IDeserializer _deserializer;

    public YamlConfigurationLoader()
    {
        _deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();
    }

    public AccountType LoadFromFile(string filePath);
    public AccountType LoadFromString(string yaml);
    public AccountType LoadFromStream(Stream stream);
}
```

## Acceptance Criteria

- [ ] LoadFromFile reads file and deserializes
- [ ] LoadFromString parses YAML string
- [ ] LoadFromStream reads from stream
- [ ] Naming convention converts snake_case → PascalCase
- [ ] Enum values deserialize correctly

---

*Last Updated: 2026-02-03*
