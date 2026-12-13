const form = document.querySelector(".search-form");

form.addEventListener("submit", (event) => {
    event.preventDefault();
    
    const gameName = document.getElementById("gameName").value.trim();
    const tagLine = document.getElementById("tagLine").value.trim();
    
    console.log("Name:", gameName);
    console.log("Tag:", tagLine);
    
    if (gameName === "" || tagLine === "") {
        alert("Bitte Spielername und Tag eingeben");
        return;
    }
    const params = new URLSearchParams({gameName: gameName, tagLine: tagLine});
    window.location.href = `dashboard.html?${params}`;
});