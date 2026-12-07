import { useState, useEffect, useCallback } from 'react'
import { useTranslation } from 'react-i18next'
import { releveApi } from '../services/releveApi'
import type { RelèveNote, RelèveItem } from '../services/releveApi'
import { useDock } from '../hooks/useDock'
import { ContingencyPdfButton } from '../components/ContingencyPdfButton'

function fmtTime(iso: string) {
  return new Date(iso).toLocaleTimeString('fr-CA', { hour: '2-digit', minute: '2-digit' })
}

function turnoColor(turno: string) {
  if (turno === 'Jour') return 'text-amber-400'
  if (turno === 'Soir') return 'text-purple-400'
  return 'text-blue-400'
}

export default function RelèvePage() {
  const { t } = useTranslation()
  const { docks } = useDock()
  const [turno,   setTurno]   = useState('')
  const [notes,   setNotes]   = useState<RelèveNote[]>([])
  const [items,   setItems]   = useState<RelèveItem[]>([])
  const [loading, setLoading] = useState(true)

  const [noteInput, setNoteInput] = useState('')
  const [itemInput, setItemInput] = useState('')
  const [savingNote, setSavingNote] = useState(false)
  const [savingItem, setSavingItem] = useState(false)
  const [doneIds, setDoneIds] = useState<Set<number>>(new Set())

  const load = useCallback(async () => {
    try {
      const data = await releveApi.getCurrent()
      setTurno(data.turno)
      setNotes(data.notes)
      setItems(data.items)
    } catch { }
    finally { setLoading(false) }
  }, [])

  useEffect(() => { load() }, [load])

  const handleAddNote = async () => {
    if (!noteInput.trim()) return
    setSavingNote(true)
    try {
      const note = await releveApi.addNote(noteInput.trim())
      setNotes(prev => [note, ...prev])
      setNoteInput('')
    } catch { }
    finally { setSavingNote(false) }
  }

  const handleArchiveNote = async (id: number) => {
    try {
      await releveApi.archiveNote(id)
      setNotes(prev => prev.filter(n => n.id !== id))
    } catch { }
  }

  const handleAddItem = async () => {
    if (!itemInput.trim()) return
    setSavingItem(true)
    try {
      const item = await releveApi.addItem(itemInput.trim())
      setItems(prev => [...prev, item])
      setItemInput('')
    } catch { }
    finally { setSavingItem(false) }
  }

  const handleMarkDone = async (id: number) => {
    try {
      await releveApi.markDone(id)
      setDoneIds(prev => new Set(prev).add(id))
      setTimeout(() => {
        setItems(prev => prev.filter(i => i.id !== id))
        setDoneIds(prev => { const s = new Set(prev); s.delete(id); return s })
      }, 1500)
    } catch { }
  }

  if (loading) return (
    <div className="flex items-center justify-center h-full text-slate-500 condensed text-xs uppercase tracking-widest">
      {t('releve.loading')}
    </div>
  )

  return (
    <div className="flex flex-col h-full overflow-y-auto p-3 gap-3">

      <div className="flex items-center justify-between">
        <div>
          <div className="condensed text-[9px] uppercase tracking-widest text-slate-600">{t('releve.current_shift')}</div>
          <div className={`condensed text-lg font-black uppercase tracking-wider ${turnoColor(turno)}`}>
            {turno}
          </div>
        </div>
        <div className="text-[8px] text-slate-600 mono">
          {new Date().toLocaleDateString('fr-CA', { weekday: 'long', day: '2-digit', month: 'long' })}
        </div>
      </div>

      <div className="bg-[#162010] border border-red-900/40 rounded-lg p-3">
        <div className="condensed text-[9px] font-black uppercase tracking-widest text-red-400 mb-2">
          {t('releve.contingency_title')}
        </div>
        <div className="text-[9px] text-slate-500 mb-2">
          {t('releve.contingency_desc')}
        </div>
        <ContingencyPdfButton docks={docks} />
      </div>

      <div className="bg-[#162010] border border-[#1f3020] rounded-lg overflow-hidden">
        <div className="px-3 py-2 bg-[#162010] border-b border-[#1f3020] flex items-center justify-between">
          <div className="condensed text-[9px] font-black uppercase tracking-widest text-amber-400">
            {t('releve.notes_title')}
          </div>
          <div className="condensed text-[8px] text-slate-600 uppercase tracking-wider">
            {notes.length} {notes.length !== 1 ? t('releve.notes_count_plural', { count: notes.length }) : t('releve.notes_count', { count: notes.length })}
          </div>
        </div>

        <div className="p-2 border-b border-[#1f3020]">
          <div className="flex gap-2">
            <textarea
              value={noteInput}
              onChange={e => setNoteInput(e.target.value)}
              onKeyDown={e => e.key === 'Enter' && !e.shiftKey && (e.preventDefault(), handleAddNote())}
              placeholder={t('releve.notes_placeholder')}
              rows={2}
              className="flex-1 bg-[#0f1a14] border border-[#1f3020] rounded px-2 py-1.5 text-[10px] text-white placeholder-slate-700 focus:outline-none focus:border-amber-500/50 resize-none"
            />
            <button
              onClick={handleAddNote}
              disabled={!noteInput.trim() || savingNote}
              className="px-3 py-1.5 bg-amber-700 hover:bg-amber-600 disabled:opacity-40 rounded condensed text-[9px] font-bold uppercase tracking-wider text-white transition-colors shrink-0 self-end"
            >
              {savingNote ? t('releve.notes_posting') : t('releve.notes_post')}
            </button>
          </div>
        </div>

        <div className="p-2 flex flex-col gap-1.5">
          {notes.length === 0 ? (
            <div className="text-center py-4 text-slate-700 condensed text-[9px] uppercase tracking-widest">
              {t('releve.notes_empty')}
            </div>
          ) : notes.map(note => (
            <div key={note.id} className="bg-amber-900/10 border border-amber-800/30 rounded p-2.5 flex gap-2">
              <div className="text-amber-400 text-base shrink-0 mt-0.5">📌</div>
              <div className="flex-1 min-w-0">
                <div className="text-[10px] text-slate-200 leading-relaxed whitespace-pre-wrap">
                  {note.content}
                </div>
                <div className="flex items-center gap-2 mt-1">
                  <span className="text-[8px] text-slate-600">{note.createdByUserName}</span>
                  <span className="text-[8px] text-slate-700">·</span>
                  <span className="mono text-[8px] text-slate-600">{fmtTime(note.createdAt)}</span>
                </div>
              </div>
              <button
                onClick={() => handleArchiveNote(note.id)}
                className="shrink-0 text-slate-700 hover:text-red-400 transition-colors text-sm self-start mt-0.5"
              >
                🗑️
              </button>
            </div>
          ))}
        </div>
      </div>

      <div className="bg-[#162010] border border-[#1f3020] rounded-lg overflow-hidden">
        <div className="px-3 py-2 bg-[#162010] border-b border-[#1f3020] flex items-center justify-between">
          <div className="condensed text-[9px] font-black uppercase tracking-widest text-[#a3e635]">
            {t('releve.tasks_title')}
          </div>
          <div className="condensed text-[8px] text-slate-600 uppercase tracking-wider">
            {items.length} {items.length !== 1 ? t('releve.tasks_count_plural', { count: items.length }) : t('releve.tasks_count', { count: items.length })}
          </div>
        </div>

        <div className="p-2 border-b border-[#1f3020]">
          <div className="flex gap-2">
            <input
              value={itemInput}
              onChange={e => setItemInput(e.target.value)}
              onKeyDown={e => e.key === 'Enter' && handleAddItem()}
              placeholder={t('releve.tasks_placeholder')}
              className="flex-1 bg-[#0f1a14] border border-[#1f3020] rounded px-2 py-1.5 text-[10px] text-white placeholder-slate-700 focus:outline-none focus:border-[#1a7a4a]/50"
            />
            <button
              onClick={handleAddItem}
              disabled={!itemInput.trim() || savingItem}
              className="px-3 py-1.5 bg-[#1a7a4a] hover:bg-[#21a05e] disabled:opacity-40 rounded condensed text-[9px] font-bold uppercase tracking-wider text-white transition-colors shrink-0"
            >
              {savingItem ? t('releve.tasks_adding') : t('releve.tasks_add')}
            </button>
          </div>
        </div>

        <div className="p-2 flex flex-col gap-1">
          {items.length === 0 ? (
            <div className="text-center py-4 text-slate-700 condensed text-[9px] uppercase tracking-widest">
              {t('releve.tasks_empty')}
            </div>
          ) : items.map(item => {
            const isDone = doneIds.has(item.id)
            return (
              <div key={item.id} className={`flex items-center gap-2.5 px-2.5 py-2 rounded border transition-all ${
                isDone ? 'bg-emerald-900/20 border-emerald-700/30' : 'bg-[#0f1a14] border-[#1f3020]'
              }`}>
                <button
                  onClick={() => !isDone && handleMarkDone(item.id)}
                  disabled={isDone}
                  className={`shrink-0 w-5 h-5 rounded border-2 flex items-center justify-center transition-all ${
                    isDone ? 'border-emerald-500 bg-emerald-500' : 'border-slate-600 hover:border-[#1a7a4a]'
                  }`}
                >
                  {isDone && <span className="text-white text-[10px]">✓</span>}
                </button>
                <div className="flex-1 min-w-0">
                  <div className={`text-[10px] ${isDone ? 'line-through text-slate-600' : 'text-slate-200'}`}>
                    {item.description}
                  </div>
                  <div className="flex items-center gap-2 mt-0.5">
                    <span className="text-[8px] text-slate-600">{item.createdByUserName}</span>
                    <span className="mono text-[8px] text-slate-700">{fmtTime(item.createdAt)}</span>
                  </div>
                </div>
                {isDone && <span className="condensed text-[8px] text-emerald-400 shrink-0">{t('releve.tasks_done')}</span>}
              </div>
            )
          })}
        </div>
      </div>
    </div>
  )
}