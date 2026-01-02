using MinTodo.Api.Models;
using MinTodo.Api.Models.Auth;

namespace MinTodo.Api.Services
{
    public  interface IAuthService // Grensesnitt for autentisering, registering og innlogging
    {
        Task<User> RegisterAsync(RegisterRequest request, string role = "User"); // metode signatur for registrering
        Task<string?> LoginAsync(LoginRequest request); // metode signatur for innlogging
    }
}