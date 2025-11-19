namespace MinTodo.Api.Models
{
    // Grunnmuren for nettsiden  - en TodoItem-modell
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}