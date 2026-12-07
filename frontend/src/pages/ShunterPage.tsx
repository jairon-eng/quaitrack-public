import { useState, useEffect, useRef } from 'react'
import { clsx } from 'clsx'
import { TempBadge, useToast } from '../components/shared'
import { useSignalR } from '../hooks/useSignalR'
import { useTranslation } from 'react-i18next'
import { useOfflineQueue } from '../hooks/useOfflineQueue'
import { LanguageSwitcher } from '../components/LanguageSwitcher'
import type {
  TrailerStatus,
  TemperatureType,
  InventoryRound,
  InventoryRoundItem,
  TrailerLookup,
  PatioEntry,
  SortiDestination,
} from '../types'
import { patioApi, dieselApi, inventoryApi, dockRawApi, dockApi } from '../services/api'
import { getTrailerOwner } from '../utils/trailerUtils'
import { TEMP_LABELS } from '../types'
import { alertApi } from '../services/api'

// ─────────────────────────────────────────────────────────────────────────────
// CONSTANTES
// ─────────────────────────────────────────────────────────────────────────────

const CONTENTS = [
  'RPP Sobeys', 'RPP Metro', 'Provigo', 'Jean Coutu',
  'Familiprix', 'Cascades', 'ED Direct', 'AMAZON', 'UPS', 'LOOMIS', 'ATS'
]

const LANGS = [
  { code: 'fr', label: 'FR' },
  { code: 'es', label: 'ES' },
  { code: 'en', label: 'EN' },
  { code: 'sw', label: 'SW' },
]

// ─────────────────────────────────────────────────────────────────────────────
// OWNER BADGE
// ─────────────────────────────────────────────────────────────────────────────

function OwnerBadge({ trailerNumber }: { trailerNumber: string }) {
  const owner = getTrailerOwner(trailerNumber)
  return (
    <span className={clsx(
      'condensed text-[8px] font-bold px-1.5 py-0.5 rounded uppercase tracking-wider border shrink-0',
      owner === 'Flotte'
        ? 'bg-red-600/20 text-red-400 border-red-600/30'
        : 'bg-slate-600/20 text-slate-400 border-slate-600/30'
    )}>
      {owner}
    </span>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// PATIO TAB
// ─────────────────────────────────────────────────────────────────────────────

function PatioTab({ showToast }: { showToast: (msg: string) => void }) {
  const { t } = useTranslation()
  const [entries, setEntries] = useState<PatioEntry[]>([])
  const [loading, setLoading] = useState(true)
  const [expanded, setExpanded] = useState<Record<string, boolean>>({
    Vide: true, Charge: true, AContinuer: true, Garage: true,
  })

  useEffect(() => {
    patioApi.getCurrent()
      .then(setEntries)
      .catch(() => showToast('⚠️ Erreur chargement patio'))
      .finally(() => setLoading(false))

    const interval = setInterval(() => {
      patioApi.getCurrent().then(setEntries).catch(() => { })
    }, 10_000)
    return () => clearInterval(interval)
  }, [])

  useSignalR({
    onPatioUpdated: (entry: PatioEntry) => {
      setEntries(prev => {
        const exists = prev.find(e => e.id === entry.id)
        return exists
          ? prev.map(e => e.id === entry.id ? entry : e)
          : [entry, ...prev]
      })
    },
  })

  const toggle = (status: string) =>
    setExpanded(prev => ({ ...prev, [status]: !prev[status] }))

  const groups: {
    status: TrailerStatus; labelKey: string; icon: string
    color: string; bg: string; border: string
  }[] = [
      { status: 'Vide', labelKey: 'patio.vide', icon: '🅿️', color: 'text-slate-400', bg: 'bg-slate-700/20', border: 'border-slate-600/30' },
      { status: 'Charge', labelKey: 'patio.charge', icon: '📦', color: 'text-amber-400', bg: 'bg-amber-900/15', border: 'border-amber-700/30' },
      { status: 'AContinuer', labelKey: 'patio.a_continuer', icon: '🔄', color: 'text-purple-400', bg: 'bg-purple-900/15', border: 'border-purple-700/30' },
      { status: 'Garage', labelKey: 'patio.garage', icon: '🔧', color: 'text-red-400', bg: 'bg-red-900/15', border: 'border-red-700/30' },
    ]

  if (loading) return (
    <div className="p-6 text-center text-slate-500 condensed text-xs uppercase tracking-widest">
      {t('loading')}
    </div>
  )

  const total = entries.length

  return (
    <div className="flex flex-col gap-2">
      <div className="flex items-center justify-between px-1">
        <span className="condensed text-[10px] font-bold uppercase tracking-widest text-slate-500">
          {t('patio.title')}
        </span>
        <div className="flex items-center gap-1.5">
          <span className="w-1.5 h-1.5 rounded-full bg-emerald-400 animate-pulse" />
          <span className="condensed text-[9px] text-emerald-400 uppercase tracking-widest">
            {total} remorque{total !== 1 ? 's' : ''}
          </span>
        </div>
      </div>

      {groups.map(({ status, labelKey, icon, color, bg, border }) => {
        const items = entries.filter(e => e.status === status)
        const isOpen = expanded[status]
        return (
          <div key={status} className={clsx('qt-card overflow-hidden border', border)}>
            <button onClick={() => toggle(status)}
              className={clsx('w-full px-3 py-2.5 flex items-center justify-between', bg, 'border-b', border, 'hover:brightness-110 transition-all')}>
              <div className="flex items-center gap-2">
                <span className="text-base">{icon}</span>
                <span className={clsx('condensed text-xs font-bold uppercase tracking-wider', color)}>{t(labelKey)}</span>
              </div>
              <div className="flex items-center gap-2">
                <span className={clsx('condensed text-[10px] font-bold px-2 py-0.5 rounded',
                  items.length > 0 ? clsx(color, bg, 'border', border) : 'text-slate-600 bg-slate-800 border-slate-700')}>
                  {items.length}
                </span>
                <span className={clsx('text-[10px] transition-transform duration-200', color, !isOpen && '-rotate-90')}>▾</span>
              </div>
            </button>
            {isOpen && (
              <div className="p-2 flex flex-col gap-1">
                {items.length === 0 ? (
                  <div className="text-center py-3 text-slate-700 condensed text-[9px] uppercase tracking-widest">
                    {t('patio.no_trailer')}
                  </div>
                ) : items.map(entry => (
                  <div key={entry.id}
                    className="px-3 py-2 bg-[#0f1a14] rounded border border-[#1f3020]/40 flex items-center justify-between gap-2">
                    <div className="flex items-center gap-2 min-w-0">
                      <span className="condensed text-sm font-black text-white shrink-0">{entry.trailerNumber}</span>
                      <OwnerBadge trailerNumber={entry.trailerNumber} />
                      {entry.content && <span className="text-[9px] text-slate-400 truncate">· {entry.content}</span>}
                    </div>
                    <div className="flex items-center gap-1.5 shrink-0">
                      {entry.temperatureType && (
                        <span className="condensed text-[8px] text-sky-400 bg-sky-900/20 border border-sky-700/30 px-1.5 py-0.5 rounded">
                          {TEMP_LABELS[entry.temperatureType]}
                        </span>
                      )}
                      {entry.needsDiesel && (
                        <span className="condensed text-[8px] text-orange-400 bg-orange-900/20 border border-orange-700/30 px-1.5 py-0.5 rounded">⛽</span>
                      )}
                      <span className="condensed text-[8px] text-slate-600">
                        {new Date(entry.createdAt).toLocaleTimeString('fr-CA', { hour: '2-digit', minute: '2-digit' })}
                      </span>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        )
      })}

      {total === 0 && (
        <div className="qt-card p-6 text-center">
          <div className="text-2xl mb-2">🅿️</div>
          <div className="condensed text-xs text-slate-600 uppercase tracking-widest">
            {t('patio.empty')}
          </div>
        </div>
      )}
    </div>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// DIESEL TAB
// ─────────────────────────────────────────────────────────────────────────────

function DieselTab({ showToast }: { showToast: (msg: string) => void }) {
  const { t } = useTranslation()
  const [camion, setCamion] = useState<'Camion 1' | 'Camion 2'>('Camion 1')
  const [km, setKm] = useState('')
  const [litres, setLitres] = useState('')
  const [notes, setNotes] = useState('')
  const [logs, setLogs] = useState<any[]>([])
  const [loading, setLoading] = useState(false)

  useEffect(() => { dieselApi.getAll().then(setLogs).catch(() => { }) }, [])

  const handleSubmit = async () => {
    if (!km || !litres) { showToast(t('diesel.required')); return }
    try {
      setLoading(true)
      const log = await dieselApi.create({ camion, kilometrage: parseInt(km), litres: parseFloat(litres), notes: notes || undefined })
      setLogs(prev => [log, ...prev])
      showToast(t('diesel.success', { truck: camion }))
      setKm(''); setLitres(''); setNotes('')
    } catch { showToast(t('diesel.error')) }
    finally { setLoading(false) }
  }

  return (
    <>
      <div className="qt-card overflow-hidden">
        <div className="px-3 py-2 bg-[#162010] border-b border-[#1f3020] condensed text-[10px] font-bold uppercase tracking-widest text-orange-400">
          {t('diesel.title')}
        </div>
        <div className="p-3 flex flex-col gap-3">
          <div>
            <label className="qt-label">{t('diesel.truck')}</label>
            <div className="grid grid-cols-2 gap-1">
              {(['Camion 1', 'Camion 2'] as const).map(c => (
                <button key={c} className={clsx('qt-btn text-xs py-2', camion === c && 'bg-orange-400/10 border-orange-400/50 text-orange-400')} onClick={() => setCamion(c)}>
                  🚛 {c}
                </button>
              ))}
            </div>
          </div>
          <div>
            <label className="qt-label">{t('diesel.km')}</label>
            <input className="qt-input text-center text-xl tracking-widest" placeholder="125000" type="number" value={km} onChange={e => setKm(e.target.value)} />
          </div>
          <div>
            <label className="qt-label">{t('diesel.litres')}</label>
            <input className="qt-input text-center text-xl tracking-widest" placeholder="85.5" type="number" step="0.1" value={litres} onChange={e => setLitres(e.target.value)} />
          </div>
          <div>
            <label className="qt-label">{t('diesel.notes')}</label>
            <textarea className="qt-input resize-none h-10 text-sm text-slate-300" placeholder={t('diesel.observations')} value={notes} onChange={e => setNotes(e.target.value)} />
          </div>
          <button className="qt-btn-primary w-full py-2" onClick={handleSubmit} disabled={loading}>
            {loading ? t('diesel.saving') : t('diesel.save')}
          </button>
        </div>
      </div>
      <div className="qt-card overflow-hidden">
        <div className="px-3 py-2 bg-[#162010] border-b border-[#1f3020] flex justify-between">
          <span className="condensed text-[10px] font-bold uppercase tracking-widest text-slate-400">{t('diesel.history')}</span>
          <span className="mono text-[10px] bg-orange-400/15 text-orange-400 px-2 rounded">{logs.length}</span>
        </div>
        <div className="p-2 flex flex-col gap-1">
          {logs.length === 0 && <div className="text-center py-4 text-slate-600 condensed text-xs uppercase tracking-widest">{t('diesel.no_records')}</div>}
          {logs.map((log: any) => (
            <div key={log.id} className="px-2 py-2 bg-[#162010] rounded border border-[#1f3020]/50">
              <div className="flex items-center justify-between mb-1">
                <span className="condensed text-sm font-bold text-orange-400">🚛 {log.camion}</span>
                <span className="mono text-[8px] text-slate-500">{new Date(log.createdAt).toLocaleDateString('fr-CA')}</span>
              </div>
              <div className="flex gap-3 text-xs text-slate-300">
                <span>📏 {log.kilometrage.toLocaleString()} km</span>
                <span>⛽ {log.litres} L</span>
              </div>
              <div className="text-[9px] text-slate-500 mt-0.5">{log.shunterName}</div>
              {log.notes && <div className="text-[9px] text-slate-400 mt-1 italic">{log.notes}</div>}
            </div>
          ))}
        </div>
      </div>
    </>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// TOURNÉE TAB
// ─────────────────────────────────────────────────────────────────────────────

type Phase =
  | { tag: 'idle' }
  | { tag: 'searching' }
  | { tag: 'existing'; lookup: TrailerLookup }
  | { tag: 'choosing'; trailerNumber: string }
  | { tag: 'charge'; trailerNumber: string }
  | { tag: 'continuer'; trailerNumber: string }

function TourneeTab({ showToast }: { showToast: (msg: string) => void }) {
  const { t } = useTranslation()
  const [round, setRound] = useState<InventoryRound | null>(null)
  const [loading, setLoading] = useState(true)
  const [remInput, setRemInput] = useState('')
  const [closing, setClosing] = useState(false)
  const [lastClosed, setLastClosed] = useState<InventoryRound | null>(null)
  const [phase, setPhase] = useState<Phase>({ tag: 'idle' })
  const [saving, setSaving] = useState(false)
  const [chargeContent, setChargeContent] = useState('')
  const [chargeTemp, setChargeTemp] = useState<TemperatureType | ''>('')
  const [contContent, setContContent] = useState('')

  useEffect(() => {
    inventoryApi.getActive()
      .then((r: any) => setRound(r))
      .catch(() => setRound(null))
      .finally(() => setLoading(false))
  }, [])

  const handleStart = async () => {
    try {
      const r = await inventoryApi.start()
      setRound(r); setLastClosed(null)
      showToast('✅ ' + t('tournee.in_progress'))
    } catch { showToast('⚠️ Une tournée est déjà en cours') }
  }

  const handleSearch = async () => {
    const num = remInput.trim().toUpperCase()
    if (!num || !round) return
    if (round.items.some(i => i.trailerNumber === num)) {
      showToast(t('tournee.already_confirmed', { num })); setRemInput(''); return
    }
    setPhase({ tag: 'searching' })
    try {
      const lookup = await inventoryApi.lookup(num)
      setRemInput('')
      setPhase(lookup.found ? { tag: 'existing', lookup } : { tag: 'choosing', trailerNumber: num })
    } catch {
      showToast('⚠️ Erreur réseau — réessayez')
      setPhase({ tag: 'idle' })
    }
  }

  const handleConfirmExisting = async () => {
    if (phase.tag !== 'existing' || !round) return
    const { lookup } = phase
    setSaving(true)
    try {
      const item = await inventoryApi.addItem(round.id, {
        trailerNumber: lookup.trailerNumber, status: lookup.status ?? 'Vide',
        content: lookup.content, temperatureType: lookup.temperatureType, needsDiesel: lookup.needsDiesel,
      })
      setRound(prev => prev ? { ...prev, items: [item, ...prev.items] } : prev)
      showToast(`✅ Rem.${lookup.trailerNumber} ${t('tournee.confirm')}`)
      setPhase({ tag: 'idle' })
    } catch (err: any) { showToast(`⚠️ ${err?.response?.data?.message ?? 'Erreur'}`) }
    finally { setSaving(false) }
  }

  const handleAddSimple = async (status: TrailerStatus, trailerNumber: string) => {
    if (!round) return
    setSaving(true)
    try {
      const item = await inventoryApi.addItem(round.id, { trailerNumber, status, needsDiesel: false })
      setRound(prev => prev ? { ...prev, items: [item, ...prev.items] } : prev)
      showToast(`${status === 'Garage' ? '🔧' : '🅿️'} Rem.${trailerNumber} — ${status.toUpperCase()}`)
      setPhase({ tag: 'idle' })
    } catch (err: any) { showToast(`⚠️ ${err?.response?.data?.message ?? 'Erreur'}`) }
    finally { setSaving(false) }
  }

  const handleAddCharge = async () => {
    if (phase.tag !== 'charge' || !round) return
    setSaving(true)
    try {
      const item = await inventoryApi.addItem(round.id, {
        trailerNumber: phase.trailerNumber, status: 'Charge',
        content: chargeContent || undefined,
        temperatureType: (chargeTemp || undefined) as TemperatureType | undefined,
        needsDiesel: false,
      })
      setRound(prev => prev ? { ...prev, items: [item, ...prev.items] } : prev)
      showToast(`📦 Rem.${phase.trailerNumber}${chargeContent ? ` · ${chargeContent}` : ''}`)
      setPhase({ tag: 'idle' }); setChargeContent(''); setChargeTemp('')
    } catch (err: any) { showToast(`⚠️ ${err?.response?.data?.message ?? 'Erreur'}`) }
    finally { setSaving(false) }
  }

  const handleAddContinuer = async () => {
    if (phase.tag !== 'continuer' || !round) return
    setSaving(true)
    try {
      const item = await inventoryApi.addItem(round.id, {
        trailerNumber: phase.trailerNumber, status: 'AContinuer',
        content: contContent || undefined, needsDiesel: false,
      })
      setRound(prev => prev ? { ...prev, items: [item, ...prev.items] } : prev)
      showToast(`🔄 Rem.${phase.trailerNumber}`)
      setPhase({ tag: 'idle' }); setContContent('')
    } catch (err: any) { showToast(`⚠️ ${err?.response?.data?.message ?? 'Erreur'}`) }
    finally { setSaving(false) }
  }

  const handleClose = async () => {
    if (!round || round.items.length === 0) { showToast(t('tournee.min_one')); return }
    if (!confirm(t('tournee.close_confirm', { count: round.items.length }))) return
    setClosing(true)
    try {
      const closed = await inventoryApi.close(round.id)
      setLastClosed(closed); setRound(null); setPhase({ tag: 'idle' })
      showToast(t('tournee.closed', { count: closed.items.length, archived: closed.archivedCount }))
    } catch { showToast('⚠️ Erreur lors de la fermeture') }
    finally { setClosing(false) }
  }

  const cancelPhase = () => { setPhase({ tag: 'idle' }); setChargeContent(''); setChargeTemp(''); setContContent('') }

  if (loading) return <div className="p-6 text-center text-slate-500 condensed text-xs uppercase tracking-widest">{t('loading')}</div>

  if (!round) return (
    <div className="flex flex-col gap-3">
      {lastClosed && (
        <div className="p-3 bg-emerald-900/20 border border-emerald-700/30 rounded-lg">
          <div className="condensed text-xs font-bold text-emerald-400 uppercase tracking-wider mb-1">✅ {t('tournee.last_tournee')} — {lastClosed.turno}</div>
          <div className="text-[10px] text-slate-400">{lastClosed.items.length} {t('tournee.confirmed_count', { count: lastClosed.items.length })} · {lastClosed.archivedCount} {t('tournee.archived')}</div>
          <div className="text-[9px] text-slate-600 mt-1">{new Date(lastClosed.closedAt!).toLocaleTimeString('fr-CA')}</div>
        </div>
      )}
      <div className="qt-card p-5 text-center flex flex-col gap-3">
        <div className="text-3xl">📋</div>
        <div className="condensed text-sm font-bold text-white uppercase tracking-wider">{t('tournee.title')}</div>
        <div className="text-[10px] text-slate-400 leading-relaxed">{t('tournee.desc')}</div>
        <button onClick={handleStart}
          className="w-full py-3 bg-cyan-600 hover:bg-cyan-500 active:bg-cyan-700 condensed text-sm font-bold uppercase tracking-wider text-white rounded-lg transition-colors">
          {t('tournee.start')}
        </button>
      </div>
    </div>
  )

  return (
    <div className="flex flex-col gap-3">
      <div className="p-3 bg-cyan-900/20 border border-cyan-700/30 rounded-lg flex items-center justify-between">
        <div>
          <div className="flex items-center gap-2">
            <span className="w-2 h-2 rounded-full bg-cyan-400 animate-pulse" />
            <span className="condensed text-xs font-bold text-cyan-400 uppercase tracking-wider">{t('tournee.in_progress')} — {round.turno}</span>
          </div>
          <div className="text-[9px] text-slate-500 mt-1 ml-4">{t('tournee.confirmed_count', { count: round.items.length })}</div>
        </div>
        <button onClick={handleClose} disabled={closing || round.items.length === 0}
          className="px-3 py-2 bg-emerald-600 hover:bg-emerald-500 disabled:opacity-40 disabled:cursor-not-allowed condensed text-[10px] font-bold uppercase tracking-wider text-white rounded-lg transition-colors">
          {closing ? t('tournee.closing') : t('tournee.close')}
        </button>
      </div>

      {(phase.tag === 'idle' || phase.tag === 'searching') && (
        <div className="qt-card p-3">
          <label className="qt-label mb-2 block">{t('tournee.trailer_number')}</label>
          <div className="flex gap-2">
            <input value={remInput} onChange={e => setRemInput(e.target.value.toUpperCase())}
              onKeyDown={e => e.key === 'Enter' && handleSearch()} placeholder={t('tournee.placeholder')}
              className="flex-1 bg-[#0f1a14] border border-[#1f3020] rounded-lg px-3 py-2 text-white text-sm font-mono placeholder-slate-600 tracking-widest focus:outline-none focus:border-[#1a7a4a]transition-colors"
              autoFocus />
            <button onClick={handleSearch} disabled={phase.tag === 'searching' || !remInput.trim()}
              className="px-4 py-2 bg-cyan-600 hover:bg-cyan-500 disabled:opacity-40 condensed text-xs font-bold uppercase tracking-wider text-white rounded-lg transition-colors min-w-[64px]">
              {phase.tag === 'searching' ? t('tournee.searching') : t('tournee.search')}
            </button>
          </div>
          <div className="text-[9px] text-slate-600 mt-1.5 ml-1">{t('tournee.auto_fill')}</div>
        </div>
      )}

      {phase.tag === 'existing' && (
        <div className="qt-card p-4 border border-cyan-600/40 bg-cyan-900/10">
          <div className="condensed text-[9px] text-cyan-400 uppercase tracking-widest mb-3">
            {t('tournee.found_trailer')} — {phase.lookup.source === 'patio' ? 'patio actuel' : 'historique'}
          </div>
          <div className="bg-[#0f1a14] rounded-lg p-3 mb-3 flex items-center gap-3">
            <span className="condensed text-2xl font-black text-white">{phase.lookup.trailerNumber}</span>
            <OwnerBadge trailerNumber={phase.lookup.trailerNumber} />
            <div className="flex-1">
              <div className="text-sm font-semibold text-slate-200">{phase.lookup.content ?? '— sans contenu —'}</div>
              <div className="mt-0.5"><StatusBadge status={phase.lookup.status ?? 'Vide'} /></div>
            </div>
          </div>
          <div className="grid grid-cols-3 gap-2">
            <button onClick={handleConfirmExisting} disabled={saving}
              className="py-2.5 bg-emerald-600 hover:bg-emerald-500 disabled:opacity-40 condensed text-xs font-bold uppercase tracking-wider text-white rounded-lg transition-colors">
              {saving ? '...' : t('tournee.confirm')}
            </button>
            <button onClick={() => setPhase({ tag: 'choosing', trailerNumber: phase.lookup.trailerNumber })}
              className="py-2.5 bg-amber-700 hover:bg-amber-600 border border-amber-600/40 condensed text-xs font-bold uppercase tracking-wider text-amber-200 rounded-lg transition-colors">
              Modifier
            </button>
            <button onClick={cancelPhase}
              className="py-2.5 bg-[#162010] hover:bg-[#162010] border border-[#1f3020] condensed text-xs font-bold uppercase tracking-wider text-slate-400 rounded-lg transition-colors">
              {t('tournee.cancel')}
            </button>
          </div>
        </div>
      )}

      {phase.tag === 'choosing' && (
        <div className="qt-card p-4 border border-amber-600/30 bg-amber-900/10">
          <div className="condensed text-[9px] text-amber-400 uppercase tracking-widest mb-1">{t('tournee.new_trailer')}</div>
          <div className="flex items-center gap-2 mb-3">
            <span className="condensed text-xl font-black text-white">{phase.trailerNumber}</span>
            <OwnerBadge trailerNumber={phase.trailerNumber} />
          </div>
          <div className="condensed text-[9px] text-slate-500 uppercase tracking-widest mb-2">{t('tournee.what_state')}</div>
          <div className="grid grid-cols-2 gap-2">
            <button onClick={() => handleAddSimple('Vide', phase.trailerNumber)} disabled={saving}
              className="py-3 bg-[#162010] hover:bg-slate-700 border border-[#1f3020] condensed text-[10px] font-bold uppercase text-slate-300 rounded-lg transition-colors flex flex-col items-center gap-1">
              <span className="text-lg">🅿️</span>{t('patio.vide').toUpperCase()}
            </button>
            <button onClick={() => { setChargeContent(''); setChargeTemp(''); setPhase({ tag: 'charge', trailerNumber: phase.trailerNumber }) }} disabled={saving}
              className="py-3 bg-amber-900/20 hover:bg-amber-900/40 border border-amber-600/40 condensed text-[10px] font-bold uppercase text-amber-400 rounded-lg transition-colors flex flex-col items-center gap-1">
              <span className="text-lg">📦</span>{t('patio.charge').toUpperCase()}
            </button>
            <button onClick={() => { setContContent(''); setPhase({ tag: 'continuer', trailerNumber: phase.trailerNumber }) }} disabled={saving}
              className="py-3 bg-purple-900/20 hover:bg-purple-900/40 border border-purple-600/40 condensed text-[10px] font-bold uppercase text-purple-400 rounded-lg transition-colors flex flex-col items-center gap-1">
              <span className="text-lg">🔄</span>{t('patio.a_continuer').toUpperCase()}
            </button>
            <button onClick={() => handleAddSimple('Garage', phase.trailerNumber)} disabled={saving}
              className="py-3 bg-red-900/20 hover:bg-red-900/40 border border-red-600/40 condensed text-[10px] font-bold uppercase text-red-400 rounded-lg transition-colors flex flex-col items-center gap-1">
              <span className="text-lg">🔧</span>{t('patio.garage').toUpperCase()}
            </button>
          </div>
          <button onClick={cancelPhase} className="w-full mt-2 py-1.5 text-[9px] text-slate-600 hover:text-slate-400 condensed uppercase tracking-wider transition-colors">
            {t('tournee.cancel')}
          </button>
        </div>
      )}

      {phase.tag === 'charge' && (
        <div className="qt-card p-4 border border-amber-600/40 bg-amber-900/10">
          <div className="condensed text-[9px] text-amber-400 uppercase tracking-widest mb-1">📦 {t('patio.charge')} — {phase.trailerNumber}</div>
          <div className="mb-3">
            <label className="qt-label mb-1.5 block">{t('tournee.content')}</label>
            <div className="grid grid-cols-2 gap-1">
              {CONTENTS.map(c => (
                <button key={c} onClick={() => setChargeContent(c)}
                  className={clsx('qt-btn text-[9px] py-1.5', chargeContent === c && 'bg-amber-400/15 border-amber-400/50 text-amber-400')}>{c}</button>
              ))}
            </div>
            {/* Campo libre si no está en la lista */}
            <input
              className="qt-input text-xs mt-1"
              placeholder="Autre contenu..."
              value={CONTENTS.includes(chargeContent) ? '' : chargeContent}
              onChange={e => setChargeContent(e.target.value)}
            />
          </div>
          <div className="mb-3">
            <label className="qt-label mb-1.5 block">{t('tournee.temp')}</label>
            <div className="grid grid-cols-2 gap-1">
              {(['MultiANorm', 'MultiAInv', 'MultiBNorm', 'MultiBInv', 'F75', 'Familiprix', 'Colis'] as TemperatureType[]).map(temp => (
                <button key={temp} onClick={() => setChargeTemp(chargeTemp === temp ? '' : temp)}
                  className={clsx('qt-btn text-[9px] py-1.5', chargeTemp === temp && 'bg-sky-400/15 border-sky-400/50 text-sky-400')}>
                  {TEMP_LABELS[temp]}
                </button>
              ))}
            </div>
          </div>
          <div className="grid grid-cols-2 gap-2">
            <button onClick={handleAddCharge} disabled={saving}
              className="py-2.5 bg-amber-600 hover:bg-amber-500 disabled:opacity-40 condensed text-xs font-bold uppercase tracking-wider text-white rounded-lg transition-colors">
              {saving ? '...' : t('tournee.confirm')}
            </button>
            <button onClick={() => setPhase({ tag: 'choosing', trailerNumber: phase.trailerNumber })}
              className="py-2.5 bg-[#162010] hover:bg-[#162010] border border-[#1f3020] condensed text-xs font-bold uppercase tracking-wider text-slate-400 rounded-lg transition-colors">
              {t('tournee.back')}
            </button>
          </div>
        </div>
      )}

      {phase.tag === 'continuer' && (
        <div className="qt-card p-4 border border-purple-600/40 bg-purple-900/10">
          <div className="condensed text-[9px] text-purple-400 uppercase tracking-widest mb-1">🔄 {t('patio.a_continuer')} — {phase.trailerNumber}</div>
          <div className="mb-3">
            <label className="qt-label mb-1.5 block">{t('tournee.content')} ({t('tournee.temp').toLowerCase()})</label>
            <div className="grid grid-cols-2 gap-1">
              {CONTENTS.map(c => (
                <button key={c} onClick={() => setContContent(c)}
                  className={clsx('qt-btn text-[9px] py-1.5', contContent === c && 'bg-purple-400/15 border-purple-400/50 text-purple-400')}>{c}</button>
              ))}
            </div>
            {/* Campo libre si no está en la lista */}
            <input
              className="qt-input text-xs mt-1"
              placeholder="Autre contenu..."
              value={CONTENTS.includes(contContent) ? '' : contContent}
              onChange={e => setContContent(e.target.value)}
            />
          </div>
          <div className="grid grid-cols-2 gap-2">
            <button onClick={handleAddContinuer} disabled={saving}
              className="py-2.5 bg-purple-600 hover:bg-purple-500 disabled:opacity-40 condensed text-xs font-bold uppercase tracking-wider text-white rounded-lg transition-colors">
              {saving ? '...' : t('tournee.confirm')}
            </button>
            <button onClick={() => setPhase({ tag: 'choosing', trailerNumber: phase.trailerNumber })}
              className="py-2.5 bg-[#162010] hover:bg-[#162010] border border-[#1f3020] condensed text-xs font-bold uppercase tracking-wider text-slate-400 rounded-lg transition-colors">
              {t('tournee.back')}
            </button>
          </div>
        </div>
      )}

      <div className="qt-card overflow-hidden">
        <div className="px-3 py-2 bg-[#162010] border-b border-[#1f3020] flex items-center justify-between">
          <span className="condensed text-[10px] font-bold uppercase tracking-widest text-slate-400">{t('tournee.confirmed_this')}</span>
          <span className="mono text-[10px] bg-cyan-400/15 text-cyan-400 px-2 py-0.5 rounded">{round.items.length}</span>
        </div>
        <div className="p-2 flex flex-col gap-1 max-h-72 overflow-y-auto">
          {round.items.length === 0 && (
            <div className="text-center py-6 text-slate-600 condensed text-xs uppercase tracking-widest">{t('tournee.start_tournee')}</div>
          )}
          {round.items.map((item: InventoryRoundItem) => (
            <div key={item.id} className={clsx(
              'px-3 py-2 rounded border flex items-center justify-between gap-2',
              item.status === 'Garage' ? 'bg-red-900/15 border-red-700/30' :
                item.status === 'Charge' ? 'bg-amber-900/15 border-amber-700/30' :
                  item.status === 'AContinuer' ? 'bg-purple-900/15 border-purple-700/30' :
                    item.wasExisting ? 'bg-[#162010] border-[#1f3020]/50' :
                      'bg-emerald-900/15 border-emerald-700/30'
            )}>
              <div className="flex items-center gap-2 min-w-0">
                <span className="text-sm shrink-0">
                  {item.status === 'Garage' ? '🔧' : item.status === 'Charge' ? '📦' : item.status === 'AContinuer' ? '🔄' : item.wasExisting ? '✅' : '➕'}
                </span>
                <div className="min-w-0 flex items-center gap-1.5">
                  <span className="condensed text-sm font-bold text-white shrink-0">{item.trailerNumber}</span>
                  <OwnerBadge trailerNumber={item.trailerNumber} />
                  {item.content && <span className="text-[9px] text-slate-400 truncate">{item.content}</span>}
                </div>
              </div>
              <StatusBadge status={item.status} />
            </div>
          ))}
        </div>
      </div>
    </div>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// SHARED SUB-COMPONENTS
// ─────────────────────────────────────────────────────────────────────────────

function StatusBadge({ status }: { status: string }) {
  const { t } = useTranslation()
  return (
    <span className={clsx(
      'condensed text-[8px] font-bold uppercase px-1.5 py-0.5 rounded shrink-0',
      status === 'Charge' ? 'bg-amber-400/15 text-amber-400' :
        status === 'AContinuer' ? 'bg-purple-400/15 text-purple-400' :
          status === 'Garage' ? 'bg-red-400/15 text-red-400' :
            'bg-slate-700 text-slate-400'
    )}>
      {t(`status.${status}`, { defaultValue: status })}
    </span>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
// TYPE TAB
// ─────────────────────────────────────────────────────────────────────────────

type Tab = 'portes' | 'patio' | 'tournee' | 'diesel'

function getCurrentShift(): 'jour' | 'soir' | 'nuit' {
  const hour = new Date().getHours()
  if (hour >= 8 && hour < 16) return 'jour'
  if (hour >= 16 && hour < 24) return 'soir'
  return 'nuit'
}

// ─────────────────────────────────────────────────────────────────────────────
// SHUNTER PAGE
// ─────────────────────────────────────────────────────────────────────────────

interface ShunterPageProps {
  onLogout: () => void
  user: { fullName: string; role: string }
}

export default function ShunterPage({ onLogout, user }: ShunterPageProps) {
  const { t, i18n } = useTranslation()
  const [activeTab, setActiveTab] = useState<Tab>('portes')
  const [showSorti, setShowSorti] = useState<string | null>(null)
  const [showTransfer, setShowTransfer] = useState<string | null>(null)
  const [transferDest, setTransferDest] = useState<number | null>(null)
  const [transferring, setTransferring] = useState(false)
  const { show: showToast, ToastEl } = useToast()
  const knownSortiIds = useRef<Set<number>>(new Set())
  const knownEnRouteIds = useRef<Set<number>>(new Set())
  const audioCtxRef = useRef<AudioContext | null>(null)

  const [isOnline, setIsOnline] = useState(navigator.onLine)
  useOfflineQueue()

  useEffect(() => {
    const up = () => setIsOnline(true)
    const down = () => setIsOnline(false)
    window.addEventListener('online', up)
    window.addEventListener('offline', down)
    return () => {
      window.removeEventListener('online', up)
      window.removeEventListener('offline', down)
    }
  }, [])

  const [tareas, setTareas] = useState<
    { dockNumber: number; trailerNumber: string; content?: string; temperatureType?: string }[]
  >([])
  const [sortiTasks, setSortiTasks] = useState<
    { id: number; dockNumber: number; trailerNumber: string; destination: string; content?: string }[]
  >([])
  const [portesOccupees, setPortesOccupees] = useState<any[]>([])
  const [tankModal, setTankModal] = useState<{ taskId: number; trailerNumber: string } | null>(null)

  // ── Estado alerta diesel entrante ──────────────────────────────────────────
  // id=0 mientras el backend no incluya el id en el payload de AlertSent.
  // En cuanto lo agregues al backend, llegará con id real y la confirmación
  // hará el PATCH /api/alert/:id/confirm correctamente.
  const [incomingAlert, setIncomingAlert] = useState<{
    id: number
    trailerNumber: string
    message: string
  } | null>(null)
  const [confirmingAlert, setConfirmingAlert] = useState(false)

  // ── Bocina ─────────────────────────────────────────────────────────────────
  const playHorn = () => {
    try {
      if (!audioCtxRef.current || audioCtxRef.current.state === 'closed') {
        audioCtxRef.current = new AudioContext()
      }
      const ctx = audioCtxRef.current

      const ding = (freq: number, start: number, vol = 0.4) => {
        const osc = ctx.createOscillator()
        const gain = ctx.createGain()
        osc.connect(gain)
        gain.connect(ctx.destination)
        osc.type = 'sine'
        osc.frequency.setValueAtTime(freq, ctx.currentTime + start)
        gain.gain.setValueAtTime(0, ctx.currentTime + start)
        gain.gain.linearRampToValueAtTime(vol, ctx.currentTime + start + 0.01)
        gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + start + 1.2)
        osc.start(ctx.currentTime + start)
        osc.stop(ctx.currentTime + start + 1.2)
      }

      // Tres notas ascendentes tipo campanita
      ding(1046, 0)     // Do
      ding(1318, 0.15)  // Mi
      ding(1568, 0.30)  // Sol
    } catch (e) { console.warn('Ding error:', e) }
  }

  useEffect(() => {
    const unlock = () => {
      if (!audioCtxRef.current) audioCtxRef.current = new AudioContext()
      if (audioCtxRef.current.state === 'suspended') audioCtxRef.current.resume()
      window.removeEventListener('touchstart', unlock)
      window.removeEventListener('click', unlock)
    }
    window.addEventListener('touchstart', unlock)
    window.addEventListener('click', unlock)
    return () => {
      window.removeEventListener('touchstart', unlock)
      window.removeEventListener('click', unlock)
    }
  }, [])

  // ── SignalR — alertas diesel entrantes ─────────────────────────────────────
  // onAlertSent: coordinador envió alerta desde PatioPage
  // El payload tiene: trailerNumber, dockNumber?, message
  // Si el backend también manda `id`, llegará en alert.id y la confirmación
  // funcionará directamente. Si no, id queda en 0 y el PATCH se omite
  // (el shunter igual puede descartar el banner tocando OK).
  useSignalR({
    onAlertSent: (alert) => {
      setIncomingAlert({
        id: (alert as any).id ?? 0,
        trailerNumber: alert.trailerNumber,
        message: alert.message,
      })
      playHorn()
    },
  })

  // ── Polling ────────────────────────────────────────────────────────────────
  useEffect(() => {
    const load = () =>
      dockRawApi.getAll()
        .then((docks: any[]) => {
          const enRoute = docks
            .filter(d => d.status === 'EnRoute')
            .map(d => ({
              dockNumber: d.dockNumber as number,
              trailerNumber: (d.trailerNumber ?? '') as string,
              content: d.content as string | undefined,
              temperatureType: d.temperatureType as string | undefined,
            }))
          setTareas(enRoute)
          const newEnRoute = enRoute.filter(d => !knownEnRouteIds.current.has(d.dockNumber))
          if (newEnRoute.length > 0 && knownEnRouteIds.current.size > 0) playHorn()
          enRoute.forEach(d => knownEnRouteIds.current.add(d.dockNumber))
        })
        .catch(console.error)
    load()
    const interval = setInterval(load, 5000)
    return () => clearInterval(interval)
  }, [])

  useEffect(() => {
    const load = () =>
      dockRawApi.getSortiPending()
        .then((tasks: any[]) => {
          const mapped = tasks.map(t => ({
            id: t.id as number,
            dockNumber: t.dockNumber as number,
            trailerNumber: (t.trailerNumber ?? '') as string,
            destination: (t.destination ?? '') as string,
            content: t.content as string | undefined,
          }))
          setSortiTasks(mapped)
          const newIds = mapped.filter(t => !knownSortiIds.current.has(t.id))
          if (newIds.length > 0 && knownSortiIds.current.size > 0) playHorn()
          mapped.forEach(t => knownSortiIds.current.add(t.id))
        })
        .catch(console.error)
    load()
    const interval = setInterval(load, 5000)
    return () => clearInterval(interval)
  }, [])

  useEffect(() => {
    const load = () =>
      dockRawApi.getAll()
        .then((docks: any[]) => setPortesOccupees(
          docks.filter(d => ['Ocupado', 'EnDechargement', 'AContinuer'].includes(d.status))
        ))
        .catch(console.error)
    load()
    const interval = setInterval(load, 5000)
    return () => clearInterval(interval)
  }, [])

  // ── Transferir remolque ────────────────────────────────────────────────────
  const handleTransfer = async (dock: any) => {
    if (!transferDest) { showToast('⚠️ Sélectionnez une porte destination'); return }
    if (transferDest === dock.dockNumber) { showToast('⚠️ Même porte — choisissez une autre'); return }
    setTransferring(true)
    try {
      await dockApi.transferer(dock.dockNumber, transferDest, dock.trailerNumber)
      showToast(`✅ Rem.${dock.trailerNumber} — P.${dock.dockNumber} → P.${transferDest}`)
      setShowTransfer(null)
      setTransferDest(null)
      dockRawApi.getAll().then((docks: any[]) =>
        setPortesOccupees(docks.filter(d => ['Ocupado', 'EnDechargement', 'AContinuer'].includes(d.status)))
      )
    } catch (err: any) {
      showToast(err?.response?.data?.message ?? t('portes.error'))
    }
    finally { setTransferring(false) }
  }

  // ── Confirmar alerta diesel ────────────────────────────────────────────────
  const handleConfirmAlert = async () => {
    if (!incomingAlert) return
    setConfirmingAlert(true)
    try {
      // Solo llamamos confirm si tenemos un id real (> 0)
      // Si el backend aún no manda el id en AlertSent, el banner
      // igual se cierra visualmente — el coordinador lo verá
      // confirmado por SignalR cuando se implemente en el backend.
      if (incomingAlert.id > 0) {
        await alertApi.confirm(incomingAlert.id)
      }
      setIncomingAlert(null)
      showToast('✅ Diesel confirmé')
    } catch {
      showToast('⚠️ Erreur confirmation — réessayez')
    } finally {
      setConfirmingAlert(false)
    }
  }

  const tabs: { key: Tab; label: string }[] = [
    { key: 'portes', label: t('tabs.portes') },
    { key: 'patio', label: t('tabs.patio') },
    { key: 'tournee', label: t('tabs.tournee') },
    { key: 'diesel', label: t('tabs.diesel') },
  ]

  // ── Render ─────────────────────────────────────────────────────────────────
  return (
    <div className="flex flex-col bg-[#0f1a14]" style={{ height: '100vh' }}>

      {/* ── Banner alerta diesel — cubre toda la pantalla, z-50 ────────────── */}
      {/* Aparece cuando el coordinador envía ⛽ desde PatioPage               */}
      {incomingAlert && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/60 backdrop-blur-sm">
          <div className="w-full max-w-sm bg-[#162010] border-2 border-orange-500/60 rounded-2xl shadow-2xl overflow-hidden">
            {/* Banda superior */}
            <div className="bg-orange-500/20 border-b border-orange-500/30 px-4 py-3 flex items-center gap-3">
              <span className="text-2xl animate-bounce">⛽</span>
              <span className="condensed text-sm font-black uppercase tracking-widest text-orange-400">
                Alerte diesel
              </span>
            </div>
            {/* Cuerpo */}
            <div className="px-5 py-5 flex flex-col gap-3">
              <div className="text-center">
                <div className="condensed text-4xl font-black text-white mb-1">
                  Rem. {incomingAlert.trailerNumber}
                </div>
                <div className="text-sm text-slate-300">{incomingAlert.message}</div>
              </div>
              {/* Botón OK — grande, fácil de tocar en tablet */}
              <button
                onClick={handleConfirmAlert}
                disabled={confirmingAlert}
                className="w-full mt-2 py-4 bg-orange-500 hover:bg-orange-400 active:bg-orange-600 disabled:opacity-50 rounded-xl condensed text-lg font-black uppercase tracking-widest text-white transition-colors shadow-lg"
              >
                {confirmingAlert ? '...' : '✅ OK — COMPRIS'}
              </button>
            </div>
          </div>
        </div>
      )}

      {/* Header QuaiTrack */}
<div className="bg-[#1a7a4a] px-4 py-3 flex items-center justify-between shrink-0">
        <div className="flex items-center gap-3">
          <div className="flex items-center gap-2">
            <svg width="20" height="20" viewBox="0 0 40 40" fill="none">
              <rect x="4" y="27" width="32" height="6" rx="2" fill="#ffffff" />
              <path d="M20 7 L29 21 H23 V27 H17 V21 H11 Z" fill="#a3e635" />
            </svg>
            <span style={{ fontFamily: "'DM Sans', sans-serif", fontWeight: 800, fontSize: '16px', color: '#ffffff', letterSpacing: '-0.3px' }}>
              Quai<span style={{ color: '#a3e635' }}>Track</span>
            </span>
          </div>
          <div className="w-px h-4 bg-white/30" />
          <div>
            <div className="text-[10px] text-white/90 font-semibold uppercase tracking-wider">{t('header.shunter')}</div>
            <div className="text-[8px] text-white/50 uppercase tracking-widest">{t(`header.${getCurrentShift()}`)}</div>
          </div>
        </div>
        <div className="flex items-center gap-2">
        <LanguageSwitcher variant="light" />
          <div className="flex items-center gap-2">
            <div className="w-8 h-8 rounded-full bg-white/20 flex items-center justify-center condensed text-sm font-bold text-white shrink-0">
              {user.fullName.split(' ').map(n => n[0]).join('').toUpperCase()}
            </div>
            <div>
              <div className="text-sm font-semibold text-white">{user.fullName}</div>
              <div className="text-[8px] text-white/50 uppercase tracking-wider">{user.role}</div>
            </div>
          </div>
          <button onClick={onLogout}
            className="condensed text-[9px] font-bold uppercase tracking-wider text-white/60 border border-white/30 px-2 py-1 rounded hover:text-white hover:border-white/60 transition-colors">
            {t('header.quit')}
          </button>
        </div>
      </div>

      {/* Banner offline */}
      {
        !isOnline && (
          <div className="bg-amber-500/90 backdrop-blur-sm px-4 py-2 flex items-center justify-center gap-2 shrink-0">
            <span className="text-sm">📡</span>
            <span className="condensed text-xs font-bold uppercase tracking-wider text-black">
              Mode hors-ligne — actions en attente de sync
            </span>
          </div>
        )
      }

      {/* Tabs */}
      <div className="flex bg-[#162010] border-b border-[#1f3020] shrink-0">
        {tabs.map(tab => (
          <button key={tab.key} onClick={() => setActiveTab(tab.key)}
            className={clsx(
              'flex-1 py-3 condensed text-[10px] font-bold uppercase tracking-wider border-b-2 transition-colors whitespace-nowrap',
              activeTab === tab.key ? 'text-cyan-400 border-cyan-400' : 'text-slate-500 border-transparent hover:text-white'
            )}>
            {tab.label}
          </button>
        ))}
      </div>

      {/* Contenido */}
      <div className="flex-1 overflow-y-auto">
        <div className="w-full max-w-2xl mx-auto p-3 flex flex-col gap-3">

          {activeTab === 'portes' && (
            <>
              {/* Tareas EnRoute */}
              {tareas.length > 0 && (
                <div className="bg-cyan-500/5 border border-cyan-500/25 rounded-lg overflow-hidden">
                  <div className="px-3 py-2 bg-cyan-500/10 border-b border-cyan-500/20 flex items-center gap-2">
                    <span className="w-2 h-2 rounded-full bg-cyan-400 animate-pulse" />
                    <span className="condensed text-[10px] font-bold uppercase tracking-widest text-cyan-400">{t('portes.pending_tasks')} · {tareas.length}</span>
                  </div>
                  <div className="p-2 flex flex-col gap-1">
                    {tareas.map(tarea => (
                      <div key={tarea.dockNumber} className="flex items-center gap-3 px-3 py-3 bg-[#162010] rounded border border-cyan-500/20">
                        <span className="text-2xl shrink-0">🚛</span>
                        <div className="flex-1 min-w-0">
                          <div className="flex items-center gap-2 flex-wrap">
                            <span className="condensed text-base font-bold text-white">Rem. {tarea.trailerNumber}</span>
                            <OwnerBadge trailerNumber={tarea.trailerNumber} />
                            <span className="condensed text-sm text-cyan-400">→ P.{tarea.dockNumber}</span>
                          </div>
                          <div className="text-[10px] text-slate-400 mt-0.5">
                            {tarea.content ?? '—'}
                          </div>
                        </div>
                        <button className="qt-btn-primary text-xs py-2 px-3 shrink-0"
                          onClick={async () => {
                            try {
                              await dockRawApi.confirmFait(tarea.dockNumber)
                              showToast(t('portes.confirmed', { num: tarea.trailerNumber, dock: tarea.dockNumber }))
                              setTareas(prev => prev.filter(x => x.dockNumber !== tarea.dockNumber))
                            } catch { showToast(t('portes.error')) }
                          }}>{t('portes.done')}
                        </button>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {/* Tareas Sorti */}
              {sortiTasks.length > 0 && (
                <div className="bg-amber-500/5 border border-amber-500/25 rounded-lg overflow-hidden">
                  <div className="px-3 py-2 bg-amber-500/10 border-b border-amber-500/20 flex items-center gap-2">
                    <span className="w-2 h-2 rounded-full bg-amber-400 animate-pulse" />
                    <span className="condensed text-[10px] font-bold uppercase tracking-widest text-amber-400">{t('portes.move_to_patio')} · {sortiTasks.length}</span>
                  </div>
                  <div className="p-2 flex flex-col gap-1">
                    {sortiTasks.map(st => (
                      <div key={st.id} className="flex items-center gap-3 px-3 py-3 bg-[#162010] rounded border border-amber-500/20">
                        <span className="text-2xl shrink-0">{st.destination === 'vide' ? '🅿️' : st.destination === 'charge' ? '📦' : st.destination === 'continuer' ? '🔄' : '🔧'}</span>
                        <div className="flex-1 min-w-0">
                          <div className="flex items-center gap-2 flex-wrap">
                            <span className="condensed text-base font-bold text-white">Rem. {st.trailerNumber}</span>
                            <OwnerBadge trailerNumber={st.trailerNumber} />
                            <span className="condensed text-xs text-slate-400">· P.{st.dockNumber}</span>
                          </div>
                          <div className="text-[10px] text-slate-400 mt-0.5">
                            → {st.destination === 'vide' ? t('portes.patio_vide') : st.destination === 'charge' ? t('portes.patio_charge') : st.destination === 'continuer' ? t('portes.a_continuer') : t('portes.garage')}
                            {st.content && ` · ${st.content}`}
                          </div>
                        </div>
                        <button className="qt-btn text-xs py-2 px-3 text-amber-400 border-amber-400/40 bg-amber-400/5 shrink-0"
                          onClick={() => {
                            if (getTrailerOwner(st.trailerNumber) === 'Flotte') {
                              setTankModal({ taskId: st.id, trailerNumber: st.trailerNumber })
                            } else {
                              dockRawApi.completeSortiTask(st.id)
                                .then(() => {
                                  showToast(t('portes.moved', { num: st.trailerNumber }))
                                  setSortiTasks(prev => prev.filter(x => x.id !== st.id))
                                })
                                .catch(() => showToast(t('portes.error')))
                            }
                          }}>{t('portes.done')}
                        </button>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {/* Portes ocupadas */}
              {portesOccupees.length === 0 ? (
                <div className="text-center py-10 text-slate-600 condensed text-sm uppercase tracking-widest">{t('portes.no_doors')}</div>
              ) : portesOccupees.map(d => (
                <div key={d.dockNumber} className="qt-card overflow-hidden">
                  <div className="px-4 py-3 bg-[#162010] border-b border-[#1f3020] flex items-center gap-3">
                    <span className="condensed text-4xl font-black text-white">P.{d.dockNumber}</span>
                    <div className="flex-1 min-w-0">
                      <div className="flex items-center gap-2 flex-wrap">
                        <span className="condensed text-xl font-bold text-slate-200">
                          {d.trailerNumber ? `Rem. ${d.trailerNumber}` : '—'}
                        </span>
                        {d.trailerNumber && <OwnerBadge trailerNumber={d.trailerNumber} />}
                      </div>
                      <div className="text-sm text-slate-500 mt-0.5">{d.content ?? '—'}</div>
                    </div>
                    {d.temperatureType && <TempBadge type={d.temperatureType} custom={d.customTemperature} size="sm" showLock />}
                  </div>
                  <div className="p-4 flex flex-col gap-3">
                    <span className={clsx('condensed text-xs font-bold uppercase tracking-wider px-3 py-1 rounded-full self-start',
                      d.status === 'EnDechargement' ? 'bg-amber-500/15 text-amber-400' :
                        d.status === 'AContinuer' ? 'bg-purple-500/15 text-purple-400' :
                          'bg-red-500/15 text-red-400')}>
                      {d.status === 'EnDechargement' ? t('portes.en_dechargement') : d.status === 'AContinuer' ? t('portes.a_continuer_status') : t('portes.occupe')}
                    </span>

                    <div className="grid grid-cols-3 gap-2">
                      {/* Sortir */}
                      <button className="qt-btn-success col-span-2 py-3 text-sm"
                        onClick={() => {
                          setShowSorti(showSorti === String(d.dockNumber) ? null : String(d.dockNumber))
                          setShowTransfer(null)
                          setTransferDest(null)
                        }}>
                        {t('portes.sorti')}
                      </button>

                      {/* Transferir */}
                      <button className={clsx(
                        'py-3 text-sm condensed font-bold uppercase tracking-wider rounded-lg border transition-colors',
                        showTransfer === String(d.dockNumber)
                          ? 'bg-indigo-500/20 border-indigo-400/50 text-indigo-300'
                          : 'qt-btn text-indigo-400 border-indigo-400/30 bg-indigo-400/5'
                      )}
                        onClick={() => {
                          setShowTransfer(showTransfer === String(d.dockNumber) ? null : String(d.dockNumber))
                          setShowSorti(null)
                          setTransferDest(null)
                        }}>
                        {t('portes.transferer')}
                      </button>
                    </div>

                    {/* Panel Sortir */}
                    {showSorti === String(d.dockNumber) && (
                      <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-4">
                        <div className="condensed text-[10px] text-slate-500 uppercase tracking-widest text-center mb-4">{t('portes.where_trailer')}</div>
                        <div className="grid grid-cols-2 gap-3">
                          {[
                            { dest: 'vide', icon: '🅿️', labelKey: 'portes.patio_vide', subKey: 'portes.decharge', extra: '' },
                            { dest: 'charge', icon: '📦', labelKey: 'portes.patio_charge', subKey: 'portes.pret_partir', extra: '' },
                            { dest: 'continuer', icon: '🔄', labelKey: 'portes.a_continuer', subKey: 'portes.reprendre', extra: 'border-purple-500/40' },
                            { dest: 'garage', icon: '🔧', labelKey: 'portes.garage', subKey: 'portes.probleme', extra: 'border-red-500/40' },
                          ].map(o => (
                            <button key={o.dest}
                              className={clsx('border rounded-xl p-3 text-center cursor-pointer hover:brightness-125 transition-all bg-[#162010]', o.extra || 'border-[#1f3020]')}
                              onClick={async () => {
                                try {
                                  await dockApi.sorti(d.dockNumber, {
                                    dockNumber: d.dockNumber,
                                    trailerNumber: d.trailerNumber,
                                    destination: o.dest as SortiDestination,
                                  })
                                  setShowSorti(null)
                                  showToast(`✅ Rem.${d.trailerNumber} → ${t(o.labelKey)}`)
                                  setPortesOccupees(prev => prev.filter(x => x.dockNumber !== d.dockNumber))
                                } catch { showToast(t('portes.error')) }
                              }}>
                              <div className="text-2xl mb-1">{o.icon}</div>
                              <div className="condensed text-xs font-bold text-white">{t(o.labelKey)}</div>
                              <div className="text-[9px] text-slate-500 mt-0.5">{t(o.subKey)}</div>
                            </button>
                          ))}
                        </div>
                      </div>
                    )}

                    {/* Panel Transferir */}
                    {showTransfer === String(d.dockNumber) && (
                      <div className="bg-[#162010] border border-indigo-500/30 rounded-lg p-4">
                        <div className="condensed text-[10px] text-indigo-400 uppercase tracking-widest text-center mb-3">
                          {t('portes.transferer_vers', { num: d.trailerNumber })}
                        </div>
                        <div className="mb-3">
                          <label className="qt-label mb-1 block">{t('portes.porte_dest')}</label>
                          <input
                            type="number"
                            min="1"
                            max="50"
                            placeholder="Ex: 12"
                            value={transferDest ?? ''}
                            onChange={e => setTransferDest(e.target.value ? parseInt(e.target.value) : null)}
                            className="qt-input text-center text-xl tracking-widest w-full"
                          />
                          <div className="text-[9px] text-slate-600 mt-1 text-center">{t('portes.portes_dispo')}</div>
                        </div>
                        <div className="grid grid-cols-2 gap-2">
                          <button
                            className="py-2.5 bg-indigo-600 hover:bg-indigo-500 disabled:opacity-40 condensed text-xs font-bold uppercase tracking-wider text-white rounded-lg transition-colors"
                            disabled={!transferDest || transferring}
                            onClick={() => handleTransfer(d)}>
                            {transferring ? '...' : t('portes.confirmer')}
                          </button>
                          <button
                            className="py-2.5 bg-[#162010] hover:bg-[#1a3050] border border-[#1f3020] condensed text-xs font-bold uppercase tracking-wider text-slate-400 rounded-lg transition-colors"
                            onClick={() => { setShowTransfer(null); setTransferDest(null) }}>
                            {t('portes.annuler')}
                          </button>
                        </div>
                      </div>
                    )}
                  </div>
                </div>
              ))}
            </>
          )}

          {activeTab === 'patio' && <PatioTab showToast={showToast} />}
          {activeTab === 'tournee' && <TourneeTab showToast={showToast} />}
          {activeTab === 'diesel' && <DieselTab showToast={showToast} />}
        </div>
      </div>

      {/* Tank modal */}
      {
        tankModal && (
          <div className="fixed inset-0 bg-black/70 z-50 flex items-center justify-center p-4">
            <div className="bg-[#162010] border border-amber-500/40 rounded-xl p-6 max-w-sm w-full flex flex-col gap-4">
              <div className="text-3xl text-center">⛽</div>
              <div className="condensed text-lg font-black text-white text-center">
                {t('tank_modal.title')}
              </div>
              <div className="text-xs text-slate-400 text-center">
                {t('tank_modal.subtitle', { num: tankModal.trailerNumber })}
              </div>
              <div className="flex gap-3 mt-2">
                <button
                  className="flex-1 py-3 rounded-lg bg-emerald-600 hover:bg-emerald-500 condensed font-black text-white text-sm uppercase tracking-wider transition-colors"
                  onClick={async () => {
                    try {
                      await dockRawApi.completeSortiTask(tankModal.taskId)
                      showToast(t('tank_modal.confirmed', { num: tankModal.trailerNumber }))
                      setSortiTasks(prev => prev.filter(x => x.id !== tankModal.taskId))
                    } catch { showToast(t('portes.error')) }
                    setTankModal(null)
                  }}>
                  {t('tank_modal.oui')}
                </button>
                <button
                  className="flex-1 py-3 rounded-lg bg-red-700 hover:bg-red-600 condensed font-black text-white text-sm uppercase tracking-wider transition-colors"
                  onClick={async () => {
                    try {
                      await dockRawApi.completeSortiTask(tankModal.taskId)
                      showToast(t('tank_modal.reminder', { num: tankModal.trailerNumber }))
                      setSortiTasks(prev => prev.filter(x => x.id !== tankModal.taskId))
                    } catch { showToast(t('portes.error')) }
                    setTankModal(null)
                  }}>
                  {t('tank_modal.non')}
                </button>
              </div>
            </div>
          </div>
        )
      }

      {ToastEl}
    </div >
  )
}