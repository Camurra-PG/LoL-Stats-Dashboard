using LolStats.DTOs;

namespace LolStats.Clients;

public class RiotLeagueClient : IRiotLeagueClient
{
    private readonly HttpClient _httpClient;
    
    public RiotLeagueClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<LeagueEntryDto>> GetLeagueEntriesAsync(string puuid)
    {
        var url = $"lol/league/v4/entries/by-puuid/{puuid}";

        var response = await _httpClient.GetAsync(url);
        
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<LeagueEntryDto>>() ?? [];
    
    }
    
}