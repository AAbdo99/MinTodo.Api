// ============================================================
// KONFIG / DOM-REFERANSER
// ============================================================


const apiBase = "/api/todo";

// denne referansen brukes for å bytte mellom forside og todo-app
const landingView = document.getElementById("landing-view");
const todoView = document.getElementById("todo-view");

// Todo-UI elementer
const listEl = document.getElementById("todo-list");
const formEl = document.getElementById("todo-form");
const titleInputEl = document.getElementById("todo-title");
const countEl = document.getElementById("todo-count");
const filterButtons = document.querySelectorAll(".filter-btn");

// Toast-container for meldinger til brukeren 
const toastContainer = document.getElementById("toast-container");

// Auth-UI elementer for innlogging/registrering
const authFormEl = document.getElementById("auth-form");
const authTabs = document.querySelectorAll(".auth-tab");
const authUsernameInput = document.getElementById("auth-username");
const authPasswordInput = document.getElementById("auth-password");
const authNameInput = document.getElementById("auth-name");
const authEmailInput = document.getElementById("auth-email");
const authAgeInput = document.getElementById("auth-age");
const authRegisterExtra = document.querySelector(".auth-register-extra");
const authSubmitBtn = document.getElementById("auth-submit-btn");

const authUserLabel = document.getElementById("auth-user-label");
const logoutBtn = document.getElementById("logout-btn");

// ============================================================
// FRONTEND-TILSTAND
// ============================================================

let currentFilter = "all";
let latestTodos = [];

let authMode = "login";      // "login" | "register"
let authToken = null;        // JWT-token
let authUsername = null;     // brukernavn
let isAuthenticated = false; // true/false

// ============================================================
// TOAST-MELDINGER
// ============================================================

function showToast(message, type = "info") {
    if (!toastContainer) return;

    const toast = document.createElement("div");
    toast.className = `toast toast-${type}`;
    toast.textContent = message;

    toastContainer.appendChild(toast);

    requestAnimationFrame(() => {
        toast.classList.add("show");
    });

    setTimeout(() => {
        toast.classList.remove("show");
        setTimeout(() => toast.remove(), 200);
    }, 3000);
}

// ============================================================
// AUTH: MODUS / UI-OPPDATERING
// ============================================================

function setAuthMode(mode) {
    authMode = mode;

    authTabs.forEach(tab => {
        const tabMode = tab.getAttribute("data-mode");
        tab.classList.toggle("active", tabMode === mode);
    });

    if (mode === "login") {
        if (authRegisterExtra) authRegisterExtra.style.display = "none";
        authSubmitBtn.textContent = "Logg inn";
    } else {
        if (authRegisterExtra) authRegisterExtra.style.display = "grid";
        authSubmitBtn.textContent = "Registrer";
    }
}

// Bytt mellom forside (landing) og innlogget view
function updateViewForAuthState() {
    if (isAuthenticated) {
        // Skjul forside, vis todo-app
        landingView.classList.add("hidden");
        todoView.classList.remove("hidden");

        // Oppdater label + logout-knapp
        authUserLabel.textContent = `Innlogget som ${authUsername}`;
    } else {
        // Vis forside, skjul todo-app
        landingView.classList.remove("hidden");
        todoView.classList.add("hidden");

        // Nullstill visning
        authUserLabel.textContent = "";
        listEl.innerHTML = "";
        countEl.textContent = "Ikke innlogget";
    }
}

function setAuthenticated(token, username) {
    if (token && username) {
        authToken = token;
        authUsername = username;
        isAuthenticated = true;
        localStorage.setItem("authToken", token);
        localStorage.setItem("authUsername", username);
    } else {
        authToken = null;
        authUsername = null;
        isAuthenticated = false;
        localStorage.removeItem("authToken");
        localStorage.removeItem("authUsername");
    }

    updateViewForAuthState();
}

// Prøv auto-login fra localStorage
function initAuthFromStorage() {
    const storedToken = localStorage.getItem("authToken");
    const storedUsername = localStorage.getItem("authUsername");

    if (storedToken && storedUsername) {
        authToken = storedToken;
        authUsername = storedUsername;
        isAuthenticated = true;
    } else {
        authToken = null;
        authUsername = null;
        isAuthenticated = false;
    }

    updateViewForAuthState();
}

// Wrapper rundt fetch som legger på Authorization hvis vi har token
function authFetch(url, options = {}) {
    const headers = { ...(options.headers || {}) };

    if (authToken) {
        headers["Authorization"] = `Bearer ${authToken}`;
    }

    return fetch(url, {
        ...options,
        headers
    });
}

// ============================================================
// TODO: FILTER
// ============================================================

function setFilter(filter) {
    currentFilter = filter;

    filterButtons.forEach(btn => {
        const btnFilter = btn.getAttribute("data-filter");
        btn.classList.toggle("active", btnFilter === filter);
    });

    renderTodos(latestTodos);
}

// ============================================================
// HENTE TODOS
// ============================================================

async function loadTodos() {
    if (!isAuthenticated) {
        // Hvis ikke innlogget, sørg for at forsiden vises
        updateViewForAuthState();
        return;
    }

    listEl.innerHTML = "<li>Laster...</li>";

    try {
        const res = await authFetch(apiBase);

        if (res.status === 401) {
            // Ugyldig/utløpt token → logg ut
            setAuthenticated(null, null);
            showToast("Sesjonen din er utløpt. Logg inn på nytt.", "error");
            return;
        }

        if (!res.ok) throw new Error("Kunne ikke hente gjøremål");

        const data = await res.json();
        latestTodos = data || [];
        renderTodos(latestTodos);
    } catch (err) {
        console.error(err);
        listEl.innerHTML = "<li>Feil ved lasting av gjøremål</li>";
        showToast("Feil ved henting av gjøremål.", "error");
    }
}

// ============================================================
// RENDER TODO-LISTE
// ============================================================

function renderTodos(todos) {
    if (!Array.isArray(todos)) {
        console.error("Forventet en liste (array), men fikk:", todos);
        listEl.innerHTML = "<li>Feil format på data fra serveren</li>";
        showToast("Feil dataformat fra serveren.", "error");
        return;
    }

    const filtered = todos.filter(todo => {
        if (currentFilter === "active") return !todo.isCompleted;
        if (currentFilter === "completed") return todo.isCompleted;
        return true;
    });

    const sorted = [...filtered].sort((a, b) => b.id - a.id);

    const total = todos.length;
    const completed = todos.filter(t => t.isCompleted).length;
    const active = total - completed;

    if (total === 0) {
        countEl.textContent = "Ingen registrert gjøremål enda";
    } else {
        countEl.textContent = `${active} aktive, ${completed} fullførte (totalt ${total})`;
    }

    if (sorted.length === 0) {
        listEl.innerHTML = "<li>Ingen gjøremål i dette filteret.</li>";
        return;
    }

    listEl.innerHTML = "";

    sorted.forEach(todo => {
        const li = document.createElement("li");
        li.className = "todo-item";

        const titleSpan = document.createElement("span");
        titleSpan.textContent = todo.title;
        titleSpan.className = "todo-title" + (todo.isCompleted ? " completed" : "");
        li.appendChild(titleSpan);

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
        deleteBtn.className = "delete-btn";
        deleteBtn.onclick = () => deleteTodo(todo.id);
        actions.appendChild(deleteBtn);

        li.appendChild(actions);
        listEl.appendChild(li);
    });
}

// ============================================================
// OPPRETTE NYTT TODO
// ============================================================

formEl.addEventListener("submit", async e => {
    e.preventDefault();

    if (!isAuthenticated) {
        showToast("Du må være innlogget for å legge til gjøremål.", "error");
        return;
    }

    const title = titleInputEl.value.trim();
    if (!title) return;

    try {
        const res = await authFetch(apiBase, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ title, isCompleted: false })
        });

        if (!res.ok) throw new Error("Kunne ikke opprette gjøremål");

        titleInputEl.value = "";
        setFilter("active");
        await loadTodos();

        showToast("Gjøremål opprettet ✅", "success");
    } catch (err) {
        console.error(err);
        showToast("Klarte ikke å opprette gjøremål.", "error");
    }
});

// ============================================================
// TOGGLE COMPLETED
// ============================================================

async function toggleTodo(todo) {
    try {
        const res = await authFetch(`${apiBase}/${todo.id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                id: todo.id,
                title: todo.title,
                isCompleted: !todo.isCompleted
            })
        });

        if (!res.ok) throw new Error("Kunne ikke oppdatere gjøremål");

        await loadTodos();

        const msg = !todo.isCompleted
            ? "Gjøremål markert som fullført ✔️"
            : "Gjøremål markert som ikke fullført";
        showToast(msg, "info");
    } catch (err) {
        console.error(err);
        showToast("Klarte ikke å oppdatere gjøremål.", "error");
    }
}

// ============================================================
// SLETTE TODO
// ============================================================

async function deleteTodo(id) {
    if (!confirm("Er du sikker på at du vil slette dette gjøremålet?")) return;

    try {
        const res = await authFetch(`${apiBase}/${id}`, {
            method: "DELETE"
        });

        if (!res.ok) throw new Error("Kunne ikke slette gjøremål");

        setFilter("all");
        await loadTodos();

        showToast("Gjøremål slettet 🗑️", "success");
    } catch (err) {
        console.error(err);
        showToast("Klarte ikke å slette gjøremål.", "error");
    }
}

// ============================================================
// AUTH: HENDELSER
// ============================================================

// Bytte mellom logg inn / registrer
authTabs.forEach(tab => {
    tab.addEventListener("click", () => {
        const mode = tab.getAttribute("data-mode");
        setAuthMode(mode);
    });
});

// Logg inn / registrer submit
authFormEl.addEventListener("submit", async e => {
    e.preventDefault();

    const username = authUsernameInput.value.trim();
    const password = authPasswordInput.value;

    if (!username || !password) {
        showToast("Brukernavn og passord er påkrevd.", "error");
        return;
    }

    if (authMode === "login") {
        // ---- LOGG INN ----
        try {
            const res = await fetch("/api/auth/login", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ username, password })
            });

            if (!res.ok) {
                showToast("Ugyldig brukernavn eller passord.", "error");
                return;
            }

            const data = await res.json();
            const token = data.token;

            setAuthenticated(token, username);
            showToast("Logget inn ✅", "success");

            await loadTodos();
        } catch (err) {
            console.error(err);
            showToast("Feil ved innlogging.", "error");
        }
    } else {
        // ---- REGISTRER ----
        const name = authNameInput.value.trim();
        const email = authEmailInput.value.trim();
        const age = parseInt(authAgeInput.value, 10) || 0;

        try {
            const registerRes = await fetch("/api/auth/register", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ username, password, name, email, age })
            });

            if (!registerRes.ok) {
                const text = await registerRes.text();
                showToast(text || "Klarte ikke å registrere bruker.", "error");
                return;
            }

            showToast("Bruker registrert. Logger inn ...", "success");

            // Automatisk innlogging etter registrering
            const loginRes = await fetch("/api/auth/login", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ username, password })
            });

            if (!loginRes.ok) {
                showToast("Registrert, men innlogging feilet. Prøv å logge inn.", "error");
                return;
            }

            const loginData = await loginRes.json();
            const token = loginData.token;

            setAuthenticated(token, username);
            await loadTodos();
        } catch (err) {
            console.error(err);
            showToast("Feil ved registrering.", "error");
        }
    }
});

// Logout
logoutBtn.addEventListener("click", () => {
    setAuthenticated(null, null);
    showToast("Du er logget ut.", "info");
    // Forside vises igjen automatisk via updateViewForAuthState()
});

// Filter-knapper (Alle / Aktive / Fullførte)
filterButtons.forEach(btn => {
    btn.addEventListener("click", () => {
        const filter = btn.getAttribute("data-filter");
        setFilter(filter);
    });
});

// ============================================================
// INIT
// ============================================================

// Start i login-modus
setAuthMode("login");

// Prøv auto-login og oppdater view
initAuthFromStorage();
loadTodos();

/*
Denne filen sørger for at todo-applikasjonen fungerer ved å håndtere:
- Henting av alle gjøremål (GET /api/todo)
- Opprettelse av nye gjøremål (POST /api/todo)
- Oppdatering av eksisterende gjøremål (PUT /api/todo/{id})
- Sletting av gjøremål (DELETE /api/todo/{id})
Den oppdaterer også brukergrensesnittet dynamisk basert på brukerens handlinger.
*/
