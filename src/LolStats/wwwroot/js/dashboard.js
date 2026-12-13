const params = new URLSearchParams(window.location.search);

const gameName = params.get("gameName");
const tagLine = params.get("tagLine");

console.log("Name:", gameName);
console.log("Tag:", tagLine);

async function loadStats() {
    
    const url = `api/players/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}/stats?count=10`;
    
    const response = await fetch(url);
    
    if (response.status === 404) {
        document.getElementById("playerName").textContent = "Spieler nicht gefunden";
        return;
    }
    
    if (!response.ok) {
        console.error("Fehler beim Laden: ", response.status);
        return;
    }
    const stats = await response.json();
    showStats(stats);
}

function showStats(stats) {
    const count = stats.champions.length;
    document.getElementById("playerName").textContent = `${stats.gameName} #${stats.tagLine}`;
    document.getElementById("playerInfo").textContent = `Letzte ${stats.games} Spiele`;
    document.getElementById("winrate").textContent = `${stats.winrate} %`;
    document.getElementById("winsLosses").textContent = `${stats.wins} Siege · ${stats.losses} Niederlagen`;
    document.getElementById("kda").textContent = stats.kda;
    document.getElementById("avgKda").textContent = `Ø ${stats.avgKills} / ${stats.avgDeaths} / ${stats.avgAssists}`;
    document.getElementById("csPerMinute").textContent = stats.avgCsPerMinute;
    document.getElementById("games").textContent = stats.games;
    document.getElementById("stat-sub").textContent = `über alle Spiele`;
    document.getElementById("championCount").textContent = `${count} ${count === 1 ? "Champion" : "Champions"} gespielt`;
    
    const tbody = document.getElementById("championRows");
    
    for (const champ of stats.champions) {
        const row = document.createElement("tr");
        addCell(row, champ.championName);
        addCell(row, champ.games);
        addCell(row, `${champ.wins} / ${champ.losses}`);
        addCell(row, `${champ.winrate} %`);
        addCell(row, champ.kda)
        addCell(row, champ.csPerMinute);
        tbody.appendChild(row);
    }
    
}

function addCell(row, text) {
    const cell = document.createElement("td");
    cell.textContent = text;
    row.appendChild(cell);
}
loadStats()