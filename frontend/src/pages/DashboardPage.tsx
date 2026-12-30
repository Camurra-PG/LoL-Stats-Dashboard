import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import type { PlayerStats } from '../types'

function DashboardPage() {
    const [searchParams] = useSearchParams()
    const gameName = searchParams.get('gameName') ?? ''
    const tagLine = searchParams.get('tagLine') ?? ''

    const [stats, setStats] = useState<PlayerStats | null>(null)
    const [error, setError] = useState('')
    const [loading, setLoading] = useState(true)

    useEffect(() => {
        async function loadStats() {
            setLoading(true)
            setError('')

            const url = `/api/players/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}/stats?count=10`
            const response = await fetch(url)

            if (response.status === 404) {
                setError('Spieler nicht gefunden')
            } else if (!response.ok) {
                setError('Fehler beim Laden')
            } else {
                const data: PlayerStats = await response.json()
                setStats(data)
            }

            setLoading(false)
        }

        loadStats()
    }, [gameName, tagLine])

    if (loading) {
        return (
            <main className="dashboard">
                <h1>Lädt …</h1>
            </main>
        )
    }

    if (error || stats === null) {
        return (
            <main className="dashboard">
                <h1>{error}</h1>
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
        </main>
    )
}

export default DashboardPage