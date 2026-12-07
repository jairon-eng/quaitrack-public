import { useState, useEffect, useCallback } from 'react'
import { useTranslation } from 'react-i18next'
import { BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, Cell } from 'recharts'
import { exportReportExcel } from '../utils/exportExcel'

const API = import.meta.env.VITE_API_URL ?? ''

interface LogEntry {
  id: number
  userId: string
  userName: string
  action: string
  details?: string
  dockNumber?: number
  trailerNumber?: string
  createdAt: string
}

interface PagedResult {
  total: number
  page: number
  pageSize: number
  items: LogEntry[]
}

interface Summary {
  from: string
  to: string
  totalEvents: number
  byAction:  { action: string;  count: number }[]
  byUser:    { userName: string; count: number }[]
  byDock:    { dockNumber: number; count: number }[]
  byTrailer: { trailerNumber: string; count: number }[]
  byHour:    { hour: number; count: number }[]
}

interface PatioEntry {
  id: number
  trailerNumber: string
  status: string
  content?: string
  temperatureType?: string
  needsDiesel: boolean
  notes?: string
  turno: string
  createdAt: string
  createdByUserName: string
}

interface GarageEntry {
  id: number
  trailerNumber: string
  problem: string
  status: string
  notes?: string
  ticketNumber?: string
  daysInGarage: number
  enteredAt: string
  createdByUserName?: string
}

interface TimelineEvent {
  id: string
  type: 'activity' | 'patio' | 'garage'
  time: string
  action?: string
  description: string
  user: string
  dockNumber?: number
  extra?: string
}

const ACTION_META: Record<string, { label: string; color: string; dot: string }> = {
  DOCK_UPDATE:   { label: 'Mise à jour porte', color: '#22d3ee', dot: 'bg-cyan-400'    },
  SORTI:         { label: 'Sortie remorque',   color: '#fb923c', dot: 'bg-orange-400'  },
  DIESEL:        { label: 'Diesel',            color: '#facc15', dot: 'bg-yellow-400'  },
  GARAGE_CREATE: { label: 'Entrée garage',     color: '#f87171', dot: 'bg-red-400'     },
  GARAGE_UPDATE: { label: 'Màj garage',        color: '#fca5a5', dot: 'bg-red-300'     },
  PATIO_ADD:     { label: 'Ajout patio',       color: '#34d399', dot: 'bg-emerald-400' },
  PATIO_DELETE:  { label: 'Retrait patio',     color: '#94a3b8', dot: 'bg-slate-400'   },
  LOGIN:         { label: 'Connexion',          color: '#475569', dot: 'bg-slate-600'   },
  TRANSFERT:     { label: 'Transfert',          color: '#818cf8', dot: 'bg-indigo-400'  },
}

const TRAILER_STATUS_LABELS: Record<string, string> = {
  Vide:       'Vide',
  Charge:     'Chargé',
  AContinuer: 'À continuer',
  Garage:     'Garage',
}

const TEMP_LABELS: Record<string, string> = {
  MultiANorm: '+34/-10 Multi A',
  MultiAInv:  '-10/+34 Multi A',
  MultiBNorm: '+40/-10 Multi B',
  MultiBInv:  '-10/+40 Multi B',
  F75:        '75F',
  Familiprix: 'Médicaments',
  Colis:      'Colis',
  Custom:     'Personnalisée',
}

function actionMeta(action: string) {
  return ACTION_META[action] ?? { label: action, color: '#64748b', dot: 'bg-slate-500' }
}

function fmtDateTime(iso: string) {
  return new Date(iso).toLocaleString('fr-CA', {
    month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit',
  })
}
function fmtDateLocal(d: Date) {
  return d.toISOString().slice(0, 16)
}
function shiftRange() {
  const to   = new Date()
  const from = new Date(to.getTime() - 8 * 60 * 60 * 1000)
  return { from, to }
}
function exportCsv(items: LogEntry[]) {
  const header = 'ID,Date,Heure,Utilisateur,Action,Porte,Remorque,Details\n'
  const rows = items.map(l => {
    const dt = new Date(l.createdAt)
    return [
      l.id,
      dt.toLocaleDateString('fr-CA'),
      dt.toLocaleTimeString('fr-CA'),
      `"${l.userName}"`,
      l.action,
      l.dockNumber ?? '',
      l.trailerNumber ?? '',
      `"${(l.details ?? '').replace(/"/g, "'")}"`,
    ].join(',')
  }).join('\n')
  const blob = new Blob(['\uFEFF' + header + rows], { type: 'text/csv;charset=utf-8;' })
  const url  = URL.createObjectURL(blob)
  const a    = document.createElement('a')
  a.href = url
  a.download = `quaitrack-${new Date().toISOString().slice(0, 10)}.csv`
  a.click()
  URL.revokeObjectURL(url)
}

// ── Sub-components ────────────────────────────────────────────────────────────

function KpiStrip({ summary, sortiCount, dockCount, garageCount }: {
  summary: Summary
  sortiCount: number
  dockCount: number
  garageCount: number
}) {
  const { t } = useTranslation()
  const items = [
    { label: t('rapports.kpi_events'),       value: summary.totalEvents,                               accent: '#f87171' },
    { label: t('rapports.kpi_sorties'),      value: sortiCount,                                        accent: '#fb923c' },
    { label: t('rapports.kpi_updates'),      value: dockCount,                                         accent: '#22d3ee' },
    { label: t('rapports.kpi_garage'),       value: garageCount,                                       accent: '#f87171' },
    { label: t('rapports.kpi_action_types'), value: summary.byAction.filter(x => x.count > 0).length, accent: '#818cf8' },
    { label: t('rapports.kpi_users'),        value: summary.byUser.length,                             accent: '#34d399' },
    { label: t('rapports.kpi_active_doors'), value: summary.byDock.length,                             accent: '#fb923c' },
    { label: t('rapports.kpi_trailers'),     value: summary.byTrailer.length,                          accent: '#facc15' },
  ]
  return (
    <div className="grid grid-cols-4 gap-px bg-[#1f3020]/40 border border-[#1f3020] rounded-lg overflow-hidden">
      {items.map((item, i) => (
        <div key={i} className="bg-[#162010] px-3 py-2.5 flex flex-col gap-0.5">
          <div className="condensed text-[22px] font-black leading-none" style={{ color: item.accent }}>{item.value}</div>
          <div className="text-[8px] uppercase tracking-widest text-slate-500 font-semibold leading-tight">{item.label}</div>
        </div>
      ))}
    </div>
  )
}

function SectionHeader({ title, sub }: { title: string; sub?: string }) {
  return (
    <div className="flex items-baseline justify-between mb-2">
      <div className="condensed text-[10px] font-black uppercase tracking-widest text-slate-300">{title}</div>
      {sub && <div className="text-[8px] text-slate-600 uppercase tracking-wider">{sub}</div>}
    </div>
  )
}

function RankList({ items, accent = '#22d3ee' }: { items: { name: string; count: number }[]; accent?: string }) {
  const { t } = useTranslation()
  if (items.length === 0) return <div className="text-[9px] text-slate-600 italic py-2">{t('rapports.no_data')}</div>
  const max = items[0]?.count ?? 1
  return (
    <div className="flex flex-col gap-0.5">
      {items.slice(0, 8).map((item, i) => (
        <div key={i} className="flex items-center gap-2 py-1 border-b border-[#1f3020]/30 last:border-0">
          <div className="condensed text-[9px] font-black w-5 text-center shrink-0"
            style={{ color: i === 0 ? '#facc15' : i === 1 ? '#94a3b8' : i === 2 ? '#b45309' : '#334155' }}>
            {i + 1}
          </div>
          <div className="flex-1 min-w-0 mono text-[9px] text-slate-300 truncate">{item.name}</div>
          <div className="w-16 h-1 bg-[#1f3020] rounded-full overflow-hidden shrink-0">
            <div className="h-full rounded-full" style={{ width: `${(item.count / max) * 100}%`, backgroundColor: accent }} />
          </div>
          <div className="condensed text-[11px] font-black w-6 text-right shrink-0" style={{ color: accent }}>{item.count}</div>
        </div>
      ))}
    </div>
  )
}

function ActionTable({ byAction }: { byAction: { action: string; count: number }[] }) {
  const active = byAction.filter(x => x.count > 0).sort((a, b) => b.count - a.count)
  const total  = active.reduce((s, x) => s + x.count, 0)
  if (active.length === 0) return <div className="text-[9px] text-slate-600 italic py-2">Aucune activité</div>
  return (
    <div className="flex flex-col gap-0.5">
      {active.map((item, i) => {
        const meta = actionMeta(item.action)
        const pct  = total > 0 ? Math.round((item.count / total) * 100) : 0
        return (
          <div key={i} className="flex items-center gap-2 py-1 border-b border-[#1f3020]/30 last:border-0">
            <div className={`w-1.5 h-1.5 rounded-full shrink-0 ${meta.dot}`} />
            <div className="flex-1 text-[9px] text-slate-400">{meta.label}</div>
            <div className="w-8 text-right mono text-[9px] text-slate-500">{pct}%</div>
            <div className="condensed text-[11px] font-black w-5 text-right shrink-0" style={{ color: meta.color }}>{item.count}</div>
          </div>
        )
      })}
      <div className="flex items-center justify-between pt-1 mt-0.5 border-t border-[#1f3020]/60">
        <div className="text-[8px] text-slate-600 uppercase tracking-wider">Total</div>
        <div className="condensed text-[11px] font-black text-white">{total}</div>
      </div>
    </div>
  )
}

function BarTooltip({ active, payload, label }: any) {
  if (!active || !payload?.length) return null
  return (
    <div className="bg-[#162010] border border-[#1f3020] rounded px-2.5 py-1.5 shadow-xl">
      <div className="mono text-[9px] text-slate-400">{label}</div>
      <div className="condensed text-sm font-black text-red-400">{payload[0].value}</div>
    </div>
  )
}

// ═════════════════════════════════════════════════════════════════════════════
// TAB RÉSUMÉ
// ═════════════════════════════════════════════════════════════════════════════

function TabResume({ token }: { token: string | null }) {
  const { t } = useTranslation()
  const [summary,   setSummary]   = useState<Summary | null>(null)
  const [loading,   setLoading]   = useState(false)
  const [exporting, setExporting] = useState(false)
  const [period,    setPeriod]    = useState<'shift' | 'today' | '24h' | 'week'>('shift')

  function getRange(p: typeof period) {
    const now = new Date()
    switch (p) {
      case 'shift': return { from: new Date(now.getTime() - 8 * 3600000), to: now }
      case 'today': { const f = new Date(now); f.setHours(0,0,0,0); return { from: f, to: now } }
      case '24h':   return { from: new Date(now.getTime() - 24 * 3600000), to: now }
      case 'week':  return { from: new Date(now.getTime() - 7 * 24 * 3600000), to: now }
    }
  }

  const handleExport = async () => {
    if (!summary) return
    setExporting(true)
    try {
      const { from, to } = getRange(period)
      const headers: HeadersInit = token ? { Authorization: `Bearer ${token}` } : {}
      const params = new URLSearchParams({
        from: from.toISOString(), to: to.toISOString(), page: '1', pageSize: '500',
      })
      const [logsRes, patioRes, garageRes, dieselRes] = await Promise.all([
        fetch(`${API}/activitylog?${params}`, { headers }),
        fetch(`${API}/patio`, { headers }),
        fetch(`${API}/garage`, { headers }),
        fetch(`${API}/diesel`, { headers }),
      ])
      const logs   = (await logsRes.json()).items ?? []
      const patio  = await patioRes.json()
      const garage = await garageRes.json()
      const diesel = await dieselRes.json()
      await exportReportExcel(summary, logs, patio, garage, diesel, from.toISOString(), to.toISOString())
    } catch (e) {
      console.error('Export error:', e)
    } finally {
      setExporting(false)
    }
  }

  const load = useCallback(async (p: typeof period) => {
    setLoading(true)
    const { from, to } = getRange(p)
    const params = new URLSearchParams({ from: from.toISOString(), to: to.toISOString() })
    try {
      const r = await fetch(`${API}/activitylog/summary?${params}`, {
        headers: token ? { Authorization: `Bearer ${token}` } : {},
      })
      setSummary(await r.json())
    } catch { setSummary(null) }
    finally { setLoading(false) }
  }, [token])

  useEffect(() => { load(period) }, [period]) // eslint-disable-line

  const PERIOD_LABELS = {
    shift: t('rapports.period_shift'),
    today: t('rapports.period_today'),
    '24h': t('rapports.period_24h'),
    week:  t('rapports.period_week'),
  }

  const sortiCount  = summary?.byAction.find(x => x.action === 'SORTI')?.count ?? 0
  const dockCount   = summary?.byAction.find(x => x.action === 'DOCK_UPDATE')?.count ?? 0
  const garageCount = summary?.byAction.find(x => x.action === 'GARAGE_CREATE')?.count ?? 0

  const allHourData = Array.from({ length: 24 }, (_, h) => ({
    h: `${String(h).padStart(2, '0')}h`,
    count: summary?.byHour.find(x => x.hour === h)?.count ?? 0,
  }))
  const activeHours = allHourData.filter(x => x.count > 0)
  const minH = activeHours.length > 0 ? Math.max(0, parseInt(activeHours[0].h) - 1) : 0
  const maxH = activeHours.length > 0 ? Math.min(23, parseInt(activeHours[activeHours.length - 1].h) + 2) : 23
  const hourData = allHourData.slice(minH, maxH + 1)
  const maxCount = Math.max(...hourData.map(h => h.count), 1)

  return (
    <div className="flex flex-col gap-3">
      <div className="flex bg-[#162010] rounded border border-[#1f3020] overflow-hidden">
        {(Object.entries(PERIOD_LABELS) as [typeof period, string][]).map(([k, label]) => (
          <button key={k} onClick={() => setPeriod(k)}
            className={`flex-1 py-2 text-[9px] condensed font-bold uppercase tracking-wider transition-all ${period === k ? 'bg-red-600 text-white' : 'text-slate-500 hover:text-slate-300'}`}>
            {label}
          </button>
        ))}
      </div>

      {loading && <div className="py-16 text-center text-slate-600 condensed text-[10px] uppercase tracking-widest animate-pulse">{t('rapports.loading')}</div>}

      {!loading && summary && (
        <>
          <div className="flex items-center justify-between gap-2">
            <div className="text-[8px] text-slate-600 uppercase tracking-wider">
              {t('rapports.events_analyzed', { count: summary.totalEvents })}
            </div>
            <button onClick={handleExport} disabled={exporting}
              className="flex items-center gap-1.5 px-3 py-1.5 bg-[#162010] hover:bg-[#1f3020] border border-[#1f3020] rounded condensed text-[9px] font-bold uppercase tracking-wider text-emerald-400 disabled:opacity-40 transition-colors shrink-0">
              {exporting ? t('rapports.exporting') : t('rapports.export_excel')}
            </button>
          </div>
          <KpiStrip summary={summary} sortiCount={sortiCount} dockCount={dockCount} garageCount={garageCount} />
          <div className="grid grid-cols-2 gap-3">
            <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
              <SectionHeader title={t('rapports.chart_by_hour')} sub={t('rapports.hours_shown', { count: hourData.length })} />
              {hourData.every(h => h.count === 0) ? (
                <div className="py-6 text-center text-[9px] text-slate-600 italic">{t('rapports.no_activity')}</div>
              ) : (
                <ResponsiveContainer width="100%" height={120}>
                  <BarChart data={hourData} margin={{ top: 4, right: 0, left: -28, bottom: 0 }}>
                    <XAxis dataKey="h" tick={{ fill: '#475569', fontSize: 7, fontFamily: 'monospace' }} tickLine={false} axisLine={false} />
                    <YAxis tick={{ fill: '#475569', fontSize: 7 }} tickLine={false} axisLine={false} allowDecimals={false} />
                    <Tooltip content={<BarTooltip />} cursor={{ fill: 'rgba(255,255,255,0.03)' }} />
                    <Bar dataKey="count" radius={[2, 2, 0, 0]}>
                      {hourData.map((entry, i) => (
                        <Cell key={i} fill={entry.count === 0 ? '#1f3020' : `rgba(220,38,38,${0.4 + (entry.count / maxCount) * 0.6})`} />
                      ))}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              )}
            </div>
            <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
              <SectionHeader title={t('rapports.chart_by_action')} />
              <ActionTable byAction={summary.byAction} />
            </div>
          </div>
          <div className="grid grid-cols-3 gap-3">
            <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
              <SectionHeader title={t('rapports.rank_users')} sub={t('rapports.rank_users_sub')} />
              <RankList items={summary.byUser.map(u => ({ name: u.userName, count: u.count }))} accent="#22d3ee" />
            </div>
            <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
              <SectionHeader title={t('rapports.rank_doors')} sub={t('rapports.rank_doors_sub')} />
              <RankList items={summary.byDock.map(d => ({ name: `P.${d.dockNumber}`, count: d.count }))} accent="#dc2626" />
            </div>
            <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
              <SectionHeader title={t('rapports.rank_trailers')} sub={t('rapports.rank_trailers_sub')} />
              <RankList items={summary.byTrailer.map(t => ({ name: t.trailerNumber, count: t.count }))} accent="#fb923c" />
            </div>
          </div>
          <div className="flex items-center justify-between px-1 pb-1">
            <div className="text-[8px] text-slate-600 mono">{new Date(summary.from).toLocaleString('fr-CA', { month:'2-digit', day:'2-digit', hour:'2-digit', minute:'2-digit' })}</div>
            <div className="text-[8px] text-slate-700 uppercase tracking-widest">{t('rapports.period_label')}</div>
            <div className="text-[8px] text-slate-600 mono">{new Date(summary.to).toLocaleString('fr-CA', { month:'2-digit', day:'2-digit', hour:'2-digit', minute:'2-digit' })}</div>
          </div>
        </>
      )}
      {!loading && !summary && <div className="py-16 text-center text-slate-600 condensed text-[10px] uppercase tracking-widest">{t('rapports.error_load')}</div>}
    </div>
  )
}

// ═════════════════════════════════════════════════════════════════════════════
// TAB HISTORIQUE
// ═════════════════════════════════════════════════════════════════════════════

function TabHistorique({ token }: { token: string | null }) {
  const { t } = useTranslation()
  const shift = shiftRange()
  const [from,    setFrom]    = useState(fmtDateLocal(shift.from))
  const [to,      setTo]      = useState(fmtDateLocal(shift.to))
  const [action,  setAction]  = useState('')
  const [trailer, setTrailer] = useState('')
  const [dock,    setDock]    = useState('')
  const [user,    setUser]    = useState('')
  const [page,    setPage]    = useState(1)
  const [result,  setResult]  = useState<PagedResult | null>(null)
  const [loading, setLoading] = useState(false)
  const [actions, setActions] = useState<string[]>([])

  useEffect(() => {
    fetch(`${API}/activitylog/actions`, { headers: token ? { Authorization: `Bearer ${token}` } : {} })
      .then(r => r.json()).then(setActions).catch(() => {})
  }, [token])

  const load = useCallback(async (p = page) => {
    setLoading(true)
    const params = new URLSearchParams({ from: new Date(from).toISOString(), to: new Date(to).toISOString(), page: String(p), pageSize: '50' })
    if (action)  params.set('action',        action)
    if (trailer) params.set('trailerNumber', trailer)
    if (dock)    params.set('dockNumber',    dock)
    if (user)    params.set('userName',      user)
    try {
      const r = await fetch(`${API}/activitylog?${params}`, { headers: token ? { Authorization: `Bearer ${token}` } : {} })
      setResult(await r.json())
    } catch { setResult(null) }
    finally { setLoading(false) }
  }, [from, to, action, trailer, dock, user, page, token])

  useEffect(() => { load(1); setPage(1) }, [from, to, action, trailer, dock, user]) // eslint-disable-line

  const totalPages = result ? Math.ceil(result.total / result.pageSize) : 1
  const inputCls = "w-full bg-[#0f1a14] border border-[#1f3020] rounded px-2 py-1.5 text-[10px] text-white focus:outline-none focus:border-red-500/60 placeholder-slate-700"
  const labelCls = "text-[8px] text-slate-600 uppercase tracking-wider mb-0.5 block"

  return (
    <div className="flex flex-col gap-3">
      <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
        <div className="condensed text-[9px] font-black uppercase tracking-widest text-slate-500 mb-2">{t('rapports.filters')}</div>
        <div className="grid grid-cols-2 gap-2 mb-2">
          <div><label className={labelCls}>{t('rapports.filter_from')}</label><input type="datetime-local" value={from} onChange={e => setFrom(e.target.value)} className={inputCls} /></div>
          <div><label className={labelCls}>{t('rapports.filter_to')}</label><input type="datetime-local" value={to} onChange={e => setTo(e.target.value)} className={inputCls} /></div>
        </div>
        <div className="grid grid-cols-2 gap-2 mb-2">
          <div>
            <label className={labelCls}>{t('rapports.filter_action')}</label>
            <select value={action} onChange={e => setAction(e.target.value)} className={inputCls}>
              <option value="">{t('rapports.filter_all')}</option>
              {actions.map(a => <option key={a} value={a}>{actionMeta(a).label}</option>)}
            </select>
          </div>
          <div><label className={labelCls}>{t('rapports.filter_user')}</label><input placeholder="nom…" value={user} onChange={e => setUser(e.target.value)} className={inputCls} /></div>
        </div>
        <div className="grid grid-cols-2 gap-2 mb-3">
          <div><label className={labelCls}>{t('rapports.filter_trailer')}</label><input placeholder="ex: 200-456" value={trailer} onChange={e => setTrailer(e.target.value)} className={inputCls} /></div>
          <div><label className={labelCls}>{t('rapports.filter_door')}</label><input type="number" placeholder="17" value={dock} onChange={e => setDock(e.target.value)} className={inputCls} /></div>
        </div>
        <div className="flex gap-2">
          <button onClick={() => load(1)} className="flex-1 py-1.5 bg-[#1a7a4a] hover:bg-[#21a05e] rounded condensed text-[10px] font-bold uppercase tracking-wider text-white transition-colors">
            {t('rapports.search')}
          </button>
          {result && result.items.length > 0 && (
            <button onClick={() => exportCsv(result.items)} className="px-4 py-1.5 bg-[#162010] hover:bg-[#1f3020] border border-[#1f3020] rounded condensed text-[10px] font-bold uppercase tracking-wider text-emerald-400 transition-colors">
              {t('rapports.export_csv')}
            </button>
          )}
        </div>
      </div>

      {loading && <div className="py-12 text-center text-slate-600 condensed text-[10px] uppercase tracking-widest animate-pulse">{t('rapports.loading')}</div>}

      {!loading && result && (
        <>
          <div className="flex items-center justify-between px-0.5">
            <span className="condensed text-[10px] font-bold text-slate-400">
              {result.total} {result.total !== 1 ? t('rapports.total_events_plural', { count: result.total }) : t('rapports.total_events', { count: result.total })}
            </span>
            {totalPages > 1 && <span className="mono text-[8px] text-slate-600">{result.page} / {totalPages}</span>}
          </div>

          {result.items.length === 0 ? (
            <div className="py-12 text-center text-slate-600 condensed text-[10px] uppercase tracking-widest">{t('rapports.no_events')}</div>
          ) : (
            <div className="bg-[#162010] border border-[#1f3020] rounded-lg overflow-hidden">
              <div className="grid grid-cols-[auto_1fr_auto_auto] gap-3 px-3 py-1.5 bg-[#0f1a14] border-b border-[#1f3020]">
                <div className="text-[7px] uppercase tracking-widest text-slate-600 w-20">Heure</div>
                <div className="text-[7px] uppercase tracking-widest text-slate-600">Action · Détails</div>
                <div className="text-[7px] uppercase tracking-widest text-slate-600">Porte</div>
                <div className="text-[7px] uppercase tracking-widest text-slate-600 w-16 text-right">Remorque</div>
              </div>
              {result.items.map((log, i) => {
                const meta = actionMeta(log.action)
                return (
                  <div key={log.id} className={`grid grid-cols-[auto_1fr_auto_auto] gap-3 px-3 py-2 items-center ${i !== result.items.length - 1 ? 'border-b border-[#1f3020]/30' : ''} hover:bg-[#162010]/40 transition-colors`}>
                    <div className="mono text-[8px] text-slate-600 w-20 shrink-0">{fmtDateTime(log.createdAt)}</div>
                    <div className="min-w-0">
                      <div className="flex items-center gap-1.5">
                        <div className={`w-1.5 h-1.5 rounded-full shrink-0 ${meta.dot}`} />
                        <span className="condensed text-[10px] font-bold" style={{ color: meta.color }}>{meta.label}</span>
                        <span className="text-[9px] text-slate-500">·</span>
                        <span className="text-[9px] text-slate-400">{log.userName}</span>
                      </div>
                      {log.details && <div className="text-[8px] text-slate-600 truncate mt-0.5 pl-3">{log.details}</div>}
                    </div>
                    <div className="shrink-0">
                      {log.dockNumber ? <span className="mono text-[9px] bg-red-900/20 border border-red-800/30 px-1.5 py-0.5 rounded text-red-300">P.{log.dockNumber}</span> : <span className="text-slate-700 text-[8px]">—</span>}
                    </div>
                    <div className="w-16 text-right shrink-0">
                      {log.trailerNumber ? <span className="mono text-[9px] text-amber-400">{log.trailerNumber}</span> : <span className="text-slate-700 text-[8px]">—</span>}
                    </div>
                  </div>
                )
              })}
            </div>
          )}

          {totalPages > 1 && (
            <div className="flex gap-2 justify-center">
              <button disabled={page <= 1} onClick={() => { const p = page - 1; setPage(p); load(p) }}
                className="condensed text-[10px] font-bold uppercase tracking-wider px-4 py-1.5 bg-[#162010] border border-[#1f3020] rounded text-slate-400 disabled:opacity-30 hover:text-white transition-colors">
                {t('rapports.prev')}
              </button>
              <button disabled={page >= totalPages} onClick={() => { const p = page + 1; setPage(p); load(p) }}
                className="condensed text-[10px] font-bold uppercase tracking-wider px-4 py-1.5 bg-[#162010] border border-[#1f3020] rounded text-slate-400 disabled:opacity-30 hover:text-white transition-colors">
                {t('rapports.next')}
              </button>
            </div>
          )}
        </>
      )}
    </div>
  )
}

// ═════════════════════════════════════════════════════════════════════════════
// TAB TRAÇABILITÉ
// ═════════════════════════════════════════════════════════════════════════════

function TabTracabilite({ token }: { token: string | null }) {
  const { t } = useTranslation()
  const [input,      setInput]      = useState('')
  const [query,      setQuery]      = useState('')
  const [loading,    setLoading]    = useState(false)
  const [timeline,   setTimeline]   = useState<TimelineEvent[]>([])
  const [patioInfo,  setPatioInfo]  = useState<PatioEntry | null>(null)
  const [garageInfo, setGarageInfo] = useState<GarageEntry | null>(null)
  const [notFound,   setNotFound]   = useState(false)

  const headers: HeadersInit = token ? { Authorization: `Bearer ${token}` } : {}

  const search = useCallback(async (num: string) => {
    if (!num.trim()) return
    setLoading(true)
    setNotFound(false)
    setTimeline([])
    setPatioInfo(null)
    setGarageInfo(null)

    try {
      const since = new Date(Date.now() - 30 * 24 * 3600000).toISOString()
      const now   = new Date().toISOString()

      const [logsRes, patioRes, garageRes] = await Promise.all([
        fetch(`${API}/activitylog?trailerNumber=${encodeURIComponent(num)}&pageSize=100&page=1&from=${since}&to=${now}`, { headers }),
        fetch(`${API}/patio`, { headers }),
        fetch(`${API}/garage`, { headers }),
      ])

      const logsData:   PagedResult   = await logsRes.json()
      const patioData:  PatioEntry[]  = await patioRes.json()
      const garageData: GarageEntry[] = await garageRes.json()

      const patioMatch  = patioData.find(p => p.trailerNumber.toUpperCase() === num.toUpperCase()) ?? null
      const garageMatch = garageData.find(g => g.trailerNumber.toUpperCase() === num.toUpperCase()) ?? null

      setPatioInfo(patioMatch)
      setGarageInfo(garageMatch)

      const events: TimelineEvent[] = []

      logsData.items.forEach(log => {
        events.push({
          id:          `log-${log.id}`,
          type:        'activity',
          time:        log.createdAt,
          action:      log.action,
          description: actionMeta(log.action).label,
          user:        log.userName,
          dockNumber:  log.dockNumber,
          extra:       log.details,
        })
      })

      if (patioMatch) {
        events.push({
          id:          'patio-current',
          type:        'patio',
          time:        patioMatch.createdAt,
          description: `Ajouté au patio — ${TRAILER_STATUS_LABELS[patioMatch.status] ?? patioMatch.status}${patioMatch.content ? ` · ${patioMatch.content}` : ''}${patioMatch.temperatureType ? ` · ${TEMP_LABELS[patioMatch.temperatureType] ?? patioMatch.temperatureType}` : ''}`,
          user:        patioMatch.createdByUserName,
          extra:       patioMatch.notes,
        })
      }

      if (garageMatch) {
        events.push({
          id:          'garage-current',
          type:        'garage',
          time:        garageMatch.enteredAt,
          description: `Entrée garage — ${garageMatch.problem}`,
          user:        garageMatch.createdByUserName ?? '—',
          extra:       garageMatch.notes,
        })
      }

      events.sort((a, b) => new Date(b.time).getTime() - new Date(a.time).getTime())
      if (events.length === 0) setNotFound(true)
      setTimeline(events)
    } catch {
      setNotFound(true)
    } finally {
      setLoading(false)
    }
  }, [token])

  const handleSearch = () => {
    const num = input.trim().toUpperCase()
    setQuery(num)
    search(num)
  }

  const typeConfig = {
    activity: { color: '#22d3ee', bg: 'bg-cyan-400' },
    patio:    { color: '#34d399', bg: 'bg-emerald-400' },
    garage:   { color: '#f87171', bg: 'bg-red-400' },
  }

  const ficheRows = (data: [string, string][]) => data.map(([k, v]) => (
    <div key={k} className="flex justify-between items-baseline py-0.5 border-b border-[#1f3020]/20 last:border-0">
      <span className="text-[7px] uppercase tracking-wider text-slate-600">{k}</span>
      <span className="text-[9px] text-slate-300 mono">{v}</span>
    </div>
  ))

  return (
    <div className="flex flex-col gap-3">
      <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
        <div className="condensed text-[9px] font-black uppercase tracking-widest text-slate-500 mb-2">
          {t('rapports.tracability_title')}
        </div>
        <div className="flex gap-2">
          <input
            value={input}
            onChange={e => setInput(e.target.value)}
            onKeyDown={e => e.key === 'Enter' && handleSearch()}
            placeholder={t('rapports.tracability_placeholder')}
            className="flex-1 bg-[#0f1a14] border border-[#1f3020] rounded px-3 py-2 text-[11px] text-white focus:outline-none focus:border-cyan-500/60 placeholder-slate-700 mono uppercase"
          />
          <button onClick={handleSearch} disabled={!input.trim() || loading}
            className="px-4 py-2 bg-cyan-700 hover:bg-cyan-600 disabled:opacity-40 rounded condensed text-[10px] font-bold uppercase tracking-wider text-white transition-colors shrink-0">
            {loading ? t('rapports.tracability_searching') : t('rapports.tracability_search')}
          </button>
        </div>
        <div className="text-[8px] text-slate-700 mt-1.5">
          {t('rapports.tracability_hint')}
        </div>
      </div>

      {loading && (
        <div className="py-12 text-center text-slate-600 condensed text-[10px] uppercase tracking-widest animate-pulse">
          {t('rapports.loading')}
        </div>
      )}

      {!loading && notFound && (
        <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-8 text-center">
          <div className="condensed text-[11px] font-bold text-slate-500 uppercase tracking-widest">{t('rapports.tracability_no_result')}</div>
          <div className="mono text-lg font-black text-slate-300 mt-1">{query}</div>
          <div className="text-[9px] text-slate-600 mt-1">{t('rapports.tracability_verify')}</div>
        </div>
      )}

      {!loading && timeline.length > 0 && (
        <>
          <div className="flex items-center justify-between">
            <div>
              <span className="mono text-sm font-black text-amber-400">{query}</span>
              <span className="condensed text-[9px] text-slate-500 ml-2 uppercase tracking-wider">
                {timeline.length} événement{timeline.length !== 1 ? 's' : ''} · 30 jours
              </span>
            </div>
            <div className="flex gap-2">
              {patioInfo  && <span className="condensed text-[8px] font-bold uppercase tracking-wider px-2 py-0.5 rounded bg-emerald-900/30 border border-emerald-700/30 text-emerald-400">{t('rapports.in_patio')}</span>}
              {garageInfo && <span className="condensed text-[8px] font-bold uppercase tracking-wider px-2 py-0.5 rounded bg-red-900/30 border border-red-700/30 text-red-400">{t('rapports.in_garage')}</span>}
            </div>
          </div>

          {(patioInfo || garageInfo) && (
            <div className="grid grid-cols-2 gap-3">
              {patioInfo && (
                <div className="bg-[#162010] border border-emerald-800/30 rounded-lg p-3">
                  <div className="condensed text-[8px] font-black uppercase tracking-widest text-emerald-500 mb-2">Estado actual — Patio</div>
                  {ficheRows([
                    ['Statut',     TRAILER_STATUS_LABELS[patioInfo.status] ?? patioInfo.status],
                    ['Contenu',    patioInfo.content ?? '—'],
                    ['Temp.',      patioInfo.temperatureType ? TEMP_LABELS[patioInfo.temperatureType] ?? patioInfo.temperatureType : '—'],
                    ['Diesel',     patioInfo.needsDiesel ? 'OUI' : 'Non'],
                    ['Quart',      patioInfo.turno],
                    ['Ajouté par', patioInfo.createdByUserName],
                    ['Notes',      patioInfo.notes ?? '—'],
                  ])}
                </div>
              )}
              {garageInfo && (
                <div className="bg-[#162010] border border-red-800/30 rounded-lg p-3">
                  <div className="condensed text-[8px] font-black uppercase tracking-widest text-red-500 mb-2">Estado actual — Garage</div>
                  {ficheRows([
                    ['Problème', garageInfo.problem],
                    ['Statut',   garageInfo.status],
                    ['Ticket',   garageInfo.ticketNumber ?? '—'],
                    ['Jours',    String(garageInfo.daysInGarage)],
                    ['Entré le', fmtDateTime(garageInfo.enteredAt)],
                    ['Par',      garageInfo.createdByUserName ?? '—'],
                    ['Notes',    garageInfo.notes ?? '—'],
                  ])}
                </div>
              )}
            </div>
          )}

          <div className="bg-[#162010] border border-[#1f3020] rounded-lg overflow-hidden">
            <div className="px-3 py-2 bg-[#0f1a14] border-b border-[#1f3020]">
              <div className="condensed text-[8px] font-black uppercase tracking-widest text-slate-500">{t('rapports.timeline')}</div>
            </div>
            <div className="relative">
              <div className="absolute left-[28px] top-0 bottom-0 w-px bg-[#1f3020]" />
              {timeline.map((event, i) => {
                const cfg  = typeConfig[event.type]
                const meta = event.action ? actionMeta(event.action) : null
                return (
                  <div key={event.id} className={`flex gap-3 px-3 py-2.5 relative ${i !== timeline.length - 1 ? 'border-b border-[#1f3020]/20' : ''} hover:bg-[#162010]/30 transition-colors`}>
                    <div className="shrink-0 w-8 flex items-start justify-center pt-1 relative z-10">
                      <div className={`w-2 h-2 rounded-full ${cfg.bg}`} />
                    </div>
                    <div className="flex-1 min-w-0">
                      <div className="flex items-center gap-2 flex-wrap">
                        <span className="condensed text-[10px] font-bold" style={{ color: meta?.color ?? cfg.color }}>
                          {event.description}
                        </span>
                        {event.dockNumber && (
                          <span className="mono text-[8px] bg-red-900/20 border border-red-800/30 px-1.5 py-0.5 rounded text-red-300">
                            P.{event.dockNumber}
                          </span>
                        )}
                      </div>
                      <div className="flex items-center gap-2 mt-0.5">
                        <span className="text-[8px] text-slate-500">{event.user}</span>
                        {event.extra && <span className="text-[8px] text-slate-600 truncate">· {event.extra}</span>}
                      </div>
                    </div>
                    <div className="mono text-[8px] text-slate-600 shrink-0 pt-0.5">{fmtDateTime(event.time)}</div>
                  </div>
                )
              })}
            </div>
          </div>
        </>
      )}
    </div>
  )
}

// ═════════════════════════════════════════════════════════════════════════════
// MAIN PAGE
// ═════════════════════════════════════════════════════════════════════════════

type RapTab = 'resume' | 'historique' | 'tracabilite'

interface RapportsPageProps {
  token?: string | null
}

export default function RapportsPage({ token }: RapportsPageProps) {
  const { t } = useTranslation()
  const [tab, setTab] = useState<RapTab>('resume')

  const TABS: { id: RapTab; label: string }[] = [
    { id: 'resume',      label: t('rapports.tab_resume')      },
    { id: 'historique',  label: t('rapports.tab_historique')  },
    { id: 'tracabilite', label: t('rapports.tab_tracabilite') },
  ]

  return (
    <div className="flex flex-col h-full overflow-hidden">
      <div className="flex bg-[#162010] border-b border-[#1f3020] shrink-0">
        {TABS.map(t => (
          <button key={t.id} onClick={() => setTab(t.id)}
            className={`flex-1 py-2.5 condensed text-xs font-bold uppercase tracking-wider border-b-2 transition-colors -mb-px ${tab === t.id ? 'border-[#a3e635] text-[#a3e635]' : 'border-transparent text-slate-500 hover:text-slate-300'}`}>
            {t.label}
          </button>
        ))}
      </div>
      <div className="flex-1 overflow-y-auto p-3">
        {tab === 'resume'      && <TabResume      token={token ?? null} />}
        {tab === 'historique'  && <TabHistorique  token={token ?? null} />}
        {tab === 'tracabilite' && <TabTracabilite token={token ?? null} />}
      </div>
    </div>
  )
}