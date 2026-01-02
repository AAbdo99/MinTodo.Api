using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MinTodo.Api.Data;
using MinTodo.Api.Models;
using MinTodo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// 💡 Konfigurer tjenester (Dependency Injection)
// ============================================================================

// Oppsett av database (SQLite + EF Core)
// UseSqlite leser connection string fra appsettings.json -> ConnectionStrings:DefaultConnection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=todo.db"));

// Binder JWT-innstillinger fra appsettings.json
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

// Registrer tjenestene
builder.Services.AddScoped<IAuthService, AuthService>();     // Authentisering
builder.Services.AddScoped<ITodoService, EfTodoService>();   // TodoService (EF Core)

// Konfigurer JWT autentisering
var key = Encoding.UTF8.GetBytes(jwtSettings!.SecretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ============================================================================
// 💾 Seed standarddata (brukere og todo) ved oppstart
// ============================================================================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    DataSeeder.SeedDatabase(db, logger);
}

// ============================================================================
// 🌐 Konfigurer HTTP-request pipeline
// ============================================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();             // Serverer statiske filer (index.html, css, js)
app.MapFallbackToFile("index.html"); // Fallback til SPA (frontend)
app.UseAuthentication();          // Aktiver autentisering (JWT)
app.UseAuthorization();           // Aktiver autorisasjon (roller og rettigheter)
app.MapControllers();             // Aktiver API-endepunkter

app.Run();

