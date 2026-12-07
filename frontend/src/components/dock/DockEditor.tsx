import { useState } from 'react'
import { clsx } from 'clsx'
import type { Dock, UpdateDockRequest, SortiRequest, TemperatureType, DockStatus, PatioEntry } from '../../types'
import { TempBadge } from '../shared'
import { patioApi } from '../../services/api'
import { useTranslation } from 'react-i18next'

interface DockEditorProps {
  dock: Dock
  onSave: (dockNumber: number, data: UpdateDockRequest) => Promise<Dock | void>
  onSorti: (data: SortiRequest) => Promise<void>
  onAlert: (msg: string) => void
  onToast: (msg: string) => void
}

const TEMP_PRESETS: { key: TemperatureType; icon: string; name: string; deg: string; color: string }[] = [
  { key: 'MultiANorm', icon: '🥬❄️', name: 'Multi-temp A', deg: '+34 | -10', color: 'border-emerald-400/60 bg-emerald-400/10' },
  { key: 'MultiAInv', icon: '❄️🥬', name: 'Multi-temp A Inv.', deg: '-10 | +34', color: 'border-sky-400/60 bg-sky-400/10' },
  { key: 'MultiBNorm', icon: '🌡️❄️', name: 'Multi-temp B', deg: '+40 | -10', color: 'border-orange-400/60 bg-orange-400/10' },
  { key: 'MultiBInv', icon: '❄️🌡️', name: 'Multi-temp B Inv.', deg: '-10 | +40', color: 'border-orange-300/60 bg-orange-300/10' },
  { key: 'F75', icon: '🌡️', name: '75°F', deg: '75°F', color: 'border-yellow-400/60 bg-yellow-400/10' },
  { key: 'Familiprix', icon: '💊', name: 'Familiprix', deg: 'Méd.', color: 'border-pink-400/60 bg-pink-400/10' },
  { key: 'Colis', icon: '📦', name: 'Colis', deg: 'Ambiant', color: 'border-amber-400/60 bg-amber-400/10' },
  { key: 'Custom', icon: '🌡️', name: 'Personnalisée', deg: 'Saisie libre', color: 'border-purple-400/60 bg-purple-400/10' },
]


const CONTENTS = ['RPP Sobeys', 'RPP Metro', 'Provigo', 'Jean Coutu', 'Familiprix', 'Cascades', 'ED Direct', 'Amazon', 'UPS', 'Charest']

const ALERT_PRESETS = [
  { key: 'eteindre', label: '⛔ Éteindre le réfrigérateur', sub: 'Avant de déplacer' },
  { key: 'temp', label: '🌡️ Surveiller la température', sub: 'Vérifier avant départ' },
  { key: 'delai', label: '⏱️ Attendre avant de déplacer', sub: '' },
]

export function DockEditor({ dock, onSave, onSorti, onAlert, onToast }: DockEditorProps) {
  const [trailerNumber, setTrailerNumber] = useState(dock.trailerNumber ?? '')
  const [content, setContent] = useState(dock.content ?? '')
  const [status, setStatus] = useState<DockStatus>(dock.status)
  const [tempType, setTempType] = useState<TemperatureType | undefined>(dock.temperatureType)
  const [customTemp, setCustomTemp] = useState(dock.customTemperature ?? '')
  const [notes, setNotes] = useState(dock.notes ?? '')
  const [customMsg, setCustomMsg] = useState('')
  const [showSorti, setShowSorti] = useState(false)
  const [saving, setSaving] = useState(false)
  const { t } = useTranslation()

  const STATUS_OPTIONS: { key: DockStatus; label: string }[] = [
    { key: 'Ocupado',        label: t('portes.occupe') },
    { key: 'EnDechargement', label: t('portes.en_dechargement') },
    { key: 'AContinuer',     label: t('portes.a_continuer_status') },
    { key: 'EnRoute',        label: '🚛 En route' },
    { key: 'SortiPending',   label: t('portes.sorti') },
    { key: 'Brise',          label: '⚠️ ' + t('portes.probleme') },
    { key: 'Libre',          label: '✅ Libre' },
  ]



  // Patio selector
  const [showPatioSelector, setShowPatioSelector] = useState(false)
  const [patioEntries, setPatioEntries] = useState<PatioEntry[]>([])
  const [loadingPatio, setLoadingPatio] = useState(false)

  // Agregar al patio (coordinador)
  const [showAddToPatio, setShowAddToPatio] = useState(false)
  const [patioRem, setPatioRem] = useState('')
  const [patioCont, setPatioCont] = useState('')
  const [patioTemp, setPatioTemp] = useState<TemperatureType | ''>('')
  const [patioEtat, setPatioEtat] = useState<'Vide' | 'Charge' | 'AContinuer'>('Charge')
  const [patioDiesel, setPatioDiesel] = useState(false)
  const [savingPatio, setSavingPatio] = useState(false)
  const [autreContent, setAutreContent] = useState('')


  const loadPatio = async () => {
    setLoadingPatio(true)
    try {
      const entries = await patioApi.getCurrent()
      setPatioEntries(entries)
    } catch {
      onToast('⚠️ Erreur chargement patio')
    } finally {
      setLoadingPatio(false)
    }
  }

  const openPatioSelector = () => {
    setShowPatioSelector(true)
    loadPatio()
  }

  const selectFromPatio = (entry: PatioEntry) => {
    setTrailerNumber(entry.trailerNumber)
    if (entry.content) setContent(entry.content)
    if (entry.temperatureType) setTempType(entry.temperatureType)
    setStatus('EnRoute')
    setShowPatioSelector(false)
    onToast(`🚛 Rem.${entry.trailerNumber} → En route vers P.${dock.dockNumber}`)
  }

  const handleAddToPatio = async () => {
    if (!patioRem) { onToast('⚠️ Entrez un numéro de remorque'); return }
    setSavingPatio(true)
    try {
      await patioApi.add({
        trailerNumber: patioRem,
        status: patioEtat,
        content: patioCont || undefined,
        temperatureType: (patioTemp || undefined) as TemperatureType | undefined,
        needsDiesel: patioDiesel,
      })
      onToast(`✅ Rem.${patioRem} ajouté au patio`)
      setPatioRem(''); setPatioCont(''); setPatioTemp(''); setPatioDiesel(false)
      setShowAddToPatio(false)
      if (showPatioSelector) loadPatio()
    } catch {
      onToast('⚠️ Erreur — réessayez')
    } finally {
      setSavingPatio(false)
    }
  }

  // ── Sauvegarder — affiche le message du serveur si 409 ───────────────────
  const handleSave = async () => {
    setSaving(true)
    try {
      // Si hay remolque y estado es Libre → automáticamente Ocupado
      const effectiveStatus = (trailerNumber && status === 'Libre') ? 'Ocupado' : status

      await onSave(dock.dockNumber, {
        trailerNumber: trailerNumber || undefined,
        content: content === '__autre__' ? (autreContent || undefined) : (content || undefined),
        status: effectiveStatus,
        temperatureType: tempType,
        customTemperature: tempType === 'Custom' ? customTemp : undefined,
        notes: notes || undefined,
      })
      onToast(`💾 P.${dock.dockNumber} sauvegardé`)
    } catch (err: any) {
      const msg = err?.response?.data?.message ?? '⚠️ Erreur — réessayez'
      onToast(`🚫 ${msg}`)
    } finally {

      setSaving(false)
    }
  }

  // ── SORTI — affiche le message du serveur si erreur ──────────────────────
  const handleSorti = async (destination: SortiRequest['destination']) => {
    try {
      // Verificar si el remolque ya está en el patio
      const API = import.meta.env.VITE_API_URL ?? ''
      const token = localStorage.getItem('qt_token')
      const patioRes = await fetch(`${API}/patio`, {
        headers: token ? { Authorization: `Bearer ${token}` } : {},
      })
      const patioItems = await patioRes.json()
      const existing = patioItems.find((p: any) =>
        p.trailerNumber === trailerNumber
      )


      if (existing) {
        const STATUS_FR: Record<string, string> = {
          Vide: 'VIDE', Charge: 'CHARGÉ', AContinuer: 'À CONTINUER', Garage: 'GARAGE'
        }
        const confirm = window.confirm(
          `⚠️ Rem.${trailerNumber} est déjà dans le patio (${STATUS_FR[existing.status] ?? existing.status}).\n\nVoulez-vous le déplacer quand même? Il sera remplacé.`
        )
        if (!confirm) return
      }

      await onSorti({ dockNumber: dock.dockNumber, trailerNumber, destination })
      onToast(`✅ Rem.${trailerNumber} → ${destination.toUpperCase()}`)
      setShowSorti(false)
    } catch (err: any) {
      const msg = err?.response?.data?.message ?? '⚠️ Erreur SORTI — réessayez'
      onToast(`🚫 ${msg}`)
    }

  }

  if (dock.isSpecial) {
    return (
      <div className="p-4 text-center text-slate-500">
        <div className="text-3xl mb-2">🔒</div>
        <div className="condensed font-bold text-sm">{dock.specialLabel}</div>
        <div className="text-xs mt-1">{t('dock.fixed_door')}</div>
      </div>
    )
  }

  return (
    <div className="flex flex-col gap-3 p-3">

      {/* Port number */}
      <div className="condensed text-5xl font-black text-white text-center py-2
                      bg-[#162010] border border-[#1f3020] rounded-lg leading-none">
        P.{dock.dockNumber}
      </div>

      {/* Trailer number + patio button */}
      <div>
        <div className="flex items-center justify-between mb-1">
        <label className="qt-label mb-0">{t('dock.trailer_number')}</label>
          <button
            className="condensed text-[9px] font-bold uppercase tracking-wider text-cyan-400
                       border border-[#1a7a4a]/30bg-cyan-400/5 px-2 py-0.5 rounded
                       hover:bg-cyan-400/15 transition-colors"
            onClick={openPatioSelector}
          >
          {t('dock.from_patio')}
          </button>
        </div>
        <input
          className="qt-input tracking-widest text-center text-xl"
          value={trailerNumber}
          onChange={e => setTrailerNumber(e.target.value.toUpperCase())}
          placeholder="635"
        />
      </div>

      {/* PATIO SELECTOR */}
      {showPatioSelector && (
        <div className="bg-[#162010] border border-[#1a7a4a]/30rounded-lg overflow-hidden">
          <div className="flex items-center justify-between px-3 py-2 bg-cyan-400/10 border-b border-cyan-400/20">
            <span className="condensed text-[10px] font-bold uppercase tracking-widest text-cyan-400">
            {t('dock.from_patio')}
            </span>
            <div className="flex gap-2 items-center">
              <button
                className="condensed text-[9px] font-bold text-emerald-400 border border-emerald-400/30
                           bg-emerald-400/5 px-2 py-0.5 rounded hover:bg-emerald-400/15"
                onClick={() => setShowAddToPatio(v => !v)}
              >
                {t('dock.add')}
              </button>
              <button
                className="text-slate-500 hover:text-white text-base leading-none px-1"
                onClick={() => { setShowPatioSelector(false); setShowAddToPatio(false) }}
              >
                ✕
              </button>
            </div>
          </div>

          {/* Formulaire ajout rapide */}
          {showAddToPatio && (
            <div className="px-3 py-2 border-b border-cyan-400/10 bg-emerald-400/5">
              <div className="flex gap-2 mb-2">
                <input
                  className="qt-input flex-1 text-xs"
                  placeholder={t('dock.trailer_number')}
                  value={patioRem}
                  onChange={e => setPatioRem(e.target.value.toUpperCase())}
                />
                <input
                  className="qt-input flex-1 text-xs"
                  placeholder={t('dock.content')}
                  value={patioCont}
                  onChange={e => setPatioCont(e.target.value)}
                />
              </div>
              <div className="flex gap-2 mb-2">
                <select
                  className="qt-input flex-1 text-xs"
                  value={patioEtat}
                  onChange={e => setPatioEtat(e.target.value as any)}
                >
                  <option value="Vide">{t('patio_page.stat_vide')}</option>
                  <option value="Charge">{t('patio_page.stat_charge')}</option>
                  <option value="AContinuer">{t('patio_page.stat_continue')}</option>
                </select>
                <label className="flex items-center gap-1 text-[10px] text-slate-400 cursor-pointer">
                  <input type="checkbox" checked={patioDiesel} onChange={e => setPatioDiesel(e.target.checked)} />
                  Diesel
                </label>
              </div>
              <button
                className="qt-btn-primary w-full py-1 text-xs"
                onClick={handleAddToPatio}
                disabled={savingPatio}
              >{savingPatio ? '...' : `✅ ${t('dock.add_to_patio')}`}
              </button>
            </div>
          )}

          {/* Lista de remorques */}
          <div className="max-h-48 overflow-y-auto">
            {loadingPatio ? (
              <div className="text-center text-slate-500 text-xs py-4">{t('coord.loading')}</div>
            ) : patioEntries.length === 0 ? (
              <div className="text-center text-slate-500 text-xs py-4">{t('patio.empty').split('—')[0].trim()}</div>
            ) : (
              patioEntries.map(entry => (
                <button
                  key={entry.id}
                  onClick={() => selectFromPatio(entry)}
                  className="w-full flex items-center justify-between px-3 py-2
                             hover:bg-[#1a7a4a]/10 border-b border-[#1f3020]/50
                             transition-colors text-left"
                >
                  <span className="condensed font-bold text-white text-sm tracking-wider">
                    {entry.trailerNumber}
                  </span>
                  <span className="text-[10px] text-slate-400">{entry.content ?? '—'}</span>
                  <span className={clsx('condensed text-[9px] font-bold px-1.5 py-0.5 rounded',
                    entry.status === 'Vide' ? 'bg-slate-500/20 text-slate-400' :
                      entry.status === 'Charge' ? 'bg-blue-500/20 text-blue-400' :
                        entry.status === 'AContinuer' ? 'bg-purple-500/20 text-purple-400' :
                          'bg-slate-500/20 text-slate-400'
                  )}>
                    {entry.status}
                  </span>
                </button>
              ))
            )}
          </div>
        </div>
      )}

      {/* Content */}
      <div>
      <label className="qt-label">{t('dock.content')}</label>
        <select
          className="qt-input"
          value={content}
          onChange={e => setContent(e.target.value)}
        >
          <option value="">{t('dock.select_content')}</option>
          {CONTENTS.map(c => <option key={c} value={c}>{c}</option>)}
          <option value="__autre__">{t('dock.other_content')}</option>
        </select>
        {content === '__autre__' && (
          <input
            className="qt-input mt-1 text-sm"
            placeholder="Saisir le contenu..."
            value={autreContent}
            onChange={e => setAutreContent(e.target.value)}
          />
        )}
      </div>

      {/* Status */}
      <div>
      <label className="qt-label">{t('dock.status')}</label>
        <div className="grid grid-cols-2 gap-1.5">
          {STATUS_OPTIONS.map(opt => (
            <button
              key={opt.key}
              onClick={() => setStatus(opt.key)}
              className={clsx(
                'condensed text-[10px] font-bold py-1.5 px-2 rounded border transition-all',
                status === opt.key
                  ? 'border-cyan-400 bg-cyan-400/20 text-cyan-300'
                  : 'border-[#1f3020] bg-[#162010] text-slate-400 hover:border-slate-500'
              )}
            >
              {opt.label}
            </button>
          ))}
        </div>
      </div>

      {/* Température */}
      <div>
      <label className="qt-label">{t('dock.temperature')}</label>
        <div className="grid grid-cols-1 gap-1">
          {TEMP_PRESETS.map(t => (
            <button
              key={t.key}
              onClick={() => setTempType(prev => prev === t.key ? undefined : t.key)}
              className={clsx(
                'flex items-center gap-2 px-2 py-1.5 rounded border text-left transition-all',
                tempType === t.key ? t.color + ' opacity-100' : 'border-[#1f3020] bg-transparent opacity-60 hover:opacity-90'
              )}
            >
              <span>{t.icon}</span>
              <span className="condensed text-[10px] font-bold text-white">{t.name}</span>
              <span className="ml-auto text-[9px] text-slate-400">{t.deg}</span>
            </button>
          ))}
        </div>
        {tempType === 'Custom' && (
          <input
            className="qt-input mt-1.5 text-sm"
            value={customTemp}
            onChange={e => setCustomTemp(e.target.value)}
            placeholder="+7°C Familiprix"
          />
        )}
        {tempType && <div className="mt-1"><TempBadge type={tempType} custom={customTemp} /></div>}
      </div>

      {/* Notes */}
      <div>
      <label className="qt-label">{t('dock.notes')}</label>
        <textarea
          className="qt-input text-xs resize-none"
          rows={2}
          value={notes}
          onChange={e => setNotes(e.target.value)}
          placeholder="Problème bruyant..."
        />
      </div>

      {/* Guardar */}
      <button className="qt-btn-primary w-full py-2" onClick={handleSave} disabled={saving}>
      {saving ? '...' : t('dock.save')}
      </button>

      {dock.status !== 'Libre' && (
        <>
          <button className="qt-btn-success w-full py-2" onClick={() => setShowSorti(v => !v)}>
          {t('dock.mark_sorti')}
          </button>

          {showSorti && (
            <div className="bg-[#162010] border border-[#1f3020] rounded-lg p-3">
              <div className="condensed text-[8px] text-slate-500 uppercase tracking-widest text-center mb-3">
              {t('dock.where_trailer')}
              </div>
              <div className="grid grid-cols-2 gap-2">
                {[
                  { dest: 'vide' as const,     icon: '🅿️', label: t('portes.patio_vide'),  sub: t('portes.decharge') },
                  { dest: 'charge' as const,   icon: '📦', label: t('portes.patio_charge'), sub: t('portes.pret_partir') },
                  { dest: 'continuer' as const,icon: '🔄', label: t('portes.a_continuer'),  sub: t('portes.reprendre') },
                  { dest: 'garage' as const,   icon: '🔧', label: t('portes.garage'),       sub: t('portes.probleme') },
                ].map(o => (
                
                  <button key={o.dest} onClick={() => handleSorti(o.dest)}
                    className={clsx('border rounded-lg p-2 text-center cursor-pointer transition-all hover:brightness-125',
                      o.dest === 'continuer' ? 'border-purple-500/40 bg-purple-500/5' :
                        o.dest === 'garage' ? 'border-red-500/40 bg-red-500/5' :
                          'border-[#1f3020] bg-[#162010]')}>
                    <div className="text-xl">{o.icon}</div>
                    <div className="condensed text-[10px] font-bold text-white">{o.label}</div>
                    <div className="text-[8px] text-slate-500">{o.sub}</div>
                  </button>
                ))}
              </div>
            </div>
          )}
        </>
      )}

    </div>
  )
}