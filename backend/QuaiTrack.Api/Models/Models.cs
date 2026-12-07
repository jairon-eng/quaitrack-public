namespace QuaiTrack.Api.Models;

// ─────────────────────────────────────────────────────────────────────────────
// ENUMS
// ─────────────────────────────────────────────────────────────────────────────
public enum DockStatus
{
    Libre,
    Ocupado,
    EnDechargement,
    AContinuer,
    EnRoute,    // remolque en camino desde el patio
    SortiPending, //en attendre shunter sorte remorque
    EnReparation,   // porte brise
    Special, // puertas fijas
    Brise  // 
}

public enum TrailerStatus
{
    Vide,
    Charge,
    AContinuer,
    Garage
}

public enum TemperatureType
{
    MultiANorm,    // 🥬❄️ +34 | -10 (normal)
    MultiAInv,     // ❄️🥬 -10 | +34 (inversé)
    MultiBNorm,    // 🌡️❄️ +40 | -10 (normal)
    MultiBInv,     // ❄️🌡️ -10 | +40 (inversé)
    F75,           // 🌡️ 75°F
    Familiprix,    // 💊 Méd.
    Colis,         // 📦 Colis
    Custom         // ✏️ Custom
}

public enum GarageStatus
{
    EnReparation,
    AttentePieces,
    Pret
}

public enum Turno
{
    Jour,   // 08h-16h
    Soir,   // 16h-00h
    Nuit    // 00h-08h
}

public enum UserRole
{
    Admin,
    Directeur,
    Superviseur,
    Coordinateur,
    Shunter,
    Viewer
}

// ─────────────────────────────────────────────────────────────────────────────
// DOCK (porte de quai)
// ─────────────────────────────────────────────────────────────────────────────

public class Dock
{
    public int Id { get; set; }
    public int DockNumber { get; set; }          // 1-50
    public DockStatus Status { get; set; } = DockStatus.Libre;
    public bool IsSpecial { get; set; }          // P.26-P.29 fixes
    public string? SpecialLabel { get; set; }    // ex: "POUBELLES", "CONGELÉ"

    // Remolque actuellement à cette porte
    public int? TrailerId { get; set; }
    public Trailer? Trailer { get; set; }

    // Température — définie par le coordinateur, visible shunter en lecture seule
    public TemperatureType? TemperatureType { get; set; }
    public string? CustomTemperature { get; set; } // ex: "+7°C" pour Familiprix

    public string? Notes { get; set; }

    public DateTime? UnloadingStartedAt { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? UpdatedByUserId { get; set; }
}

// ─────────────────────────────────────────────────────────────────────────────
// TRAILER (remolque)
// ─────────────────────────────────────────────────────────────────────────────

public class Trailer
{
    public int Id { get; set; }
    public string TrailerNumber { get; set; } = "";  // ex: "635", "C201"
    public TrailerStatus Status { get; set; } = TrailerStatus.Vide;

    public string? Content { get; set; }   // ex: "RPP Sobeys", "Amazon"
    public string? Notes { get; set; }

    // Diesel
    public bool NeedsDiesel { get; set; }
    public DateTime? LastDieselAt { get; set; }
    public string? LastDieselByUserId { get; set; }

    // Patio position (when not at a dock)
    public bool IsInPatio { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// ─────────────────────────────────────────────────────────────────────────────
// GARAGE ENTRY
// ─────────────────────────────────────────────────────────────────────────────

public class GarageEntry
{
    public int Id { get; set; }

    public int TrailerId { get; set; }
    public Trailer Trailer { get; set; } = null!;

    public string Problem { get; set; } = "";
    public GarageStatus Status { get; set; } = GarageStatus.EnReparation;
    public string? Notes { get; set; }
    public string? TicketNumber { get; set; }

    public DateTime EnteredAt { get; set; } = DateTime.UtcNow;
    public DateTime? RepairedAt { get; set; }

    public string? CreatedByUserId { get; set; }
}

// ─────────────────────────────────────────────────────────────────────────────
// ALERT (coordinateur → shunter)
// ─────────────────────────────────────────────────────────────────────────────

public class Alert
{
    public int Id { get; set; }

    public string TrailerNumber { get; set; } = "";
    public int? DockNumber { get; set; }
    public string Message { get; set; } = "";

    public string SentByUserId { get; set; } = "";
    public string? TargetUserId { get; set; }   // null = todos los shunters

    public bool IsConfirmed { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string? ConfirmedByUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ─────────────────────────────────────────────────────────────────────────────
// ACTIVITY LOG (audit trail)
// ─────────────────────────────────────────────────────────────────────────────

public class ActivityLog
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string UserName { get; set; } = "";
    public string Action { get; set; } = "";      // ex: "DOCK_UPDATE", "SORTI", "DIESEL"
    public string? Details { get; set; }          // JSON or text
    public int? DockNumber { get; set; }
    public string? TrailerNumber { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ─────────────────────────────────────────────────────────────────────────────
// PATIO ENTRY (inventaire du patio — saisi par le shunter)
// ─────────────────────────────────────────────────────────────────────────────

public class PatioEntry
{
    public int Id { get; set; }

    public string TrailerNumber { get; set; } = "";
    public TrailerStatus Status { get; set; }
    public string? Content { get; set; }
    public TemperatureType? TemperatureType { get; set; }
    public bool NeedsDiesel { get; set; }
    public string? Notes { get; set; }
    public bool IsArchived { get; set; } = false;
public DateTime? ArchivedAt { get; set; }
    public Turno Turno { get; set; }
    public string CreatedByUserId { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// ─────────────────────────────────────────────────────────────────────────────
// USER
// ─────────────────────────────────────────────────────────────────────────────

public class AppUser
{
    public int Id { get; set; }
    public string UserName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Shunter;
    public string? PreferredLanguage { get; set; } = "fr";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ─────────────────────────────────────────────────────────────────────────────
// SORTI TASK (tâche shunter — déplacer remolque de la porte au patio)
// ─────────────────────────────────────────────────────────────────────────────

public class SortiTask
{
    public int Id { get; set; }
    public int DockNumber { get; set; }
    public string TrailerNumber { get; set; } = "";
    public string Destination { get; set; } = "";
    public string? Content { get; set; }
    public string? TemperatureType { get; set; }
    public bool NeedsDiesel { get; set; } = false;
    public bool IsCompleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? CompletedByUserId { get; set; }
}

// ─────────────────────────────────────────────────────────────────────────────
// DIESEL LOG
// ─────────────────────────────────────────────────────────────────────────────
public class DieselLog
{
    public int Id { get; set; }
    public string Camion { get; set; } = "";         // "Camion 1" / "Camion 2"
    public int Kilometrage { get; set; }
    public double Litres { get; set; }
    public string? Notes { get; set; }
    public string ShunterId { get; set; } = "";
    public string ShunterName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ─────────────────────────────────────────────────────────────────────────────
// INVENTORY ROUND (ronda de inventario por turno)
// ─────────────────────────────────────────────────────────────────────────────

public enum RoundStatus
{
    EnCours,    // shunter está haciendo la ronda
    Cerrada     // ronda finalizada, patio sincronizado
}

public class InventoryRound
{
    public int Id { get; set; }
    public Turno Turno { get; set; }
    public RoundStatus Status { get; set; } = RoundStatus.EnCours;
    public string CreatedByUserId { get; set; } = "";
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public int ArchivedCount { get; set; } = 0; // cuántos se archivaron al cerrar

    public List<InventoryRoundItem> Items { get; set; } = [];
}

public class InventoryRoundItem
{
    public int Id { get; set; }
    public int RoundId { get; set; }
    public InventoryRound Round { get; set; } = null!;

    public string TrailerNumber { get; set; } = "";
    public TrailerStatus Status { get; set; }
    public string? Content { get; set; }
    public TemperatureType? TemperatureType { get; set; }
    public bool NeedsDiesel { get; set; }
    public string? Notes { get; set; }
    public bool WasExisting { get; set; } // true = ya estaba en DB, false = nuevo

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}

// ─────────────────────────────────────────────────────────────────────────────
// RELÈVE DE QUART
// ─────────────────────────────────────────────────────────────────────────────
public class RelèveNote
{
    public int Id { get; set; }
    public string Content { get; set; } = "";
    public Turno Turno { get; set; }
    public string CreatedByUserId { get; set; } = "";
    public string CreatedByUserName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsArchived { get; set; } = false;
    public DateTime? ArchivedAt { get; set; }
    public string? ArchivedByUserId { get; set; }
}

public class RelèveItem
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public Turno Turno { get; set; }
    public string CreatedByUserId { get; set; } = "";
    public string CreatedByUserName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDone { get; set; } = false;
    public DateTime? DoneAt { get; set; }
    public string? DoneByUserId { get; set; }
    public string? DoneByUserName { get; set; }
    public bool IsArchived { get; set; } = false;
    public DateTime? ArchivedAt { get; set; }
}