using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// Startar hela API:t mot en riktig relationsdatabas (SQLite i minnet) och med
/// den riktiga seeddatan. Behörighetstesterna måste gå genom API-ytan –
/// en enhetstestad regel som inte är kopplad till endpointen skyddar
/// ingenting (07, Teststrategi).
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString = $"Data Source=serviceraad-test-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
    private SqliteConnection? _keepAlive;

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Databasen i minnet lever bara så länge någon håller en anslutning öppen.
        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();

        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
        builder.UseSetting("Jwt:Key", "test-nyckel-for-serviceraad-integrationstester-minst-32-tecken");
    }

    /// <summary>Loggar in och returnerar en klient med token i Authorization-huvudet.</summary>
    public async Task<HttpClient> LoginAsync(string email)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Demo!1234" });
        response.EnsureSuccessStatusCode();

        var login = await response.Content.ReadFromJsonAsync<LoginDto>(Json);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }

    public Task<HttpClient> AnalystAsync() => LoginAsync("sam@volvopenta.example");
    public Task<HttpClient> OtherAnalystAsync() => LoginAsync("maja@volvopenta.example");
    public Task<HttpClient> ManagerGoteborgAsync() => LoginAsync("chef.goteborg@nordmarin.example");
    public Task<HttpClient> ManagerStockholmAsync() => LoginAsync("chef.stockholm@hamnverkstaden.example");
    public Task<HttpClient> TechnicianTinaAsync() => LoginAsync("tina@nordmarin.example");
    public Task<HttpClient> TechnicianTomasAsync() => LoginAsync("tomas@nordmarin.example");
    public Task<HttpClient> RegionAsync() => LoginAsync("region.norden@volvopenta.example");

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
            _keepAlive?.Dispose();
    }
}

internal sealed record LoginDto(string Token, string Role, Guid? DealerId, Guid? TechnicianId);

internal sealed record AdvisoryDto(
    Guid Id,
    string EngineSerial,
    Guid DealerId,
    string Status,
    string Priority,
    DateTimeOffset? PublishedAt,
    DateTimeOffset? DueDate,
    Guid? AssignedTechnicianId,
    string? ReturnComment,
    int ReturnCount,
    OutcomeDto? Outcome,
    EngineDto? Engine);

internal sealed record EngineDto(
    string SerialNumber,
    string Model,
    string Segment,
    int OperatingHours,
    string CustomerId);

internal sealed record OutcomeDto(string Result, string WorkPerformed, double Hours);

internal sealed record EventDto(string EventType, Guid ActorId, DateTimeOffset Timestamp, string Payload);

internal sealed record TechnicianDto(Guid Id, string Name);

internal sealed record MetricsDto(
    int PublishedCount,
    int WithOutcomeCount,
    double? OutcomeRate,
    List<AccuracyDto> Accuracy);

internal sealed record AccuracyDto(
    string Group,
    int FaultConfirmed,
    int NoFaultFound,
    int CouldNotPerform,
    double? Accuracy);
