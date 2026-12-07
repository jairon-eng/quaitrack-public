using Microsoft.AspNetCore.SignalR;
using QuaiTrack.Api.DTOs;
using QuaiTrack.Api.Hubs;
using QuaiTrack.Api.Models;
using QuaiTrack.Api.Repositories;

namespace QuaiTrack.Api.Services;

public interface IDockService
{
    Task<List<DockDto>> GetAllDocksAsync();
    Task<DockDto?> GetDockAsync(int dockNumber);
    Task<DockDto> UpdateDockAsync(int dockNumber, UpdateDockRequest request, string userId);
    Task<DockDto> SortiAsync(SortiRequest request, string userId);
    Task<DockDto> TransfererAsync(TransfererRequest request, string userId);
    Task<DashboardStatsDto> GetStatsAsync();
}

public class DockService : IDockService
{
    private readonly IUnitOfWork _uow;
    private readonly IHubContext<QuaiHub> _hub;

    public DockService(IUnitOfWork uow, IHubContext<QuaiHub> hub)
    {
        _uow = uow;
        _hub = hub;
    }

   public async Task<List<DockDto>> GetAllDocksAsync()
    {
        var docks    = await _uow.Docks.GetAllWithTrailerAsync();
        var allUsers = await _uow.AppUsers.GetAllAsync();
        var userDict = allUsers.ToDictionary(u => u.Id.ToString(), u => u.FullName ?? u.UserName);
        return docks.Select(d => MapToDto(d, userDict)).ToList();
    }

    public async Task<DockDto?> GetDockAsync(int dockNumber)
    {
        var dock = await _uow.Docks.GetByDockNumberWithTrailerAsync(dockNumber);
        return dock is null ? null : MapToDto(dock);
    }

    public async Task<DockDto> UpdateDockAsync(int dockNumber, UpdateDockRequest request, string userId)
    {
        var dock = await _uow.Docks.GetByDockNumberWithTrailerAsync(dockNumber)
            ?? throw new KeyNotFoundException($"Porte P.{dockNumber} introuvable");

        // ── RÈGLE 1 — Porte occupée non assignable ────────────────────────
        var isAssigning     = request.Status is "Ocupado" or "EnRoute" or "EnDechargement";
        var porteBusy       = dock.Status is DockStatus.Ocupado
                                          or DockStatus.EnDechargement
                                          or DockStatus.AContinuer;
        var differentTrailer = !string.IsNullOrWhiteSpace(request.TrailerNumber)
                             && dock.Trailer?.TrailerNumber != request.TrailerNumber;

        if (isAssigning && porteBusy && differentTrailer)
            throw new InvalidOperationException(
                $"P.{dockNumber} est occupée par Rem.{dock.Trailer?.TrailerNumber}. Faites SORTI d'abord.");

        // ── RÈGLE 2 — Pas de remorque en double ───────────────────────────
        if (isAssigning && !string.IsNullOrWhiteSpace(request.TrailerNumber))
        {
            var isDuplicate = await _uow.Docks
                .IsTrailerActiveElsewhereAsync(request.TrailerNumber, dockNumber);

            if (isDuplicate)
                throw new InvalidOperationException(
                    $"Rem.{request.TrailerNumber} est déjà actif à une autre porte. Impossible de l'assigner ici.");
        }
// ── Assigner le remorque ──────────────────────────────────────────
if (!string.IsNullOrWhiteSpace(request.TrailerNumber))
{
    var trailer = await _uow.Trailers.GetByTrailerNumberAsync(request.TrailerNumber);

    if (trailer is null)
    {
        trailer = new Trailer { TrailerNumber = request.TrailerNumber };
        await _uow.Trailers.AddAsync(trailer);
        await _uow.SaveChangesAsync(); // necesitamos el Id generado
    }

    trailer.Content = request.Content;
    dock.TrailerId  = trailer.Id;
}

// ── Archivar del patio cuando llega a puerta ─────────────────────
if (request.Status is "Ocupado" or "EnDechargement" or "EnRoute" && !string.IsNullOrWhiteSpace(request.TrailerNumber))
{
    var patioEntries = await _uow.PatioEntries
        .FindAsync(p => p.TrailerNumber == request.TrailerNumber && !p.IsArchived);
    
    foreach (var entry in patioEntries)
    {
        entry.IsArchived = true;
        entry.ArchivedAt = DateTime.UtcNow;
    }
}
        dock.Status = Enum.Parse<DockStatus>(request.Status, true);
        dock.TemperatureType = string.IsNullOrEmpty(request.TemperatureType)
            ? null
            : Enum.Parse<TemperatureType>(request.TemperatureType, true);
        dock.CustomTemperature = request.CustomTemperature;
        dock.Notes             = request.Notes;
        dock.UpdatedAt         = DateTime.UtcNow;
        dock.UpdatedByUserId   = userId;

        if (dock.Status == DockStatus.EnDechargement && dock.UnloadingStartedAt is null)
            dock.UnloadingStartedAt = DateTime.UtcNow;

        await _uow.ActivityLogs.AddAsync(new ActivityLog
        {
            UserId        = userId,
            UserName      = userId,
            Action        = "DOCK_UPDATE",
            DockNumber    = dockNumber,
            TrailerNumber = request.TrailerNumber,
            Details       = $"Status: {request.Status}, Temp: {request.TemperatureType ?? request.CustomTemperature}"
        });

        await _uow.SaveChangesAsync();

        var dto = MapToDto(dock);
        await _hub.Clients.All.SendAsync(QuaiHub.Events.DockUpdated, dto);
        return dto;
    }

    public async Task<DockDto> SortiAsync(SortiRequest request, string userId)
    {
        var dock = await _uow.Docks.GetByDockNumberWithTrailerAsync(request.DockNumber)
            ?? throw new KeyNotFoundException($"Porte P.{request.DockNumber} introuvable");

        var trailer = await _uow.Trailers.GetByTrailerNumberAsync(request.TrailerNumber ?? "");

        if (trailer is not null)
        {
            trailer.Status = request.Destination switch
            {
                "vide"      => TrailerStatus.Vide,
                "charge"    => TrailerStatus.Charge,
                "continuer" => TrailerStatus.AContinuer,
                "garage"    => TrailerStatus.Garage,
                _           => TrailerStatus.Vide
            };
            trailer.IsInPatio = request.Destination != "garage";
            trailer.UpdatedAt = DateTime.UtcNow;

            if (request.Destination == "garage" && !string.IsNullOrEmpty(request.GarageProblem))
            {
                await _uow.GarageEntries.AddAsync(new GarageEntry
                {
                    TrailerId       = trailer.Id,
                    Problem         = request.GarageProblem,
                    Status          = GarageStatus.EnReparation,
                    CreatedByUserId = userId
                });
            }
        }

        dock.Status             = DockStatus.SortiPending;
        dock.UnloadingStartedAt = null;
        dock.UpdatedAt          = DateTime.UtcNow;
        dock.UpdatedByUserId    = userId;

        await _uow.ActivityLogs.AddAsync(new ActivityLog
        {
            UserId        = userId,
            UserName      = userId,
            Action        = "SORTI",
            DockNumber    = request.DockNumber,
            TrailerNumber = request.TrailerNumber,
            Details       = $"Destination: {request.Destination}"
        });

        await _uow.SortiTasks.AddAsync(new SortiTask
        {
            DockNumber    = request.DockNumber,
            TrailerNumber = request.TrailerNumber ?? "",
            Destination   = request.Destination,
            Content       = trailer?.Content,
            IsCompleted   = false
        });

        await _uow.SaveChangesAsync();

        var dto = MapToDto(dock);
        await _hub.Clients.All.SendAsync(QuaiHub.Events.SortiCompleted, dto);
        return dto;
    }

public async Task<DockDto> TransfererAsync(TransfererRequest request, string userId)
{
    // Verificar puerta origen
    var origin = await _uow.Docks.GetByDockNumberWithTrailerAsync(request.DockNumberOrigin)
        ?? throw new KeyNotFoundException($"Porte P.{request.DockNumberOrigin} introuvable");

    // Verificar puerta destino
    var dest = await _uow.Docks.GetByDockNumberWithTrailerAsync(request.DockNumberDest)
        ?? throw new KeyNotFoundException($"Porte P.{request.DockNumberDest} introuvable");

                // ──validacion puertas fijas ──────────────────────────────────────────────────────────
if (dest.IsSpecial)
    throw new InvalidOperationException(
        $"P.{request.DockNumberDest} est une porte fixe — transfert non autorisé.");


    // Destino debe estar libre
    if (dest.Status is DockStatus.Ocupado or DockStatus.EnDechargement or DockStatus.AContinuer)
        throw new InvalidOperationException(
            $"P.{request.DockNumberDest} est occupée. Choisissez une porte libre.");

    // Mover trailer a destino
    dest.TrailerId         = origin.TrailerId;
    dest.Status            = origin.Status;
    dest.TemperatureType   = origin.TemperatureType;
    dest.CustomTemperature = origin.CustomTemperature;
    dest.UpdatedAt         = DateTime.UtcNow;
    dest.UpdatedByUserId   = userId;

    // Liberar origen
    origin.TrailerId         = null;
    origin.Status            = DockStatus.Libre;
    origin.TemperatureType   = null;
    origin.CustomTemperature = null;
    origin.UnloadingStartedAt = null;
    origin.UpdatedAt         = DateTime.UtcNow;
    origin.UpdatedByUserId   = userId;

    // Log
    await _uow.ActivityLogs.AddAsync(new ActivityLog
    {
        UserId        = userId,
        UserName      = userId,
        Action        = "TRANSFERT",
        DockNumber    = request.DockNumberOrigin,
        TrailerNumber = request.TrailerNumber,
        Details       = $"P.{request.DockNumberOrigin} → P.{request.DockNumberDest}"
    });

    await _uow.SaveChangesAsync();

    // Notificar ambas puertas via SignalR
    var dtoOrigin = MapToDto(origin);
    var dtoDest   = MapToDto(dest);
    await _hub.Clients.All.SendAsync(QuaiHub.Events.DockUpdated, dtoOrigin);
    await _hub.Clients.All.SendAsync(QuaiHub.Events.DockUpdated, dtoDest);

    return dtoDest;
}
    public async Task<DashboardStatsDto> GetStatsAsync()
    {
        var docks  = await _uow.Docks.GetAllAsync();
        var garage = await _uow.GarageEntries.FindAsync(g => g.Status != GarageStatus.Pret);
        var diesel = await _uow.Trailers.FindAsync(t => t.NeedsDiesel && t.IsInPatio);

        var unloading = docks.Where(d =>
            d.Status == DockStatus.EnDechargement && d.UnloadingStartedAt.HasValue);
        var avgMinutes = unloading.Any()
            ? unloading.Average(d => (DateTime.UtcNow - d.UnloadingStartedAt!.Value).TotalMinutes)
            : 0;

        return new DashboardStatsDto(
            TotalDocks:       50,
            Occupied:         docks.Count(d => d.Status is DockStatus.Ocupado
                                                          or DockStatus.EnDechargement
                                                          or DockStatus.AContinuer),
            Free:             docks.Count(d => d.Status == DockStatus.Libre),
            Unloading:        docks.Count(d => d.Status == DockStatus.EnDechargement),
            ToContinue:       docks.Count(d => d.Status == DockStatus.AContinuer),
            NeedsDiesel:      diesel.Count,
            AvgUnloadMinutes: Math.Round(avgMinutes, 1),
            InGarage:         garage.Count
        );
    }

 private static DockDto MapToDto(Dock d, Dictionary<string, string>? users = null) => new(
        d.Id,
        d.DockNumber,
        d.Status.ToString(),
        d.IsSpecial,
        d.SpecialLabel,
        d.Trailer?.TrailerNumber,
        d.Trailer?.Content,
        d.TemperatureType?.ToString(),
        d.CustomTemperature,
        d.Notes,
        d.UnloadingStartedAt,
        d.UpdatedAt,
        users != null
            ? users.GetValueOrDefault(d.UpdatedByUserId ?? "", d.UpdatedByUserId ?? "—")
            : d.UpdatedByUserId ?? "—"
    );
}