using System.ComponentModel.DataAnnotations;

namespace QuaiTrack.Api.DTOs;

// ─────────────────────────────────────────────────────────────────────────────
// DOCK
// ─────────────────────────────────────────────────────────────────────────────

public record DockDto(
    int Id,
    int DockNumber,
    string Status,
    bool IsSpecial,
    string? SpecialLabel,
    string? TrailerNumber,
    string? Content,
    string? TemperatureType,
    string? CustomTemperature,
    string? Notes,
    DateTime? UnloadingStartedAt,
    DateTime UpdatedAt,
    string? UpdatedByUserName
);

public record UpdateDockRequest(
    string? TrailerNumber,
    string? Content,
    string Status,
    string? TemperatureType,
    string? CustomTemperature,
    string? Notes
);


public record SortiRequest(
    [Required] int    DockNumber,
    [Required][StringLength(20, MinimumLength = 1)] string TrailerNumber,
    [Required] string Destination, //vide garage etc
    string? GarageProblem
);


public record TransfererRequest(
    int DockNumberOrigin,
    int DockNumberDest,
    string TrailerNumber
);
// ─────────────────────────────────────────────────────────────────────────────
// PATIO
// ─────────────────────────────────────────────────────────────────────────────

public record PatioEntryDto(
    int Id,
    string TrailerNumber,
    string Status,
    string? Content,
    string? TemperatureType,
    bool NeedsDiesel,
    string? Notes,
    string Turno,
    DateTime CreatedAt,
    string CreatedByUserName
);

public record CreatePatioEntryRequest(
    string TrailerNumber,
    string Status,
    string? Content,
    string? TemperatureType,
    bool NeedsDiesel,
    string? Notes
);

// ─────────────────────────────────────────────────────────────────────────────
// GARAGE
// ─────────────────────────────────────────────────────────────────────────────

public record GarageEntryDto(
    int Id,
    string TrailerNumber,
    string Problem,
    string Status,
    string? Notes,
    string? TicketNumber,
    int DaysInGarage,
    DateTime EnteredAt,
    string? CreatedByUserName
);

public record CreateGarageEntryRequest(
    string TrailerNumber,
    string Problem,
    string? Notes,
    string? TicketNumber
);

public record UpdateGarageStatusRequest(
    string Status,
    string? Notes
);

// ─────────────────────────────────────────────────────────────────────────────
// ALERT
// ─────────────────────────────────────────────────────────────────────────────

public record SendAlertRequest(
    string TrailerNumber,
    int? DockNumber,
    string Message,
    string? TargetUserId
);

public record ConfirmAlertRequest(
    int AlertId
);

// ─────────────────────────────────────────────────────────────────────────────
// DIESEL
// ─────────────────────────────────────────────────────────────────────────────

public record DieselUpdateRequest(
    string TrailerNumber,
    bool IsFull
);

// ─────────────────────────────────────────────────────────────────────────────
// DASHBOARD STATS
// ─────────────────────────────────────────────────────────────────────────────

public record DashboardStatsDto(
    int TotalDocks,
    int Occupied,
    int Free,
    int Unloading,
    int ToContinue,
    int NeedsDiesel,
    double AvgUnloadMinutes,
    int InGarage
);

// ── Diesel ────────────────────────────────────────────────────────────────
public record CreateDieselLogRequest(
    string Camion,
    int Kilometrage,
    double Litres,
    string? Notes
);

public record DieselLogDto(
    int Id,
    string Camion,
    int Kilometrage,
    double Litres,
    string? Notes,
    string ShunterId,
    string ShunterName,
    DateTime CreatedAt
);


// ── inventoryronde ────────────────────────────────────────────────────────────────
public record InventoryRoundDto(
    int Id,
    string Turno,
    string Status,
    string CreatedByUserId,
    DateTime StartedAt,
    DateTime? ClosedAt,
    int ArchivedCount,
    List<InventoryRoundItemDto> Items
);

public record InventoryRoundItemDto(
    int Id,
    string TrailerNumber,
    string Status,
    string? Content,
    string? TemperatureType,
    bool NeedsDiesel,
    string? Notes,
    bool WasExisting,
    DateTime AddedAt
);

public record AddRoundItemRequest(
    string TrailerNumber,
    string Status,
    string? Content,
    string? TemperatureType,
    bool NeedsDiesel,
    string? Notes
);

public record TrailerLookupDto(
    bool    Found,
    string  TrailerNumber,
    string? Status,
    string? Content,
    string? TemperatureType,
    bool    NeedsDiesel,
    string? Source          // "patio" | "historique" | null
);
// ── ADMIN  ────────────────────────────────────────────────────────────────
public record UserDto(
    int      Id,
    string   UserName,
    string   FullName,
    string   Role,
    string   Language,
    bool     IsActive,
    DateTime CreatedAt);

public record CreateUserRequest(
    [Required][StringLength(50, MinimumLength = 2)]  string  UserName,
    [Required][StringLength(100, MinimumLength = 2)] string  FullName,
    [Required][StringLength(100, MinimumLength = 6)] string  Password,
    [Required]                                       string  Role,
    string? Language
);
public record UpdateUserRequest(
    string?  FullName,
    string?  Role,
    string?  Language,
    bool?    IsActive,
    string?  Password);

    // ── Relève ────────────────────────────────────────────────────────────────────
public record RelèveNoteDto(
    int Id,
    string Content,
    string Turno,
    string CreatedByUserName,
    DateTime CreatedAt,
    bool IsArchived
);

public record RelèveItemDto(
    int Id,
    string Description,
    string Turno,
    string CreatedByUserName,
    DateTime CreatedAt,
    bool IsDone,
    DateTime? DoneAt,
    string? DoneByUserName,
    bool IsArchived
);

public record CreateRelèveNoteRequest(string Content);
public record CreateRelèveItemRequest(string Description);