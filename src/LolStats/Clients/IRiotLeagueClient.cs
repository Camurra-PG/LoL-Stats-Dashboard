using LolStats.DTOs;

namespace LolStats.Clients;

public interface IRiotLeagueClient
{
    Task<List<LeagueEntryDto>> GetLeagueEntriesAsync(string puuid);
}