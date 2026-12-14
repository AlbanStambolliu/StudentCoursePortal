const search = document.getElementById("search");
const rows = document.querySelectorAll("#catalog tbody tr");
function filterCourses() {
    const query = search.value.trim().toLowerCase();
    let found = 0;
    rows.forEach(row => {
        const [code, title] = row.cells;
        const text = code.textContent + " " + title.textContent;
        row.hidden = !text.toLowerCase().includes(query);
        if (!row.hidden) found++;
    });
    document.getElementById("count").textContent = found;
    document.getElementById("empty").hidden = found > 0;
    document.getElementById("catalog").hidden = found === 0;
}
search.addEventListener("input", filterCourses);
document.getElementById("clear").addEventListener("click", () => {
    search.value = "";
    filterCourses();
    search.focus();
});
filterCourses();
