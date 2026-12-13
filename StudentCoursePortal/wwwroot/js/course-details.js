const button = document.getElementById("creditsButton");
const panel = document.getElementById("creditsPanel");
button.addEventListener("click", () => {
    const open = panel.hidden;
    panel.hidden = !open;
    button.setAttribute("aria-expanded", String(open));
    button.textContent = open
        ? "Fshih shpjegimin" : "Shfaq shpjegimin";
});