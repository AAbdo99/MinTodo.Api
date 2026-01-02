using MinTodo.Api.Models;
using MinTodo.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace MinTodo.Api.Data;

public static class DataSeeder
{
    // Kalles fra Program.cs under oppstart
    public static void SeedDatabase(AppDbContext db, ILogger logger)
    {
        // 1 Sjekk om det finnes ventende migrasjoner
        var pendingMigrations = db.Database.GetPendingMigrations();
        if (pendingMigrations.Any())
        {
            logger.LogWarning(" Det finnes {count} ventende EF Core migrasjoner. Kjør 'dotnet ef database update' for å oppdatere databasen.", pendingMigrations.Count());
        }

        // 2 Opprett standard testbruker hvis ingen finnes
        if (!db.Users.Any())
        {
            var user = new User
            {
                Username = "testuser",
                PasswordHash = AuthService.HashPassword("password123"),
                Name = "Test Bruker",
                Age = 30,
                PhoneNumber = "12345678",
                Email = "test@example.com",
                Role = "User"
            };

            db.Users.Add(user);
            db.SaveChanges();
            logger.LogInformation("Testbruker opprettet.");
        }

        // 3 Opprett SuperAdmin hvis ikke finnes
        if (!db.Users.Any(u => u.Role == "SuperAdmin"))
        {
            var hashedPassword = AuthService.HashPassword("superadmin123");

            var superAdmin = new User
            {
                Username = "superadmin",
                PasswordHash = hashedPassword,
                Name = "System Administrator",
                Email = "admin@mintodo.local",
                Role = "SuperAdmin"
            };

            db.Users.Add(superAdmin);
            db.SaveChanges();
            logger.LogInformation(" SuperAdmin opprettet.");
        }

        // 4 Seed et TodoItem hvis databasen er tom
        if (!db.TodoItems.Any())
        {
            db.TodoItems.Add(new TodoItem
            {
                Title = "Seed Gjøremål",
                IsCompleted = false,
                UserId = db.Users.First().Id
            });

            db.SaveChanges();
            logger.LogInformation("📝 Seed gjøremål er opprettet.");
        }
        // 5 Avsluttet med bekreftelse for om databasen er initialiserint
        logger.LogInformation("Databasen kjører, den ble initialisert og seedet. ");

    }
}
