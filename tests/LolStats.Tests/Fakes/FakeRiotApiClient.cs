using System.Runtime.InteropServices;
using LolStats.Clients;
using LolStats.DTOs;

namespace LolStats.Tests.Fakes;

public class FakeRiotApiClient : IRiotApiClient
{
    public List<string> MatchIds { get; set; } = [];
    public Dictionary<string, MatchDto> Matches { get; set; } = new();

    public List<string> RequestedMatchIds { get; } = [];

    public bool AccountExists { get; set; } = true;
    
    public int? LastQueueId { get; private set; }
    public int LastCount { get; private set; }

    public Task<AccountDto?> GetAccountAsync(string gameName, string tagLine)
    {
        if (!AccountExists)
        {
            return Task.FromResult<AccountDto?>(null);
        }
        
        var account = new AccountDto("puuid-123", gameName, tagLine);
        return Task.FromResult<AccountDto?>(account);
    }

    public Task<List<string>> GetMatchIdsAsync(string puuid, int count, int? queueId = null)
    {
        LastCount = count;
        LastQueueId = queueId;
        return Task.FromResult(MatchIds.Take(count).ToList());
    }

    public Task<MatchDto?> GetMatchAsync(string matchId)
    {
        RequestedMatchIds.Add(matchId);
        Matches.TryGetValue(matchId, out var match);
        return Task.FromResult(match);
    }
    public static MatchDto CreateMatch(string matchId, long gameCreation, string championName = "LeeSin", string puuid = "puuid-123", string gameName = "Camurra")
    {
        var participant = new ParticipantDto(
            Puuid: puuid,
            RiotIdGameName: gameName,
            RiotIdTagline: "EUW",
            ChampionName: championName,
            TeamPosition: "JUNGLE",
            TeamId: 100,
            Kills: 5,
            Deaths: 2,
            Assists: 7,
            Win: true,
            TotalMinionsKilled: 150,
            NeutralMinionsKilled: 30,
            GoldEarned: 10000,
            TotalDamageDealtToChampions: 20000,
            VisionScore: 25);

        return new MatchDto(
            new MetadataDto(matchId),
            new InfoDto(
                GameCreation: gameCreation,
                GameDuration: 1800,
                QueueId: 420,
                Participants: [participant]));
    }
}