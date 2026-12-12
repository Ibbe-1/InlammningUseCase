using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Dealers;
using InlammningUseCase.Domain.Engines;
using InlammningUseCase.Domain.Technicians;
using InlammningUseCase.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace InlammningUseCase.Infrastructure.Persistence;

public sealed class AdvisoryRepository(AppDbContext db) : IAdvisoryRepository
{
    public async Task<Advisory?> GetAsync(Guid id, CancellationToken ct = default)
        => await Query().FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task AddAsync(Advisory advisory, CancellationToken ct = default)
        => await db.Advisories.AddAsync(advisory, ct);

    /// <summary>Utkast hör inte hit – de har aldrig nått någon verkstad (AK-02.8).</summary>
    public async Task<IReadOnlyList<Advisory>> ForDealerAsync(Guid dealerId, CancellationToken ct = default)
        => await Query()
            .Where(a => a.DealerId == dealerId && a.Status != AdvisoryStatus.Utkast)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Advisory>> ForTechnicianAsync(Guid technicianId, CancellationToken ct = default)
        => await Query()
            .Where(a => a.AssignedTechnicianId == technicianId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Advisory>> ForAnalystAsync(Guid analystId, CancellationToken ct = default)
        => await Query()
            .Where(a => a.CreatedByAnalyst == analystId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Advisory>> PublishedAsync(CancellationToken ct = default)
        => await Query()
            .Where(a => a.PublishedAt != null)
            .ToListAsync(ct);

    private IQueryable<Advisory> Query()
        => db.Advisories
            .Include(a => a.Outcome)
            .Include("_events")
            .AsSplitQuery();
}

public sealed class EngineRepository(AppDbContext db) : IEngineRepository
{
    public async Task<Engine?> GetAsync(string serialNumber, CancellationToken ct = default)
        => await db.Engines.FirstOrDefaultAsync(e => e.SerialNumber == serialNumber, ct);

    public async Task<IReadOnlyDictionary<string, Engine>> ForSerialsAsync(
        IEnumerable<string> serialNumbers,
        CancellationToken ct = default)
    {
        var unika = serialNumbers.Distinct().ToArray();

        if (unika.Length == 0)
            return new Dictionary<string, Engine>();

        return await db.Engines
            .Where(e => unika.Contains(e.SerialNumber))
            .ToDictionaryAsync(e => e.SerialNumber, ct);
    }
}

public sealed class DealerRepository(AppDbContext db) : IDealerRepository
{
    public async Task<Dealer?> GetAsync(Guid id, CancellationToken ct = default)
        => await db.Dealers.FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<IReadOnlyList<Dealer>> AllAsync(CancellationToken ct = default)
        => await db.Dealers.OrderBy(d => d.Name).ToListAsync(ct);
}

public sealed class TechnicianRepository(AppDbContext db) : ITechnicianRepository
{
    public async Task<Technician?> GetAsync(Guid id, CancellationToken ct = default)
        => await db.Technicians.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<Technician>> ActiveForDealerAsync(Guid dealerId, CancellationToken ct = default)
        => await db.Technicians
            .Where(t => t.DealerId == dealerId && t.Active)
            .OrderBy(t => t.Name)
            .ToListAsync(ct);
}

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task<AppUser?> ByEmailAsync(string email, CancellationToken ct = default)
        => await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
}

public sealed class LoginAttemptRepository(AppDbContext db) : ILoginAttemptRepository
{
    public async Task<LoginAttempt?> ByEmailAsync(string email, CancellationToken ct = default)
        => await db.LoginAttempts.FirstOrDefaultAsync(a => a.Email == email, ct);

    public async Task AddAsync(LoginAttempt attempt, CancellationToken ct = default)
        => await db.LoginAttempts.AddAsync(attempt, ct);
}

public sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
