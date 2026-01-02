using Microsoft.AspNetCore.Mvc;
using MinTodo.Api.Models;
using MinTodo.Api.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MinTodo.Api.Controllers
{
    [ApiController] // Controller for håndtering av gjøremål (TodoItems)
    [Route("api/[controller]")] // Ruter til /api/todo
    [Authorize] // Krever at brukeren er autentisert for å få tilgang til disse endepunktene
    public class TodoController : ControllerBase // Arver fra ControllerBase for API-funksjonalitet
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        // Henter UserId fra en JWT-tokenens claims
        private int GetUserId() //Metoden returnerer brukerens ID som er lagret i JWT-tokenen.
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        //Hent alle gjøremål. Async-metode som kaller tjenestens async-API.
        //Asynkrone controller-actioner lar ASP.NET frigjøre tråder mens DB-IO foregår.
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll()
        {
            int userId = GetUserId(); // Hent brukerens ID fra tokenen
            var items = await _todoService.GetAllForUserAsync(userId);
            return Ok(items);
        }
            

        [HttpGet("{id:int}")]
        /// <summary>
        /// Hent ett gjøremål etter ID. Returnerer 404 hvis ikke funnet.
        /// </summary>
        public async Task<ActionResult<TodoItem>> GetById(int id)
        {
            int userId = GetUserId(); // Hent brukerens ID fra tokenen
            var todo = await _todoService.GetByIdForUserAsync(id, userId);

            if (todo == null)
                return NotFound(); // Returner 404 Not Found hvis gjøremålet ikke finnes

            return Ok(todo);
        }

        [HttpPost]
        /// <summary>
        /// Opprett et nytt gjøremål.
        /// </summary>
        public async Task<ActionResult<TodoItem>> Create([FromBody] TodoItem input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.Title))
                return BadRequest("Tittel er påkrevd.");

            int UserId = GetUserId(); // Hent brukerens ID fra tokenen
            var todo = await _todoService.CreateAsync(input.Title, UserId);

            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }

        [HttpPut("{id:int}")]
        /// <summary>
        /// Oppdater et eksisterende gjøremål.
        /// </summary>
        public async Task<ActionResult<TodoItem>> Update(int id, [FromBody] TodoItem input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.Title))
                return BadRequest("Tittel er påkrevd.");

            int UserId = GetUserId(); // Hent brukerens ID fra tokenen

            var updated = await _todoService.UpdateAsync(id, input.Title, input.IsCompleted, UserId);
            
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        /// <summary>
        /// Slett et gjøremål.
        /// </summary>
        public async Task<ActionResult> Delete(int id)
        {
            int userId = GetUserId(); // Hent brukerens ID fra tokenen

            bool removed = await _todoService.DeleteAsync(id, userId);

            if (!removed)
                return NotFound();

            return NoContent();
        }
    }
}