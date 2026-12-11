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

    public async Task<List<PlayerMatchDto>> GetPlayerMatchesAsync(AccountDto account, int count)
    {
        var matches = await _matchService.GetRecentMatchesAsync(account.Puuid, count);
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
        double csPerMinute = Math.Round((double) cs / (match.GameDuration / 60.0), 2);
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

    public async Task<PlayerStatsDto> GetPlayerStatsAsync(AccountDto account, int count)
    {
        var matches = await GetPlayerMatchesAsync(account, count);

        if (matches.Count == 0)
        {
            return new PlayerStatsDto(account.GameName, account.TagLine, 0, 0, 0, 0, 0, 0, 0, 0, 0,[]);
        }
        int games = matches.Count;
        int wins = matches.Count(m => m.Win);
        int losses = games - wins;
        int totalKills = matches.Sum(m => m.Kills);
        int totalDeaths = matches.Sum(m => m.Deaths);
        int totalAssists = matches.Sum(m => m.Assists);
        
        int totalCs = matches.Sum(m => m.Cs);
        double totalMinutes = matches.Sum(m => m.GameDuration) / 60.0;

        double winRate = (double) wins / games * 100;
        double kda = (double)(totalKills + totalAssists) / Math.Max(totalDeaths, 1);
        double csPerMinute = totalCs / totalMinutes;

        double avgKills = (double) totalKills / games;
        double avgDeaths = (double) totalDeaths / games;
        double avgAssists = (double) totalAssists / games;
        
        var champions = matches
            .GroupBy(m => m.ChampionName)
            .Select(group => ToChampionStats(group.Key, group.ToList()))
            .OrderByDescending(c  => c.Games)
            .ToList();

        return new PlayerStatsDto(
            GameName: account.GameName,
            TagLine: account.TagLine,
            Games: games,
            Wins: wins,
            Losses: losses,
            Winrate: winRate,
            AvgKills: avgKills,
            AvgDeaths: avgDeaths,
            AvgAssists: avgAssists,
            Kda: Math.Round(kda, 2),
            AvgCsPerMinute: Math.Round(csPerMinute,2),
            Champions: champions);
    }

    private static ChampionStatsDto ToChampionStats(string championName, List<PlayerMatchDto> matches)
    {
        int games = matches.Count;                 
        int wins = matches.Count(m => m.Win);       
        int losses = games - wins;
        int totalKills = matches.Sum(m => m.Kills);
        int totalDeaths = matches.Sum(m => m.Deaths);
        int totalAssists = matches.Sum(m => m.Assists);
        
        int totalCs = matches.Sum(m => m.Cs);
        double kda = (double)(totalKills + totalAssists) / Math.Max(totalDeaths, 1);
        double totalMinutes = matches.Sum(m => m.GameDuration) / 60.0;
        
        double winRate = (double) wins / games * 100;
        double csPerMinute = totalCs / totalMinutes;

        return new ChampionStatsDto(championName, games, wins, losses, Math.Round(winRate, 2), Math.Round(kda, 2), Math.Round(csPerMinute,2));
       
    }

    
    
    
}