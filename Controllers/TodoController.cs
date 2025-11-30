using Microsoft.AspNetCore.Mvc;
using MinTodo.Api.Models;
using MinTodo.Api.Services;

namespace MinTodo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        /// <summary>
        /// Hent alle gjøremål. Async-metode som kaller tjenestens async-API.
        /// Asynkrone controller-actioner lar ASP.NET frigjøre tråder mens DB-IO foregår.
        /// </summary>
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll()
        {
            var items = await _todoService.GetAllAsync();
            return Ok(items);
        }
            

        [HttpGet("{id:int}")]
        /// <summary>
        /// Hent ett gjøremål etter ID. Returnerer 404 hvis ikke funnet.
        /// </summary>
        public async Task<ActionResult<TodoItem>> GetById(int id)
        {
            var todo = await _todoService.GetByIdAsync(id);
            if (todo == null)
                return NotFound();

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

            var todo = await _todoService.CreateAsync(input.Title);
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

            var updated = await _todoService.UpdateAsync(id, input.Title, input.IsCompleted);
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
            var ok = await _todoService.DeleteAsync(id);
            if (!ok)
                return NotFound();

            return NoContent();
        }
    }
}