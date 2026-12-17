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
        double csPerMinute = StatsCalculator.CalculateCsPerMinute(cs, match.GameDuration);
        double kda = StatsCalculator.CalculateKda(me.Kills, me.Deaths, me.Assists);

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

        var summary = StatsCalculator.Summarize(matches);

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
        var summary = StatsCalculator.Summarize(matches);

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