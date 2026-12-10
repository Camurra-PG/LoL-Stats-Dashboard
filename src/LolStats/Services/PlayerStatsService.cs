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
    
}