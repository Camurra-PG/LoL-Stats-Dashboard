namespace LolStats.DTOs;

public record PlayerMatchDto(
    string MatchId,
    long GameCreation,
    int GameDuration,
    int QueueId,
    string ChampionName,
    string TeamPosition,
    int Kills,
    int Deaths,
    int Assists,
    bool Win,
    int Cs,
    double CsPerMinute,
    double Kda
);