using LolStats.Data;
using LolStats.Services;
using LolStats.Tests.Fakes;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using LolStats.Models;

namespace LolStats.Tests.Services;

public class MatchServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly LolStatsDbContext _db;
    private readonly FakeRiotApiClient _riot;
    private readonly MatchService _service;

    public MatchServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LolStatsDbContext>()
            .UseSqlite(_connection)
            .Options;
        
        _db = new LolStatsDbContext(options);
        _db.Database.EnsureCreated();
        
        _riot = new FakeRiotApiClient();
        _service = new MatchService(_riot, _db);

    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetRecentMatchesAsync_NoMatchesAtRiot_ReturnsEmptyList()
    {
        var matches = await _service.GetRecentMatchesAsync("puuid-123", count: 5);
        
        Assert.Empty(matches);
    }

    [Fact]
    public async Task GetRecentMatchesAsync_NewMatches_FetchesAndSavesThem()
    {
        _riot.MatchIds = ["EUW_1", "EUW_2"];
        _riot.Matches["EUW_1"] = FakeRiotApiClient.CreateMatch("EUW_1", gameCreation: 1000);
        _riot.Matches["EUW_2"] = FakeRiotApiClient.CreateMatch("EUW_2", gameCreation: 2000);
        
        var matches = await _service.GetRecentMatchesAsync("puuid-123", 5);
        
        Assert.Equal(2, matches.Count);
        Assert.Equal(2, _riot.RequestedMatchIds.Count);
        Assert.Equal(2, await _db.Matches.CountAsync());
    }

    [Fact]
    public async Task GetRecentMatchesAsync_MatchAlreadyInDatabase_OnlyFetchesMissingMatch()
    {
        _db.Matches.Add(new Match
        {
            MatchId = "EUW1_1",
            GameCreation = 1000,
            GameDuration = 1800,
            QueueId = 420
        });
        await _db.SaveChangesAsync();
        
        _riot.MatchIds = ["EUW1_1", "EUW1_2"];
        _riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000);
        _riot.Matches["EUW1_2"] = FakeRiotApiClient.CreateMatch("EUW1_2", gameCreation: 1000);
        
        var matches = await _service.GetRecentMatchesAsync("puuid-123", 5);
        
        var requested = Assert.Single(_riot.RequestedMatchIds);
        Assert.Equal("EUW1_2", requested);
        Assert.Equal(2, matches.Count);
        
    }
    
}
