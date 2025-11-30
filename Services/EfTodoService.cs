using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinTodo.Api.Data;
using MinTodo.Api.Models;

namespace MinTodo.Api.Services
{
    // Asynkron EF Core-basert implementasjon av ITodoService.
    // Forklaring: EF Core tilbyr asynkrone metoder (ToListAsync, FindAsync, SaveChangesAsync)
    // som ikke blokkerer tråder mens IO-operasjoner mot databasen utføres. Dette gir
    // bedre skalerbarhet i en webapplikasjon.
    public class EfTodoService : ITodoService
    {
        private readonly AppDbContext _db;

        public EfTodoService(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Hent alle TodoItems fra databasen asynkront.
        /// </summary>
        public async Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            // ToListAsync henter resultatsettet uten å blokkere tråden.
            return await _db.TodoItems.ToListAsync();
        }

        /// <summary>
        /// Finn et TodoItem etter primærnøkkel asynkront.
        /// </summary>
        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            // FindAsync bruker primærnøkkeloptimalisert spørring.
            return await _db.TodoItems.FindAsync(id);
        }

        /// <summary>
        /// Opprett og persist et nytt TodoItem asynkront.
        /// </summary>
        public async Task<TodoItem> CreateAsync(string title)
        {
            var user = await _db.Users.FirstOrDefaultAsync(); // Hent en bruker for å tilordne todoitem til den.

            if (user == null)
            {
                user = new User
                {
                    Username = "auto-user",
                    PasswordHash = "hashed-password", // I en ekte app må du hashe passordet skikkelig.
                    Name = "Autogenerert bruker",
                    Age = 0,
                    PhoneNumber = "00000000",
                    Email = "auto@example.com",
                    Role = "User"
                };

                _db.Users.Add(user);
                await _db.SaveChangesAsync(); // Lagre den nye brukeren til databasen.
            }

            var todo = new TodoItem 
            { 
                Title = title, 
                IsCompleted = false,
                UserId = user.Id}; //kobler todoitem til bruker.

            _db.TodoItems.Add(todo);
            await _db.SaveChangesAsync(); // SaveChangesAsync skriver til databasen uten å blokkere
            
            return todo;
        }

        /// <summary>
        /// Oppdater et eksisterende TodoItem asynkront.
        /// </summary>
        public async Task<TodoItem?> UpdateAsync(int id, string title, bool isCompleted)
        {
            var todo = await _db.TodoItems.FindAsync(id);
            if (todo == null) return null;
            todo.Title = title;
            todo.IsCompleted = isCompleted;
            await _db.SaveChangesAsync();
            return todo;
        }

        /// <summary>
        /// Slett et TodoItem asynkront.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var todo = await _db.TodoItems.FindAsync(id);
            if (todo == null) return false;
            _db.TodoItems.Remove(todo);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}