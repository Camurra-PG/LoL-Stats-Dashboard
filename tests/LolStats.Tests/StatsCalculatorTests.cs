using LolStats.DTOs;
using LolStats.Services;

namespace LolStats.Tests;

public class StatsCalculatorTests


{
    private static PlayerMatchDto CreateMatch(
        int kills, int deaths, int assists, bool win, int cs, int durationSeconds)
    {
        return new PlayerMatchDto(
            MatchId: "TEST",
            GameCreation: 0,
            GameDuration: durationSeconds,
            QueueId: 420,
            ChampionName: "LeeSin",
            TeamPosition: "JUNGLE",
            Kills: kills,
            Deaths: deaths,
            Assists: assists,
            Win: win,
            Cs: cs,
            CsPerMinute: 0,
            Kda: 0);
    }

    [Fact]
    public void CalculateKda_NormalGame_ReturnsKda()
    {
        int kills = 10;
        int deaths = 5;
        int assists = 5;

        double kda = StatsCalculator.CalculateKda(kills, deaths, assists);
        Assert.Equal(3.0, kda);
    }

    [Fact]
    public void CalculateKda_ZeroDeaths_ReturnsKda()
    {
        double kda = StatsCalculator.CalculateKda(5, 0, 5);

        Assert.Equal(10.0, kda);
    }

    [Theory]
    [InlineData(7, 3, 8, 5.0)]
    [InlineData(1, 3, 1, 0.67)]
    [InlineData(0, 0, 0, 0.0)]
    public void CalculateKda_Various_Values_ReturnsRoundedResult(int kills, int deaths, int assists, double expected)
    {
        double kda = StatsCalculator.CalculateKda(kills, deaths, assists);
        Assert.Equal(expected, kda);
    }

    [Fact]
    public void CalculateCsPerMinute_ZeroDuration_ReturnsZero()
    {
        double csPerMinute = StatsCalculator.CalculateCsPerMinute(50, 0);
        Assert.Equal(0, csPerMinute);
    }

    [Fact]
    public void CalculateCsPerMinute_ThirtyMinuteGame_ReturnsRoundedValue()
    {
        double csPerMinute = StatsCalculator.CalculateCsPerMinute(100, 1800);
        Assert.Equal(3.33, csPerMinute);
    }

    [Fact]
    public void Summarize_NoMatches_ReturnAllZero()
    {
        var summary = StatsCalculator.Summarize(new List<PlayerMatchDto>());
        
        Assert.Equal(0, summary.Games);
        Assert.Equal(0, summary.Kda);
        Assert.Equal(0, summary.Winrate);
    }

    [Fact]
    public void Summarize_TwoMatches_CalculatesTotalsAndAverages()
    {
        var matches = new List<PlayerMatchDto>
        {
            CreateMatch(10, 2, 5, true, 180, durationSeconds: 1800),
            CreateMatch(2, 4, 3, false, 150, 1200),
        };

        var summary = StatsCalculator.Summarize(matches);
        
        Assert.Equal(2, summary.Games);
        Assert.Equal(1, summary.Wins);
        Assert.Equal(50, summary.Winrate);
        Assert.Equal(6.00, summary.AvgKills);
        Assert.Equal(3.00, summary.AvgDeaths);
        Assert.Equal(4.00, summary.AvgAssists);
        Assert.Equal(3.33, summary.Kda);
        Assert.Equal(6.60, summary.CsPerMinute);

    }
}