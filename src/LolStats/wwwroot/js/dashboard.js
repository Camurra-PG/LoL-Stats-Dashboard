const params = new URLSearchParams(window.location.search);

const gameName = params.get("gameName");
const tagLine = params.get("tagLine");

console.log("Name:", gameName);
console.log("Tag:", tagLine);

async function loadStats() {
    
    const url = `api/players/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}/stats?count=10`;
    
    const response = await fetch(url);
    
    if (!response.ok) {
        console.error("Fehler beim Laden: ", response.status);
        return;
    }
    const stats = await response.json();
    console.log("Stats:", stats);
}
loadStats()