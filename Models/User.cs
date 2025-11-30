using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MinTodo.Api.Models;

// Denne klassen representerer en bruker i applikasjonen og kan brukes til
// å knytte gjøremål til spesifikke brukere i fremtiden.

public class User
{
    public int Id { get; set; } // Primærnøkkel for brukeren
    
    [Required]
    public string Username { get; set; } = string.Empty; // Brukernavn påkrevd

    public string PasswordHash { get; set; } = string.Empty; // Hash av brukerens passord

    // profilinformasjon til bruker 

    public string Name {get; set; } = string.Empty;
    public int Age {get; set;  }
    public string Email {get; set; } = string.Empty;
    public string PhoneNumber {get; set; } = string.Empty;

    // Applikasjonen har to ulike roller, en vanlig bruker og en administrator.
    // Dette kan brukes til å gi ulike rettigheter i applikasjonen.
    public string Role { get; set; } = "User"; // Standardrolle er "User"

    [JsonIgnore]
    public List<TodoItem> Todos { get; set; } = new(); // Navigasjonsegenskap til brukerens gjøremål
}
