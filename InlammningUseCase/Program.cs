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
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Render och de flesta containervärdar talar om vilken port de vill nå appen
// på genom PORT. Utan den här raden lyssnar Kestrel på sin standardport,
// värden får inget svar på hälsokontrollen och driftsättningen rullas tillbaka
// utan att något i loggen ser trasigt ut.
var port = Environment.GetEnvironmentVariable("PORT");

if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://*:{port}");

// Server: Kestrel säger bara vilken serverprogramvara som ska letas upp i
// sårbarhetsdatabasen. Huvudet gör ingen nytta för någon som ska använda
// API:t (docs/sakerhet).
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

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

// Render avslutar TLS och skickar vidare över http internt. Utan de här
// raderna tror appen att varje begäran är okrypterad, och då hoppar
// HSTS-middlewaren över sitt huvud – skyddet hade funnits i koden men inte i
// svaret. KnownProxies töms för att plattformens proxy-adress inte är känd i
// förväg; det är försvarbart här eftersom plattformen är enda vägen in, och
// det är ett beslut och inte en slump (docs/sakerhet).
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// CORS behövs bara i utveckling, där Vite står på 5173 och API:t på 5199. I
// drift ligger klienten i wwwroot bakom samma Kestrel, alltså samma origin –
// och då ska det inte finnas någon tillåten främmande origin alls.
if (builder.Environment.IsDevelopment())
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

app.UseForwardedHeaders();
app.UseSecurityHeaders();

// NFR-7: all åtkomst över TLS. Render avslutar TLS och skickar vidare över
// http internt, så HSTS-huvudet sätts här och passerar ut genom proxyn.
if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.UseDomainExceptionHandling();

if (app.Environment.IsDevelopment())
    app.UseCors();

// Den byggda React-klienten ligger i wwwroot i avbildningen. I utveckling är
// katalogen tom och Vite serverar klienten i stället – samma kod, två lägen.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// Hälsokontroll för driftsplattformen. Den rör inte databasen med flit: den
// ska svara på frågan "lever processen", inte "är allt i hela systemet bra".
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapAuthEndpoints();
app.MapAdvisoryEndpoints();
app.MapReferenceEndpoints();
app.MapAnalyticsEndpoints();

// Allt under /api som ingen endpoint matchat är ett fel, inte en sida. Utan
// den här raden skulle reservvägen nedan svara med index.html på en PUT mot
// /api/advisories/{id}/outcome – alltså 200 på något som uttryckligen inte ska
// finnas (MB-7, AK-14.2). Literala rutter vinner över en catch-all, så den här
// fångar bara det som verkligen blev över.
app.Map("/api/{**resten}", () => Results.NotFound());

// Klientens router äger resten av adresserna. En direktlänk till /inkorg/<id>
// ska ge appen, inte 404 från Kestrel.
app.MapFallbackToFile("index.html");

app.Run();

/// <summary>Synliggör Program för WebApplicationFactory i integrationstesterna.</summary>
public partial class Program;
