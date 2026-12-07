import { useState, useEffect } from 'react'
import { garageApi } from '../services/api'
import { GarageStatusPill, useToast } from '../components/shared'
import type { GarageEntry } from '../types'

export default function GaragePage() {
  const [entries, setEntries] = useState<GarageEntry[]>([])
  const { show: showToast, ToastEl } = useToast()

  useEffect(() => {
    garageApi.getActive().then(setEntries).catch(console.error)
  }, [])

  const handleRetour = async (entry: GarageEntry) => {
    const updated = await garageApi.retourPatio(entry.id)
    setEntries(prev => prev.map(e => e.id === updated.id ? updated : e))
    showToast(`✅ Rem.${entry.trailerNumber} retour patio`)
  }

  return (
    <div className="flex flex-col h-full overflow-hidden">

      {/* Stats */}
      <div className="flex  bg-[#162010] border-b border-[#1f3020] shrink-0">
        {[
          { v: entries.length,                                          l: 'En garage',     c: 'text-red-400'     },
          { v: entries.filter(e => e.status === 'EnReparation').length, l: 'En réparation', c: 'text-amber-400'   },
          { v: entries.filter(e => e.status === 'AttentePieces').length,l: 'Attente pièces',c: 'text-slate-400'   },
          { v: entries.filter(e => e.status === 'Pret').length,         l: 'Prêt ✓',        c: 'text-emerald-400' },
        ].map((s, i) => (
          <div key={i} className="flex-1 px-3 py-2 border-r border-[#1f3020] last:border-0">
            <div className={`condensed text-xl font-black leading-none ${s.c}`}>{s.v}</div>
            <div className="text-[8px] text-slate-500 uppercase tracking-wider mt-0.5">{s.l}</div>
          </div>
        ))}
      </div>

      {/* Contingency banner */}
      <div className="mx-4 mt-3 p-3 bg-red-500/5 border border-red-500/20 rounded-lg flex gap-3 shrink-0">
        <span className="text-2xl">🛡️</span>
        <div className="flex-1">
          <div className="condensed text-xs font-bold text-red-400 uppercase tracking-wider mb-1">
            Plan de Contingence
          </div>
          <div className="text-xs text-slate-500 mb-2">
            Générez ce PDF au début de chaque quart. Si le système tombe, continuez avec ce PDF.
          </div>
          <button
            className="qt-btn-danger text-[10px] py-1 px-3"
            onClick={() => showToast('🛡️ PDF de contingence généré')}
          >
            🛡️ Générer PDF contingence
          </button>
        </div>
      </div>

      {/* Garage cards */}
      <div className="flex-1 overflow-y-auto p-4">
        <div className="grid grid-cols-3 gap-3">
          {entries.map(entry => (
            <div
              key={entry.id}
              className={`rounded-lg border overflow-hidden ${
                entry.status === 'Pret'
                  ? 'border-emerald-500/25 bg-emerald-500/3'
                  : 'border-red-500/18  bg-[#162010]'
              }`}
            >
              <div className="px-3 py-2 flex justify-between items-start border-b border-[#1f3020]/40">
                <div>
                  <div className={`condensed text-2xl font-black leading-none ${
                    entry.status === 'Pret' ? 'text-emerald-400' : 'text-red-400'
                  }`}>
                    {entry.trailerNumber}
                  </div>
                  <div className="mono text-[8px] text-slate-500 mt-1">{entry.daysInGarage}j</div>
                </div>
                <GarageStatusPill status={entry.status} />
              </div>
              <div className="px-3 py-2 flex flex-col gap-2">
                <div>
                  <div className="text-[8px] text-slate-500 uppercase tracking-wider">Problème</div>
                  <div className="text-xs text-white">{entry.problem}</div>
                </div>
                {entry.notes && (
                  <div className="text-[10px] text-slate-400 italic border-l-2 border-[#1f3020] pl-2">
                    {entry.notes}
                  </div>
                )}
                <div className="flex gap-2 mt-1">
                  <button
                    className="qt-btn flex-1 text-[9px] py-1"
                    onClick={() => showToast('✏️ Édition...')}
                  >
                    ✏️ Éditer
                  </button>
                  <button
                    className="qt-btn-success flex-1 text-[9px] py-1"
                    onClick={() => handleRetour(entry)}
                  >
                    ✅ Retour
                  </button>
                </div>
              </div>
            </div>
          ))}

          {entries.length === 0 && (
            <div className="col-span-3 text-center text-slate-600 condensed text-sm py-16">
              Aucun remolque en garage
            </div>
          )}
        </div>
      </div>

      {ToastEl}
    </div>
  )
}
