
using Microsoft.AspNetCore.Mvc;
using MinTodo.Api.Models;

namespace MinTodo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        // Legger til midlertidig database 
        private static readonly List<TodoItem> _todos = new List<TodoItem>();
        private static int _nextId = 1;

        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            return Ok(_todos);
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        }

        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem input) // Dette er det som gjør at brukeren kan skrive inn gjøremål
        {
            var todo = new TodoItem
            {
                Id = _nextId++,
                Title = input.Title,
                IsCompleted = false
            };

            _todos.Add(todo);
            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }


        [HttpPut("{id:int}")]
        public ActionResult<TodoItem> update(int id, TodoItem input)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound();
            
            todo.Title = input.Title;
            todo.IsCompleted = input.IsCompleted;

            return Ok(todo);
        }

        [HttpDelete("{id:int}")]
        public ActionResult Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound();
            
            _todos.Remove(todo);
            return NoContent();
        }
    }
}