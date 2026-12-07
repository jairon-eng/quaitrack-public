using Microsoft.AspNetCore.SignalR;
using QuaiTrack.Api.DTOs;

namespace QuaiTrack.Api.Hubs;

/// <summary>
/// Hub SignalR — connexion temps réel entre shunter et coordinateur.
/// Le frontend React s'y connecte via useSignalR.ts
/// </summary>
public class QuaiHub : Hub
{
    // ── Groupes ──────────────────────────────────────────────────────────────
    // Chaque role rejoint son groupe au login
    public async Task JoinRole(string role)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, role);
    }

    // ── Events envoyés par le serveur → clients ───────────────────────────────
    // Ces méthodes sont appelées depuis les Services via IHubContext<QuaiHub>
    // Le client React écoute: connection.on("DockUpdated", handler)

    // Quand une porte change (coordinateur édite)
    // → tous les clients voient le changement en temps réel
    public static class Events
    {
        public const string DockUpdated = "DockUpdated";
        public const string PatioUpdated = "PatioUpdated";
        public const string GarageUpdated = "GarageUpdated";
        public const string AlertSent = "AlertSent";
        public const string AlertConfirmed = "AlertConfirmed";
        public const string SortiCompleted = "SortiCompleted";
        public const string DieselUpdated = "DieselUpdated";
    }
}
