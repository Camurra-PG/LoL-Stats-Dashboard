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
}