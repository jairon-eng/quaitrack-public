import { useEffect, useRef } from 'react'
import * as signalR from '@microsoft/signalr'
import type { Dock, PatioEntry, GarageEntry } from '../types'

// ── Eventos que llegan del servidor ──────────────────────────────────────────
export interface QuaiHubEvents {
  onDockUpdated?: (dock: Dock) => void
  onPatioUpdated?: (entry: PatioEntry) => void
  onGarageUpdated?: (entry: GarageEntry) => void
  onAlertSent?: (alert: { trailerNumber: string; dockNumber?: number; message: string }) => void
  onSortiCompleted?: (dock: Dock) => void
  onRoundStarted?: (round: any) => void
  onRoundItemAdded?: (item: any) => void
  onAlertConfirmed?: (data: { alertId: number; trailerNumber: string; confirmedBy: string }) => void
}

export function useSignalR(events: QuaiHubEvents) {
  const connectionRef = useRef<signalR.HubConnection | null>(null)

  useEffect(() => {
    const hubUrl = import.meta.env.VITE_SIGNALR_URL || 'https://quaitrack-api.onrender.com/hubs/quai'

    const connection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl)
      .withAutomaticReconnect([0, 2000, 5000, 10000]) // reintentos
      .configureLogging(signalR.LogLevel.Warning)
      .build()

    // ── Registrar listeners ─────────────────────────────────────────────────
    if (events.onDockUpdated)
      connection.on('DockUpdated', events.onDockUpdated)

    if (events.onPatioUpdated)
      connection.on('PatioUpdated', events.onPatioUpdated)

    if (events.onGarageUpdated)
      connection.on('GarageUpdated', events.onGarageUpdated)

    if (events.onAlertSent)
      connection.on('AlertSent', events.onAlertSent)

    if (events.onSortiCompleted)
      connection.on('SortiCompleted', events.onSortiCompleted)

    if (events.onRoundStarted)
      connection.on('roundstarted', events.onRoundStarted)

    if (events.onRoundItemAdded)
      connection.on('rounditemadded', events.onRoundItemAdded)

    if (events.onAlertConfirmed)
      connection.on('AlertConfirmed', events.onAlertConfirmed)

    // ── Conectar ────────────────────────────────────────────────────────────
    connection.start()
    .then(() => {
      // Unirse al grupo según el rol del usuario
      const user = localStorage.getItem('qt_user')
      if (user) {
        const parsed = JSON.parse(user)
        const role = parsed.role // "Coordinateur" | "Shunter" | "Admin"
        connection.invoke('JoinRole', role).catch(console.warn)
      }
    })
    .catch((err) => console.warn('SignalR connection failed:', err))

    connectionRef.current = connection

    // ── Cleanup al desmontar el componente ──────────────────────────────────
    return () => {
      connection.stop()
    }
  }, []) // solo se ejecuta una vez al montar

  return connectionRef
}
