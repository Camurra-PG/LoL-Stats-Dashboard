namespace LolStats.DTOs;

public record PlayerStatsDto
(
    string GameName,
    string TagLine,
    int Games,
    int Wins,
    int Losses,
    double Winrate, 
    double AvgKills,
    double AvgDeaths,
    double AvgAssists,
    double Kda,
    double AvgCsPerMinute,
    List<ChampionStatsDto> Champions);