namespace MinTodo.Api.Models.Auth
{

    public class RegisterRequest // DTO eller Data Transfer Object for registreringsforespørsel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // Felt som ikke er påkrevd men kan inkluderes ved registrering og profil informasjon
        public string Name { get; set; } = string.Empty;
        public int Age {get; set; }
        public string Email { get; set; } = string.Empty;
    }
}