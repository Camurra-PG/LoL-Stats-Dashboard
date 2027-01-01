export interface ChampionStats {
    championName: string;
    games: number;
    wins: number;
    losses: number;
    winrate: number;
    winners: number;
    kda: number;
    csPerMinute: number;
}
export interface PlayerStats {
    gameName: string;
    tagLine: string;
    games: number;
    wins: number;
    losses: number;
    winrate: number;
    avgKills: number;
    avgDeaths: number;
    avgAssists: number;
    kda: number;
    avgCsPerMinute: number;
    champions: ChampionStats[];
}
export interface PlayerMatch {
    matchId: string;
    gameCreation: number;
    gameDuration: number;
    queueId: number;
    championName: string;
    teamPosition: string;
    kills: number;
    deaths: number;
    assists: number;
    win: boolean;
    cs: number;
    csPerMinute: number;
    kda: number;
}