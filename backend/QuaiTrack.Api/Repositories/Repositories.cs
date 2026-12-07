using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using QuaiTrack.Api.Data;
using QuaiTrack.Api.Models;
using QuaiTrack.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace QuaiTrack.Api.Repositories;

// ─────────────────────────────────────────────────────────────────────────────
// GENERIC REPOSITORY
// ─────────────────────────────────────────────────────────────────────────────

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    public Repository(AppDbContext db)
    {
        _db  = db;
        _set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id)
        => await _set.FindAsync(id);

    public async Task<List<T>> GetAllAsync()
        => await _set.ToListAsync();

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _set.Where(predicate).ToListAsync();

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        => await _set.FirstOrDefaultAsync(predicate);

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        => await _set.AnyAsync(predicate);

    public async Task AddAsync(T entity)
        => await _set.AddAsync(entity);

    public void Update(T entity)
        => _set.Update(entity);

    public void Remove(T entity)
        => _set.Remove(entity);
}

// ─────────────────────────────────────────────────────────────────────────────
// UNIT OF WORK
// ─────────────────────────────────────────────────────────────────────────────

public interface IUnitOfWork : IDisposable
{
    IDockRepository      Docks         { get; }
    ITrailerRepository   Trailers      { get; }
    IPatioRepository     PatioEntries  { get; }
    IGarageRepository    GarageEntries { get; }
    IRepository<ActivityLog>       ActivityLogs        { get; }
    IRepository<SortiTask>         SortiTasks          { get; }
    IRepository<DieselLog>         DieselLogs          { get; }
    IRepository<AppUser>           AppUsers            { get; }
    IRepository<InventoryRound>    InventoryRounds     { get; }
    IRepository<InventoryRoundItem> InventoryRoundItems { get; }
    IRepository<RelèveNote>        RelèveNotes         { get; }
    IRepository<RelèveItem>        RelèveItems         { get; }
    IRepository<Alert>             AlertLogs           { get; }
    Task<int> SaveChangesAsync();
}

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public IDockRepository      Docks         { get; }
    public ITrailerRepository   Trailers      { get; }
    public IPatioRepository     PatioEntries  { get; }
    public IGarageRepository    GarageEntries { get; }
    public IRepository<ActivityLog>       ActivityLogs        { get; }
    public IRepository<SortiTask>         SortiTasks          { get; }
    public IRepository<DieselLog>         DieselLogs          { get; }
    public IRepository<AppUser>           AppUsers            { get; }
    public IRepository<InventoryRound>    InventoryRounds     { get; }
    public IRepository<InventoryRoundItem> InventoryRoundItems { get; }
    public IRepository<RelèveNote>        RelèveNotes         { get; }
    public IRepository<RelèveItem>        RelèveItems         { get; }
    public IRepository<Alert>             AlertLogs           { get; }

    public UnitOfWork(AppDbContext db)
    {
        _db                 = db;
        Docks               = new DockRepository(db);
        Trailers            = new TrailerRepository(db);
        PatioEntries        = new PatioRepository(db);
        GarageEntries       = new GarageRepository(db);
        ActivityLogs        = new Repository<ActivityLog>(db);
        SortiTasks          = new Repository<SortiTask>(db);
        DieselLogs          = new Repository<DieselLog>(db);
        AppUsers            = new Repository<AppUser>(db);
        InventoryRounds     = new Repository<InventoryRound>(db);
        InventoryRoundItems = new Repository<InventoryRoundItem>(db);
        RelèveNotes         = new Repository<RelèveNote>(db);
        RelèveItems         = new Repository<RelèveItem>(db);
        AlertLogs           = new Repository<Alert>(db);
    }

    public async Task<int> SaveChangesAsync()
        => await _db.SaveChangesAsync();

    public void Dispose()
        => _db.Dispose();
}

// ─────────────────────────────────────────────────────────────────────────────
// DOCK REPOSITORY
// ─────────────────────────────────────────────────────────────────────────────

public interface IDockRepository : IRepository<Dock>
{
    Task<List<Dock>> GetAllWithTrailerAsync();
    Task<Dock?> GetByDockNumberAsync(int dockNumber);
    Task<Dock?> GetByDockNumberWithTrailerAsync(int dockNumber);
    Task<bool> IsTrailerActiveElsewhereAsync(string trailerNumber, int excludeDockNumber);
}

public class DockRepository : Repository<Dock>, IDockRepository
{
    public DockRepository(AppDbContext db) : base(db) { }

    public async Task<List<Dock>> GetAllWithTrailerAsync()
        => await _set
            .Include(d => d.Trailer)
            .OrderBy(d => d.DockNumber)
            .ToListAsync();

    public async Task<Dock?> GetByDockNumberAsync(int dockNumber)
        => await _set.FirstOrDefaultAsync(d => d.DockNumber == dockNumber);

    public async Task<Dock?> GetByDockNumberWithTrailerAsync(int dockNumber)
        => await _set
            .Include(d => d.Trailer)
            .FirstOrDefaultAsync(d => d.DockNumber == dockNumber);

    public async Task<bool> IsTrailerActiveElsewhereAsync(string trailerNumber, int excludeDockNumber)
    {
        var activeStatuses = new[]
        {
            DockStatus.Ocupado, DockStatus.EnDechargement,
            DockStatus.AContinuer, DockStatus.EnRoute
        };

        return await _set
            .Include(d => d.Trailer)
            .AnyAsync(d => d.DockNumber != excludeDockNumber
                        && d.Trailer != null
                        && d.Trailer.TrailerNumber == trailerNumber
                        && activeStatuses.Contains(d.Status));
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// TRAILER REPOSITORY
// ─────────────────────────────────────────────────────────────────────────────

public interface ITrailerRepository : IRepository<Trailer>
{
    Task<Trailer?> GetByTrailerNumberAsync(string trailerNumber);
}

public class TrailerRepository : Repository<Trailer>, ITrailerRepository
{
    public TrailerRepository(AppDbContext db) : base(db) { }

    public async Task<Trailer?> GetByTrailerNumberAsync(string trailerNumber)
        => await _set.FirstOrDefaultAsync(t => t.TrailerNumber == trailerNumber);
}

// ─────────────────────────────────────────────────────────────────────────────
// PATIO REPOSITORY
// ─────────────────────────────────────────────────────────────────────────────

public interface IPatioRepository : IRepository<PatioEntry>
{
    Task<List<PatioEntry>> GetByTurnoAsync(Turno turno);
    Task<PatioEntry?> GetByTrailerAndTurnoAsync(string trailerNumber, Turno turno);
}

public class PatioRepository : Repository<PatioEntry>, IPatioRepository
{
    public PatioRepository(AppDbContext db) : base(db) { }

    public async Task<List<PatioEntry>> GetByTurnoAsync(Turno turno)
        => await _set
            .Where(p => p.Turno == turno)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<PatioEntry?> GetByTrailerAndTurnoAsync(string trailerNumber, Turno turno)
        => await _set
            .FirstOrDefaultAsync(p => p.TrailerNumber == trailerNumber && p.Turno == turno && !p.IsArchived);
}

// ─────────────────────────────────────────────────────────────────────────────
// GARAGE REPOSITORY
// ─────────────────────────────────────────────────────────────────────────────

public interface IGarageRepository : IRepository<GarageEntry>
{
    Task<List<GarageEntry>> GetActiveWithTrailerAsync();
    Task<GarageEntry?> GetByIdWithTrailerAsync(int id);
}

public class GarageRepository : Repository<GarageEntry>, IGarageRepository
{
    public GarageRepository(AppDbContext db) : base(db) { }

    public async Task<List<GarageEntry>> GetActiveWithTrailerAsync()
        => await _set
            .Include(g => g.Trailer)
            .Where(g => g.Status != GarageStatus.Pret || g.RepairedAt > DateTime.UtcNow.AddDays(-1))
            .OrderByDescending(g => g.EnteredAt)
            .ToListAsync();

    public async Task<GarageEntry?> GetByIdWithTrailerAsync(int id)
        => await _set
            .Include(g => g.Trailer)
            .FirstOrDefaultAsync(g => g.Id == id);
}