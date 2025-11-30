using System.Collections.Generic;
using System.Threading.Tasks;
using MinTodo.Api.Models;

namespace MinTodo.Api.Services
{
    // Asynkront grensesnitt for Todo-tjenesten.
    // Vi bruker async-signaturer (Task<...>) fordi implementasjoner som bruker database-IO
    // (f.eks. EF Core) bør bruke asynkrone API-er for bedre skalerbarhet og unngå
    // å blokkere tråder i ASP.NET Core.
    public interface ITodoService
    {
        /// <summary>
        /// Hent alle gjøremål asynkront.
        /// </summary>
        Task<IEnumerable<TodoItem>> GetAllAsync();

        /// <summary>
        /// Hent ett gjøremål etter ID asynkront.
        /// </summary>
        Task<TodoItem?> GetByIdAsync(int id);

        /// <summary>
        /// Opprett et nytt gjøremål asynkront.
        /// </summary>
        Task<TodoItem> CreateAsync(string title);

        /// <summary>
        /// Oppdater et eksisterende gjøremål asynkront.
        /// </summary>
        Task<TodoItem?> UpdateAsync(int id, string title, bool isCompleted);

        /// <summary>
        /// Slett et gjøremål asynkront.
        /// </summary>
        Task<bool> DeleteAsync(int id);
    }
}