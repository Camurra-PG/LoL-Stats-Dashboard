import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import type { PlayerMatch, PlayerStats } from '../types'
import StatCard from '../components/StatCard'
import ChampionTable from '../components/ChampionTable'
import MatchList from '../components/MatchList'

function DashboardPage() {
    const [searchParams] = useSearchParams()
    const gameName = searchParams.get('gameName') ?? ''
    const tagLine = searchParams.get('tagLine') ?? ''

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
                <StatCard
                    label="Winrate"
                    value={`${stats.winrate} %`}
                    sub={`${stats.wins} Siege · ${stats.losses} Niederlagen`}
                />
                <StatCard
                    label="KDA"
                    value={stats.kda}
                    sub={`Ø ${stats.avgKills} / ${stats.avgDeaths} / ${stats.avgAssists}`}
                />
                <StatCard
                    label="CS pro Minute"
                    value={stats.avgCsPerMinute}
                    sub="über alle Spiele"
                />
                <StatCard
                    label="Spiele"
                    value={stats.games}
                    sub={`${championCount} ${championCount === 1 ? 'Champion' : 'Champions'} gespielt`}
                />
            </section>
            
            <ChampionTable champions={stats.champions} />

            <MatchList matches={matches} />
        </main>
    )
}

export default DashboardPage