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
        public async Task<IEnumerable<TodoItem>> GetAllForUserAsync(int userId)
        {
            // ToListAsync henter resultatsettet uten å blokkere tråden.
            return await _db.TodoItems
                .Where(t => t.UserId == userId) // Filtrer på bruker-ID
                .ToListAsync();
        }
    

        /// <summary>
        /// Finn et TodoItem etter primærnøkkel asynkront.
        /// </summary>
        public async Task<TodoItem?> GetByIdForUserAsync(int id, int userId)
        {
            // FindAsync bruker primærnøkkeloptimalisert spørring.
            return await _db.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        /// <summary>
        /// Opprett og persist et nytt TodoItem asynkront.
        /// </summary>
        public async Task<TodoItem> CreateAsync(string title, int userId)
        {
            // Valider at bruker finnes
            var user = await _db.Users.FindAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with id {userId} not found.");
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
        public async Task<TodoItem?> UpdateAsync(int id, string title, bool isCompleted, int userId)
        {
            var todo = await _db.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            
        if (todo == null) 
            return null;
        
        todo.Title = title;
        todo.IsCompleted = isCompleted;
        await _db.SaveChangesAsync();
        
        return todo;
        }

        /// <summary>
        /// Slett et TodoItem asynkront.
        /// </summary>
        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var todo = await _db.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (todo == null) 
                return false;

            _db.TodoItems.Remove(todo);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}