interface FilterProps {
    queueId: string
    count: string
    onQueueIdChange: (value: string) => void
    onCountChange: (value: string) => void
}

function Filters({queueId, count, onQueueIdChange, onCountChange}: FilterProps) {
    return(
        <section className="filters">
            <label>
                Spielmodus
                <select value={queueId} onChange={(e) => onQueueIdChange(e.target.value)}>
                    <option value="">Alle Modi</option>
                    <option value="420">Solo/Duo</option>
                    <option value="440">Flex</option>
                    <option value="450">ARAM</option>
                </select>
            </label>
            <label>
                Anzahl Spiele
                <select value={count} onChange={(e) => onCountChange(e.target.value)}>
                    <option value="5">5</option>
                    <option value="10">10</option>
                    <option value="20">20</option>
                </select>
            </label>
        </section>
        
        
        
    )   
    
}
export default Filters;