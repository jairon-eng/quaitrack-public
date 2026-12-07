import { useEffect, useRef, useCallback } from 'react'
import { queueGetAll, queueRemove } from '../db/offlineDb'
import { dockRawApi, patioApi } from '../services/api'

export function useOfflineQueue() {
  const isSyncing = useRef(false)

  const syncQueue = useCallback(async () => {
    if (isSyncing.current) return
    isSyncing.current = true
    try {
      const pending = await queueGetAll()
      for (const action of pending) {
        try {
          if (action.type === 'fait') {
            const { dockId } = action.payload as { dockId: number }
            await dockRawApi.confirmFait(dockId)
          } else if (action.type === 'sorti') {
            const { dockId, payload } = action.payload as { dockId: number; payload: unknown }
            await dockRawApi.createSorti(dockId, payload)
          } else if (action.type === 'sorti_complete') {
            const { taskId } = action.payload as { taskId: number }
            await dockRawApi.completeSortiTask(taskId)
          } else if (action.type === 'patio_add') {
            await patioApi.add(action.payload as unknown as Parameters<typeof patioApi.add>[0])
          }
          await queueRemove(action.id!)
          console.log(`[offline] synced action ${action.type} id=${action.id}`)
        } catch (err) {
          console.warn(`[offline] action ${action.id} failed, keeping in queue`, err)
          // Si falla, dejamos en cola para el próximo intento
        }
      }
    } finally {
      isSyncing.current = false
    }
  }, [])

  useEffect(() => {
    // Sincronizar cuando vuelve la conexión
    const handleOnline = () => {
      console.log('[offline] conexión restaurada — sincronizando cola...')
      syncQueue()
    }
    window.addEventListener('online', handleOnline)
    // Intentar sync al montar (por si había cola de sesión anterior)
    if (navigator.onLine) syncQueue()
    return () => window.removeEventListener('online', handleOnline)
  }, [syncQueue])

  return { syncQueue }
}