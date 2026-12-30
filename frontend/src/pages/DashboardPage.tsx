import { useSearchParams } from 'react-router'

function DashBoardPage() {
    const [searchParams] = useSearchParams()
    const gameName = searchParams.get('gameName')
    const tagLine = searchParams.get('tagLine')
    
    return(
        <main className="dashboard">
            <section className="player">
                <h1>{gameName} #{tagLine}</h1>
                <p className="player-info">Hier kommen gleich die Statistiken hin</p>
            </section>
        </main>
        
    )
        
}
export default DashBoardPage