import { useState } from 'react'
import { clsx } from 'clsx'
import { useDock } from '../hooks/useDock'
import { DockEditor } from '../components/dock/DockEditor'
import { useToast } from '../components/shared'
import type { Dock } from '../types'

const STATUS_CFG: Record<string, { label: string; color: string; dot: string }> = {
    Libre: { label: 'Libre', color: 'text-emerald-400', dot: 'bg-emerald-400' },
    Ocupado: { label: 'Occupé', color: 'text-red-400', dot: 'bg-red-500' },
    EnDechargement: { label: 'Déchargement', color: 'text-amber-400', dot: 'bg-amber-400 animate-pulse' },
    AContinuer: { label: 'À Continuer', color: 'text-purple-400', dot: 'bg-purple-400' },
    EnRoute: { label: 'En route 🚛', color: 'text-cyan-400', dot: 'bg-cyan-400 animate-pulse' },
    SortiPending: { label: 'Sorti en cours', color: 'text-orange-400', dot: 'bg-orange-400 animate-pulse' },
    EnReparation: { label: 'En réparation', color: 'text-red-500', dot: 'bg-red-600' },
    Special: { label: 'Fixe', color: 'text-blue-400', dot: 'bg-blue-400' },
}

type FilterType = 'actives' | 'toutes' | 'libres'

export default function CoordPortesTab() {
    const { docks, loading, updateDock, sorti } = useDock()
    const [selected, setSelected] = useState<Dock | null>(null)
    const [filter, setFilter] = useState<FilterType>('actives')
    const { show: showToast, ToastEl } = useToast()

    if (loading) {
        return (
            <div className="flex items-center justify-center py-10 text-slate-500 condensed text-xs tracking-widest">
                Chargement...
            </div>
        )
    }

    const filteredDocks = docks.filter(d => {
        if (filter === 'actives') return !['Libre', 'Special'].includes(d.status)
        if (filter === 'libres') return d.status === 'Libre'
        return true
    }).sort((a, b) => a.dockNumber - b.dockNumber)

    const activesCount = docks.filter(d => !['Libre', 'Special'].includes(d.status)).length

    return (
        <div className="flex flex-col h-full overflow-hidden">

            {/* ── Filtres — fijo ── */}
            <div className="flex gap-1 px-3 py-2 bg-[#162010] border-b border-[#1c3a60] shrink-0">
                {([
                    { key: 'actives', label: `Actives (${activesCount})` },
                    { key: 'toutes', label: 'Toutes' },
                    { key: 'libres', label: 'Libres' },
                ] as { key: FilterType; label: string }[]).map(f => (
                    <button
                        key={f.key}
                        onClick={() => setFilter(f.key)}
                        className={clsx(
                            'flex-1 py-1.5 condensed text-[10px] font-bold uppercase tracking-wider rounded transition-colors',
                            filter === f.key
                                ? 'bg-cyan-500/20 text-cyan-400 border border-cyan-500/40'
                                : 'text-slate-500 border border-transparent hover:text-white'
                        )}
                    >
                        {f.label}
                    </button>
                ))}
            </div>

            {/* ── Editor inline — fijo cuando está abierto, max 50% altura ── */}
            {selected && (
                <div className="shrink-0 border-b border-[#1c3a60] bg-[#0f1a14] overflow-y-auto" style={{ maxHeight: '50vh' }}>
                    <div className="flex items-center justify-between px-3 py-2 bg-[#162010] border-b border-[#1c3a60] sticky top-0 z-10">
                        <span className="condensed text-[11px] font-bold uppercase tracking-widest text-cyan-400">
                            P.{selected.dockNumber} — Éditer
                        </span>
                        <button
                            className="text-slate-500 hover:text-white text-lg leading-none"
                            onClick={() => setSelected(null)}
                        >×</button>
                    </div>
                    <DockEditor
                        key={selected.dockNumber}
                        dock={selected}
                        onSave={async (n, data) => {
                            const updated = await updateDock(n, data)
                            setSelected(null)
                            showToast(`✅ P.${n} mis à jour`)
                            return updated
                        }}
                        onSorti={async (data) => {
                            await sorti(data)
                            setSelected(null)
                            showToast(`🚛 SORTI enregistré · P.${data.dockNumber}`)
                        }}
                        onAlert={(msg) => showToast(`🔔 Alerte: ${msg}`)}
                        onToast={showToast}
                    />
                </div>
            )}

            {/* ── Lista de portes — siempre scrollable ── */}
            <div className="flex-1 overflow-y-auto p-2 flex flex-col gap-1 min-h-0">
                {filteredDocks.length === 0 && (
                    <div className="text-center py-8 text-slate-600 condensed text-xs uppercase tracking-widest">
                        Aucune porte
                    </div>
                )}
                {filteredDocks.map(dock => {
                    const cfg = STATUS_CFG[dock.status] ?? STATUS_CFG.Libre
                    const isActive = selected?.dockNumber === dock.dockNumber

                    return (
                        <div
                            key={dock.id}
                            onClick={() => setSelected(isActive ? null : dock)}
                            className={clsx(
                                'flex items-center gap-3 px-3 py-2.5 rounded border cursor-pointer transition-all',
                                isActive
                                    ? 'bg-cyan-500/10 border-cyan-500/40'
                                    : 'bg-[#162010] border-[#1c3a60]  hover:border-[#1a7a4a]/30'
                            )}
                        >
                            {/* Número puerta */}
                            <div className="condensed text-2xl font-black text-white min-w-[44px] text-center">
                                P.{dock.dockNumber}
                            </div>

                            {/* Info */}
                            <div className="flex-1 min-w-0">
                                <div className="flex items-center gap-2">
                                    <span className={clsx('w-2 h-2 rounded-full flex-shrink-0', cfg.dot)} />
                                    <span className={clsx('condensed text-xs font-bold uppercase tracking-wide', cfg.color)}>
                                        {cfg.label}
                                    </span>
                                </div>
                                {dock.trailerNumber && (
                                    <div className="text-sm font-bold text-white mt-0.5">
                                        Rem. {dock.trailerNumber}
                                        {dock.content && <span className="text-slate-400 font-normal text-xs"> · {dock.content}</span>}
                                    </div>
                                )}
                                {dock.isSpecial && dock.specialLabel && (
                                    <div className="text-xs text-blue-400">{dock.specialLabel}</div>
                                )}
                            </div>

                            {/* Temp badge */}
                            {dock.temperatureType && (
                                <div className="text-lg">
                                    {dock.temperatureType === 'MultiANorm' ? '🥬❄️' :
                                        dock.temperatureType === 'MultiAInv' ? '❄️🥬' :
                                            dock.temperatureType === 'MultiBNorm' ? '🌡️❄️' :
                                                dock.temperatureType === 'MultiBInv' ? '❄️🌡️' :
                                                    dock.temperatureType === 'F75' ? '🌡️' :
                                                        dock.temperatureType === 'Familiprix' ? '💊' :
                                                            dock.temperatureType === 'Colis' ? '📦' : '🌡️'}
                                </div>
                            )}

                            {/* Chevron */}
                            <div className={clsx('text-slate-600 transition-transform', isActive && 'rotate-180')}>▼</div>
                        </div>
                    )
                })}
            </div>

            {ToastEl}
        </div>
    )
}