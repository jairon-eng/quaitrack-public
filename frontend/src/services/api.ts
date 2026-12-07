import axios from 'axios'
import type {
  Dock,
  PatioEntry,
  GarageEntry,
  DashboardStats,
  UpdateDockRequest,
  SortiRequest,
  CreatePatioEntryRequest,
  CreateGarageEntryRequest,
} from '../types'
import { cacheSet, cacheGet, queueAdd } from '../db/offlineDb'

// ── Axios instance ────────────────────────────────────────────────────────────
const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'https://quaitrack-api.onrender.com/api',
  headers: { 'Content-Type': 'application/json' },
})

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('qt_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem('qt_token')
      localStorage.removeItem('qt_user')
      window.location.href = '/'
    }
    console.error('API Error:', err.response?.data ?? err.message)
    return Promise.reject(err)
  }
)

// ── Helper: fetch con fallback a cache ────────────────────────────────────────
async function fetchWithCache<T>(cacheKey: string, fetcher: () => Promise<T>): Promise<T> {
  if (!navigator.onLine) {
    const cached = await cacheGet<T>(cacheKey)
    if (cached !== null) return cached
    throw new Error(`offline:no-cache:${cacheKey}`)
  }
  const data = await fetcher()
  await cacheSet(cacheKey, data)
  return data
}

// ── Docks ─────────────────────────────────────────────────────────────────────
export const dockApi = {
  getAll: () =>
    fetchWithCache('docks', () => api.get<Dock[]>('/dock').then(r => r.data)),
  getStats: () =>
    fetchWithCache('stats', () => api.get<DashboardStats>('/dock/stats').then(r => r.data)),
  update: (id: number, body: UpdateDockRequest) =>
    api.put(`/dock/${id}`, body).then(r => r.data),
  sorti: (id: number, body: SortiRequest) =>
    api.post(`/dock/sorti`, body).then(r => r.data),
  transferer: (dockNumberOrigin: number, dockNumberDest: number, trailerNumber: string) =>
    api.post('/dock/transferer', { dockNumberOrigin, dockNumberDest, trailerNumber }).then(r => r.data),
}


// ── dockRawApi (usado por ShunterPage y useOfflineQueue) ──────────────────────
export const dockRawApi = {
  getAll: () =>
    fetchWithCache('docks', () => api.get<Dock[]>('/dock').then(r => r.data)),

  getSortiPending: () =>
    fetchWithCache('sorti-pending', () =>
      api.get<{ dockNumber: number; trailerNumber: string; content?: string; temperatureType?: string; sortiTaskId: number }[]>(
        '/sorti/pending'
      ).then(r => r.data)
    ),

  confirmEnRoute: async (taskId: number) => {
    if (!navigator.onLine) {
      await queueAdd({ type: 'sorti_complete', payload: { taskId }, createdAt: Date.now() })
      return { queued: true }
    }
    return api.post(`/sorti/${taskId}/en-route`).then(r => r.data)
  },

  confirmFait: async (dockId: number) => {
    if (!navigator.onLine) {
      await queueAdd({ type: 'fait', payload: { dockId }, createdAt: Date.now() })
      return { queued: true }
    }
    return api.put(`/dock/${dockId}`, { status: 'Ocupado' }).then(r => r.data)
  },

  createSorti: async (dockId: number, payload: unknown) => {
    if (!navigator.onLine) {
      await queueAdd({ type: 'sorti', payload: { dockId, payload }, createdAt: Date.now() })
      return { queued: true }
    }
    return api.post(`/dock/sorti`, payload).then(r => r.data)
  },

  completeSortiTask: async (taskId: number) => {
    if (!navigator.onLine) {
      await queueAdd({ type: 'sorti_complete', payload: { taskId }, createdAt: Date.now() })
      return { queued: true }
    }
    return api.put(`/sorti/${taskId}/complete`).then(r => r.data)
  },

  registerDiesel: (taskId: number, filled: boolean) =>
    api.post(`/sorti/${taskId}/diesel`, { filled }).then(r => r.data),
}


export const patioApi = {
  getAll: () =>
    fetchWithCache('patio', () => api.get<PatioEntry[]>('/patio').then(r => r.data)),
  // alias para compatibilidad con PatioPage y DockEditor
  getCurrent: () =>
    fetchWithCache('patio', () => api.get<PatioEntry[]>('/patio').then(r => r.data)),
  add: async (body: CreatePatioEntryRequest) => {
    if (!navigator.onLine) {
      await queueAdd({ type: 'patio_add', payload: body as unknown as Record<string, unknown>, createdAt: Date.now() })
      return { queued: true }
    }
    return api.post<PatioEntry>('/patio', body).then(r => r.data)
  },
  update: (id: number, body: Partial<CreatePatioEntryRequest>) =>
    api.put(`/patio/${id}`, body).then(r => r.data),
  archive: (id: number) =>
    api.patch(`/patio/${id}/archive`).then(r => r.data),
  delete: (id: number) =>
    api.delete(`/patio/${id}`).then(r => r.data),
    toggleDiesel: (id: number) =>
    api.patch<PatioEntry>(`/patio/${id}/diesel`).then((r) => r.data),
}

// ── Garage ────────────────────────────────────────────────────────────────────
export const garageApi = {
  getAll: () =>
    fetchWithCache('garage', () => api.get<GarageEntry[]>('/garage').then(r => r.data)),
  // alias para compatibilidad con GaragePage
  getActive: () =>
    fetchWithCache('garage', () => api.get<GarageEntry[]>('/garage').then(r => r.data)),
  add: (body: CreateGarageEntryRequest) =>
    api.post<GarageEntry>('/garage', body).then(r => r.data),
  update: (id: number, body: Partial<CreateGarageEntryRequest>) =>
    api.put(`/garage/${id}`, body).then(r => r.data),
  retourPatio: (id: number) =>
    api.post(`/garage/${id}/retour`).then(r => r.data),
}

// ── Auth ──────────────────────────────────────────────────────────────────────
export const authApi = {
  login: (userName: string, password: string) =>
    fetch(`${import.meta.env.VITE_API_URL ?? 'https://quaitrack-api.onrender.com/api'}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ userName, password }),
    }).then(r => r.json()),
}

// ── Activity log ──────────────────────────────────────────────────────────────
export const activityApi = {
  getAll: () => api.get('/activitylog/recent').then(r => r.data),
  getRecent: (n: number) => api.get(`/activitylog/recent?limit=${n}`).then(r => r.data),
}

// ── Diesel ────────────────────────────────────────────────────────────────────
export const dieselApi = {
  getAll: () =>
    fetchWithCache('fuel', () => api.get('/diesel').then(r => r.data)),
  create: (body: { camion: string; kilometrage: number; litres: number; notes?: string }) =>
    api.post('/diesel', body).then(r => r.data),
}

// ── Fuel (alias legacy) ───────────────────────────────────────────────────────
export const fuelApi = {
  getLogs: () =>
    fetchWithCache('fuel', () => api.get('/diesel').then(r => r.data)),
  addLog: (body: unknown) =>
    api.post('/diesel', body).then(r => r.data),
}

// ── Inventory / Tournée ───────────────────────────────────────────────────────
export const inventoryApi = {
  getActive: () => api.get('/inventory/active').then(r => r.data),
  start: () => api.post('/inventory/start').then(r => r.data),
  close: (id: number) => api.post(`/inventory/${id}/close`).then(r => r.data),
  lookup: (trailerNumber: string) => api.get(`/inventory/lookup/${trailerNumber}`).then(r => r.data),
  addItem: (roundId: number, body: unknown) => api.post(`/inventory/${roundId}/item`, body).then(r => r.data),
}

// ── ALERT ─────────────────────────────────────────────────────────────────────
export const alertApi = {
  send: (data: { trailerNumber: string; dockNumber?: number; message: string; targetUserId?: string }) =>
    api.post<{ id: number }>('/alert', data).then((r) => r.data),

  confirm: (alertId: number) =>
    api.patch(`/alert/${alertId}/confirm`).then((r) => r.data),
}

export default api