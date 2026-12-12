using InlammningUseCase.Domain.Advisories;
using InlammningUseCase.Domain.Dealers;
using InlammningUseCase.Domain.Engines;
using InlammningUseCase.Domain.Technicians;
using InlammningUseCase.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace InlammningUseCase.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Advisory> Advisories => Set<Advisory>();
    public DbSet<AdvisoryEvent> AdvisoryEvents => Set<AdvisoryEvent>();
    public DbSet<Outcome> Outcomes => Set<Outcome>();
    public DbSet<Engine> Engines => Set<Engine>();
    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<LoginAttempt> LoginAttempts => Set<LoginAttempt>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Alla Guid-nycklar sätts i domänen, aldrig av databasen. Utan det här
        // tolkar EF en nyskapad händelse med satt nyckel som en befintlig rad
        // och försöker uppdatera i stället för att lägga till.
        model.Entity<Dealer>().Property(d => d.Id).ValueGeneratedNever();
        model.Entity<Technician>().Property(t => t.Id).ValueGeneratedNever();
        model.Entity<AppUser>().Property(u => u.Id).ValueGeneratedNever();
        model.Entity<Advisory>().Property(a => a.Id).ValueGeneratedNever();
        model.Entity<AdvisoryEvent>().Property(e => e.Id).ValueGeneratedNever();
        model.Entity<Outcome>().Property(o => o.Id).ValueGeneratedNever();

        model.Entity<Dealer>(b =>
        {
            b.HasKey(d => d.Id);
            b.Property(d => d.Name).IsRequired();
            b.Property(d => d.Region).IsRequired();
        });

        model.Entity<Engine>(b =>
        {
            b.HasKey(e => e.SerialNumber);
            b.Property(e => e.Model).IsRequired();
            b.Property(e => e.Segment).HasConversion<string>().IsRequired();
            // Obligatorisk, inte nullbar: varje motor hör till exakt en återförsäljare (svar 2).
            b.Property(e => e.DealerId).IsRequired();
            b.HasOne<Dealer>().WithMany().HasForeignKey(e => e.DealerId).OnDelete(DeleteBehavior.Restrict);
        });

        model.Entity<Technician>(b =>
        {
            b.HasKey(t => t.Id);
            b.Property(t => t.Name).IsRequired();
            b.HasOne<Dealer>().WithMany().HasForeignKey(t => t.DealerId).OnDelete(DeleteBehavior.Restrict);

            b.Property(t => t.Certifications)
                .HasConversion(
                    list => string.Join(';', list),
                    text => text.Length == 0 ? new List<string>() : text.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList(),
                    new ValueComparer<List<string>>(
                        (a, b2) => a!.SequenceEqual(b2!),
                        list => list.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
                        list => list.ToList()));
        });

        model.Entity<AppUser>(b =>
        {
            b.HasKey(u => u.Id);
            b.HasIndex(u => u.Email).IsUnique();
            b.Property(u => u.Email).IsRequired();
            b.Property(u => u.PasswordHash).IsRequired();
            b.Property(u => u.Role).HasConversion<string>().IsRequired();
        });

        // E-postadressen är nyckeln. Raden finns per inskickad adress, också
        // för adresser utan konto – annars skulle bara riktiga konton kunna
        // låsas, och låsningen i sig vore ett svar på vilka konton som finns.
        model.Entity<LoginAttempt>(b =>
        {
            b.HasKey(a => a.Email);
            b.Property(a => a.Email).HasMaxLength(320);
        });

        model.Entity<Advisory>(b =>
        {
            b.HasKey(a => a.Id);
            b.Property(a => a.EngineSerial).IsRequired();
            b.Property(a => a.Observation).IsRequired();
            b.Property(a => a.SignalType).IsRequired();
            b.Property(a => a.Status).HasConversion<string>().IsRequired();
            b.Property(a => a.Priority).HasConversion<string>().IsRequired();
            b.Property(a => a.AdvisoryType).HasConversion<string>().IsRequired();

            b.HasOne<Engine>().WithMany().HasForeignKey(a => a.EngineSerial).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Dealer>().WithMany().HasForeignKey(a => a.DealerId).OnDelete(DeleteBehavior.Restrict);

            // Händelseloggen nås via backing-fältet: inget utanför aggregatet
            // kan lägga till eller ändra en händelse (AK-14.2).
            b.Ignore(a => a.Events);
            b.HasMany<AdvisoryEvent>("_events")
                .WithOne()
                .HasForeignKey(e => e.AdvisoryId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(a => a.Outcome)
                .WithOne()
                .HasForeignKey<Outcome>(o => o.AdvisoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        model.Entity<AdvisoryEvent>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.EventType).HasConversion<string>().IsRequired();
            b.Property(e => e.Payload).IsRequired();
        });

        model.Entity<Outcome>(b =>
        {
            b.HasKey(o => o.Id);
            b.HasIndex(o => o.AdvisoryId).IsUnique();
            b.Property(o => o.Result).HasConversion<string>().IsRequired();
            b.Property(o => o.WorkPerformed).IsRequired();
        });
    }
}
