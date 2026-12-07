using Microsoft.EntityFrameworkCore;
using QuaiTrack.Api.Models;

namespace QuaiTrack.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── Tables ───────────────────────────────────────────────────────────────
    public DbSet<Dock> Docks => Set<Dock>();
    public DbSet<Trailer> Trailers => Set<Trailer>();
    public DbSet<GarageEntry> GarageEntries => Set<GarageEntry>();
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<PatioEntry> PatioEntries => Set<PatioEntry>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<SortiTask> SortiTasks => Set<SortiTask>();
    public DbSet<DieselLog> DieselLogs => Set<DieselLog>();
    public DbSet<InventoryRound> InventoryRounds => Set<InventoryRound>();
    public DbSet<InventoryRoundItem> InventoryRoundItems => Set<InventoryRoundItem>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<RelèveNote> RelèveNotes => Set<RelèveNote>();
    public DbSet<RelèveItem> RelèveItems => Set<RelèveItem>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── AppUser ──────────────────────────────────────────────────────────────
modelBuilder.Entity<AppUser>(e =>
{
    e.HasIndex(u => u.UserName).IsUnique();
    e.Property(u => u.Role).HasConversion<string>();
});

// ── Seed: usuarios iniciales ─────────────────────────────────────────────
modelBuilder.Entity<AppUser>().HasData(
    new AppUser { Id = 1, UserName = "coord1", FullName = "Marie Tremblay", PasswordHash = "AQAAAAEAACcQAAAAEDummyHashForNow", Role = UserRole.Coordinateur, PreferredLanguage = "fr", IsActive = true },
    new AppUser { Id = 2, UserName = "alex",  FullName = "Alex Martin",   PasswordHash = "AQAAAAEAACcQAAAAEDummyHashForNow", Role = UserRole.Shunter,       PreferredLanguage = "es", IsActive = true },
    new AppUser { Id = 3, UserName = "admin",  FullName = "Admin QuaiTrack",    PasswordHash = "AQAAAAEAACcQAAAAEDummyHashForNow", Role = UserRole.Admin,         PreferredLanguage = "fr", IsActive = true }

);
// ── RefreshToken ──────────────────────────────────────────────────────────
modelBuilder.Entity<RefreshToken>(e =>
{
    e.HasIndex(r => r.Token).IsUnique();
    e.HasOne(r => r.User)
     .WithMany()
     .HasForeignKey(r => r.UserId)
     .OnDelete(DeleteBehavior.Cascade);
});
// ── DieselLog ─────────────────────────────────────────────────────────────
modelBuilder.Entity<DieselLog>(e =>
{
    e.HasIndex(d => d.CreatedAt);
    e.HasIndex(d => d.Camion);
});

// ── SortiTask ─────────────────────────────────────────────────────────────
modelBuilder.Entity<SortiTask>(e =>
{
    e.HasIndex(s => s.IsCompleted);
});

        // ── Dock ─────────────────────────────────────────────────────────────
        modelBuilder.Entity<Dock>(e =>
        {
            e.HasIndex(d => d.DockNumber).IsUnique();
            e.Property(d => d.Status).HasConversion<string>();
            e.Property(d => d.TemperatureType).HasConversion<string>();
        });

        // ── Trailer ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Trailer>(e =>
        {
            e.HasIndex(t => t.TrailerNumber);
            e.Property(t => t.Status).HasConversion<string>();
        });

        // ── GarageEntry ──────────────────────────────────────────────────────
        modelBuilder.Entity<GarageEntry>(e =>
        {
            e.HasOne(g => g.Trailer)
             .WithMany()
             .HasForeignKey(g => g.TrailerId)
             .OnDelete(DeleteBehavior.Restrict);
            e.Property(g => g.Status).HasConversion<string>();
        });

        // ── PatioEntry ───────────────────────────────────────────────────────
        modelBuilder.Entity<PatioEntry>(e =>
        {
            e.Property(p => p.Status).HasConversion<string>();
            e.Property(p => p.TemperatureType).HasConversion<string>();
            e.Property(p => p.Turno).HasConversion<string>();
        });
        
        // Shunter rond
        modelBuilder.Entity<InventoryRound>(e =>
{
    e.Property(r => r.Status).HasConversion<string>();
    e.Property(r => r.Turno).HasConversion<string>();
});

modelBuilder.Entity<InventoryRoundItem>(e =>
{
    e.Property(i => i.Status).HasConversion<string>();
    e.Property(i => i.TemperatureType).HasConversion<string>();
    e.HasOne(i => i.Round)
     .WithMany(r => r.Items)
     .HasForeignKey(i => i.RoundId)
     .OnDelete(DeleteBehavior.Cascade);
});

        // ── Seed: 50 docks ───────────────────────────────────────────────────
        var docks = new List<Dock>();
        for (int i = 1; i <= 50; i++)
        {
            var dock = new Dock
            {
                Id = i,
                DockNumber = i,
                Status = DockStatus.Libre
            };

            // Portes fixes
            switch (i)
            {
                case 26: dock.IsSpecial = true; dock.SpecialLabel = "POUBELLES"; dock.Status = DockStatus.Special; break;
                case 27: dock.IsSpecial = true; dock.SpecialLabel = "ENTREPÔT CONGELÉ"; dock.Status = DockStatus.Special; break;
                case 28: dock.IsSpecial = true; dock.SpecialLabel = "ENTREPÔT SEC"; dock.Status = DockStatus.Special; break;
                case 29: dock.IsSpecial = true; dock.SpecialLabel = "ENTREPÔT FRAIS"; dock.Status = DockStatus.Special; break;
            }

            docks.Add(dock);
        }
        modelBuilder.Entity<Dock>().HasData(docks);
    }
}
