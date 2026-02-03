using NGCP.SharedKernel.Primitives;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Primitives;

public class DateRangeTests
{
    [Fact]
    public void Constructor_ValidDates_CreatesRange()
    {
        var start = new DateOnly(2024, 1, 1);
        var end = new DateOnly(2024, 1, 31);

        var range = new DateRange(start, end);

        range.Start.Should().Be(start);
        range.End.Should().Be(end);
    }

    [Fact]
    public void Constructor_EndBeforeStart_ThrowsArgumentException()
    {
        var start = new DateOnly(2024, 1, 31);
        var end = new DateOnly(2024, 1, 1);

        var act = () => new DateRange(start, end);

        act.Should().Throw<ArgumentException>()
           .WithMessage("End date cannot be before start date*");
    }

    [Fact]
    public void Create_ValidDates_CreatesRange()
    {
        var start = new DateOnly(2024, 1, 1);
        var end = new DateOnly(2024, 1, 31);

        var range = DateRange.Create(start, end);

        range.Start.Should().Be(start);
        range.End.Should().Be(end);
    }

    [Fact]
    public void SingleDay_CreatesSingleDayRange()
    {
        var date = new DateOnly(2024, 6, 15);

        var range = DateRange.SingleDay(date);

        range.Start.Should().Be(date);
        range.End.Should().Be(date);
        range.Days.Should().Be(1);
    }

    [Fact]
    public void ForMonth_CreatesMonthRange()
    {
        var range = DateRange.ForMonth(2024, 2); // February leap year

        range.Start.Should().Be(new DateOnly(2024, 2, 1));
        range.End.Should().Be(new DateOnly(2024, 2, 29));
        range.Days.Should().Be(29);
    }

    [Fact]
    public void ForYear_CreatesYearRange()
    {
        var range = DateRange.ForYear(2024); // Leap year

        range.Start.Should().Be(new DateOnly(2024, 1, 1));
        range.End.Should().Be(new DateOnly(2024, 12, 31));
        range.Days.Should().Be(366);
    }

    [Fact]
    public void Days_ReturnsInclusiveCount()
    {
        var range = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 10));

        range.Days.Should().Be(10);
    }

    [Theory]
    [InlineData(2024, 1, 1, true)]   // Start date
    [InlineData(2024, 1, 15, true)]  // Middle
    [InlineData(2024, 1, 31, true)]  // End date
    [InlineData(2023, 12, 31, false)] // Before
    [InlineData(2024, 2, 1, false)]   // After
    public void Contains_ReturnsCorrectResult(int year, int month, int day, bool expected)
    {
        var range = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));
        var date = new DateOnly(year, month, day);

        range.Contains(date).Should().Be(expected);
    }

    [Fact]
    public void Overlaps_OverlappingRanges_ReturnsTrue()
    {
        var range1 = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));
        var range2 = new DateRange(
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 2, 15));

        range1.Overlaps(range2).Should().BeTrue();
        range2.Overlaps(range1).Should().BeTrue();
    }

    [Fact]
    public void Overlaps_AdjacentRanges_ReturnsFalse()
    {
        var range1 = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));
        var range2 = new DateRange(
            new DateOnly(2024, 2, 1),
            new DateOnly(2024, 2, 28));

        range1.Overlaps(range2).Should().BeFalse();
    }

    [Fact]
    public void Overlaps_TouchingRanges_ReturnsTrue()
    {
        var range1 = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));
        var range2 = new DateRange(
            new DateOnly(2024, 1, 31),
            new DateOnly(2024, 2, 28));

        range1.Overlaps(range2).Should().BeTrue();
    }

    [Fact]
    public void Intersect_OverlappingRanges_ReturnsIntersection()
    {
        var range1 = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));
        var range2 = new DateRange(
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 2, 15));

        var intersection = range1.Intersect(range2);

        intersection.Should().NotBeNull();
        intersection!.Value.Start.Should().Be(new DateOnly(2024, 1, 15));
        intersection!.Value.End.Should().Be(new DateOnly(2024, 1, 31));
    }

    [Fact]
    public void Intersect_NonOverlappingRanges_ReturnsNull()
    {
        var range1 = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));
        var range2 = new DateRange(
            new DateOnly(2024, 3, 1),
            new DateOnly(2024, 3, 31));

        var intersection = range1.Intersect(range2);

        intersection.Should().BeNull();
    }

    [Fact]
    public void ExtendTo_DateBeforeStart_ExtendsStart()
    {
        var range = new DateRange(
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 31));

        var extended = range.ExtendTo(new DateOnly(2024, 1, 1));

        extended.Start.Should().Be(new DateOnly(2024, 1, 1));
        extended.End.Should().Be(new DateOnly(2024, 1, 31));
    }

    [Fact]
    public void ExtendTo_DateAfterEnd_ExtendsEnd()
    {
        var range = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 15));

        var extended = range.ExtendTo(new DateOnly(2024, 1, 31));

        extended.Start.Should().Be(new DateOnly(2024, 1, 1));
        extended.End.Should().Be(new DateOnly(2024, 1, 31));
    }

    [Fact]
    public void ExtendTo_DateWithinRange_NoChange()
    {
        var range = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));

        var extended = range.ExtendTo(new DateOnly(2024, 1, 15));

        extended.Should().Be(range);
    }

    [Fact]
    public void ToString_FormatsRange()
    {
        var range = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));

        range.ToString().Should().Be("2024-01-01 to 2024-01-31");
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var range1 = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));
        var range2 = new DateRange(
            new DateOnly(2024, 1, 1),
            new DateOnly(2024, 1, 31));

        range1.Should().Be(range2);
        (range1 == range2).Should().BeTrue();
    }
}
