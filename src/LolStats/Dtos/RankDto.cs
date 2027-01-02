namespace LolStats.DTOs;

public record RankDto(
    string QueueType,
    string Tier,
    string Division,
    int LeaguePoints,
    int Wins,
    int Losses,
    int Games,
    double Winrate
    );