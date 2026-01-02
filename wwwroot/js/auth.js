const apiBase = '/api/auth'; // Backend endepunktet for auth relaterte operasjoner

// --- Hjelpefunksjon som lagrer token i nettleseren ---
function saveToken(token) {
    localStorage.setItem("token", token);
}

// --- Hjelpefuksjon som henter token for autentiserte operasjoner ---
function getToken() {
    return localStorage.getItem("token");
}

// --- Hjelpefunksjon som fjerner token etter utlogging ---
function removeToken() {
    localStorage.removeItem("token");
    window.location.href = '/login.html'; // Omdirigerer til innloggingssiden
}

// --- Når brukeren er på login-siden ---
if (document.getElementById('login-form')) {
    document.getElementById("login-form").addEventListener("submit", async (e) => {
        e.preventDefault();
        
        const username = document.getElementById("username").value.trim;
        const password = document.getElementById("password").value.trim;

        try {
            const res = await fetch(`${apiBase}/login`, {
                method: "POST",
                headers: {"Content-Type": "application/json"},
                body: JSON.stringify({ username, password }),
            });

            if (!res.ok) {
                const msg = await res.text();
                alert("Innloggingsfeil: " + msg);
                return;
            }

            const data = await res.json();
            saveToken(data.token);
            window.location.href = "todo.html"; // send brukeren til todo-siden etter innlogging
        } catch (erroro) {
            console.error(error);
            alert("Klarte ikke å logge inn. Prøv igjen senere.");
        }
    });

    // --- Når en bruker er på registreringssiden ---
    if (document.getElementById('register-form')) {
        document.getElementById("register-form").addEventListener("submit", async (e) => {
            e.preventDefault();

            const user = {
                username: document.getElementById("username").value.trim(),
                name: document.getElementById("name").value.trim(),
                email: document.getElementById("email").value.trim(),
                password: document.getElementById("password").value.trim(),
            };

            try {
                const res = await fetch(`${apiBase}/register`, {
                    method: "POST",
                    headers: {"Content-Type": "application/json"},
                    body: JSON.stringify(user),
                });

                if (!res.ok) {
                    const msg = await res.text();
                    alert("Registreringsfeil: " + msg);
                    return;
                }

                alert("Brukeren er nå registrert, vennligst logg inn.");
                window.location.href = "login.html"; // send brukeren til innloggingssiden etter registrering
            } catch (error) {
                console.error(error);
                alert("Klarte ikke å registrere. Prøv igjen senere.");
            }
        });
    }
}