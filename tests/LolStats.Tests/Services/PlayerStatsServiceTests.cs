
using LolStats.Data;
using LolStats.DTOs;
using LolStats.Models;
using LolStats.Services;
using LolStats.Tests.Fakes;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LolStats.Tests.Services;

public class PlayerStatsServiceTests : IDisposable
{
    
    private readonly SqliteConnection _connection;
    private readonly LolStatsDbContext _db;
    private readonly FakeRiotApiClient _riot;
    private readonly PlayerStatsService _service;

    private readonly AccountDto _account = new("puuid-123", "Camurra", "EUW");

    public PlayerStatsServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LolStatsDbContext>()
            .UseSqlite(_connection)
            .Options;
        
        _db = new LolStatsDbContext(options);
        _db.Database.EnsureCreated();
        
        _riot = new FakeRiotApiClient();
        var matchService = new MatchService(_riot, _db);
        _service = new PlayerStatsService(matchService);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetPlayerMatchesAsync_PlayerFoundByPuuid_ReturnsMatchWithCsSum()
    {
        _riot.MatchIds = ["EUW1_1"];
        _riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000);
        
        var result = await _service.GetPlayerMatchesAsync(_account, count:5);
        
        var match = Assert.Single(result);
        Assert.Equal("LeeSin", match.ChampionName);
        Assert.Equal(180, match.Cs);

    }

    [Fact]
    public async Task GetPlayerMatchesAsync_PuuidDiffersButNameMatches_FindsPlayer()
    {
        _riot.MatchIds = ["EUW1_1"];
        _riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000, puuid: "alte-puuid");
        
        var result = await _service.GetPlayerMatchesAsync(_account, count: 5);
        
        var match = Assert.Single(result);
        Assert.Equal("LeeSin", match.ChampionName);

    }

    [Fact]
    public async Task GetPlayerMatchesAsync_PlayerNotInMatch_SkipsMatch()
    {
        _riot.MatchIds = ["EUW1_1"];
        _riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000, puuid: "alte-puuid", gameName:"Fremder");
        
        var result = await _service.GetPlayerMatchesAsync(_account, count: 5);
        
        Assert.Empty(result);
        Assert.Equal(1, await _db.Matches.CountAsync());
    }

    [Fact]
    public async Task GetPlayerStatsAsync_MultipleChampions_GroupsAndSortsByGames()
    {

        _riot.MatchIds = ["EUW1_1", "EUW2_1", "EUW3_1"];
        _riot.Matches["EUW1_1"] = FakeRiotApiClient.CreateMatch("EUW1_1", gameCreation: 1000);
        _riot.Matches["EUW2_1"] = FakeRiotApiClient.CreateMatch("EUW2_1", gameCreation: 2000, championName: "Yasuo");
        _riot.Matches["EUW3_1"] = FakeRiotApiClient.CreateMatch("EUW3_1", gameCreation: 1000);

        var result = await _service.GetPlayerStatsAsync(_account, count: 5);
        
        Assert.Equal(3, result.Games);
        Assert.Equal(2, result.Champions.Count);
        
        Assert.Equal("LeeSin", result.Champions[0].ChampionName);
        Assert.Equal(2, result.Champions[0].Games);
        
        Assert.Equal("Yasuo", result.Champions[1].ChampionName);
        Assert.Equal(1, result.Champions[1].Games);
       
        
    }
    
}