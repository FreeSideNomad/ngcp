using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class PropertyValueTests
{
    [Fact]
    public void PropertyValue_NewInstance_HasEmptyValue()
    {
        var propertyValue = new PropertyValue();

        propertyValue.Value.Should().BeEmpty();
    }

    [Fact]
    public void Indexer_Set_AddsValueForDate()
    {
        var propertyValue = new PropertyValue();
        var date = new DateOnly(2024, 1, 1);

        propertyValue[date] = 0.05m;

        propertyValue.Value.Should().ContainKey(date);
        propertyValue.Value[date].Should().Be(0.05m);
    }

    [Fact]
    public void Indexer_Get_ReturnsExactDateValue()
    {
        var propertyValue = new PropertyValue();
        var date = new DateOnly(2024, 1, 1);
        propertyValue[date] = 100m;

        var result = propertyValue[date];

        result.Should().Be(100m);
    }

    [Fact]
    public void Indexer_Get_ReturnsEarlierDateValueWhenExactNotFound()
    {
        var propertyValue = new PropertyValue();
        propertyValue[new DateOnly(2024, 1, 1)] = 100m;

        var result = propertyValue[new DateOnly(2024, 6, 15)];

        result.Should().Be(100m);
    }

    [Fact]
    public void Indexer_Get_ReturnsClosestEarlierValue()
    {
        var propertyValue = new PropertyValue();
        propertyValue[new DateOnly(2024, 1, 1)] = 100m;
        propertyValue[new DateOnly(2024, 4, 1)] = 150m;
        propertyValue[new DateOnly(2024, 7, 1)] = 200m;

        propertyValue[new DateOnly(2024, 5, 15)].Should().Be(150m);
        propertyValue[new DateOnly(2024, 3, 1)].Should().Be(100m);
        propertyValue[new DateOnly(2024, 12, 31)].Should().Be(200m);
    }

    [Fact]
    public void Indexer_Get_NoValueBeforeDate_ThrowsException()
    {
        var propertyValue = new PropertyValue();
        propertyValue[new DateOnly(2024, 6, 1)] = 100m;

        var action = () => propertyValue[new DateOnly(2024, 1, 1)];

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Indexer_Set_CanOverwriteExistingValue()
    {
        var propertyValue = new PropertyValue();
        var date = new DateOnly(2024, 1, 1);
        propertyValue[date] = 100m;
        propertyValue[date] = 200m;

        propertyValue[date].Should().Be(200m);
    }

    [Fact]
    public void Indexer_SupportsValueDatedPropertyChanges()
    {
        // Simulates a withholding tax rate changing mid-year
        var propertyValue = new PropertyValue();
        propertyValue[new DateOnly(2024, 1, 1)] = 0.20m;   // 20%
        propertyValue[new DateOnly(2024, 7, 1)] = 0.15m;   // 15%

        propertyValue[new DateOnly(2024, 3, 15)].Should().Be(0.20m);
        propertyValue[new DateOnly(2024, 7, 1)].Should().Be(0.15m);
        propertyValue[new DateOnly(2024, 9, 30)].Should().Be(0.15m);
    }
}
