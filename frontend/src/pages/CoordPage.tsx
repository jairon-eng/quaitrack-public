import { useState, useEffect } from 'react'
import { clsx } from 'clsx'
import { useDock } from '../hooks/useDock'
import { DockCell } from '../components/dock/DockCell'
import { DockEditor } from '../components/dock/DockEditor'
import { StatBar, useToast } from '../components/shared'
import CoordPortesTab from './CoordPortesTab'
import type { Dock } from '../types'
import { activityApi } from '../services/api'
import { useTranslation } from 'react-i18next'

type CoordTab = 'grille' | 'portes'

export default function CoordPage() {
  const { docks, zoneA, zoneB, stats, loading, updateDock, sorti } = useDock()
  const [selected, setSelected] = useState<Dock | null>(null)
  const [activeTab, setActiveTab] = useState<CoordTab>(
    window.innerWidth < 768 ? 'portes' : 'grille'
  )
  const { show: showToast, ToastEl } = useToast()
  const [activityLogs, setActivityLogs] = useState<any[]>([])
  const { t } = useTranslation()

  useEffect(() => {
    const load = () =>
      activityApi.getRecent(15)
        .then(setActivityLogs)
        .catch(() => { })
    load()
    const t = setInterval(load, 10_000)
    return () => clearInterval(t)
  }, [])

  if (loading) {
    return (
      <div className="flex items-center justify-center h-full text-slate-500 condensed text-sm tracking-widest">
        {t('coord.loading')}
      </div>
    )
  }



  const statItems = [
    { value: stats?.occupied ?? 0, label: t('coord.stat_occupied'), color: 'text-red-400' },
    { value: stats?.free ?? 0, label: t('coord.stat_free'), color: 'text-emerald-400' },
    { value: stats?.unloading ?? 0, label: t('coord.stat_unloading'), color: 'text-amber-400' },
    { value: stats?.toContinue ?? 0, label: t('coord.stat_continue'), color: 'text-purple-400' },
    { value: stats?.needsDiesel ?? 0, label: t('coord.stat_diesel'), color: 'text-orange-400' },
    {
      value: stats
        ? `${Math.floor(stats.avgUnloadMinutes / 60)}h${String(Math.round(stats.avgUnloadMinutes % 60)).padStart(2, '0')}`
        : '—',
      label: t('coord.stat_avg'),
      color: 'text-cyan-400',
    },
  ]


  return (
    <div className="flex h-full overflow-hidden">

      <div className="flex-1 flex flex-col overflow-hidden">

        <StatBar items={statItems} />

        {/* Tabs */}
        <div className="flex bg-[#162010] border-b border-[#1f3020] shrink-0 items-center">
          {([
            { key: 'grille', label: t('coord.tab_grille') },
            { key: 'portes', label: t('coord.tab_portes') },
          ] as { key: CoordTab; label: string }[]).map(t => (
            <button
              key={t.key}
              onClick={() => setActiveTab(t.key)}
              className={clsx(
                t.key === 'grille' ? (window.innerWidth < 768 ? 'hidden' : 'flex') : 'flex',
                'px-4 py-2 condensed text-xs font-bold uppercase tracking-wider border-b-2 transition-colors',
                activeTab === t.key
                  ? 'text-[#a3e635] border-[#a3e635]'
                  : 'text-slate-500 border-transparent hover:text-white'
              )}
            >
              {t.label}
            </button>
          ))}
        </div>

        {/* ── TAB PORTES ── */}
        {activeTab === 'portes' && (
          <div className="flex-1 flex flex-col overflow-hidden">
            <CoordPortesTab />
          </div>
        )}

        {/* ── TAB GRILLE ── */}
        {activeTab === 'grille' && (
          <div className="flex-1 flex overflow-hidden">

            <div className="flex-1 flex flex-col overflow-hidden">

              {/* Zonas — scrollable */}
              <div className="overflow-y-auto p-4 pb-10 space-y-6">

                {/* ZONE A — P.1–P.10 */}
                <div>
                  <div className="flex items-center gap-3 mb-3">
                    <span className="condensed text-[13px] font-bold uppercase tracking-widest text-sky-400">
                      {t('coord.zone_a')}
                    </span>
                    <span className="condensed text-[10px] text-slate-500 uppercase tracking-widest">
                      P.1 – P.10
                    </span>
                  </div>
                  <div
                    className="grid"
                    style={{ gridTemplateColumns: 'repeat(10, minmax(0, 1fr))', gap: '4px' }}
                  >
                    {zoneA.map(dock => (
                      <DockCell
                        key={dock.id}
                        dock={dock}
                        isSelected={selected?.dockNumber === dock.dockNumber}
                        onClick={() => setSelected(dock)}
                      />
                    ))}
                  </div>
                </div>

                {/* ZONE B — P.11–P.20 */}
                <div>
                  <div className="flex items-center gap-3 mb-3">
                    <span className="condensed text-[13px] font-bold uppercase tracking-widest text-amber-400">
                      {t('coord.zone_b')}
                    </span>
                    <span className="condensed text-[10px] text-slate-500 uppercase tracking-widest">
                      P.11 – P.20
                    </span>
                  </div>
                  <div
                    className="grid"
                    style={{ gridTemplateColumns: 'repeat(10, minmax(0, 1fr))', gap: '4px' }}
                  >
                    {zoneB.map(dock => (
                      <DockCell
                        key={dock.id}
                        dock={dock}
                        isSelected={selected?.dockNumber === dock.dockNumber}
                        onClick={() => setSelected(dock)}
                      />
                    ))}
                  </div>
                </div>

              </div>

              {/* Activity log — fondo fijo */}
              <div
                className="border-t border-[#1f3020] bg-[#162010] shrink-0 px-3 py-2 overflow-y-auto"
                style={{ height: '100px' }}
              >
                <div className="mono text-[7px] text-slate-500 uppercase tracking-widest mb-1">
                  {t('coord.activity')}
                </div>
                {activityLogs.length === 0 ? (
                  <div className="text-[8px] text-slate-600 condensed">{t('coord.no_activity')}</div>
                ) : activityLogs.map((log, i) => (
                  <div
                    key={log.id ?? i}
                    className="flex gap-2 text-[9px] py-0.5 border-b border-[#1f3020]/30 last:border-0"
                  >
                    <span className="text-slate-400 shrink-0">
                      {log.action === 'DOCK_UPDATE' ? t('coord.activity_update') :
                        log.action === 'SORTI' ? t('coord.activity_sorti') :
                          log.action === 'DIESEL' ? t('coord.activity_diesel') :
                            log.action}
                    </span>
                    {log.dockNumber && (
                      <span className="text-white shrink-0">P.{log.dockNumber}</span>
                    )}
                    {log.trailerNumber && (
                      <span className="text-amber-400 shrink-0">Rem.{log.trailerNumber}</span>
                    )}
                    {log.details && (
                      <span className="text-slate-500 truncate">
                        {log.details
                          .replace(', Temp:', '')
                          .replace('Status: ', '')
                          .replace('Ocupado', t('portes.occupe').replace('🔴 ', ''))
                          .replace('Libre', '✅ Libre')
                          .replace('EnDechargement', t('portes.en_dechargement').replace('🟡 ', ''))
                          .replace('AContinuer', t('portes.a_continuer_status').replace('🔄 ', ''))
                          .replace('EnRoute', 'En route')
                          .replace('SortiPending', t('portes.sorti').replace('✅ ', ''))
                          .replace('Brise', t('portes.probleme'))
                          .replace('EnReparation', 'En réparation')
                        }
                      </span>
                    )}
                  </div>
                ))}
              </div>

            </div>

            {/* ── SIDEBAR EDITOR ── */}
            {selected && (
              <div
                className="w-[300px] border-l border-[#1f3020] bg-[#0f1a14] flex flex-col overflow-hidden"
                style={{ height: 'calc(100vh - 142px)' }}
              >
                <div className="flex items-center justify-between px-3 py-2 bg-[#162010] border-b border-[#1f3020] shrink-0">
                  <span className="condensed text-[11px] font-bold uppercase tracking-widest text-slate-400">
                    P.{selected.dockNumber} — {t('coord.edit_door')}
                  </span>
                  <button
                    className="text-slate-500 hover:text-white text-lg leading-none"
                    onClick={() => setSelected(null)}
                  >×</button>
                </div>
                <div className="flex-1 overflow-y-auto">
                  <DockEditor
                    key={selected.dockNumber}
                    dock={selected}
                    onSave={async (n, data) => {
                      const updated = await updateDock(n, data)
                      setSelected(updated)
                      setTimeout(() => setSelected(null), 800)
                    }}
                    onSorti={async (data) => { await sorti(data) }}
                    onAlert={(msg) => showToast(`🔔 Alerte: ${msg}`)}
                    onToast={showToast}
                  />
                </div>
              </div>
            )}

          </div>
        )}

      </div>
      {ToastEl}
    </div>
  )
}