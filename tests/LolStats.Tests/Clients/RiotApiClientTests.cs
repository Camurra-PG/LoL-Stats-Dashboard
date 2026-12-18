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

}