const params = new URLSearchParams(window.location.search);

const gameName = params.get("gameName");
const tagLine = params.get("tagLine");

console.log("Name:", gameName);
console.log("Tag:", tagLine);

const baseUrl = `/api/players/${encodeURIComponent(gameName)}/${encodeURIComponent(tagLine)}`;

function buildQuery() {
    const count = document.getElementById("countFilter").value;
    const queue = document.getElementById("queueFilter").value;
    
    const query = new URLSearchParams({count: count});
    
    if(queue !== "") {
        query.append("queueId", queue);
    }
    
    return query.toString();
}

function loadAll() {
    document.getElementById("championRows").replaceChildren();
    document.getElementById("matchList").replaceChildren();
    loadStats();
    loadHistory();
}

async function fetch_json (path) {
    const url = baseUrl + path;
    const response = await fetch(url);
    
    if (!response.ok) {
        console.error("Fehler beim Laden: ", response.status);
        return null;
    }
    return await response.json();
}

async function loadHistory() {
    const matches = await fetch_json(`/history?${buildQuery()}`);

    if (matches === null) {
        return;
    }
    showHistory(matches);
    
    
}
function showHistory(matches) {
    const list = document.getElementById("matchList");

    for (const match of matches) {
        const row = document.createElement("div");
        row.className = "match-row";
        if (match.win) {
            row.classList.add("win");
        } else {
            row.classList.add("loss");
        }
        const minutes = Math.floor(match.gameDuration / 60);
        const seconds = match.gameDuration % 60;
        const duration = `${minutes}:${String(seconds).padStart(2, "0")}`;

        addSpan(row, "match-result", match.win ? "Sieg" : "Niederlage");
        addSpan(row, "match-champ", match.championName);
        addSpan(row, "match-kda", `${match.kills} / ${match.deaths} / ${match.assists}`);
        addSpan(row, "match-meta", `${match.csPerMinute} CS/min` );
        addSpan(row, "match-meta", duration );
        list.appendChild(row);
    }
}

function addSpan(row, className, text){
    const span = document.createElement("span");
    span.className = className;
    span.textContent = text;
    row.appendChild(span);
}

async function loadStats() {

    const stats = await fetch_json(`/stats?${buildQuery()}`);

    if (stats === null) {
        document.getElementById("playerName").textContent = "Spieler nicht gefunden";
        return;
    }
    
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
document.getElementById("queueFilter").addEventListener("change", loadAll);
document.getElementById("countFilter").addEventListener("change", loadAll);
loadAll()