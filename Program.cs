using Microsoft.EntityFrameworkCore;
using MinTodo.Api.Data;
using MinTodo.Api.Models;
using MinTodo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------------------------------------------
// Konfigurer tjenester (Dependency Injection)
// -------------------------------------------------------------------------------------------------

// Registrer AppDbContext med EF Core og SQLite-provider.
// - UseSqlite er en extension-metode som kommer fra pakken `Microsoft.EntityFrameworkCore.Sqlite`.
// - Vi leser connection string fra konfigurasjonen (`appsettings.json`) under nøkkelen
//   "ConnectionStrings:DefaultConnection" og faller tilbake til filbasert DB `todo.db`.
// - DbContext registreres som `Scoped` automatisk via AddDbContext; dette er viktig fordi
//   DbContext ikke er trådsikker og bør ha én instans per HTTP-forespørsel.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=todo.db"));

// Registrer ITodoService til en EF-bassert implementasjon.
// - Vi bruker `Scoped` her (AddScoped) fordi tjenesten avhenger av AppDbContext som er Scoped.
// - Scoped betyr én instans per HTTP-forespørsel, hvilket er riktig når tjenesten bruker DbContext.
builder.Services.AddScoped<ITodoService, EfTodoService>();

// Legg til MVC/Controllers og verktøy for OpenAPI/Swagger.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope()) // Seed en testbruker hvis ingen brukere finnes for å teste relasjonen
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Sjekk om det finnes ventende migrasjoner — logg en tydelig påminnelse.
    // Dette minner deg om å kjøre migrasjoner manuelt (dotnet ef database update)
    // hvis du foretrekker manuell migrasjon i stedet for auto-migrate.
    var pendingMigrations = db.Database.GetPendingMigrations();
    if (pendingMigrations != null && pendingMigrations.Any())
    {
        app.Logger.LogWarning("Det finnes {count} ventende EF Core migrasjoner. Kjør 'dotnet ef database update' for å oppdatere databasen.", pendingMigrations.Count());
    }
    
    // Finn (eller opprett) en testbruker. Vi gjør dette uavhengig av om det finnes
    // brukere fordi vi senere også vil sørge for at det finnes minst ett TodoItem.
    var user = db.Users.FirstOrDefault();
    if (user == null)
    {
        user = new User
        {
            Username = "testuser",
            PasswordHash = "not-used-yet",
            Name = "Test Bruker",
            Age = 30,
            PhoneNumber = "12345678",
            Email = "test@example.com",
            Role = "User"
        };

        db.Users.Add(user);
        db.SaveChanges();
    }

    // Hvis det ikke finnes noen TodoItems i databasen, seed én test-todo
    // og knytt den til testbrukeren (enten ny eller eksisterende).
    if (!db.TodoItems.Any())
    {
        db.TodoItems.Add(new TodoItem
        {
            Title = "Seed Gjøremål",
            IsCompleted = false,
            UserId = db.Users.First().Id 
        });

        db.SaveChanges();
    }
}

// -------------------------------------------------------------------------------------------------
// Konfigurer HTTP pipeline
// -------------------------------------------------------------------------------------------------

// Swagger kun i utvikling for å kunne inspisere API-et raskt.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS-omdirigering: i utvikling kan dette gi en advarsel hvis ingen HTTPS-port er konfigurert.
// Det er fortsatt anbefalt å ha HTTPS i produksjon.
app.UseHttpsRedirection();

app.UseStaticFiles(); // Legg til denne linjen for å aktivere servering av statiske filer (index.html, css, js)

app.MapFallbackToFile("index.html"); // Denne linjen er for å serve index.html som fallback

// Koble opp kontrollerne slik at ruter fungerer.
app.MapControllers();

app.Run();

