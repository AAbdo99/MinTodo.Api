// Endepunktet for Todo API-et (bruker samme origin/port som backend)
// Controlleren heter TodoController → route er /api/todo (ikke /api/todos)
const apiBase = "/api/todo"; // bruker samme origin som backend

// Hent elementer fra HTML-siden basert på ID-ene
const listEl = document.getElementById("todo-list");   // Riktig ID for todo-list
const formEl = document.getElementById("todo-form");   // Riktig ID for todo-form
const titleInputEl = document.getElementById("todo-title"); // Input-felt for tittel

// =====================================================================
// Hent og vis gjøremål ved lasting av siden
// =====================================================================
async function loadTodos() {
    listEl.innerHTML = "<li>Laster...</li>";

    try {
        const res = await fetch(apiBase); // Kaller GET /api/todo
        if (!res.ok) throw new Error("Kunne ikke hente gjøremål");

        const data = await res.json();
        console.log("Data fra API:", data); // Debug: se hva backend returnerer

        renderTodos(data); 
    } catch (err) {
        console.error(err);
        listEl.innerHTML = "<li>Feil ved lasting av gjøremål</li>";
    }
}

// =====================================================================
// Render listen av gjøremål – betyr å vise dem i brukergrensesnittet
// =====================================================================
function renderTodos(todos) {
    if (!Array.isArray(todos)) {
        console.error("Forventet en liste (array), men fikk:", todos);
        listEl.innerHTML = "<li>Feil format på data fra serveren</li>";
        return;
    }

    if (!todos.length) {
        listEl.innerHTML = "<li>Ingen gjøremål funnet, vennligst legg til et!</li>";
        return;
    }

    listEl.innerHTML = "";

    todos.forEach(todo => {
        const li = document.createElement("li");
        li.className = "todo-item";

        const titleSpan = document.createElement("span");
        titleSpan.textContent = todo.title;
        titleSpan.className = "todo-title" + (todo.isCompleted ? " completed" : "");
        li.appendChild(titleSpan);

        // Handling av gjøremåls handlinger (fullfør/slett)
        const actions = document.createElement("div");
        actions.className = "todo-actions";

        const toggleBtn = document.createElement("button");
        toggleBtn.textContent = todo.isCompleted
            ? "Marker som ikke fullført"
            : "Marker som fullført";
        toggleBtn.onclick = () => toggleTodo(todo);
        actions.appendChild(toggleBtn);

        const deleteBtn = document.createElement("button");
        deleteBtn.textContent = "Slett";
        deleteBtn.onclick = () => deleteTodo(todo.id);
        actions.appendChild(deleteBtn);

        li.appendChild(actions);
        listEl.appendChild(li);
    });
}

// =====================================================================
// Oppretter og håndterer innsending av et nytt gjøremål
// =====================================================================
formEl.addEventListener("submit", async e => {
    e.preventDefault();

    const title = titleInputEl.value.trim();
    if (!title) return;

    try {
        const res = await fetch(apiBase, {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify({ title, isCompleted: false })
        });

        if (!res.ok) throw new Error("Kunne ikke opprette gjøremål");

        titleInputEl.value = "";
        await loadTodos();
    }  catch (err) {
        console.error(err);
        alert("Klarte ikke å opprette et gjøremål.");
    }
});

// =====================================================================
// Oppdater IsCompleted-status for et gjøremål
// =====================================================================
async function toggleTodo(todo) {
    try {
        const res = await fetch(`${apiBase}/${todo.id}`, {
            method: "PUT",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify({
                id: todo.id,
                title: todo.title,
                isCompleted: !todo.isCompleted
            })
        });

        if (!res.ok) throw new Error("Kunne ikke oppdatere gjøremål");

        await loadTodos();
    } catch (err) {
        console.error(err);
        alert("Klarte ikke å oppdatere gjøremål.");
    }
}

// =====================================================================
// Slette et gjøremål basert på ID
// =====================================================================
async function deleteTodo(id) {
    if (!confirm("Er du sikker på at du vil slette dette gjøremålet?")) return;

    try {
        const res = await fetch(`${apiBase}/${id}`, {
            method: "DELETE"
        });

        if (!res.ok) throw new Error("Kunne ikke slette gjøremål");

        await loadTodos();
    }   catch (err) {
        console.error(err);
        alert("Klarte ikke å slette gjøremål.");
    }
}

// =====================================================================
// Start app ved lasting av siden
// =====================================================================
loadTodos();

/*
Denne filen sørger for at todo-applikasjonen fungerer ved å håndtere:
- Henting av alle gjøremål (GET /api/todo)
- Opprettelse av nye gjøremål (POST /api/todo)
- Oppdatering av eksisterende gjøremål (PUT /api/todo/{id})
- Sletting av gjøremål (DELETE /api/todo/{id})
Den oppdaterer også brukergrensesnittet dynamisk basert på brukerens handlinger.
*/
