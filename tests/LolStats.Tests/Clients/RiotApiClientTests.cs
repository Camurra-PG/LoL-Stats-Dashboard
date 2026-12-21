using System.Net;
using LolStats.Clients;

namespace LolStats.Tests.Clients;

public class RiotApiClientTests
{
    private static RiotApiClient CreateClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://riot.test/")
            }
            ;
        return new RiotApiClient(httpClient);
    }

    [Fact]
    public async Task GetMatchIdsAsync_WithQueueId_AddsQueueParamaeter()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "[]");
        var client = CreateClient(handler);

        await client.GetMatchIdsAsync("puuid-123", count: 10, queueId: 420);
        string query = handler.LastRequest!.RequestUri!.Query;
        Assert.Contains("queue=420", query);
        Assert.DoesNotContain("queueId", query);
    }

    [Fact]
    public async Task GetMatchIdAsync_WithoutQueueId()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, responseBody: "[]");
        var client = CreateClient(handler);

        await client.GetMatchIdsAsync("puuid-123", count: 10, queueId: null);
        string query = handler.LastRequest!.RequestUri!.Query;
        Assert.DoesNotContain("queue", query);
        Assert.Contains("count=10", query); 
    }
    [Fact]
    public async Task GetMatchIdsAsync_WithPuuid_PutsPuuidInPath()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "[]");
        var client = CreateClient(handler);

        await client.GetMatchIdsAsync("puuid-123", count: 10);

        string path = handler.LastRequest!.RequestUri!.AbsolutePath;
        Assert.Equal("/lol/match/v5/matches/by-puuid/puuid-123/ids", path);
    }
    [Fact]
    public async Task GetMatchAsync_WithNotFoundStatusCode()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.NotFound);
        var client = CreateClient(handler);

        var match = await client.GetMatchAsync("EUW1_123");
        
        Assert.Null(match);


    }

    [Fact]
    public async Task GetMatchAsync_WithMatchId_PutsMatchIdInPath()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "{}");
        var client = CreateClient(handler);
        
        await client.GetMatchAsync("EUW1_123");

        var path = handler.LastRequest!.RequestUri!.AbsolutePath;
        Assert.Equal($"/lol/match/v5/matches/EUW1_123", path);

    }

    [Fact]
    public async Task GetMatchAsync_WithMatchId_PutsIntoJson()
    {
        var json = """
                              {
                                "metadata": { "matchId": "EUW1_123" },
                                "info": {
                                  "gameCreation": 1700000000000,
                                  "gameDuration": 1800,
                                  "queueId": 420,
                                  "participants": [
                                    { "puuid": "puuid-123", "championName": "LeeSin", "kills": 7, "deaths": 3, "assists": 8, "win": true }
                                  ]
                                }
                              }
                              """;
        
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, json);
        var client = CreateClient(handler);
        
        var match = await client.GetMatchAsync("EUW1_123");
        Assert.NotNull(match);
        Assert.Equal("EUW1_123", match.Metadata.MatchId);
        Assert.Equal(420, match.Info.QueueId);
        Assert.Equal(1800, match.Info.GameDuration);

        var participant = Assert.Single(match.Info.Participants);
        Assert.Equal("LeeSin", participant.ChampionName);
        Assert.Equal(7, participant.Kills);
        Assert.True(participant.Win);
        
    }
    
    [Fact]
    public async Task GetMatchAsync_ServerError_ThrowsHttpRequestException()
    {
        var handler = new FakeHttpMessageHandler(HttpStatusCode.InternalServerError);
        var client = CreateClient(handler);

        await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetMatchAsync("EUW1_123"));
    }

}