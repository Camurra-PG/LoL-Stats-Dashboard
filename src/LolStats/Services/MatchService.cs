using LolStats.Clients;
using LolStats.Data;
using LolStats.DTOs;
using LolStats.Models;
using Microsoft.EntityFrameworkCore;

namespace LolStats.Services;

public class MatchService
{
    private readonly IRiotApiClient _riotApiClient;
    private readonly LolStatsDbContext _db;

    public MatchService(IRiotApiClient riotApiClient, LolStatsDbContext db)
    {
        _riotApiClient = riotApiClient;
        _db = db;
    }

    private static Match MapToEntity(MatchDto dto)
    {
        var match = new Match
        {
            MatchId = dto.Metadata.MatchId,
            GameCreation = dto.Info.GameCreation,
            GameDuration = dto.Info.GameDuration,
            QueueId = dto.Info.QueueId,
        };

        foreach (var p in dto.Info.Participants)
        {
            var participant = new Participant
            {
                Puuid = p.Puuid,
                RiotIdGameName = p.RiotIdGameName,
                RiotIdTagline = p.RiotIdTagline,
                ChampionName = p.ChampionName,
                TeamPosition = p.TeamPosition,
                TeamId = p.TeamId,
                Kills = p.Kills,
                Deaths = p.Deaths,
                Assists = p.Assists,
                Win = p.Win,
                TotalMinionsKilled = p.TotalMinionsKilled,
                NeutralMinionsKilled = p.NeutralMinionsKilled,
                GoldEarned = p.GoldEarned,
                TotalDamageDealtToChampions =  p.TotalDamageDealtToChampions,
                VisionScore = p.VisionScore
            };
            match.Participants.Add(participant);
        }
        return match;
        
    }

    public async Task<List<Match>> GetRecentMatchesAsync(string puuid, int count, int? queueId = null)
    {
        var matchIds = await _riotApiClient.GetMatchIdsAsync(puuid, count, queueId);

        var existingIds = await _db.Matches
            .Where(m => matchIds.Contains(m.MatchId))
            .Select(m => m.MatchId)
            .ToListAsync();

        var missingIds = matchIds.Except(existingIds).ToList();

        foreach (var matchId in missingIds)
        {
            var dto = await _riotApiClient.GetMatchAsync(matchId);
            if (dto == null)
            {
                continue;
            }
            var match = MapToEntity(dto);
            _db.Matches.Add(match);

            
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();
        }
        
        return await _db.Matches
            .Include(m => m.Participants)
            .Where(m => matchIds.Contains(m.MatchId))
            .OrderByDescending(m => m.GameCreation)
            .ToListAsync();
    }
    
}