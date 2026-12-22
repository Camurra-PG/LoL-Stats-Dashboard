using LolStats.DTOs;

namespace LolStats.Clients;

public interface IRiotApiClient
{
    Task<AccountDto?> GetAccountAsync(string gameName, string tagLine);
    Task<List<string>> GetMatchIdsAsync(string puuid, int count, int? queue = null);
    Task<MatchDto?> GetMatchAsync(string matchId);
}