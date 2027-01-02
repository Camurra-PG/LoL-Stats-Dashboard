using LolStats.DTOs;

namespace LolStats.Services;

public record StatsSummary(
    int Games,
    int Wins,
    int Losses,
    double Winrate,
    double AvgKills,
    double AvgDeaths,
    double AvgAssists,
    double Kda,
    double CsPerMinute);


public class StatsCalculator
{
    public static double CalculateKda(int kills, int deaths, int assists)
    {
        return Math.Round((double)(kills + assists) / Math.Max(deaths, 1), 2);
    }

    public static double CalculateWinrate(int wins, int games)
    {
        if (games == 0)
        {
            return 0.0;
        }
        return Math.Round((double)wins / games * 100, 2);
    }

    public static double CalculateCsPerMinute(int cs, int gameDurationSeconds) 
    {
        if (gameDurationSeconds == 0)
        {
            return 0;
        }
        return Math.Round(cs / (gameDurationSeconds / 60.0), 2);
    }

    public static StatsSummary Summarize(List<PlayerMatchDto> matches)
    {
        int games = matches.Count;

        if (games == 0)
        {
            return new StatsSummary(0, 0, 0, 0, 0, 0, 0, 0, 0);
        }

        int wins = matches.Count(m => m.Win);
        int totalKills = matches.Sum(m => m.Kills);
        int totalDeaths = matches.Sum(m => m.Deaths);
        int totalAssists = matches.Sum(m => m.Assists);
        int totalCs = matches.Sum(m => m.Cs);
        int totalSeconds = matches.Sum(m => m.GameDuration);
        
        return new StatsSummary(
            Games: games,
            Wins: wins,
            Losses: games - wins,
            Winrate: CalculateWinrate(wins, games),
            AvgKills: Math.Round((double)totalKills / games, 2),
            AvgDeaths: Math.Round((double)totalDeaths / games, 2),
            AvgAssists: Math.Round((double)totalAssists / games, 2),
            Kda: CalculateKda(totalKills, totalDeaths, totalAssists),
            CsPerMinute: CalculateCsPerMinute(totalCs, totalSeconds));
    } 
}

