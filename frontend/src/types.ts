export interface ChampionStats {
    championName: string;
    games: number;
    wins: number;
    loses: number;
    winners: number;
    kda: number;
    csPerMinutes: number;
}
export interface PlayerStats {
    gameName: string;
    tagLine: string;
    games: number;
    wins: number;
    loses: number;
    winrate: number;
    avgKills: number;
    avgDeaths: number;
    avgAssists: number;
    kda: number;
    avgCsPerMinutes: number;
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
    csPerMinutes: number;
    kda: number;
}