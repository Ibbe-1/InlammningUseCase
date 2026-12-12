using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Application.UseCases;
using InlammningUseCase.Infrastructure.Persistence;
using InlammningUseCase.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InlammningUseCase.Infrastructure;

public static class InfrastructureServices
{
    /// <summary>
    /// Sprint 1 kör SQLite, så att <c>dotnet run</c> och <c>dotnet test</c>
    /// fungerar utan databasserver. Provider-bytet till SQL Server eller
    /// PostgreSQL (07, Teknikval) är en rad här.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, JwtOptions jwtOptions)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IAdvisoryRepository, AdvisoryRepository>();
        services.AddScoped<IEngineRepository, EngineRepository>();
        services.AddScoped<IDealerRepository, DealerRepository>();
        services.AddScoped<ITechnicianRepository, TechnicianRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ILoginAttemptRepository, LoginAttemptRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ISecurityLog, SecurityLog>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton(jwtOptions);
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();

        return services;
    }

    /// <summary>Use cases ur [06](../docs/06-teknisk-plan.md#arkitektur).</summary>
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<LoginUser>();
        services.AddScoped<CreateAdvisory>();
        services.AddScoped<PublishAdvisory>();
        services.AddScoped<AcknowledgeAdvisory>();
        services.AddScoped<AssignTechnician>();
        services.AddScoped<RegisterOutcome>();
        services.AddScoped<ReturnAdvisory>();
        services.AddScoped<RerouteAdvisory>();
        services.AddScoped<AdvisoryQueries>();
        services.AddScoped<AnalyticsQueries>();

        return services;
    }
}
