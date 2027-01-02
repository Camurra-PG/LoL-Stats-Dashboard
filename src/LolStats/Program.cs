using System.Reflection.Metadata.Ecma335;
using LolStats.Clients;
using LolStats.Data;
using LolStats.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var riotApiKey = builder.Configuration["Riot:ApiKey"]
    ?? throw new InvalidOperationException("Riot:ApiKey is missing. Please insert it with 'dotnet user-secrets set'.");

builder.Services.AddHttpClient<IRiotApiClient, RiotApiClient>(client =>
{
    client.BaseAddress = new Uri("https://europe.api.riotgames.com/");
    client.DefaultRequestHeaders.Add("X-Riot-Token", riotApiKey);
});

builder.Services.AddHttpClient<IRiotLeagueClient, RiotLeagueClient>(client =>
{
    client.BaseAddress = new Uri("https://euw1.api.riotgames.com/");
    client.DefaultRequestHeaders.Add("X-Riot-Token", riotApiKey);
});

builder.Services.AddDbContext<LolStatsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LolStats")));

builder.Services.AddScoped<MatchService>();
builder.Services.AddScoped<PlayerStatsService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LolStatsDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "LolStats API");
    });
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();

public partial class Program { }
