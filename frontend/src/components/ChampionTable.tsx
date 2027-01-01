import type { ChampionStats } from '../types'

interface ChampionTableProps {
    champions: ChampionStats[]
}

function ChampionTable ({ champions }: ChampionTableProps) {
    return (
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
                {champions.map((champ) => (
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

    )
    
}
export default ChampionTable