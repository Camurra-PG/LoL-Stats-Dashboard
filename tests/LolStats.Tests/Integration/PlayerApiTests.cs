using System.Net;
using System.Net.Http.Json;
using LolStats.DTOs;
using LolStats.Tests.Fakes;

namespace LolStats.Tests.Integration;

public class PlayerApiTests : IDisposable
{
    private readonly LolStatsApiFactory _factory = new();
    private readonly HttpClient _client;

    public PlayerApiTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task GetStats_KnownPlayer_ReturnOkWithStats()
    {
        _factory.Riot.MatchIds = ["EUW1_1"];
        _factory.Riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000);

        var response = await _client.GetAsync("/api/players/Camurra/EUW/stats?count=5");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var stats = await response.Content.ReadFromJsonAsync<PlayerStatsDto>();
        Assert.NotNull(stats);
        Assert.Equal(1, stats.Games);
    }

    [Fact]
    public async Task GetStats_UnknownPlayer_ReturnsNotFound()
    {
        _factory.Riot.AccountExists = false;

        var response = await _client.GetAsync("/api/players/Gibts/Keine/Stats");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetStats_WithQueueAndCount_PassesThemToRiotClient()
    {
        await _client.GetAsync("/api/players/Camurra/EUW/stats?count=10&queueId=440");

        Assert.Equal(10, _factory.Riot.LastCount);
        Assert.Equal(440, _factory.Riot.LastQueueId);
    }

    [Fact]
    public async Task GetHistory_KnownPlayer_ReturnsOkWithHistory()
    {
        _factory.Riot.MatchIds = ["EUW1_1"];
        _factory.Riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000);

        var response = await _client.GetAsync("/api/players/Camurra/EUW/history?count=5");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var history = await response.Content.ReadFromJsonAsync<List<PlayerMatchDto>>();
        Assert.NotNull(history);


        var match = Assert.Single(history);
        Assert.Equal("EUW1_1", match.MatchId);
        Assert.Equal(1000, match.GameCreation);
    }

    [Fact]
    public async Task GetHistory_UnknownPlayer_ReturnsNotFound()
    {
        _factory.Riot.AccountExists = false;
        var response = await _client.GetAsync("/api/players/Gibts/Nicht/history");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task GetHistory_WithQueueAndCount_PassesThemToRiotClient()
    {
        await _client.GetAsync("/api/players/Camurra/EUW/history?count=7&queueId=420");

        Assert.Equal(7, _factory.Riot.LastCount);
        Assert.Equal(420, _factory.Riot.LastQueueId);
    }

    [Fact]
    public async Task GetMatches_KnownPlayer_ReturnsOkWithMatchIds()
    {
        _factory.Riot.MatchIds = ["EUW1_1", "EUW1_2"];
        
        var response = await _client.GetAsync("/api/players/Camurra/EUW/matches");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var matches = await response.Content.ReadFromJsonAsync<List<string>>();
        Assert.NotNull(matches);
        
        Assert.Equal(new[] { "EUW1_1", "EUW1_2" }, matches);
        
    }

    [Fact]
    public async Task GetMatches_UnknownPlayer_ReturnsNotFound()
    {
        _factory.Riot.AccountExists = false;
        var response = await _client.GetAsync("/api/players/Gibts/Nicht/matches");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetMatches_WithCount_PassesCountToRiotClient()
    {
        await _client.GetAsync("/api/players/Camurra/EUW/matches?count=7");
        Assert.Equal(7, _factory.Riot.LastCount);

    }

    [Fact]
    public async Task GetAccount_KnownPlayer_ReturnsOkWithAccountDto()
    {
        
        var response = await _client.GetAsync("/api/players/Camurra/EUW");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var account = await response.Content.ReadFromJsonAsync<AccountDto>();
        Assert.NotNull(account);
        Assert.Equal("puuid-123", account.Puuid);
        Assert.Equal("Camurra", account.GameName);
        Assert.Equal("EUW", account.TagLine);
        
    }

    [Fact]
    public async Task GetAccount_UnknownPlayer_ReturnsNotFound()
    {
        _factory.Riot.AccountExists = false;
        var response = await _client.GetAsync("/api/players/Gibts/Nicht");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
