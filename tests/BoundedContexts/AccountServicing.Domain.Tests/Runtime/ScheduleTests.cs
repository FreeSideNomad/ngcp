using AccountServicing.Domain.Configuration;
using AccountServicing.Domain.Runtime;
using FluentAssertions;

namespace AccountServicing.Domain.Tests.Runtime;

public class ScheduleTests
{
    [Fact]
    public void Schedule_Creation_SetsProperties()
    {
        var startDate = new DateOnly(2024, 1, 1);

        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NoAdjustment);

        schedule.StartDate.Should().Be(startDate);
        schedule.EndType.Should().Be(ScheduleEndType.NoEnd);
        schedule.Frequency.Should().Be(ScheduleFrequency.Monthly);
        schedule.Interval.Should().Be(1);
        schedule.Adjustment.Should().Be(BusinessDayAdjustment.NoAdjustment);
    }

    [Fact]
    public void IsDue_SimpleDailySchedule_BeforeStartDate_ReturnsFalse()
    {
        var startDate = new DateOnly(2024, 1, 10);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Daily,
            interval: 1);

        schedule.IsDue(new DateOnly(2024, 1, 9)).Should().BeFalse();
    }

    [Fact]
    public void IsDue_SimpleDailySchedule_OnStartDate_ReturnsTrue()
    {
        var startDate = new DateOnly(2024, 1, 10);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Daily,
            interval: 1);

        schedule.IsDue(startDate).Should().BeTrue();
    }

    [Fact]
    public void IsDue_SimpleDailySchedule_AfterStartDate_ReturnsTrue()
    {
        var startDate = new DateOnly(2024, 1, 10);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Daily,
            interval: 1);

        schedule.IsDue(new DateOnly(2024, 2, 15)).Should().BeTrue();
    }

    [Fact]
    public void IsDue_SimpleDailyScheduleWithEndDate_AfterEndDate_ReturnsFalse()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var endDate = new DateOnly(2024, 1, 31);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Daily,
            interval: 1,
            endDate: endDate);

        schedule.IsDue(new DateOnly(2024, 2, 1)).Should().BeFalse();
    }

    [Fact]
    public void IsDue_SimpleDailyScheduleWithEndDate_OnEndDate_ReturnsTrue()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var endDate = new DateOnly(2024, 1, 31);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Daily,
            interval: 1,
            endDate: endDate);

        schedule.IsDue(endDate).Should().BeTrue();
    }

    [Fact]
    public void GetAllDates_MonthlySchedule_ReturnsCorrectDates()
    {
        var startDate = new DateOnly(2024, 1, 15);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndRepeats,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            numberOfRepeats: 3);

        var dates = schedule.GetAllDates(new DateOnly(2025, 1, 1)).ToList();

        dates.Should().HaveCount(3);
        dates[0].Should().Be(new DateOnly(2024, 1, 15));
        dates[1].Should().Be(new DateOnly(2024, 2, 15));
        dates[2].Should().Be(new DateOnly(2024, 3, 15));
    }

    [Fact]
    public void GetAllDates_DailyScheduleWithInterval_ReturnsCorrectDates()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndRepeats,
            frequency: ScheduleFrequency.Daily,
            interval: 7, // Weekly
            numberOfRepeats: 4);

        var dates = schedule.GetAllDates(new DateOnly(2025, 1, 1)).ToList();

        dates.Should().HaveCount(4);
        dates[0].Should().Be(new DateOnly(2024, 1, 1));
        dates[1].Should().Be(new DateOnly(2024, 1, 8));
        dates[2].Should().Be(new DateOnly(2024, 1, 15));
        dates[3].Should().Be(new DateOnly(2024, 1, 22));
    }

    [Fact]
    public void GetAllDates_ScheduleWithEndDate_StopsAtEndDate()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var endDate = new DateOnly(2024, 3, 1);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            endDate: endDate);

        var dates = schedule.GetAllDates(new DateOnly(2025, 1, 1)).ToList();

        dates.Should().HaveCount(3);
        dates[0].Should().Be(new DateOnly(2024, 1, 1));
        dates[1].Should().Be(new DateOnly(2024, 2, 1));
        dates[2].Should().Be(new DateOnly(2024, 3, 1));
    }

    [Fact]
    public void GetAllDates_ScheduleWithIncludeDates_IncludesExtraDates()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndRepeats,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            numberOfRepeats: 2);
        schedule.IncludeDates.Add(new DateOnly(2024, 1, 15));

        var dates = schedule.GetAllDates(new DateOnly(2025, 1, 1)).ToList();

        dates.Should().Contain(new DateOnly(2024, 1, 15));
    }

    [Fact]
    public void GetAllDates_ScheduleWithExcludeDates_ExcludesDates()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndRepeats,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            numberOfRepeats: 3);
        schedule.ExcludeDates.Add(new DateOnly(2024, 2, 1));

        var dates = schedule.GetAllDates(new DateOnly(2025, 1, 1)).ToList();

        dates.Should().NotContain(new DateOnly(2024, 2, 1));
        dates.Should().HaveCount(2);
    }

    [Fact]
    public void IsDue_MonthlySchedule_OnScheduledDate_ReturnsTrue()
    {
        var startDate = new DateOnly(2024, 1, 15);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Monthly,
            interval: 1);

        schedule.IsDue(new DateOnly(2024, 3, 15)).Should().BeTrue();
    }

    [Fact]
    public void IsDue_MonthlySchedule_NotOnScheduledDate_ReturnsFalse()
    {
        var startDate = new DateOnly(2024, 1, 15);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Monthly,
            interval: 1);

        schedule.IsDue(new DateOnly(2024, 3, 16)).Should().BeFalse();
    }

    [Fact]
    public void IsDue_BiMonthlySchedule_OnScheduledDate_ReturnsTrue()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Monthly,
            interval: 2);

        schedule.IsDue(new DateOnly(2024, 3, 1)).Should().BeTrue();
        schedule.IsDue(new DateOnly(2024, 5, 1)).Should().BeTrue();
    }

    [Fact]
    public void IsDue_BiMonthlySchedule_NotOnScheduledDate_ReturnsFalse()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Monthly,
            interval: 2);

        schedule.IsDue(new DateOnly(2024, 2, 1)).Should().BeFalse();
        schedule.IsDue(new DateOnly(2024, 4, 1)).Should().BeFalse();
    }

    [Fact]
    public void IsDue_CachesResults_ReturnsSameResult()
    {
        var startDate = new DateOnly(2024, 1, 1);
        var schedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndRepeats,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            numberOfRepeats: 12);

        var testDate = new DateOnly(2024, 6, 1);

        var firstResult = schedule.IsDue(testDate);
        var secondResult = schedule.IsDue(testDate);

        firstResult.Should().BeTrue();
        secondResult.Should().BeTrue();
        firstResult.Should().Be(secondResult);
    }

    /// <summary>
    /// Matches reference implementation's test_monthly_schedule from test_schedule.py.
    /// Tests monthly schedule with end-of-month dates and include/exclude dates.
    /// </summary>
    [Fact]
    public void MonthlySchedule_EndOfMonth_MatchesReferenceImplementation()
    {
        var interestStart = new DateOnly(2013, 3, 31);
        var endDate = new DateOnly(2038, 3, 8); // start_date + 25 years

        var schedule = new Schedule(
            startDate: interestStart,
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NoAdjustment,
            endDate: endDate);

        schedule.ExcludeDates.Add(new DateOnly(2013, 12, 31));
        schedule.IncludeDates.Add(endDate);

        var interestDates = schedule.GetAllDates(endDate).ToList();

        // Verify schedule properties
        schedule.Adjustment.Should().Be(BusinessDayAdjustment.NoAdjustment);
        schedule.Frequency.Should().Be(ScheduleFrequency.Monthly);
        schedule.EndType.Should().Be(ScheduleEndType.EndDate);
        schedule.Interval.Should().Be(1);
        schedule.StartDate.Should().Be(interestStart);
        schedule.EndDate.Should().Be(endDate);

        // Verify specific dates - reference assertions
        interestDates[0].Should().Be(interestStart);
        interestDates[1].Should().Be(new DateOnly(2013, 4, 30));
        interestDates[2].Should().Be(new DateOnly(2013, 5, 31));
        interestDates[10].Should().Be(new DateOnly(2014, 2, 28));
        interestDates[^1].Should().Be(endDate);

        // Verify excluded date
        schedule.IsDue(new DateOnly(2013, 12, 31)).Should().BeFalse();
    }

    /// <summary>
    /// Matches reference implementation's test_daily_schedule_no_end_tests from test_schedule.py.
    /// </summary>
    [Fact]
    public void DailySchedule_NoEnd_MatchesReferenceImplementation()
    {
        var startDate = new DateOnly(2013, 3, 8);
        var endDate = new DateOnly(2038, 3, 8); // start_date + 25 years

        var accrualSchedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.NoEnd,
            frequency: ScheduleFrequency.Daily,
            interval: 1,
            adjustment: BusinessDayAdjustment.NoAdjustment);

        var accrualDates = accrualSchedule.GetAllDates(endDate).ToList();

        accrualDates[0].Should().Be(startDate);
        accrualDates[^1].Should().Be(endDate);
        accrualDates.Count.Should().Be((endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).Days + 1);

        accrualSchedule.IsDue(startDate).Should().BeTrue();
        accrualSchedule.IsDue(endDate).Should().BeTrue();

        accrualSchedule.IsDue(startDate.AddDays(-1)).Should().BeFalse();
        accrualSchedule.IsDue(endDate.AddDays(1)).Should().BeTrue(); // NoEnd means it continues
    }

    /// <summary>
    /// Matches reference implementation's test_daily_schedule_with_end_date from test_schedule.py.
    /// </summary>
    [Fact]
    public void DailySchedule_WithEndDate_MatchesReferenceImplementation()
    {
        var startDate = new DateOnly(2013, 3, 8);
        var endDate = new DateOnly(2038, 3, 8); // start_date + 25 years

        var accrualSchedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndDate,
            frequency: ScheduleFrequency.Daily,
            interval: 1,
            adjustment: BusinessDayAdjustment.NoAdjustment,
            endDate: endDate);

        var accrualDates = accrualSchedule.GetAllDates(endDate).ToList();

        accrualDates[0].Should().Be(startDate);
        accrualDates[^1].Should().Be(endDate);
        accrualDates.Count.Should().Be((endDate.ToDateTime(TimeOnly.MinValue) - startDate.ToDateTime(TimeOnly.MinValue)).Days + 1);

        accrualSchedule.IsDue(startDate).Should().BeTrue();
        accrualSchedule.IsDue(endDate).Should().BeTrue();

        accrualSchedule.IsDue(startDate.AddDays(-1)).Should().BeFalse();
        accrualSchedule.IsDue(endDate.AddDays(1)).Should().BeFalse(); // EndDate means it stops
    }

    /// <summary>
    /// Matches reference implementation's test_monthly_repeats_schedule from test_schedule.py.
    /// </summary>
    [Fact]
    public void MonthlySchedule_Repeats_MatchesReferenceImplementation()
    {
        var startDate = new DateOnly(2019, 12, 1);
        var farEndDate = new DateOnly(2038, 3, 8);

        var discountSchedule = new Schedule(
            startDate: startDate,
            endType: ScheduleEndType.EndRepeats,
            frequency: ScheduleFrequency.Monthly,
            interval: 1,
            adjustment: BusinessDayAdjustment.NoAdjustment,
            numberOfRepeats: 3);

        var discountDates = discountSchedule.GetAllDates(farEndDate).ToList();

        discountDates.Count.Should().Be(3);
        discountDates[2].Should().Be(new DateOnly(2020, 2, 1));
    }
}
