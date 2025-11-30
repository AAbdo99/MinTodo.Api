# MinTodo.Api

En enkel Todo-API som nå bruker EF Core med SQLite for lagring.

Raskstart

1. Restore og bygg:

```bash
dotnet restore
dotnet build
```

2. Kjør applikasjonen:

```bash
dotnet run
```

3. Test med curl (eksempler):

Opprett et gjøremål:

```bash
curl -k -X POST https://localhost:5001/api/todo -H "Content-Type: application/json" -d '{"title":"Lær EF Core"}'
```

Hent alle gjøremål:

```bash
curl -k https://localhost:5001/api/todo
```

Hent ett gjøremål:

```bash
curl -k https://localhost:5001/api/todo/1
```

Oppdater et gjøremål:

```bash
curl -k -X PUT https://localhost:5001/api/todo/1 -H "Content-Type: application/json" -d '{"id":1,"title":"Oppdatert","isCompleted":true}'
```

Slett et gjøremål:

```bash
curl -k -X DELETE https://localhost:5001/api/todo/1
```

Migrasjoner

Hvis du trenger å gjenskape migrasjoner eller oppdatere databasen:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Manuelle migrasjoner & påminnelse ved oppstart
-------------------------------------------

Denne applikasjonen minner deg ved oppstart hvis det finnes ventende EF Core-migrasjoner. Meldingen vises i loggen og sier hvor mange migrasjoner som venter, slik at du ikke glemmer å kjøre migrasjonen manuelt.

Anbefalt arbeidsflyt (sikrer kontroll over produksjon):

- Utvikling: kjør migrasjoner lokalt når du endrer modellen så databasen matcher (eller bruk automatiske migrasjoner *kun* i Development).
- Produksjon: kjør migrasjoner manuelt via CI/CD eller administrasjonsjobb før du deployer — unngå automatisk migrate i produksjon.

Kommandoer som brukes manuelt:

```bash
dotnet ef migrations add <Name>
dotnet ef database update
```

Hvis du heller vil at appen skal auto-migrere i utvikling kan du legge til `db.Database.Migrate()` i `Program.cs` under en `if (app.Environment.IsDevelopment())`-sjekk.


Dependency Injection og connection string

Applikasjonen bruker ASP.NET Core sin innebygde Dependency Injection. Viktige punkter:

- `AppDbContext` registreres i `Program.cs` med `AddDbContext<AppDbContext>(options => options.UseSqlite(...))`.
	Dette konfigurerer EF Core til å bruke SQLite som provider.

- `ITodoService` er registrert som en `Scoped` tjeneste og mappes til `EfTodoService`.
	Scoped betyr én instans per HTTP-forespørsel, og er riktig for tjenester som bruker `DbContext`.

- Connection string finnes i `appsettings.json` under `ConnectionStrings:DefaultConnection`.
	Hvis ingen connection string er satt, vil Program.cs falle tilbake til `Data Source=todo.db`.

Eksempel på `appsettings.json` entry:

```json
{
	"ConnectionStrings": {
		"DefaultConnection": "Data Source=todo.db"
	}
}
```

Endre `DefaultConnection` hvis du vil lagre databasen et annet sted.

Hvorfor Scoped?

- `DbContext` er ikke trådsikker — derfor må den ha begrenset levetid. `Scoped` gir en instans
	per HTTP-forespørsel, som er standard og anbefalt for webapplikasjoner.

