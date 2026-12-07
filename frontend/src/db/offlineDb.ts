import { openDB, type IDBPDatabase } from 'idb'

export interface QueuedAction {
  id?: number
  type: 'fait' | 'sorti' | 'sorti_complete' | 'patio_add'
  payload: Record<string, unknown>
  createdAt: number
}

interface QtOfflineDB {
  cache: {
    key: string
    value: unknown
    updatedAt: number
  }
  queue: QueuedAction
}

let _db: IDBPDatabase<QtOfflineDB> | null = null

export async function getDb() {
  if (_db) return _db
  _db = await openDB<QtOfflineDB>('quaitrack-offline', 1, {
    upgrade(db) {
      // Cache de datos (docks, patio, tareas)
      if (!db.objectStoreNames.contains('cache')) {
        db.createObjectStore('cache', { keyPath: 'key' })
      }
      // Cola de acciones pendientes
      if (!db.objectStoreNames.contains('queue')) {
        db.createObjectStore('queue', { keyPath: 'id', autoIncrement: true })
      }
    },
  })
  return _db
}

// ── Cache helpers ─────────────────────────────────────────────────────────────
export async function cacheSet(key: string, value: unknown) {
  const db = await getDb()
  await db.put('cache', { key, value, updatedAt: Date.now() })
}

export async function cacheGet<T>(key: string): Promise<T | null> {
  const db = await getDb()
  const entry = await db.get('cache', key)
  return entry ? (entry.value as T) : null
}

// ── Queue helpers ─────────────────────────────────────────────────────────────
export async function queueAdd(action: Omit<QueuedAction, 'id'>) {
  const db = await getDb()
  await db.add('queue', action)
}

export async function queueGetAll(): Promise<QueuedAction[]> {
  const db = await getDb()
  return db.getAll('queue')
}

export async function queueRemove(id: number) {
  const db = await getDb()
  await db.delete('queue', id)
}

export async function queueClear() {
  const db = await getDb()
  await db.clear('queue')
}