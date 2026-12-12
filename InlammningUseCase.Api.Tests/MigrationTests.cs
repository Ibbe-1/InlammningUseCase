using InlammningUseCase.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InlammningUseCase.Api.Tests;

/// <summary>
/// Schemat ska komma ur migreringarna, inte ur <c>EnsureCreated</c>. Skillnaden
/// syns inte när appen kör – båda ger ett fungerande schema – men bara den ena
/// går att granska, rulla tillbaka och köra om i drift. Därför testas det.
/// </summary>
public sealed class MigrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Databasen_ar_skapad_av_migreringarna()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var applied = await db.Database.GetAppliedMigrationsAsync();
        var pending = await db.Database.GetPendingMigrationsAsync();

        Assert.NotEmpty(applied);
        Assert.Empty(pending);
    }

    [Fact]
    public void Modellen_och_migreringarna_har_inte_glidit_isar()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // En modelländring utan `dotnet ef migrations add` ger en väntande
        // migrering här. Det är den vanligaste vägen till ett schema i drift
        // som inte stämmer med koden som läser det.
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Seeddatan_finns_efter_uppstart()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.Equal(3, await db.Dealers.CountAsync());
        Assert.Equal(SeedData.EngineCount + 3, await db.Engines.CountAsync());
        Assert.True(await db.Advisories.AnyAsync());
    }
}
