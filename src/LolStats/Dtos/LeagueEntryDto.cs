namespace LolStats.DTOs;

public record LeagueEntryDto(
    string QueueType,
    string Tier,
    string Rank,
    int LeaguePoints,
    int Wins,
    int Losses
);