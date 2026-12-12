using LolStats.DTOs;
using LolStats.Models;

namespace LolStats.Services;

public class PlayerStatsService
{
    private readonly MatchService _matchService;

    public PlayerStatsService(MatchService matchService)
    {
        _matchService = matchService;
    }

    private record StatsSummary(
        int Games,
        int Wins,
        int Losses,
        double Winrate,
        double AvgKills,
        double AvgDeaths,
        double AvgAssists,
        double Kda,
        double CsPerMinute);

    private static StatsSummary CalculateSummary(List<PlayerMatchDto> matches)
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
        double totalMinutes = matches.Sum(m => m.GameDuration) / 60.0;

        return new StatsSummary(
            Games: games,
            Wins: wins,
            Losses: games - wins,
            Winrate: Math.Round((double)wins / games * 100, 2),
            AvgKills: Math.Round((double)totalKills / games, 2),
            AvgDeaths: Math.Round((double)totalDeaths / games, 2),
            AvgAssists: Math.Round((double)totalAssists / games, 2),
            Kda: Math.Round((double)(totalKills + totalAssists) / Math.Max(totalDeaths, 1), 2),
            CsPerMinute: Math.Round(totalCs / totalMinutes, 2));
    }

    public async Task<List<PlayerMatchDto>> GetPlayerMatchesAsync(AccountDto account, int count, int? queueId = null)
    {
        var matches = await _matchService.GetRecentMatchesAsync(account.Puuid, count, queueId);
        var result = new List<PlayerMatchDto>();

        foreach (var match in matches)
        {
            var me = FindPlayer(match, account);
            if (me == null)
            {
                continue;
            }

            result.Add(ToPlayerMatchDto(match, me));
        }

        return result;
    }

    private static Participant? FindPlayer(Match match, AccountDto account)
    {
        return match.Participants.FirstOrDefault(p => p.Puuid == account.Puuid)
               ?? match.Participants.FirstOrDefault(p =>
                   p.RiotIdGameName == account.GameName && p.RiotIdTagline == account.TagLine);
    }

    private static PlayerMatchDto ToPlayerMatchDto(Match match, Participant me)
    {
        int cs = me.NeutralMinionsKilled + me.TotalMinionsKilled;
        double csPerMinute = Math.Round((double)cs / (match.GameDuration / 60.0), 2);
        double kda = Math.Round((double)(me.Kills + me.Assists) / Math.Max(me.Deaths, 1), 2);

        return new PlayerMatchDto(
            match.MatchId,
            match.GameCreation,
            match.GameDuration,
            match.QueueId,
            me.ChampionName,
            me.TeamPosition,
            me.Kills,
            me.Deaths,
            me.Assists,
            me.Win,
            cs,
            csPerMinute,
            kda
        );
    }

    public async Task<PlayerStatsDto> GetPlayerStatsAsync(AccountDto account, int count, int? queueId = null)
    {
        var matches = await GetPlayerMatchesAsync(account, count, queueId);

        var summary = CalculateSummary(matches);

        var champions = matches
            .GroupBy(m => m.ChampionName)
            .Select(group => ToChampionStats(group.Key, group.ToList()))
            .OrderByDescending(c => c.Games)
            .ToList();

        return new PlayerStatsDto(
            GameName: account.GameName,
            TagLine: account.TagLine,
            Games: summary.Games,
            Wins: summary.Wins,
            Losses: summary.Losses,
            Winrate: summary.Winrate,
            AvgKills: summary.AvgKills,
            AvgDeaths: summary.AvgDeaths,
            AvgAssists: summary.AvgAssists,
            Kda: summary.Kda,
            AvgCsPerMinute: summary.CsPerMinute,
            Champions: champions);
    }

    private static ChampionStatsDto ToChampionStats(string championName, List<PlayerMatchDto> matches)
    {
        var summary = CalculateSummary(matches);

        return new ChampionStatsDto(
            ChampionName: championName,
            Games: summary.Games,
            Wins: summary.Wins,
            Losses: summary.Losses,
            Winrate: summary.Winrate,
            Kda: summary.Kda,
            CsPerMinute: summary.CsPerMinute);
        
    }
}