using EmailTracker.Utilities;
using Xunit;

namespace EmailTracker.Tests;

public class DateValueHelperTests
{
    [Fact]
    public void NormalizeInternalDate_ConvertsEpochMillisecondsToIsoUtc()
    {
        var value = DateValueHelper.NormalizeInternalDate("1704067200000");

        Assert.Equal("2024-01-01T00:00:00Z", value);
    }

    [Fact]
    public void IsDateInRange_UsesActualDateTimeComparison()
    {
        Assert.True(DateValueHelper.IsDateInRange("2024-04-17T12:00:00Z", "2024-04-17", "2024-04-17"));
        Assert.True(DateValueHelper.IsDateInRange("2024-04-17T12:00:00Z", "2024-04-17T00:00:00Z", "2024-04-17T23:59:59Z"));
        Assert.False(DateValueHelper.IsDateInRange("2024-04-18T12:00:00Z", "2024-04-17", "2024-04-17"));
    }
}
