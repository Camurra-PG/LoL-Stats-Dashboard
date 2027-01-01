import { useState } from 'react'
import { useNavigate } from 'react-router'
import type { FormEvent } from 'react'

function SearchPage() {
    const [gameName, setGameName] = useState('')
    const [tagLine, setTagLine] = useState('')
    const [error, setError] = useState('')
    const navigate = useNavigate()
    
    function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault()
        
        const name = gameName.trim()
        const tag = tagLine.trim()
        
        if (name === '' || tag === '') {
            setError('Bitte Spielername und Tag eingeben.')
            return
        }
        
        setError('')
        const params = new URLSearchParams({gameName: name, tagLine: tag})
        navigate(`/dashboard?${params}`)
    }
    return(
        <main>
            <p className="eyebrow">League of Legends Statistiken</p>
            <h1>Wie spielst du wirklich?</h1>
            <p className="type_riot_id">
                Gib deine Riot ID ein und siehe Winrate, KDA und CS pro Minute deiner letzten Spiele.
            </p>
            
            <form className="search-form" onSubmit={handleSubmit}>
                <label htmlFor="gameName">Riot ID</label>
                
                <div className="riot-id-row">
                    <input
                        id="gameName"
                        type="text"
                        placeholder="Spielername"
                        value={gameName}
                        onChange={(e) => setGameName(e.target.value)}
                    />
                    <span className="hashtag">#</span>
                    <input
                        id="tagLine"
                        type="text"
                        placeholder="EUW"
                        aria-label="Tag"
                        value={tagLine}
                        onChange={(e) => setTagLine(e.target.value)}
                        />
                </div>
                
                <button type="submit">Statistiken anzeigen</button>

                {error && <p className="form-error">{error}</p>}
                
                <p className="hint">Beispiel: Camurra#EUW</p>
            </form>
        </main>
    )
}
export default SearchPage