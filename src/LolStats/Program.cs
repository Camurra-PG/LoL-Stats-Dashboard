using System.Reflection.Metadata.Ecma335;
using LolStats.Clients;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var riotApiKey = builder.Configuration["Riot:ApiKey"]
    ?? throw new InvalidOperationException("Riot:ApiKey is missing. Please insert it with 'dotnet user-secrets set'.");

builder.Services.AddHttpClient<RiotApiClient>(client =>
{
    client.BaseAddress = new Uri("https://europe.api.riotgames.com/");
    client.DefaultRequestHeaders.Add("X-Riot-Token", riotApiKey);
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
