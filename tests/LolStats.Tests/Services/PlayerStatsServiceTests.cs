
using LolStats.Data;
using LolStats.DTOs;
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
    
}