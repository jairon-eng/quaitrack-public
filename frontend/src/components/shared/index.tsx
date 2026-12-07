import { useEffect, useState } from 'react'
import { clsx } from 'clsx'
import type { TemperatureType, DockStatus, GarageStatus } from '../../types'

// ─────────────────────────────────────────────────────────────────────────────
// TEMP BADGE
// ─────────────────────────────────────────────────────────────────────────────

interface TempBadgeProps {
  type?: TemperatureType
  custom?: string
  size?: 'sm' | 'md'
  showLock?: boolean   // shunter view — muestra "Mis por coordinateur"
}

const TEMP_CONFIG: Record<TemperatureType, { icon: string; label: string; color: string; bg: string }> = {
  MultiANorm: { icon: '🥬❄️', label: '+34 | -10', color: 'text-emerald-400', bg: 'bg-emerald-400/10 border-emerald-400/30' },
  MultiAInv:  { icon: '❄️🥬', label: '-10 | +34', color: 'text-sky-400',     bg: 'bg-sky-400/10 border-sky-400/30' },
  MultiBNorm: { icon: '🌡️❄️', label: '+40 | -10', color: 'text-orange-400',  bg: 'bg-orange-400/10 border-orange-400/30' },
  MultiBInv:  { icon: '❄️🌡️', label: '-10 | +40', color: 'text-orange-300',  bg: 'bg-orange-300/10 border-orange-300/30' },
  F75:        { icon: '🌡️',   label: '75°F',      color: 'text-yellow-400',  bg: 'bg-yellow-400/10 border-yellow-400/30' },
  Familiprix: { icon: '💊',   label: 'Méd.',      color: 'text-pink-400',    bg: 'bg-pink-400/10 border-pink-400/30' },
  Colis:      { icon: '📦',   label: 'Colis',     color: 'text-amber-400',   bg: 'bg-amber-400/10 border-amber-400/30' },
  Custom:     { icon: '🌡️',   label: '',          color: 'text-purple-400',  bg: 'bg-purple-400/10 border-purple-400/30' },
}

export function TempBadge({ type, custom, size = 'md', showLock }: TempBadgeProps) {
  if (!type) return null
  const cfg = TEMP_CONFIG[type]
  const label = type === 'Custom' ? (custom ?? '?') : cfg.label

  return (
    <div className={clsx('border rounded px-2 py-1 text-center', cfg.bg)}>
      <div className={clsx('condensed font-bold leading-none', cfg.color, size === 'sm' ? 'text-[10px]' : 'text-xs')}>
        {cfg.icon} {label}
      </div>
      {showLock && (
        <div className="text-[7px] text-slate-500 mt-0.5">Mis par coordinateur</div>
      )}
    </div>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// STAT BAR
// ─────────────────────────────────────────────────────────────────────────────

interface StatItem {
  value: string | number
  label: string
  color?: string
}

export function StatBar({ items }: { items: StatItem[] }) {
  return (
    <div className="flex bg-[#162010] border-b border-[#1f3020] shrink-0">
      {items.map((item, i) => (
        <div key={i} className="flex-1 px-3 py-2 border-r border-[#1f3020] last:border-r-0">
          <div className={clsx('condensed text-xl font-black leading-none', item.color ?? 'text-white')}>
            {item.value}
          </div>
          <div className="text-[8px] text-slate-500 uppercase tracking-wider mt-0.5">{item.label}</div>
        </div>
      ))}
    </div>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// STATUS PILL
// ─────────────────────────────────────────────────────────────────────────────

const DOCK_STATUS_PILL: Record<DockStatus, { label: string; cls: string }> = {
  Libre:          { label: '✅ Libre',           cls: 'bg-emerald-400/10 text-emerald-400' },
  Ocupado:        { label: '🔴 Occupé',          cls: 'bg-red-500/10 text-red-400' },
  EnDechargement: { label: '🟡 Déchargement',    cls: 'bg-amber-500/10 text-amber-400' },
  AContinuer:     { label: '🔄 À Continuer',     cls: 'bg-purple-500/10 text-purple-400' },
  EnRoute:        { label: '🚛 En route',         cls: 'bg-cyan-500/10 text-cyan-400' },
  SortiPending:   { label: '🚛 Sorti en cours',  cls: 'bg-amber-500/10 text-amber-400' },
  EnReparation:   { label: '🔧 En réparation',   cls: 'bg-red-500/10 text-red-400' },
  Special:        { label: '🔵 Fixe',            cls: 'bg-blue-500/10 text-blue-400' },
  Brise:          { label: '⚠️ Brisé',           cls: 'bg-yellow-400/20 text-yellow-400 border-yellow-400/40' },
}

export function StatusPill({ status }: { status: DockStatus }) {
  const cfg = DOCK_STATUS_PILL[status]
  return (
    <span className={clsx('condensed text-[9px] font-bold uppercase tracking-wider px-2 py-0.5 rounded-full', cfg.cls)}>
      {cfg.label}
    </span>
  )
}

// Garage status pill
const GARAGE_STATUS_PILL: Record<GarageStatus, { label: string; cls: string }> = {
  EnReparation:  { label: 'En réparation',  cls: 'bg-amber-500/15 text-amber-400' },
  AttentePieces: { label: 'Attente pièces', cls: 'bg-slate-500/15 text-slate-400' },
  Pret:          { label: 'Prêt ✓',         cls: 'bg-emerald-500/15 text-emerald-400' },
}

export function GarageStatusPill({ status }: { status: GarageStatus }) {
  const cfg = GARAGE_STATUS_PILL[status]
  return (
    <span className={clsx('condensed text-[8px] font-bold uppercase tracking-wider px-2 py-0.5 rounded', cfg.cls)}>
      {cfg.label}
    </span>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// TOAST
// ─────────────────────────────────────────────────────────────────────────────

interface ToastProps {
  message: string
  onDone: () => void
}

export function Toast({ message, onDone }: ToastProps) {
  useEffect(() => {
    const t = setTimeout(onDone, 3000)
    return () => clearTimeout(t)
  }, [onDone])

  return (
    <div className="fixed bottom-4 left-1/2 -translate-x-1/2 z-[9999]
                    bg-[#162010] border border-emerald-500 rounded px-4 py-2
                    condensed text-xs font-bold text-emerald-400 tracking-wider
                    shadow-xl animate-fade-in whitespace-nowrap">
      {message}
    </div>
  )
}

// ── Global toast hook ────────────────────────────────────────────────────────
export function useToast() {
  const [msg, setMsg] = useState<string | null>(null)

  const show = (message: string) => setMsg(message)
  const hide = () => setMsg(null)

  const ToastEl = msg ? <Toast message={msg} onDone={hide} /> : null

  return { show, ToastEl }
}

// ─────────────────────────────────────────────────────────────────────────────
// SECTION HEADER
// ─────────────────────────────────────────────────────────────────────────────

export function SectionHeader({ label, color = 'text-slate-500' }: { label: string; color?: string }) {
  return (
    <div className={clsx('flex items-center gap-2 condensed text-[10px] font-bold uppercase tracking-[3px] mb-2', color)}>
      {label}
      <span className="flex-1 h-px bg-[#1f3020]" />
    </div>
  )
}
