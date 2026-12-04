using System;
using Xunit;

public class GeoMathTests
{
    [Fact]
    public void DistanceNm_SamePoint_ReturnsZero()
    {
        double dist = GeoMath.DistanceNm(44.1733, 28.6383, 44.1733, 28.6383);
        Assert.Equal(0, dist, precision: 6);
    }

    [Fact]
    public void DistanceNm_OneDegreeLatitude_IsApproximatelySixtyNm()
    {
        // 1 degree of latitude is ~60 nautical miles anywhere on Earth.
        double dist = GeoMath.DistanceNm(44.0, 28.0, 45.0, 28.0);
        Assert.InRange(dist, 59.5, 60.5);
    }

    [Fact]
    public void DistanceNm_IsSymmetric()
    {
        double ab = GeoMath.DistanceNm(44.17, 28.65, 43.20, 27.91);
        double ba = GeoMath.DistanceNm(43.20, 27.91, 44.17, 28.65);
        Assert.Equal(ab, ba, precision: 6);
    }

    [Fact]
    public void SpeedKnots_ValidElapsed_ComputesCorrectly()
    {
        double speed = GeoMath.SpeedKnots(30.0, TimeSpan.FromMinutes(30));
        Assert.Equal(60.0, speed, precision: 6);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void SpeedKnots_ZeroOrNegativeElapsed_ReturnsZero(int seconds)
    {
        double speed = GeoMath.SpeedKnots(10.0, TimeSpan.FromSeconds(seconds));
        Assert.Equal(0, speed);
    }
}
