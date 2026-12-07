// ─────────────────────────────────────────────────────────────────────────────
// ENUMS (mirror del backend)
// ─────────────────────────────────────────────────────────────────────────────

export type DockStatus =
  | 'Libre'
  | 'Ocupado'
  | 'EnDechargement'
  | 'AContinuer'
  | 'EnRoute'
  | 'SortiPending'
  | 'EnReparation'
  | 'Special'
  | 'Brise'

export type TrailerStatus = 'Vide' | 'Charge' | 'AContinuer' | 'Garage'

export type TemperatureType = 'MultiANorm' | 'MultiAInv' | 'MultiBNorm' | 'MultiBInv' | 'F75' | 'Familiprix' | 'Colis' | 'Custom'


export type GarageStatus = 'EnReparation' | 'AttentePieces' | 'Pret'

export type Turno = 'Jour' | 'Soir' | 'Nuit'

export type UserRole =
  | 'Admin'
  | 'Directeur'
  | 'Superviseur'
  | 'Coordinateur'
  | 'Shunter'
  | 'Viewer'

export type SortiDestination = 'vide' | 'charge' | 'continuer' | 'garage'

// ─────────────────────────────────────────────────────────────────────────────
// DOMAIN TYPES
// ─────────────────────────────────────────────────────────────────────────────

export interface Dock {
  id: number
  dockNumber: number
  status: DockStatus
  isSpecial: boolean
  specialLabel?: string
  trailerNumber?: string
  content?: string
  temperatureType?: TemperatureType
  customTemperature?: string
  notes?: string
  unloadingStartedAt?: string   // ISO date string
  updatedAt: string
  updatedByUserName?: string
}

export interface PatioEntry {
  id: number
  trailerNumber: string
  status: TrailerStatus
  content?: string
  temperatureType?: TemperatureType
  needsDiesel: boolean
  notes?: string
  turno: Turno
  createdAt: string
  createdByUserName: string
}

export interface GarageEntry {
  id: number
  trailerNumber: string
  problem: string
  status: GarageStatus
  notes?: string
  ticketNumber?: string
  daysInGarage: number
  enteredAt: string
  createdByUserName?: string
}

export interface Alert {
  id: number
  trailerNumber: string
  dockNumber?: number
  message: string
  sentByUserName: string
  isConfirmed: boolean
  confirmedAt?: string
  createdAt: string
}

export interface DashboardStats {
  totalDocks: number
  occupied: number
  free: number
  unloading: number
  toContinue: number
  needsDiesel: number
  avgUnloadMinutes: number
  inGarage: number
}

// ─────────────────────────────────────────────────────────────────────────────
// REQUEST TYPES
// ─────────────────────────────────────────────────────────────────────────────

export interface UpdateDockRequest {
  trailerNumber?: string
  content?: string
  status: DockStatus
  temperatureType?: TemperatureType
  customTemperature?: string
  notes?: string
}

export interface SortiRequest {
  dockNumber: number
  trailerNumber: string
  destination: SortiDestination
  garageProblem?: string
  needsDiesel?: boolean
}

export interface CreatePatioEntryRequest {
  trailerNumber: string
  status: TrailerStatus
  content?: string
  temperatureType?: TemperatureType
  needsDiesel: boolean
  notes?: string
}

export interface CreateGarageEntryRequest {
  trailerNumber: string
  problem: string
  notes?: string
  ticketNumber?: string
}

export interface SendAlertRequest {
  trailerNumber: string
  dockNumber?: number
  message: string
  targetUserId?: string
}
export interface InventoryRound {
  id: number
  turno: string
  status: 'EnCours' | 'Cerrada'
  createdByUserId: string
  startedAt: string
  closedAt?: string
  archivedCount: number
  items: InventoryRoundItem[]
}

export interface InventoryRoundItem {
  id: number
  trailerNumber: string
  status: TrailerStatus
  content?: string
  temperatureType?: string
  needsDiesel: boolean
  notes?: string
  wasExisting: boolean
  addedAt: string
}

export interface AddRoundItemRequest {
  trailerNumber: string
  status: string
  content?: string
  temperatureType?: string
  needsDiesel: boolean
  notes?: string
}

export interface TrailerLookup {
  found: boolean
  trailerNumber: string
  status?: TrailerStatus
  content?: string
  temperatureType?: TemperatureType
  needsDiesel: boolean
  source?: 'patio' | 'historique'
}

// ─────────────────────────────────────────────────────────────────────────────
// UI HELPERS
// ─────────────────────────────────────────────────────────────────────────────


export const TEMP_LABELS: Record<TemperatureType, string> = {
  MultiANorm:  '🥬❄️ +34 | -10',
  MultiAInv:   '❄️🥬 -10 | +34',
  MultiBNorm:  '🌡️❄️ +40 | -10',
  MultiBInv:   '❄️🌡️ -10 | +40',
  F75:         '🌡️ 75°F',
  Familiprix:  '💊 Méd.',
  Colis:       '📦 Colis',
  Custom:      '🌡️',
}


export const TEMP_COLORS: Record<TemperatureType, string> = {
  MultiANorm:  'text-emerald-400',
  MultiAInv:   'text-sky-400',
  MultiBNorm:  'text-orange-400',
  MultiBInv:   'text-orange-300',
  F75:         'text-yellow-400',
  Familiprix:  'text-pink-400',
  Colis:       'text-amber-400',
  Custom:      'text-purple-400',
}

export const STATUS_COLORS: Record<DockStatus, string> = {
  Libre: 'opacity-30',
  Ocupado: 'border-l-red-500',
  EnDechargement: 'border-l-amber-500',
  AContinuer: 'border-l-purple-500',
  EnRoute:    'border-l-cyan-500',
  SortiPending:   'border-l-amber-500', 
  EnReparation: 'border-l-red-500',
  Special: 'border-l-blue-500',
   Brise: 'border-l-red-700',
}

export const GARAGE_STATUS_LABELS: Record<GarageStatus, string> = {
  EnReparation: 'En réparation',
  AttentePieces: 'Attente pièces',
  Pret: 'Prêt ✓',
}

// Zone helpers
export const isZoneColis = (dockNumber: number) => dockNumber >= 1 && dockNumber <= 15
export const isZoneTemp = (dockNumber: number) => dockNumber >= 16 && dockNumber <= 50
export const isSpecialDock = (dockNumber: number) => dockNumber >= 26 && dockNumber <= 29
