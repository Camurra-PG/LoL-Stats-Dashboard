using LolStats.Clients;
using LolStats.Tests.Fakes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LolStats.Tests.Integration;

public class LolStatsApiFactory : WebApplicationFactory<Program>
{

    private readonly string _dbPath =
        Path.Combine(Path.GetTempPath(), $"lolstats-test-{Guid.NewGuid()}.db");

    public FakeRiotApiClient Riot { get; } = new();

    public LolStatsApiFactory()
    {
        Environment.SetEnvironmentVariable("Riot__ApiKey", "test-key");
    } 

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:LolStats", $"Data Source={_dbPath}");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IRiotApiClient>();
            services.AddSingleton<IRiotApiClient>(Riot);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}