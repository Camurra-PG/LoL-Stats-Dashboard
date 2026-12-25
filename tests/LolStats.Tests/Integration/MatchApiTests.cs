using System.Net;
using System.Net.Http.Json;
using LolStats.DTOs;
using LolStats.Tests.Fakes;

namespace LolStats.Tests.Integration;

public class MatchApiTests : IDisposable
{
    
    private readonly LolStatsApiFactory _factory = new();
    private readonly HttpClient _client;

    public MatchApiTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task GetMatch_KnownMatchId_ReturnsMatchDto()
    {
        _factory.Riot.MatchIds = ["EUW1_1"];
        _factory.Riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000);

        var response = await _client.GetAsync("/api/matches/EUW1_1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var match = await response.Content.ReadFromJsonAsync<MatchDto>();
        Assert.NotNull(match);
        Assert.Equal("EUW1_1", match.Metadata.MatchId);
        Assert.Equal(1000, match.Info.GameCreation);
        Assert.Equal(1800, match.Info.GameDuration);
        Assert.Equal(420, match.Info.QueueId);
        
    }

    [Fact]
    public async Task GetMatch_UnknownMatchId_ReturnsNotFound()
    {

        var response = await _client.GetAsync("/api/matches/NotFound");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        
    }
    
}