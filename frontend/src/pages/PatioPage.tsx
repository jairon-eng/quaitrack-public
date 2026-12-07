import { useState, useEffect } from 'react'
import { useTranslation } from 'react-i18next'
import { patioApi, alertApi } from '../services/api'
import { useSignalR } from '../hooks/useSignalR'
import { StatBar, useToast } from '../components/shared'
import type { PatioEntry, TrailerStatus } from '../types'
import { getTrailerOwner } from '../utils/trailerUtils'

type AlertState = 'idle' | 'sent' | 'confirmed'

export function PatioPage() {
  const { t } = useTranslation()
  const [entries, setEntries] = useState<PatioEntry[]>([])
  const [alertStates, setAlertStates] = useState<Record<string, AlertState>>({})
  const { show: showToast, ToastEl } = useToast()

  useEffect(() => {
    patioApi.getCurrent().then(setEntries).catch(console.error)
    const interval = setInterval(() => {
      patioApi.getCurrent().then(setEntries).catch(() => {})
    }, 8_000)
    return () => clearInterval(interval)
  }, [])

  useSignalR({
    onPatioUpdated: (entry) => {
      setEntries(prev => {
        const exists = prev.find(e => e.id === entry.id)
        return exists
          ? prev.map(e => e.id === entry.id ? entry : e)
          : [entry, ...prev]
      })
    },
    onAlertConfirmed: (data) => {
      setAlertStates(prev => ({ ...prev, [data.trailerNumber]: 'confirmed' }))
      showToast(`✅ ${data.trailerNumber} — ${t('patio_page.alert_confirmed', { num: data.trailerNumber })}`)
    },
  })

  const handleToggleDiesel = async (entry: PatioEntry) => {
    try {
      const updated = await patioApi.toggleDiesel(entry.id)
      setEntries(prev => prev.map(e => e.id === updated.id ? updated : e))
      showToast(updated.needsDiesel
        ? t('patio_page.diesel_required', { num: entry.trailerNumber })
        : t('patio_page.diesel_removed',  { num: entry.trailerNumber })
      )
    } catch {
      showToast(t('patio_page.error_diesel'))
    }
  }

  const sendDieselAlert = async (entry: PatioEntry) => {
    try {
      setAlertStates(prev => ({ ...prev, [entry.trailerNumber]: 'sent' }))
      await alertApi.send({
        trailerNumber: entry.trailerNumber,
        message: `⛽ Diesel requis — Rem. ${entry.trailerNumber}`,
      })
      showToast(t('patio_page.diesel_sent', { num: entry.trailerNumber }))
    } catch {
      setAlertStates(prev => ({ ...prev, [entry.trailerNumber]: 'idle' }))
      showToast(t('patio_page.error_alert'))
    }
  }

  const byStatus = (s: TrailerStatus) => entries.filter(e => e.status === s)

  const cols: { status: TrailerStatus; label: string; color: string; bg: string; cnt: string }[] = [
    { status: 'Vide',       label: `✅ ${t('patio_page.stat_vide')}`,     color: 'text-emerald-400', bg: 'bg-emerald-400/5 border-emerald-400/15', cnt: 'bg-emerald-400/15 text-emerald-400' },
    { status: 'Charge',     label: `📦 ${t('patio_page.stat_charge')}`,   color: 'text-amber-400',   bg: 'bg-amber-400/5 border-amber-400/15',     cnt: 'bg-amber-400/15 text-amber-400' },
    { status: 'AContinuer', label: `🔄 ${t('patio_page.stat_continue')}`, color: 'text-purple-400',  bg: 'bg-purple-400/5 border-purple-400/15',   cnt: 'bg-purple-400/15 text-purple-400' },
    { status: 'Garage',     label: `🔧 ${t('patio_page.stat_garage')}`,   color: 'text-red-400',     bg: 'bg-red-400/5 border-red-400/15',         cnt: 'bg-red-400/15 text-red-400' },
  ]

  return (
    <div className="flex flex-col h-full overflow-hidden">
      <StatBar items={[
        { value: byStatus('Vide').length,       label: t('patio_page.stat_vide'),     color: 'text-emerald-400' },
        { value: byStatus('Charge').length,     label: t('patio_page.stat_charge'),   color: 'text-amber-400' },
        { value: byStatus('AContinuer').length, label: t('patio_page.stat_continue'), color: 'text-purple-400' },
        { value: byStatus('Garage').length,     label: t('patio_page.stat_garage'),   color: 'text-red-400' },
        { value: entries.filter(e => e.needsDiesel).length, label: t('patio_page.stat_diesel'), color: 'text-orange-400' },
        { value: entries.length, label: t('patio_page.stat_total') },
      ]} />

      <div className="flex-1 overflow-y-auto p-3 grid grid-cols-4 gap-3 content-start">
        {cols.map(col => {
          const rows = byStatus(col.status)
          return (
            <div key={col.status} className={`rounded-lg border overflow-hidden flex flex-col ${col.bg}`}>
              <div className={`px-3 py-2 flex justify-between items-center border-b ${col.bg}`}>
                <span className={`condensed text-xs font-bold uppercase tracking-widest ${col.color}`}>
                  {col.label}
                </span>
                <span className={`mono text-xs px-2 py-0.5 rounded ${col.cnt}`}>{rows.length}</span>
              </div>
              <div className="p-2 flex flex-col gap-1 overflow-y-auto max-h-[400px]">
                {rows.length === 0 && (
                  <div className="text-center text-slate-600 text-xs py-4 condensed">
                    {t('patio_page.no_trailer')}
                  </div>
                )}
                {rows.map(e => {
                  const alertState = alertStates[e.trailerNumber] ?? 'idle'
                  return (
                    <div key={e.id} className="flex items-center gap-2 px-2 py-1.5 bg-[#162010] rounded border border-[#1f3020]/50">
                      <span className={`condensed text-lg font-black min-w-[40px] ${col.color}`}>{e.trailerNumber}</span>
                      <span className={`condensed text-[8px] font-bold px-1.5 py-0.5 rounded uppercase tracking-wider border shrink-0 ${
                        getTrailerOwner(e.trailerNumber) === 'Flotte'
                          ? 'bg-red-600/20 text-red-400 border-red-600/30'
                          : 'bg-slate-600/20 text-slate-400 border-slate-600/30'
                      }`}>
                        {getTrailerOwner(e.trailerNumber)}
                      </span>
                      <div className="flex-1 min-w-0">
                        <div className="text-xs font-semibold text-white truncate">{e.content ?? '—'}</div>
                        <div className="text-[9px] text-slate-500 mt-0.5">
                          {e.temperatureType && !['Colis', 'F75', 'Familiprix'].includes(e.temperatureType) && (
                            <span className="text-sky-400 mr-1">❄️</span>
                          )}
                          {e.notes && <span>📝</span>}
                        </div>
                      </div>
                      {getTrailerOwner(e.trailerNumber) === 'Flotte' && (
                        <div className="flex items-center gap-1 shrink-0">
                          <button
                            onClick={() => handleToggleDiesel(e)}
                            className={`condensed text-[8px] font-bold px-1.5 py-0.5 rounded border transition-colors ${
                              e.needsDiesel
                                ? 'bg-orange-500/20 border-orange-500/50 text-orange-400'
                                : 'bg-[#162010] border-[#1f3020] text-slate-600 hover:text-slate-400'
                            }`}
                          >
                            ⛽
                          </button>
                          {e.needsDiesel && (
                            <button
                              onClick={() => sendDieselAlert(e)}
                              disabled={alertState !== 'idle'}
                              className={`condensed text-[8px] font-bold px-1.5 py-0.5 rounded border transition-colors ${
                                alertState === 'confirmed'
                                  ? 'bg-green-600/20 border-green-500/50 text-green-400'
                                  : alertState === 'sent'
                                    ? 'bg-orange-400/10 border-orange-400/30 text-orange-300 opacity-60'
                                    : 'bg-[#1a7a4a]/10 border-[#1a7a4a]/40 text-[#a3e635] hover:bg-[#1a7a4a]/20'
                              }`}
                            >
                              {alertState === 'confirmed' ? '✅' : alertState === 'sent' ? '⏳' : '📨'}
                            </button>
                          )}
                        </div>
                      )}
                    </div>
                  )
                })}
              </div>
            </div>
          )
        })}
      </div>

      <div className="border-t border-[#1f3020] bg-[#162010] px-3 py-2 max-h-[70px] overflow-y-auto shrink-0">
        <div className="flex items-center gap-1 mono text-[7px] text-emerald-400 uppercase tracking-widest mb-1">
          <span className="w-1.5 h-1.5 rounded-full bg-emerald-400 animate-pulse" />
          {t('patio_page.live_feed')}
        </div>
        {entries.slice(0, 3).map(e => (
          <div key={e.id} className="flex gap-2 text-[9px] py-0.5">
            <span className="mono text-slate-500">{new Date(e.createdAt).toTimeString().slice(0, 5)}</span>
            <span className="text-[#a3e635]">{e.createdByUserName}</span>
            <span className="text-amber-400">Rem.{e.trailerNumber} → {e.status} {e.content ? '· ' + e.content : ''}</span>
          </div>
        ))}
      </div>

      {ToastEl}
    </div>
  )
}

export default PatioPage