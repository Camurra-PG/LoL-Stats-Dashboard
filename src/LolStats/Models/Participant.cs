namespace LolStats.Models;

public class Participant
{
    public int Id { get; set; }
    public string MatchId { get; set; } = string.Empty;
    
    public string PuuId { get; set; } = string.Empty;
    public string RiotIdGameName { get; set; } =  string.Empty;
    public string RiotIdTagline { get; set; } = string.Empty;
    public string ChampionName { get; set; } = string.Empty;
    public string TeamPosition { get; set; } = string.Empty;
    public int TeamId { get; set; }
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    public bool Win { get; set; }
    public int TotalMinionsKilled { get; set; }
    public int NeutralMinionsKilled { get; set; }
    public int GoldEarned { get; set; }
    public int TotalDamageDealtToChampions { get; set; }
    public int VisionScore { get; set; }
    
    
    
}