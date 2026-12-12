using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InlammningUseCase.Infrastructure.Persistence;

/// <summary>
/// Används bara av <c>dotnet ef</c> när en migrering skapas eller skriptas.
/// Utan den här startar verktyget API:t för att hitta kontexten, och då körs
/// seedningen i uppstarten som en bieffekt av att lägga till en migrering.
///
/// Anslutningssträngen spelar ingen roll vid designtillfället – schemat
/// genereras ur modellen, inte ur en befintlig databas – men providern gör
/// det, eftersom det är SQLite-dialekten migreringen skrivs i.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
        => new(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=designtime.db")
            .Options);
}
