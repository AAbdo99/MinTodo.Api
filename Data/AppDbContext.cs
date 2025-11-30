using Microsoft.EntityFrameworkCore;
using MinTodo.Api.Models;

namespace MinTodo.Api.Data
{
    // EF Core DbContext for applikasjonen.
    // DbContext fungerer som en "session" mot databasen. Den holder oversikt over entiteter
    // og endringer og tilbyr metoder for å lese/lagre data.
    //
    // Viktige poenger:
    // - Registrer AppDbContext i DI via `AddDbContext` i Program.cs slik at den blir konfigurert
    //   med riktig provider (her: SQLite) og lifetid (Scoped per HTTP-forespørsel).
    // - Ikke registrer DbContext som Singleton — DbContext er ikke trådsikker.
    public class AppDbContext : DbContext
    {
        // Konstruktør som tar DbContextOptions. Disse alternativene settes opp i Program.cs
        // når du kaller `builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(...))`.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

        public DbSet<TodoItem> TodoItems { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder); // Viktig å kalle basens OnModelCreating

             // Konfigurer relasjonen mellom User og TodoItem

            modelBuilder.Entity<TodoItem>()
                .HasOne(t => t.User) // Hver TodoItem har én User
                .WithMany(u => u.Todos) // Hver User kan ha mange TodoItems
                .HasForeignKey(t => t.UserId) // Fremmednøkkelen i TodoItem er UserId
                .OnDelete(DeleteBehavior.Cascade); // Slett alle TodoItems når en User slettes
        }
        // DbSet representerer en tabell i databasen. Navnet `TodoItems` matcher entiteten TodoItem.
        // Når du kjører migrasjoner, vil EF Core opprette en tilsvarende tabell basert på denne DbSet/entiteten.
        
    // nå som vi har endret modellen for TodoItem til å inkludere en relasjon til User,
    // må vi også sørge for at databasen reflekterer denne endringen.
    // Dette gjøres ved å opprette en ny migrasjon og oppdatere databasen
    // kjører dette i terminalen --> dotnet ef migrations add AddUserToTodoItemUserRelation
    // kjøre dette i terminalen --> dotnet ef database update
}
}
