namespace LolStats.Models;

public class Match
{
    public string MatchId { get; set; } = string.Empty;
    public long GameCreation { get; set; }
    public int GameDuration  { get; set; }
    public int QueueId { get; set; }

    public List<Participant> Participants { get; set; } = [];



}