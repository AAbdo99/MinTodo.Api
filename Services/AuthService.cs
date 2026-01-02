using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MinTodo.Api.Data;
using MinTodo.Api.Models;
using MinTodo.Api.Models.Auth;

namespace MinTodo.Api.Services
{
    // Konfig for JWT – matche appsettings: "Jwt": { ... }
    public class JwtSettings
    {
        public string Issuer { get; set; } = "MinTodo";
        public string Audience { get; set; } = "MinTodoClient";
        public string SecretKey { get; set; } = "";
        public int ExpiryMinutes { get; set; } = 60;
    }

    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly JwtSettings _jwtSettings;

        public AuthService(AppDbContext db, IOptions<JwtSettings> jwtOptions)
        {
            _db = db;
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<User> RegisterAsync(RegisterRequest request, string role = "User")
        {
            var existing = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (existing != null)
            {
                throw new InvalidOperationException("Brukernavnet er allerede tatt.");
            }

            var passwordHash = HashPassword(request.Password);

            var user = new User
            {
                Username = request.Username,
                PasswordHash = passwordHash,
                Name = request.Name ?? "",
                Age = request.Age,
                Email = request.Email ?? "",
                Role = role
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return user;
        }

        public async Task<string?> LoginAsync(LoginRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null)
                return null;

            if (!VerifyPassword(request.Password, user.PasswordHash))
                return null;

            return GenerateJwtToken(user);
        }

        // ---------- Passord-hjelpere ----------

        public static string HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[16];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            var key = pbkdf2.GetBytes(32);

            var resultBytes = new byte[48];
            Buffer.BlockCopy(salt, 0, resultBytes, 0, 16);
            Buffer.BlockCopy(key, 0, resultBytes, 16, 32);

            return Convert.ToBase64String(resultBytes);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var hashBytes = Convert.FromBase64String(storedHash);
            var salt = new byte[16];
            Buffer.BlockCopy(hashBytes, 0, salt, 0, 16);
            var storedKey = new byte[32];
            Buffer.BlockCopy(hashBytes, 16, storedKey, 0, 32);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            var computedKey = pbkdf2.GetBytes(32);

            return CryptographicOperations.FixedTimeEquals(storedKey, computedKey);
        }

        // ---------- JWT-generering ----------

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
