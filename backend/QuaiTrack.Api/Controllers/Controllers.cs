using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuaiTrack.Api.DTOs;
using QuaiTrack.Api.Services;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuaiTrack.Api.Data;
using QuaiTrack.Api.Models;
using QuaiTrack.Api.Repositories;
using QuaiTrack.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace QuaiTrack.Api.Controllers;

// ─────────────────────────────────────────────────────────────────────────────
// DOCK CONTROLLER
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class DockController : ControllerBase
{
    private readonly IDockService _dockService;

    public DockController(IDockService dockService) => _dockService = dockService;

    // GET /api/dock
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _dockService.GetAllDocksAsync());

    // GET /api/dock/17
    [HttpGet("{dockNumber:int}")]
    public async Task<IActionResult> Get(int dockNumber)
    {
        var dock = await _dockService.GetDockAsync(dockNumber);
        return dock is null ? NotFound() : Ok(dock);
    }

    // PUT /api/dock/17
    [Authorize]
    [HttpPut("{dockNumber:int}")]
    public async Task<IActionResult> Update(int dockNumber, UpdateDockRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        try
        {
            var dock = await _dockService.UpdateDockAsync(dockNumber, request, userId);
            return Ok(dock);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message }); // 409
        }
    }

    // POST /api/dock/sorti
    [Authorize]
    [HttpPost("sorti")]
    public async Task<IActionResult> Sorti(SortiRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        try
        {
            var dock = await _dockService.SortiAsync(request, userId);
            return Ok(dock);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message }); // 409
        }
    }

    // GET /api/dock/stats
    [HttpGet("stats")]
    public async Task<IActionResult> Stats()
        => Ok(await _dockService.GetStatsAsync());


// POST /api/dock/transferer
[Authorize]
[HttpPost("transferer")]
public async Task<IActionResult> Transferer(TransfererRequest request)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
    try
    {
        var result = await _dockService.TransfererAsync(request, userId);
        return Ok(result);
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new { message = ex.Message });
    }
}
}
// ─────────────────────────────────────────────────────────────────────────────
// PATIO CONTROLLER
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class PatioController : ControllerBase
{
    private readonly IPatioService _patioService;

    public PatioController(IPatioService patioService) => _patioService = patioService;

    // GET /api/patio
    [HttpGet]
    public async Task<IActionResult> GetCurrent()
        => Ok(await _patioService.GetCurrentTurnoAsync());

    // POST /api/patio
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Add(CreatePatioEntryRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        var entry = await _patioService.AddEntryAsync(request, userId);
        return CreatedAtAction(nameof(GetCurrent), entry);
    }

    // DELETE /api/patio/42
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _patioService.DeleteEntryAsync(id);
        return NoContent();
    }

    // PATCH /api/patio/42/diesel
[Authorize]
[HttpPatch("{id:int}/diesel")]
public async Task<IActionResult> ToggleDiesel(int id)
{
    var entry = await _patioService.ToggleDieselAsync(id);
    return entry is null ? NotFound() : Ok(entry);
}
}

// ─────────────────────────────────────────────────────────────────────────────
// GARAGE CONTROLLER
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class GarageController : ControllerBase
{
    private readonly IGarageService _garageService;

    public GarageController(IGarageService garageService) => _garageService = garageService;

    // GET /api/garage
    [HttpGet]
    public async Task<IActionResult> GetActive()
        => Ok(await _garageService.GetActiveEntriesAsync());

    // POST /api/garage
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateGarageEntryRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        var entry = await _garageService.CreateEntryAsync(request, userId);
        return CreatedAtAction(nameof(GetActive), entry);
    }

    // PUT /api/garage/5/status
    [Authorize]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateGarageStatusRequest request)
    {
        var entry = await _garageService.UpdateStatusAsync(id, request);
        return Ok(entry);
    }

    // POST /api/garage/5/retour
    [HttpPost("{id:int}/retour")]
    public async Task<IActionResult> RetourPatio(int id)
    {
        var entry = await _garageService.RetourPatioAsync(id);
        return Ok(entry);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// REPORTS CONTROLLER
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService) => _reportService = reportService;

    // GET /api/reports/shift/Soir
    [HttpGet("shift/{turno}")]
    public async Task<IActionResult> GetShiftReport(string turno)
        => Ok(await _reportService.GetShiftReportAsync(turno));
}

// ─────────────────────────────────────────────────────────────────────────────
// SORTI TASKS CONTROLLER
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class SortiController : ControllerBase
{
    private readonly AppDbContext _db;
    public SortiController(AppDbContext db) => _db = db;

    // GET /api/sorti/pending — sin duplicados por remolque
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var tasks = await _db.SortiTasks
            .Where(t => !t.IsCompleted)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();
    var deduped = tasks
            .GroupBy(t => t.TrailerNumber)
            .Select(g => g.OrderByDescending(t => t.CreatedAt).First())
            .OrderBy(t => t.DockNumber)
            .ToList();

        return Ok(deduped);
        } 

    // PUT /api/sorti/5/complete
   [Authorize]
[HttpPut("{id:int}/complete")]
public async Task<IActionResult> Complete(int id)
{
    var task = await _db.SortiTasks.FindAsync(id);
    if (task is null) return NotFound();

    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
    var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? userId;

    task.IsCompleted = true;
    task.CompletedAt = DateTime.UtcNow;
    task.CompletedByUserId = userId;

    // Liberar la puerta
    var dock = await _db.Docks.FirstOrDefaultAsync(d => d.DockNumber == task.DockNumber);
    if (dock is not null)
    {
        dock.Status = DockStatus.Libre;
        dock.TrailerId = null;
        dock.UnloadingStartedAt = null;
        dock.TemperatureType = null;       
    dock.CustomTemperature = null;     
        dock.UpdatedAt = DateTime.UtcNow;
    }
// Si destino es garage — crear GarageEntry + PatioEntry con status Garage
    if (task.Destination == "garage")
    {
        var trailer = await _db.Trailers
            .FirstOrDefaultAsync(t => t.TrailerNumber == task.TrailerNumber);
        if (trailer is not null)
        {
            _db.GarageEntries.Add(new GarageEntry
            {
                TrailerId       = trailer.Id,
                Problem         = "Signalé par coordinateur",
                Status          = GarageStatus.EnReparation,
                CreatedByUserId = userId,
                EnteredAt       = DateTime.UtcNow,
            });
        }

        // Archivar entradas anteriores del patio
        var oldEntries = await _db.PatioEntries
            .Where(p => p.TrailerNumber == task.TrailerNumber && !p.IsArchived)
            .ToListAsync();
        foreach (var e in oldEntries)
        {
            e.IsArchived = true;
            e.ArchivedAt = DateTime.UtcNow;
        }
        // Guardar archivados ANTES de crear la nueva entrada
        await _db.SaveChangesAsync();

        var hour  = DateTime.Now.Hour;
        var turno = hour >= 6 && hour < 14 ? Turno.Jour
                  : hour >= 14 && hour < 22 ? Turno.Soir
                  : Turno.Nuit;

        _db.PatioEntries.Add(new PatioEntry
        {
            TrailerNumber   = task.TrailerNumber,
            Status          = TrailerStatus.Garage,
            Content         = null,
            NeedsDiesel     = false,
            Turno           = turno,
            CreatedByUserId = userId,
            CreatedAt       = DateTime.UtcNow,
            UpdatedAt       = DateTime.UtcNow,
        });
    }
    // Crear PatioEntry para vide, charge, continuer
    if (task.Destination != "garage")
    {
        var patioStatus = task.Destination switch
        {
            "charge"    => TrailerStatus.Charge,
            "continuer" => TrailerStatus.AContinuer,
            _           => TrailerStatus.Vide,
        };

        var hour  = DateTime.Now.Hour;
        var turno = hour >= 6 && hour < 14 ? Turno.Jour
                  : hour >= 14 && hour < 22 ? Turno.Soir
                  : Turno.Nuit;

        // Archivar entradas anteriores
        var oldEntries = await _db.PatioEntries
            .Where(p => p.TrailerNumber == task.TrailerNumber && !p.IsArchived)
            .ToListAsync();
        foreach (var e in oldEntries)
        {
            e.IsArchived = true;
            e.ArchivedAt = DateTime.UtcNow;
        }
        // Guardar archivados ANTES de crear la nueva
        await _db.SaveChangesAsync();

        _db.PatioEntries.Add(new PatioEntry
        {
            TrailerNumber   = task.TrailerNumber,
           Status          = patioStatus,
            Content         = patioStatus == TrailerStatus.Vide ? null : task.Content,
            NeedsDiesel      = task.NeedsDiesel,
            Turno           = turno,
            CreatedByUserId = userId,
            CreatedAt       = DateTime.UtcNow,
            UpdatedAt       = DateTime.UtcNow,
        });
    }

    await _db.SaveChangesAsync();
    return Ok(task);
}

    // PUT /api/sorti/5/diesel?filled=true|false
    [Authorize]
    [HttpPut("{id:int}/diesel")]
    public async Task<IActionResult> RegisterDiesel(int id, [FromQuery] bool filled)
    {
        var task = await _db.SortiTasks.FindAsync(id);
        if (task is null) return NotFound();

        var trailer = await _db.Trailers
            .FirstOrDefaultAsync(t => t.TrailerNumber == task.TrailerNumber);

        if (trailer is not null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
            if (filled)
            {
                trailer.LastDieselAt       = DateTime.UtcNow;
                trailer.LastDieselByUserId = userId;
                trailer.NeedsDiesel        = false;
            }
            else
            {
                trailer.NeedsDiesel = true;
            }
            await _db.SaveChangesAsync();
        }

        // Completar la tarea después de registrar diesel
        return await Complete(id);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// DIESEL CONTROLLER
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class DieselController : ControllerBase
{
    private readonly IDieselService _dieselService;

    public DieselController(IDieselService dieselService) => _dieselService = dieselService;

    // GET /api/diesel
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _dieselService.GetAllAsync());

    // POST /api/diesel
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateDieselLogRequest request)
    {
        var shunterId   = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        var shunterName = User.FindFirstValue(ClaimTypes.Name) ?? shunterId;
        var log = await _dieselService.CreateAsync(request, shunterId, shunterName);
        return CreatedAtAction(nameof(GetAll), log);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// INVENTORY CONTROLLER
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public InventoryController(IInventoryService inventory) => _inventory = inventory;

    // GET /api/inventory/active
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
        => Ok(await _inventory.GetActiveRoundAsync());

    // GET /api/inventory/lookup/635
    [HttpGet("lookup/{trailerNumber}")]
    public async Task<IActionResult> Lookup(string trailerNumber)
        => Ok(await _inventory.LookupTrailerAsync(trailerNumber));

    // POST /api/inventory/start
    [Authorize]
    [HttpPost("start")]
    public async Task<IActionResult> Start()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        try
        {
            var round = await _inventory.StartRoundAsync(userId);
            return CreatedAtAction(nameof(GetActive), round);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // POST /api/inventory/5/item
    [Authorize]
    [HttpPost("{roundId:int}/item")]
    public async Task<IActionResult> AddItem(int roundId, AddRoundItemRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        try
        {
            var item = await _inventory.AddItemAsync(roundId, request, userId);
            return Ok(item);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // POST /api/inventory/5/close
    [Authorize]
    [HttpPost("{roundId:int}/close")]
    public async Task<IActionResult> Close(int roundId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        try
        {
            var round = await _inventory.CloseRoundAsync(roundId, userId);
            return Ok(round);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
// ─────────────────────────────────────────────────────────────────────────────
// ACTIVITY LOG CONTROLLER — reemplaza tu ActivityLogController actual
// Usa IUnitOfWork para /recent (compatibilidad) y AppDbContext para los nuevos
// endpoints que necesitan filtrado/agregación eficiente en DB.
// ─────────────────────────────────────────────────────────────────────────────

[ApiController]
[Route("api/activitylog")]
public class ActivityLogController : ControllerBase
{
    private readonly IUnitOfWork   _uow;
    private readonly AppDbContext  _db;

    public ActivityLogController(IUnitOfWork uow, AppDbContext db)
    {
        _uow = uow;
        _db  = db;
    }

    // ── GET /api/activitylog/recent?limit=20  (sin romper nada) ───────────
    [HttpGet("recent")]
    public async Task<IActionResult> GetRecent([FromQuery] int limit = 20)
    {
        var logs = await _uow.ActivityLogs.FindAsync(_ => true);

        var userIds = logs.Select(l => l.UserId).Distinct().ToList();
        var users   = await _uow.AppUsers.FindAsync(u => userIds.Contains(u.Id.ToString()));
        var userMap = users.ToDictionary(u => u.Id.ToString(), u => u.FullName);

        var result = logs
            .OrderByDescending(l => l.CreatedAt)
            .Take(limit)
            .Select(l => new {
                l.Id,
                l.Action,
                l.DockNumber,
                l.TrailerNumber,
                l.Details,
                l.CreatedAt,
                userName = userMap.GetValueOrDefault(l.UserId, l.UserName)
            });

        return Ok(result);
    }

    // ── GET /api/activitylog  (filtrado + paginado) ────────────────────────
    // ?from=&to=&action=&trailerNumber=&dockNumber=&userName=&page=&pageSize=
    [HttpGet]
    public async Task<IActionResult> GetFiltered(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string?   action,
        [FromQuery] string?   trailerNumber,
        [FromQuery] int?      dockNumber,
        [FromQuery] string?   userName,
        [FromQuery] int       page     = 1,
        [FromQuery] int       pageSize = 50)
    {
        pageSize = Math.Clamp(pageSize, 1, 200);
        page     = Math.Max(1, page);

        var q = _db.ActivityLogs.AsQueryable();

        if (from.HasValue)
            q = q.Where(l => l.CreatedAt >= from.Value.ToUniversalTime());

        if (to.HasValue)
            q = q.Where(l => l.CreatedAt <= to.Value.ToUniversalTime());

        if (!string.IsNullOrWhiteSpace(action))
            q = q.Where(l => l.Action == action.ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(trailerNumber))
            q = q.Where(l => l.TrailerNumber != null &&
                              EF.Functions.ILike(l.TrailerNumber, $"%{trailerNumber}%"));

        if (dockNumber.HasValue)
            q = q.Where(l => l.DockNumber == dockNumber.Value);

        if (!string.IsNullOrWhiteSpace(userName))
            q = q.Where(l => EF.Functions.ILike(l.UserName, $"%{userName}%"));

        var total = await q.CountAsync();

        var items = await q
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new {
                l.Id,
                l.UserId,
                l.UserName,
                l.Action,
                l.Details,
                l.DockNumber,
                l.TrailerNumber,
                l.CreatedAt,
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // ── GET /api/activitylog/summary  (stats del turno) ───────────────────
    // ?from=&to=   (default: últimas 8h)
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var utcNow   = DateTime.UtcNow;
        var dateFrom = from?.ToUniversalTime() ?? utcNow.AddHours(-8);
        var dateTo   = to?.ToUniversalTime()   ?? utcNow;
var logs = await _db.ActivityLogs
            .Where(l => l.CreatedAt >= dateFrom && l.CreatedAt <= dateTo)
            .Select(l => new {
                l.Action,
                l.UserId,
                l.UserName,
                l.DockNumber,
                l.TrailerNumber,
                Hour = l.CreatedAt.Hour,
            })
            .ToListAsync();

        var byAction = logs
            .GroupBy(l => l.Action)
            .Select(g => new { action = g.Key, count = g.Count() })
            .OrderByDescending(x => x.count)
            .ToList();

       var summaryUserIds = logs.Select(l => l.UserId).Distinct().ToList();
        var summaryUsers   = await _uow.AppUsers.FindAsync(u => summaryUserIds.Contains(u.Id.ToString()));
        var summaryUserMap = summaryUsers.ToDictionary(u => u.Id.ToString(), u => u.FullName ?? u.UserName);

        var byUser = logs
            .GroupBy(l => l.UserId)
            .Select(g => new {
                userName = summaryUserMap.GetValueOrDefault(g.Key, g.First().UserName),
                count    = g.Count()
            })
            .OrderByDescending(x => x.count)
            .Take(5)
            .ToList();

        var byDock = logs
            .Where(l => l.DockNumber.HasValue)
            .GroupBy(l => l.DockNumber!.Value)
            .Select(g => new { dockNumber = g.Key, count = g.Count() })
            .OrderByDescending(x => x.count)
            .Take(10)
            .ToList();

        var byTrailer = logs
            .Where(l => !string.IsNullOrWhiteSpace(l.TrailerNumber))
            .GroupBy(l => l.TrailerNumber!)
            .Select(g => new { trailerNumber = g.Key, count = g.Count() })
            .OrderByDescending(x => x.count)
            .Take(10)
            .ToList();

        var byHour = logs
            .GroupBy(l => l.Hour)
            .Select(g => new { hour = g.Key, count = g.Count() })
            .OrderBy(x => x.hour)
            .ToList();

        return Ok(new {
            from        = dateFrom,
            to          = dateTo,
            totalEvents = logs.Count,
            byAction,
            byUser,
            byDock,
            byTrailer,
            byHour,
        });
    }

    // ── GET /api/activitylog/actions  (dropdown de filtros) ───────────────
    [HttpGet("actions")]
    public async Task<IActionResult> GetActions()
    {
        var actions = await _db.ActivityLogs
            .Select(l => l.Action)
            .Distinct()
            .OrderBy(a => a)
            .ToListAsync();

        return Ok(actions);
    }
}
// ── RELÈVE CONTROLLER ─────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RelèveController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public RelèveController(IUnitOfWork uow) => _uow = uow;

    // GET /api/relève/current — notas e items del turno actual + últimas 3 relèves
    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent()
    {
        var turno = GetCurrentTurno();

        var notes = await _uow.RelèveNotes.FindAsync(n =>
            n.Turno == turno && !n.IsArchived);

        var items = await _uow.RelèveItems.FindAsync(i =>
            i.Turno == turno && !i.IsArchived);

        // Historial — últimas 3 relèves anteriores (notas archivadas)
        var allUsers = await _uow.AppUsers.GetAllAsync();
        var userDict = allUsers.ToDictionary(u => u.Id.ToString(), u => u.FullName ?? u.UserName);

        return Ok(new
        {
            turno     = turno.ToString(),
            notes     = notes.OrderByDescending(n => n.CreatedAt).Select(n => MapNote(n, userDict)),
            items     = items.OrderBy(i => i.CreatedAt).Select(i => MapItem(i, userDict)),
        });
    }

    // POST /api/relève/note — crear nota
    [HttpPost("note")]
    public async Task<IActionResult> AddNote(CreateRelèveNoteRequest request)
    {
        var userId   = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? userId;
        var turno    = GetCurrentTurno();

        var note = new RelèveNote
        {
            Content             = request.Content.Trim(),
            Turno               = turno,
            CreatedByUserId     = userId,
            CreatedByUserName   = userName,
        };

        await _uow.RelèveNotes.AddAsync(note);
        await _uow.SaveChangesAsync();

        var allUsers = await _uow.AppUsers.GetAllAsync();
        var userDict = allUsers.ToDictionary(u => u.Id.ToString(), u => u.FullName ?? u.UserName);

        return Ok(MapNote(note, userDict));
    }

    // PATCH /api/relève/note/5/archive — archivar nota (el coordinador la "bota")
    [HttpPatch("note/{id:int}/archive")]
    public async Task<IActionResult> ArchiveNote(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var note   = await _uow.RelèveNotes.GetByIdAsync(id);
        if (note is null) return NotFound();

        note.IsArchived       = true;
        note.ArchivedAt       = DateTime.UtcNow;
        note.ArchivedByUserId = userId;
        _uow.RelèveNotes.Update(note);
        await _uow.SaveChangesAsync();

        return Ok();
    }

    // POST /api/relève/item — crear item pendiente
    [HttpPost("item")]
    public async Task<IActionResult> AddItem(CreateRelèveItemRequest request)
    {
        var userId   = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? userId;
        var turno    = GetCurrentTurno();

        var item = new RelèveItem
        {
            Description         = request.Description.Trim(),
            Turno               = turno,
            CreatedByUserId     = userId,
            CreatedByUserName   = userName,
        };

        await _uow.RelèveItems.AddAsync(item);
        await _uow.SaveChangesAsync();

        var allUsers = await _uow.AppUsers.GetAllAsync();
        var userDict = allUsers.ToDictionary(u => u.Id.ToString(), u => u.FullName ?? u.UserName);

        return Ok(MapItem(item, userDict));
    }

    // PATCH /api/relève/item/5/done — marcar item como hecho
    [HttpPatch("item/{id:int}/done")]
    public async Task<IActionResult> MarkDone(int id)
    {
        var userId   = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? userId;
        var item     = await _uow.RelèveItems.GetByIdAsync(id);
        if (item is null) return NotFound();

        item.IsDone          = true;
        item.DoneAt          = DateTime.UtcNow;
        item.DoneByUserId    = userId;
        item.DoneByUserName  = userName;
        item.IsArchived      = true;
        item.ArchivedAt      = DateTime.UtcNow;
        _uow.RelèveItems.Update(item);
        await _uow.SaveChangesAsync();

        return Ok();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static Turno GetCurrentTurno()
    {
        var h = DateTime.Now.Hour;
        if (h >= 6  && h < 14) return Turno.Jour;
        if (h >= 14 && h < 22) return Turno.Soir;
        return Turno.Nuit;
    }

    private static RelèveNoteDto MapNote(RelèveNote n, Dictionary<string, string> users) => new(
        n.Id,
        n.Content,
        n.Turno.ToString(),
        users.GetValueOrDefault(n.CreatedByUserId, n.CreatedByUserName),
        n.CreatedAt,
        n.IsArchived
    );

    private static RelèveItemDto MapItem(RelèveItem i, Dictionary<string, string> users) => new(
        i.Id,
        i.Description,
        i.Turno.ToString(),
        users.GetValueOrDefault(i.CreatedByUserId, i.CreatedByUserName),
        i.CreatedAt,
        i.IsDone,
        i.DoneAt,
        i.DoneByUserName,
        i.IsArchived
    );
}

// ── ALERT CONTROLLER ──────────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AlertController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IHubContext<QuaiHub> _hub;

    public AlertController(IUnitOfWork uow, IHubContext<QuaiHub> hub)
    {
        _uow = uow;
        _hub = hub;
    }

    // GET /api/alert — alertas no confirmadas
    [HttpGet]
    public async Task<IActionResult> GetPending()
    {
        var alerts = await _uow.AlertLogs.FindAsync(a => !a.IsConfirmed);
        return Ok(alerts.OrderByDescending(a => a.CreatedAt));
    }

    // POST /api/alert — coordinador envía alerta al shunter
    [HttpPost]
    public async Task<IActionResult> Send(SendAlertRequest request)
    {
        var userId   = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? userId;

        var alert = new Alert
        {
            TrailerNumber   = request.TrailerNumber.ToUpper(),
            DockNumber      = request.DockNumber,
            Message         = request.Message,
            SentByUserId    = userId,
            TargetUserId    = request.TargetUserId,
            CreatedAt       = DateTime.UtcNow,
        };

        await _uow.AlertLogs.AddAsync(alert);
        await _uow.SaveChangesAsync();

        // Broadcast via SignalR a todos los shunters
        await _hub.Clients.Group("Shunter").SendAsync(QuaiHub.Events.AlertSent, new
        {
            alert.Id,
            alert.TrailerNumber,
            alert.DockNumber,
            alert.Message,
            sentByUserName = userName,
            alert.CreatedAt,
        });

        return Ok(alert);
    }

    // PATCH /api/alert/5/confirm — shunter confirma la alerta
    [HttpPatch("{id:int}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        var userId   = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var userName = User.FindFirstValue(ClaimTypes.GivenName) ?? userId;

        var alert = await _uow.AlertLogs.GetByIdAsync(id);
        if (alert is null) return NotFound();

        alert.IsConfirmed         = true;
        alert.ConfirmedAt         = DateTime.UtcNow;
        alert.ConfirmedByUserId   = userId;
        _uow.AlertLogs.Update(alert);
        await _uow.SaveChangesAsync();

        // Notificar al coordinador que fue confirmada
        await _hub.Clients.Group("Coordinateur").SendAsync(QuaiHub.Events.AlertConfirmed, new
        {
            alert.Id,
            alert.TrailerNumber,
            confirmedByUserName = userName,
            alert.ConfirmedAt,
        });

        return Ok();
    }
}