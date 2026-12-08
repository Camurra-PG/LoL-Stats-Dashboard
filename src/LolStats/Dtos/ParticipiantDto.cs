namespace LolStats.DTOs;


    public record ParticipantDto(string Puuid, 
        string RiotIdGameName, 
        string RiotIdTagline, 
        string ChampionName, 
        string Teamposition,
        int TeamId, 
        int Kills, 
        int Deaths, 
        int Assists, 
        bool Win, 
        int TotalMinionsKilled, 
        int NeutralMinionsKilled, 
        int GoldEarned, 
        int TotalDamageDealtToChampions, 
        int VisionScore);
