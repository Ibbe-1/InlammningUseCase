using System.Text;
using System.Text.Json.Serialization;
using InlammningUseCase.Api.Auth;
using InlammningUseCase.Api.Common;
using InlammningUseCase.Api.Endpoints;
using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.UseCases;
using InlammningUseCase.Infrastructure;
using InlammningUseCase.Infrastructure.Persistence;
using InlammningUseCase.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

if (string.IsNullOrWhiteSpace(jwtOptions.Key))
{
    // Utvecklingsnyckel. I drift kommer nyckeln ur konfiguration eller en
    // hemlighetstjänst – aldrig ur koden.
    if (!builder.Environment.IsDevelopment() && !builder.Environment.IsEnvironment("Testing"))
        throw new InvalidOperationException("Jwt:Key måste vara satt utanför utvecklingsmiljön");

    jwtOptions.Key = "utvecklingsnyckel-for-serviceraad-sprint-1-minst-32-tecken";
}

var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=serviceraad.db";

builder.Services
    .AddInfrastructure(connectionString, jwtOptions)
    .AddUseCases();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

// React-klienten är ett eget projekt och pratar REST (07, Teknikval).
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins("http://localhost:5173", "https://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// Schemat kommer ur migreringarna, inte ur EnsureCreated. Skillnaden är att
// samma väg gäller lokalt, i CI och i drift, och att en modelländring blir en
// fil som går att granska i en PR i stället för ett schema som bara uppstår.
// Seedningen är idempotent och avbryter om det redan finns data.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    await SeedData.EnsureSeededAsync(
        db,
        scope.ServiceProvider.GetRequiredService<IPasswordHasher>(),
        scope.ServiceProvider.GetRequiredService<IClock>().Now);
}

app.UseDomainExceptionHandling();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new
{
    name = "Serviceråd – Web API",
    sprint = 1,
    docs = "docs/06-teknisk-plan.md"
}));

app.MapAuthEndpoints();
app.MapAdvisoryEndpoints();
app.MapReferenceEndpoints();
app.MapAnalyticsEndpoints();

app.Run();

/// <summary>Synliggör Program för WebApplicationFactory i integrationstesterna.</summary>
public partial class Program;
