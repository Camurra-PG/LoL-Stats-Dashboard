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

}