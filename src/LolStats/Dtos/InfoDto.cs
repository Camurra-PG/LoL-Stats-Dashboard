namespace LolStats.DTOs;


public record InfoDto(long GameCreation, int GameDuration, int QueueId, List<ParticipantDto> Participants);