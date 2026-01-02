using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinTodo.Api.Models.Auth;
using MinTodo.Api.Services;

namespace MinTodo.Api.Controllers;

[ApiController] /// Controller for håndtering av autentisering (registrering og innlogging)
[Route("api/[controller]")] // Ruter til /api/auth
public class AuthController : ControllerBase // Arver fra ControllerBase for API-funksjonalitet
{
    private readonly IAuthService _authService; // Avhengighetsinjisering av AuthService via grensesnitt

    public AuthController(IAuthService authService) // Konstruktør for å motta AuthService
    {
        _authService = authService; // Tildel tjenesten til privat felt
    }

    // POST: /api/auth/register
    [HttpPost("register")] //ruter til /api/auth/register som er der requests for registrering sendes inn til server-siden
    public async Task<IActionResult> Register([FromBody] RegisterRequest request) // Asynkron action for registrering av ny bruker
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) // Validering av input med ved bruk av betingelse
            return BadRequest("Brukernavn og passord er påkrevd."); // Returner 400 Bad Request hvis brukernavn eller passord mangler

        try // dersom det overstående er ok, prøv å registrere brukeren
        {
            var user = await _authService.RegisterAsync(request); // Kall AuthService for å registrere brukeren asynkront
            return Ok(new // Returner 200 OK med brukerinfo (uten passord) det er en http statuskode som vises til kunden
            {
                user.Id, 
                user.Username,
                user.Name,
                user.Email,
                user.Role
            });
        }
        catch (InvalidOperationException ex) // Fang spesifikk unntak for å håndtere feil under registrering
        {
            return Conflict(ex.Message); // 409 hvis brukernavn allerede finnes
        }
    }

    // POST: /api/auth/login
    [HttpPost("login")] // Ruter til /api/auth/login for innloggingsforespørsler
    public async Task<IActionResult> Login([FromBody] LoginRequest request) // Asynkron action for brukerinnlogging
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) // Validering av input
            return BadRequest("Brukernavn og passord er påkrevd."); // Returner 400 Bad Request hvis brukernavn eller passord mangler

        var token = await _authService.LoginAsync(request); // Kall AuthService for å logge inn brukeren og få JWT-token
        if (token == null) // Hvis token er null, betyr det ugyldig innloggingsforsøk
            return Unauthorized("Ugyldig brukernavn eller passord."); // Returner 401 Unauthorized

        return Ok(new { token }); // Returner 200 OK med JWT-token ved vellykket innlogging
    }

    // En oppdatering for å støtte rolle registrering som er ment kun for superadministrator
    // POST: /api/auth/registtrer-admin
    [HttpPost("register-admin")]
    [Authorize(Roles = "SuperAdmin")] // Dette sørger for å begrense andre roller enn admin til å lage admin brukere- sikkerhet
    public async Task<IActionResult> RegisterAdmin([FromBody] RegisterRequest request) // Denne metoden lar superadministrator opprette nye administratorbrukere
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) // Validering av input
            return BadRequest("Brukernavn og passord er påkrevd."); // Returner 400 Bad Request hvis brukernavn eller passord mangler sikkerhetssjekk om brukeren er en bruker og om den har rettigheter.

        try // Prøv å registrere en ny administratorbruker
        {
            var user = await _authService.RegisterAsync(request, role: "Admin"); // Kall AuthService for å registrere brukeren som administrator
            if (user == null) // Hvis brukeren ikke ble opprettet, returner 409 Conflict
                return Conflict("Brukernavnet er allerede tatt."); // Returner 409 Conflict hvis brukernavnet allerede finnes
            return Ok(new   // Returner 200 OK med brukerinfo (uten passord) ved vellykket registrering
            {
                user.Id,
                user.Username,
                user.Role
            });
        }
        catch (InvalidOperationException ex) // Fang spesifikk unntak for å håndtere feil under registrering
        {
            return Conflict(ex.Message); // Returner 409 Conflict hvis brukernavnet allerede finnes
        }
    }
}
