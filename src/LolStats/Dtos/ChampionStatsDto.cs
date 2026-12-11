namespace LolStats.DTOs;

public record ChampionStatsDto(
    string ChampionName,
    int Games,
    int Wins,
    int Losses,
    double Winrate,
    double Kda,
    double CsPerMinute
);

    