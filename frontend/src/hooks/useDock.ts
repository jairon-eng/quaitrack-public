import { useState, useEffect, useCallback } from 'react'
import { dockApi } from '../services/api'
import { useSignalR } from './useSignalR'
import type { Dock, DashboardStats, UpdateDockRequest, SortiRequest } from '../types'

export function useDock() {
  const [docks, setDocks] = useState<Dock[]>([])
  const [stats, setStats] = useState<DashboardStats | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const fetchDocks = useCallback(async (showLoading = true) => {
    try {
      if (showLoading) setLoading(true)
      const [docksData, statsData] = await Promise.all([
        dockApi.getAll(),
        dockApi.getStats(),
      ])
      setDocks(docksData)
      setStats(statsData)
    } catch (e) {
      setError('Error al cargar los datos du quai')
    } finally {
      if (showLoading) setLoading(false)
    }
  }, [])

  useEffect(() => {
    fetchDocks(true)
    const interval = setInterval(() => fetchDocks(false), 5000)
    return () => clearInterval(interval)
  }, [fetchDocks])

  useSignalR({
    onDockUpdated: (updatedDock) => {
      setDocks((prev) =>
        prev.map((d) => (d.dockNumber === updatedDock.dockNumber ? updatedDock : d))
      )
      dockApi.getStats().then(setStats).catch(() => {})
    },
    onSortiCompleted: (updatedDock) => {
      setDocks((prev) =>
        prev.map((d) => (d.dockNumber === updatedDock.dockNumber ? updatedDock : d))
      )
    },
  })

  const updateDock = useCallback(async (dockNumber: number, data: UpdateDockRequest) => {
    const updated = await dockApi.update(dockNumber, data)
    setDocks((prev) => prev.map((d) => (d.dockNumber === dockNumber ? updated : d)))
    return updated
  }, [])

  const sorti = useCallback(async (data: SortiRequest) => {
    const updated = await dockApi.sorti(data.dockNumber, data)
    setDocks((prev) => prev.map((d) => (d.dockNumber === data.dockNumber ? updated : d)))
    return updated
  }, [])

  const zoneA = docks
    .filter((d) => d.dockNumber >= 1 && d.dockNumber <= 10)
    .sort((a, b) => a.dockNumber - b.dockNumber)

  const zoneB = docks
    .filter((d) => d.dockNumber >= 11 && d.dockNumber <= 20)
    .sort((a, b) => a.dockNumber - b.dockNumber)

  return {
    docks,
    zoneA,
    zoneB,
    stats,
    loading,
    error,
    updateDock,
    sorti,
    refetch: fetchDocks,
  }
}