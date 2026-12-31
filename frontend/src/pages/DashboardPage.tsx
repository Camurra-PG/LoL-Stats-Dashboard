import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import type { PlayerMatch, PlayerStats } from '../types'

// Hilfsfunktion: 1694 Sekunden → "28:14"
function formatDuration(totalSeconds: number): string {
    const minutes = Math.floor(totalSeconds / 60)
    const seconds = totalSeconds % 60
    return `${minutes}:${String(seconds).padStart(2, '0')}`
}

function DashboardPage() {
    const [searchParams] = useSearchParams()
    const gameName = searchParams.get('gameName') ?? ''
    const tagLine = searchParams.get('tagLine') ?? ''

    // Drei Boxen
    const [stats, setStats] = useState<PlayerStats | null>(null)
    const [matches, setMatches] = useState<PlayerMatch[]>([])
    const [error, setError] = useState('')
    const [queueId, setQueueId] = useState('')
    const [count, setCount] = useState('10')

    useEffect(() => {
        async function loadData() {
            setError('')

            const baseUrl = `/api/players/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}`
            
            const query = new URLSearchParams( {count} )
            if (queueId !== '') {
                query.append('queueId', queueId)
            }

            // Statistiken
            const statsResponse = await fetch(`${baseUrl}/stats?${query}`)
            if (statsResponse.status === 404) {
                setError('Spieler nicht gefunden')
                return
            }
            if (!statsResponse.ok) {
                setError('Fehler beim Laden')
                return
            }
            setStats(await statsResponse.json())

            // Letzte Spiele
            const historyResponse = await fetch(`${baseUrl}/history?${query}`)
            if (historyResponse.ok) {
                setMatches(await historyResponse.json())
            }
        }

        loadData()
    }, [gameName, tagLine, queueId, count])

    // Teil 3: anzeigen
    if (error) {
        return (
            <main className="dashboard">
                <h1>{error}</h1>
            </main>
        )
    }

    if (stats === null) {
        return (
            <main className="dashboard">
                <h1>Lädt …</h1>
            </main>
        )
    }

    const championCount = stats.champions.length

    return (
        <main className="dashboard">
            <section className="player">
                <h1>{stats.gameName} #{stats.tagLine}</h1>
                <p className="player-info">Letzte {stats.games} Spiele</p>
            </section>

            <section className="filters">
                <label>
                    Spielmodus
                    <select value={queueId} onChange={(e) => setQueueId(e.target.value)}>
                        <option value="">Alle Modi</option>
                        <option value="420">Solo/Duo</option>
                        <option value="440">Flex</option>
                        <option value="450">ARAM</option>
                    </select>
                </label>
                <label>
                    Anzahl Spiele
                    <select value={count} onChange={(e) => setCount(e.target.value)}>
                        <option value="5">5</option>
                        <option value="10">10</option>
                        <option value="20">20</option>
                    </select>
                </label>
            </section>

            <section className="stat-cards">
                <div className="stat-card">
                    <p className="stat-label">Winrate</p>
                    <p className="stat-value">{stats.winrate} %</p>
                    <p className="stat-sub">{stats.wins} Siege · {stats.losses} Niederlagen</p>
                </div>
                <div className="stat-card">
                    <p className="stat-label">KDA</p>
                    <p className="stat-value">{stats.kda}</p>
                    <p className="stat-sub">Ø {stats.avgKills} / {stats.avgDeaths} / {stats.avgAssists}</p>
                </div>
                <div className="stat-card">
                    <p className="stat-label">CS pro Minute</p>
                    <p className="stat-value">{stats.avgCsPerMinute}</p>
                    <p className="stat-sub">über alle Spiele</p>
                </div>
                <div className="stat-card">
                    <p className="stat-label">Spiele</p>
                    <p className="stat-value">{stats.games}</p>
                    <p className="stat-sub">
                        {championCount} {championCount === 1 ? 'Champion' : 'Champions'} gespielt
                    </p>
                </div>
            </section>

            <section>
                <h2>Champions</h2>
                <div className="table-box">
                    <table>
                        <thead>
                        <tr>
                            <th>Champion</th>
                            <th>Spiele</th>
                            <th>S / N</th>
                            <th>Winrate</th>
                            <th>KDA</th>
                            <th>CS/Min</th>
                        </tr>
                        </thead>
                        <tbody>
                        {stats.champions.map((champ) => (
                            <tr key={champ.championName}>
                                <td>{champ.championName}</td>
                                <td>{champ.games}</td>
                                <td>{champ.wins} / {champ.losses}</td>
                                <td>{champ.winrate} %</td>
                                <td>{champ.kda}</td>
                                <td>{champ.csPerMinute}</td>
                            </tr>
                        ))}
                        </tbody>
                    </table>
                </div>
            </section>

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
        </main>
    )
}

export default DashboardPage