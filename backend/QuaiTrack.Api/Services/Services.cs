using Microsoft.AspNetCore.SignalR;
using QuaiTrack.Api.DTOs;
using QuaiTrack.Api.Hubs;
using QuaiTrack.Api.Models;
using QuaiTrack.Api.Repositories;
using QuaiTrack.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace QuaiTrack.Api.Services;

// ─────────────────────────────────────────────────────────────────────────────
// PATIO SERVICE
// ─────────────────────────────────────────────────────────────────────────────

public interface IPatioService
{
    Task<List<PatioEntryDto>> GetCurrentTurnoAsync();
    Task<PatioEntryDto> AddEntryAsync(CreatePatioEntryRequest request, string userId);
    Task DeleteEntryAsync(int id);
    Task<PatioEntryDto?> ToggleDieselAsync(int id);
}

public class PatioService : IPatioService
{
    private readonly IUnitOfWork _uow;
    private readonly IHubContext<QuaiHub> _hub;

    public PatioService(IUnitOfWork uow, IHubContext<QuaiHub> hub)
    {
        _uow = uow;
        _hub = hub;
    }
public async Task<PatioEntryDto?> ToggleDieselAsync(int id)
{
    var entry = await _uow.PatioEntries.GetByIdAsync(id);
    if (entry is null) return null;
    entry.NeedsDiesel = !entry.NeedsDiesel;
    await _uow.SaveChangesAsync();
    var dto = MapToDto(entry, new Dictionary<string, string>());
    await _hub.Clients.All.SendAsync(QuaiHub.Events.PatioUpdated, dto);
    return dto;
}
public async Task<List<PatioEntryDto>> GetCurrentTurnoAsync()
{
    var currentTurno = GetCurrentTurno();

    // ¿Ya hay una tournée cerrada en el turno actual?
var allUsers = await _uow.AppUsers.GetAllAsync();
    var userDict = allUsers.ToDictionary(u => u.Id.ToString(), u => u.FullName ?? u.UserName);
    var tourneeCerradaHoy = await _uow.InventoryRounds
        .AnyAsync(r => r.Turno == currentTurno && r.Status == RoundStatus.Cerrada);
    if (tourneeCerradaHoy)
    {
        var entries = await _uow.PatioEntries
            .FindAsync(p => p.Turno == currentTurno && !p.IsArchived);
        return entries
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToDto(p, userDict))
            .ToList();
    }
    else
    {
        var ultimaTournee = await _uow.InventoryRounds
            .FirstOrDefaultAsync(r => r.Status == RoundStatus.Cerrada);
        var since = ultimaTournee?.ClosedAt ?? DateTime.UtcNow.AddHours(-48);
        var entries = await _uow.PatioEntries
            .FindAsync(p => p.CreatedAt >= since && !p.IsArchived);
        return entries
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToDto(p, userDict))
            .ToList();
    }
}
  
    public async Task<PatioEntryDto> AddEntryAsync(CreatePatioEntryRequest request, string userId)
    {
        var entry = new PatioEntry
        {
            TrailerNumber   = request.TrailerNumber.ToUpper(),
            Status          = Enum.Parse<TrailerStatus>(request.Status, true),
            Content         = request.Content,
            TemperatureType = string.IsNullOrEmpty(request.TemperatureType)
                ? null
                : Enum.Parse<TemperatureType>(request.TemperatureType, true),
            NeedsDiesel     = request.NeedsDiesel,
            Notes           = request.Notes,
            Turno           = GetCurrentTurno(),
            CreatedByUserId = userId
        };

        await _uow.PatioEntries.AddAsync(entry);
        await _uow.SaveChangesAsync();

        var user     = await _uow.AppUsers.FirstOrDefaultAsync(u => u.Id.ToString() == userId);
        var userName = user?.FullName ?? userId;
        var dto      = MapToDto(entry, new Dictionary<string, string> { { userId, userName } });

        await _hub.Clients.All.SendAsync(QuaiHub.Events.PatioUpdated, dto);
        return dto;
    }

    public async Task DeleteEntryAsync(int id)
    {
        var entry = await _uow.PatioEntries.GetByIdAsync(id);
        if (entry is not null)
        {
            _uow.PatioEntries.Remove(entry);
            await _uow.SaveChangesAsync();
        }
    }

    // internal para que InventoryService pueda usarlo sin duplicar
    internal static Turno GetCurrentTurno()
    {
        var hour = DateTime.Now.Hour;
        return hour >= 8 && hour < 16 ? Turno.Jour
             : hour >= 16             ? Turno.Soir
                                      : Turno.Nuit;
    }

    private static PatioEntryDto MapToDto(PatioEntry p, Dictionary<string, string> users) => new(
        p.Id,
        p.TrailerNumber,
        p.Status.ToString(),
        p.Content,
        p.TemperatureType?.ToString(),
        p.NeedsDiesel,
        p.Notes,
        p.Turno.ToString(),
        p.CreatedAt,
        users.GetValueOrDefault(p.CreatedByUserId, p.CreatedByUserId)
    );
}

// ─────────────────────────────────────────────────────────────────────────────
// GARAGE SERVICE
// ─────────────────────────────────────────────────────────────────────────────

public interface IGarageService
{
    Task<List<GarageEntryDto>> GetActiveEntriesAsync();
    Task<GarageEntryDto> CreateEntryAsync(CreateGarageEntryRequest request, string userId);
    Task<GarageEntryDto> UpdateStatusAsync(int id, UpdateGarageStatusRequest request);
    Task<GarageEntryDto> RetourPatioAsync(int id);
}

public class GarageService : IGarageService
{
    private readonly IUnitOfWork _uow;
    private readonly IHubContext<QuaiHub> _hub;

    public GarageService(IUnitOfWork uow, IHubContext<QuaiHub> hub)
    {
        _uow = uow;
        _hub = hub;
    }

    public async Task<List<GarageEntryDto>> GetActiveEntriesAsync()
    {
        var entries = await _uow.GarageEntries.GetActiveWithTrailerAsync();
        return entries.Select(MapToDto).ToList();
    }

    public async Task<GarageEntryDto> CreateEntryAsync(CreateGarageEntryRequest request, string userId)
    {
        var trailer = await _uow.Trailers.GetByTrailerNumberAsync(request.TrailerNumber);

        if (trailer is null)
        {
            trailer = new Trailer { TrailerNumber = request.TrailerNumber };
            await _uow.Trailers.AddAsync(trailer);
            await _uow.SaveChangesAsync(); // necesitamos el Id
        }

        trailer.Status = TrailerStatus.Garage;

        var entry = new GarageEntry
        {
            TrailerId       = trailer.Id,
            Trailer         = trailer,
            Problem         = request.Problem,
            Notes           = request.Notes,
            TicketNumber    = request.TicketNumber,
            CreatedByUserId = userId
        };

        await _uow.GarageEntries.AddAsync(entry);
        await _uow.SaveChangesAsync();

        var dto = MapToDto(entry);
        await _hub.Clients.All.SendAsync(QuaiHub.Events.GarageUpdated, dto);
        return dto;
    }

    public async Task<GarageEntryDto> UpdateStatusAsync(int id, UpdateGarageStatusRequest request)
    {
        var entry = await _uow.GarageEntries.GetByIdWithTrailerAsync(id)
            ?? throw new KeyNotFoundException($"Entrée garage {id} introuvable");

        entry.Status = Enum.Parse<GarageStatus>(request.Status, true);
        entry.Notes  = request.Notes ?? entry.Notes;

        if (entry.Status == GarageStatus.Pret)
            entry.RepairedAt = DateTime.UtcNow;

        await _uow.SaveChangesAsync();

        var dto = MapToDto(entry);
        await _hub.Clients.All.SendAsync(QuaiHub.Events.GarageUpdated, dto);
        return dto;
    }

    public async Task<GarageEntryDto> RetourPatioAsync(int id)
    {
        var entry = await _uow.GarageEntries.GetByIdWithTrailerAsync(id)
            ?? throw new KeyNotFoundException($"Entrée garage {id} introuvable");

        entry.Status            = GarageStatus.Pret;
        entry.RepairedAt        = DateTime.UtcNow;
        entry.Trailer.Status    = TrailerStatus.Vide;
        entry.Trailer.IsInPatio = true;

        await _uow.SaveChangesAsync();

        var dto = MapToDto(entry);
        await _hub.Clients.All.SendAsync(QuaiHub.Events.GarageUpdated, dto);
        return dto;
    }

    private static GarageEntryDto MapToDto(GarageEntry g) => new(
        g.Id,
        g.Trailer.TrailerNumber,
        g.Problem,
        g.Status.ToString(),
        g.Notes,
        g.TicketNumber,
        (int)(DateTime.UtcNow - g.EnteredAt).TotalDays,
        g.EnteredAt,
        g.CreatedByUserId
    );
}

// ─────────────────────────────────────────────────────────────────────────────
// REPORT SERVICE
// ─────────────────────────────────────────────────────────────────────────────

public interface IReportService
{
    Task<object> GetShiftReportAsync(string turno);
}

public class ReportService : IReportService
{
    private readonly IUnitOfWork _uow;

    public ReportService(IUnitOfWork uow) => _uow = uow;

    public async Task<object> GetShiftReportAsync(string turno)
    {
        var docks  = await _uow.Docks.GetAllWithTrailerAsync();
        var garage = await _uow.GarageEntries.FindAsync(g => g.Status != GarageStatus.Pret);
        var diesel = await _uow.Trailers.FindAsync(t => t.NeedsDiesel);

        return new
        {
            Turno       = turno,
            GeneratedAt = DateTime.Now,
            DocksSummary = new
            {
                Total     = docks.Count,
                Occupied  = docks.Count(d => d.Status != DockStatus.Libre),
                Unloading = docks.Count(d => d.Status == DockStatus.EnDechargement)
            },
            GarageCount  = garage.Count,
            DieselNeeded = diesel.Count
        };
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// INVENTORY SERVICE
// ─────────────────────────────────────────────────────────────────────────────

public interface IInventoryService
{
    Task<InventoryRoundDto?> GetActiveRoundAsync();
    Task<TrailerLookupDto>      LookupTrailerAsync(string trailerNumber);
    Task<InventoryRoundDto>     StartRoundAsync(string userId);
    Task<InventoryRoundItemDto> AddItemAsync(int roundId, AddRoundItemRequest request, string userId);
    Task<InventoryRoundDto>     CloseRoundAsync(int roundId, string userId);
}

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork               _uow;
    private readonly IHubContext<QuaiHub>       _hub;
    private readonly ILogger<InventoryService>  _log;
    private readonly AppDbContext               _db; 

   public InventoryService(IUnitOfWork uow, IHubContext<QuaiHub> hub, ILogger<InventoryService> log, AppDbContext db)
{
    _uow = uow;
    _hub = hub;
    _log = log;
    _db  = db;
}

    public async Task<InventoryRoundDto?> GetActiveRoundAsync()
    {
        var round = await _uow.InventoryRounds.FirstOrDefaultAsync(r => r.Status == RoundStatus.EnCours);
        if (round is null) return null;

        round.Items = await _uow.InventoryRoundItems.FindAsync(i => i.RoundId == round.Id);
        return MapRoundToDto(round);
    }

   public async Task<TrailerLookupDto> LookupTrailerAsync(string trailerNumber)
{
    var num   = trailerNumber.Trim().ToUpper();
    var turno = PatioService.GetCurrentTurno();

    // 1. Buscar en patio actual
    var patio = await _uow.PatioEntries.GetByTrailerAndTurnoAsync(num, turno);
    if (patio is not null)
    {
        _log.LogDebug("Lookup {Trailer}: trouvé en PatioEntry turno {Turno}", num, turno);
        return new TrailerLookupDto(true, num, patio.Status.ToString(),
            patio.Content, patio.TemperatureType?.ToString(), patio.NeedsDiesel, "patio");
    }

    // ── AGREGAR ESTO ──────────────────────────────────────────────────────
    // 2. Buscar en puertas activas
    var dock = await _db.Docks
        .Include(d => d.Trailer)
        .FirstOrDefaultAsync(d => d.Trailer != null && d.Trailer.TrailerNumber == num
            && d.Status != DockStatus.Libre && d.Status != DockStatus.Special);
    if (dock is not null)
    {
        _log.LogDebug("Lookup {Trailer}: trouvé en Porte P.{Dock}", num, dock.DockNumber);
        return new TrailerLookupDto(true, num, dock.Status.ToString(),
            dock.Trailer!.Content, dock.TemperatureType?.ToString(),
            dock.Trailer.NeedsDiesel, $"porte-{dock.DockNumber}");
    }
    // ─────────────────────────────────────────────────────────────────────

    // 3. Buscar en histórico
    var trailer = await _uow.Trailers.GetByTrailerNumberAsync(num);
    if (trailer is not null)
    {
        _log.LogDebug("Lookup {Trailer}: trouvé en Trailers (historique)", num);
        return new TrailerLookupDto(true, num, trailer.Status.ToString(),
            trailer.Content, null, trailer.NeedsDiesel, "historique");
    }

    _log.LogDebug("Lookup {Trailer}: non trouvé", num);
    return new TrailerLookupDto(false, num, null, null, null, false, null);
}
   

    public async Task<InventoryRoundDto> StartRoundAsync(string userId)
    {
        var existing = await _uow.InventoryRounds.AnyAsync(r => r.Status == RoundStatus.EnCours);
        if (existing)
        {
            _log.LogWarning("StartRound: tentative de double tournée par {User}", userId);
            throw new InvalidOperationException("Une tournée est déjà en cours.");
        }

        var round = new InventoryRound
        {
            Turno           = PatioService.GetCurrentTurno(),
            Status          = RoundStatus.EnCours,
            CreatedByUserId = userId,
            StartedAt       = DateTime.UtcNow,
            Items           = new List<InventoryRoundItem>()
        };

        await _uow.InventoryRounds.AddAsync(round);
        await _uow.SaveChangesAsync();

        _log.LogInformation("Tournée {Id} démarrée par {User} — turno {Turno}",
            round.Id, userId, round.Turno);

        await _hub.Clients.All.SendAsync("RoundStarted", MapRoundToDto(round));
        return MapRoundToDto(round);
    }

    public async Task<InventoryRoundItemDto> AddItemAsync(int roundId, AddRoundItemRequest request, string userId)
    {
        var round = await _uow.InventoryRounds.GetByIdAsync(roundId)
            ?? throw new KeyNotFoundException($"Tournée {roundId} introuvable.");

        if (round.Status != RoundStatus.EnCours)
            throw new InvalidOperationException("La tournée est déjà fermée.");

        round.Items = await _uow.InventoryRoundItems.FindAsync(i => i.RoundId == roundId);

        var num = request.TrailerNumber.Trim().ToUpper();

        if (round.Items.Any(i => i.TrailerNumber == num))
            throw new InvalidOperationException($"Rem.{num} déjà confirmé dans cette tournée.");

        var status = Enum.Parse<TrailerStatus>(request.Status, true);
        var temp   = string.IsNullOrEmpty(request.TemperatureType)
            ? (TemperatureType?)null
            : Enum.Parse<TemperatureType>(request.TemperatureType, true);

        var turno      = PatioService.GetCurrentTurno();
        var existsInDb = await _uow.Trailers.AnyAsync(t => t.TrailerNumber == num)
                      || await _uow.PatioEntries.AnyAsync(p => p.TrailerNumber == num && p.Turno == turno);

        var item = new InventoryRoundItem
        {
            RoundId         = roundId,
            TrailerNumber   = num,
            Status          = status,
            Content         = request.Content,
            TemperatureType = temp,
            NeedsDiesel     = request.NeedsDiesel,
            Notes           = request.Notes,
            WasExisting     = existsInDb,
            AddedAt         = DateTime.UtcNow,
        };

        await _uow.InventoryRoundItems.AddAsync(item);
        await UpsertPatioEntryAsync(num, status, request.Content, temp, request.NeedsDiesel, userId);
        await _uow.SaveChangesAsync();

        _log.LogInformation("Tournée {RoundId} — item ajouté: {Trailer} [{Status}] par {User}",
            roundId, num, status, userId);

        // Broadcast PatioUpdated con nombre real
        var user       = await _uow.AppUsers.FirstOrDefaultAsync(u => u.Id.ToString() == userId);
        var patioEntry = await _uow.PatioEntries.GetByTrailerAndTurnoAsync(num, turno);

        if (patioEntry is not null)
        {
            var patioDto = new PatioEntryDto(
                patioEntry.Id, patioEntry.TrailerNumber, patioEntry.Status.ToString(),
                patioEntry.Content, patioEntry.TemperatureType?.ToString(),
                patioEntry.NeedsDiesel, patioEntry.Notes, patioEntry.Turno.ToString(),
                patioEntry.CreatedAt, user?.FullName ?? userId
            );
            await _hub.Clients.All.SendAsync(QuaiHub.Events.PatioUpdated, patioDto);
        }

        var dto = MapItemToDto(item);
        await _hub.Clients.All.SendAsync("RoundItemAdded", dto);
        return dto;
    }

    public async Task<InventoryRoundDto> CloseRoundAsync(int roundId, string userId)
    {
        var round = await _uow.InventoryRounds.GetByIdAsync(roundId)
            ?? throw new KeyNotFoundException($"Tournée {roundId} introuvable.");

        if (round.Status != RoundStatus.EnCours)
            throw new InvalidOperationException("La tournée est déjà fermée.");

        round.Items = await _uow.InventoryRoundItems.FindAsync(i => i.RoundId == roundId);

        var confirmedNumbers = round.Items.Select(i => i.TrailerNumber).ToHashSet();
        var turno = PatioService.GetCurrentTurno();

        var toArchive = await _uow.PatioEntries
            .FindAsync(p => p.Turno == turno && !confirmedNumbers.Contains(p.TrailerNumber));

        foreach (var entry in toArchive)
            _uow.PatioEntries.Remove(entry);

        round.Status        = RoundStatus.Cerrada;
        round.ClosedAt      = DateTime.UtcNow;
        round.ArchivedCount = toArchive.Count;

        await _uow.SaveChangesAsync();

        _log.LogInformation(
            "Tournée {Id} fermée par {User} — {Confirmed} confirmés, {Archived} archivés",
            roundId, userId, round.Items.Count, toArchive.Count);

        var dto = MapRoundToDto(round);
        await _hub.Clients.All.SendAsync("RoundClosed", dto);
        return dto;
    }

    private async Task UpsertPatioEntryAsync(
        string trailerNumber, TrailerStatus status, string? content,
        TemperatureType? temp, bool needsDiesel, string userId)
    {
        var turno    = PatioService.GetCurrentTurno();
        var existing = await _uow.PatioEntries.GetByTrailerAndTurnoAsync(trailerNumber, turno);

        if (existing is not null)
        {
            existing.Status          = status;
            existing.Content         = content ?? existing.Content;
            existing.TemperatureType = temp ?? existing.TemperatureType;
            existing.NeedsDiesel     = needsDiesel;
            existing.UpdatedAt       = DateTime.UtcNow;
        }
        else
        {
            await _uow.PatioEntries.AddAsync(new PatioEntry
            {
                TrailerNumber   = trailerNumber,
                Status          = status,
                Content         = content,
                TemperatureType = temp,
                NeedsDiesel     = needsDiesel,
                Turno           = turno,
                CreatedByUserId = userId,
                CreatedAt       = DateTime.UtcNow,
                UpdatedAt       = DateTime.UtcNow,
            });
        }

        var trailer = await _uow.Trailers.GetByTrailerNumberAsync(trailerNumber);
        if (trailer is not null)
        {
            trailer.Status      = status;
            trailer.Content     = content ?? trailer.Content;
            trailer.NeedsDiesel = needsDiesel;
            trailer.UpdatedAt   = DateTime.UtcNow;
        }
    }

    private static InventoryRoundDto MapRoundToDto(InventoryRound r) => new(
        r.Id, r.Turno.ToString(), r.Status.ToString(), r.CreatedByUserId,
        r.StartedAt, r.ClosedAt, r.ArchivedCount,
        r.Items.OrderByDescending(i => i.AddedAt).Select(MapItemToDto).ToList()
    );

    private static InventoryRoundItemDto MapItemToDto(InventoryRoundItem i) => new(
        i.Id, i.TrailerNumber, i.Status.ToString(), i.Content,
        i.TemperatureType?.ToString(), i.NeedsDiesel, i.Notes, i.WasExisting, i.AddedAt
    );
}

// ─────────────────────────────────────────────────────────────────────────────
// DIESEL SERVICE
// ─────────────────────────────────────────────────────────────────────────────

public interface IDieselService
{
    Task<List<DieselLogDto>> GetAllAsync();
    Task<DieselLogDto> CreateAsync(CreateDieselLogRequest request, string shunterId, string shunterName);
}

public class DieselService : IDieselService
{
    private readonly IUnitOfWork _uow;

    public DieselService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<DieselLogDto>> GetAllAsync()
    {
        var logs = await _uow.DieselLogs.FindAsync(_ => true);
        return logs.OrderByDescending(d => d.CreatedAt).Select(MapToDto).ToList();
    }

    public async Task<DieselLogDto> CreateAsync(CreateDieselLogRequest request, string shunterId, string shunterName)
    {
        var log = new DieselLog
        {
            Camion      = request.Camion,
            Kilometrage = request.Kilometrage,
            Litres      = request.Litres,
            Notes       = request.Notes,
            ShunterId   = shunterId,
            ShunterName = shunterName,
            CreatedAt   = DateTime.UtcNow
        };

        await _uow.DieselLogs.AddAsync(log);
        await _uow.SaveChangesAsync();
        return MapToDto(log);
    }

    private static DieselLogDto MapToDto(DieselLog d) => new(
        d.Id, d.Camion, d.Kilometrage, d.Litres,
        d.Notes, d.ShunterId, d.ShunterName, d.CreatedAt
    );
}