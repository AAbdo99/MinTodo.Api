namespace MinTodo.Api.Models.Auth
{
    public class LoginRequest // DTO for innloggingsforespørsel
    {
       public string Username { get; set; } = string.Empty;
       public string Password { get; set; } = string.Empty;
    }

    // La til JTW biblotekene System.IdentityModel.Tokens.Jwt via NuGet for å håndtere JWT-tokens
    // Terminalen: dotnet add package System.IdentityModel.Tokens.Jwt
}