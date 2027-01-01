import type { PlayerMatch } from '../types'

interface MatchListProps {
    matches: PlayerMatch[]
}
function formatDuration(totalSeconds: number): string {
    const minutes = Math.floor(totalSeconds / 60)
    const seconds = totalSeconds % 60
    return `${minutes}:${String(seconds).padStart(2, '0')}`
}
function MatchList ({ matches }: MatchListProps) {
    return (
        <section>
            <h2>Letzte Spiele</h2>
            <div className="match-list">
                {matches.map((match) => (
                    <div key={match.matchId} className={`match-row ${match.win ? 'win' : 'loss'}`}>
                        <span className="match-result">{match.win ? 'Sieg' : 'Niederlage'}</span>
                        <span className="match-champ">{match.championName}</span>
                        <span className="match-kda">{match.kills} / {match.deaths} / {match.assists}</span>
                        <span className="match-meta">{match.csPerMinute} CS/min</span>
                        <span className="match-meta">{formatDuration(match.gameDuration)}</span>
                    </div>
                ))}
            </div>
        </section>
    )
}
export default MatchList