using System.Runtime.InteropServices;
using LolStats.Clients;
using LolStats.DTOs;

namespace LolStats.Tests.Fakes;

public class FakeRiotApiClient : IRiotApiClient
{
    public List<string> MatchIds { get; set; } = [];
    public Dictionary<string, MatchDto> Matches { get; set; } = new();

    public List<string> RequestedMatchIds { get; } = [];

    public Task<AccountDto?> GetAccountAsync(string gameName, string tagLine)
    {
        var account = new AccountDto("puuid-123", gameName, tagLine);
        return Task.FromResult<AccountDto?>(account);
    }

    public Task<List<string>> GetMatchIdsAsync(string puuid, int count, int? queueId = null)
    {
        return Task.FromResult(MatchIds.Take(count).ToList());
    }

    public Task<MatchDto?> GetMatchAsync(string matchId)
    {
        RequestedMatchIds.Add(matchId);
        Matches.TryGetValue(matchId, out var match);
        return Task.FromResult(match);
    }
}