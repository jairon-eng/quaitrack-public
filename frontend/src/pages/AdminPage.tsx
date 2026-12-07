// frontend/src/pages/AdminPage.tsx
// ─────────────────────────────────────────────────────────────────────────────
// ADMIN PAGE — gestión de usuarios + acceso a Grille / Garage / Rapports
// Solo visible para rol Admin
// ─────────────────────────────────────────────────────────────────────────────

import { useState, useEffect } from 'react'
import { clsx } from 'clsx'
import { useToast } from '../components/shared'
import { useTranslation } from 'react-i18next'

const API = import.meta.env.VITE_API_URL ?? ''

// ── Types ────────────────────────────────────────────────────────────────────

interface AppUser {
  id: number
  userName: string
  fullName: string
  role: string
  language: string
  isActive: boolean
  createdAt: string
}

// ── Helpers ──────────────────────────────────────────────────────────────────

const ROLES = ['Admin', 'Directeur', 'Superviseur', 'Coordinateur', 'Shunter', 'Viewer']
const LANGUAGES = [
  { code: 'fr', label: '🇫🇷 Français' },
  { code: 'es', label: '🇪🇸 Español' },
  { code: 'en', label: '🇬🇧 English' },
]

const ROLE_COLORS: Record<string, string> = {
  Admin: 'text-red-400 bg-red-900/20 border-red-700/30',
  Directeur: 'text-purple-400 bg-purple-900/20 border-purple-700/30',
  Superviseur: 'text-blue-400 bg-blue-900/20 border-blue-700/30',
  Coordinateur: 'text-cyan-400 bg-cyan-900/20 border-cyan-700/30',
  Shunter: 'text-amber-400 bg-amber-900/20 border-amber-700/30',
  Viewer: 'text-slate-400 bg-slate-900/20 border-slate-700/30',
}

function RoleBadge({ role }: { role: string }) {
  return (
    <span className={clsx('condensed text-[8px] font-bold px-1.5 py-0.5 rounded uppercase tracking-wider border', ROLE_COLORS[role] ?? ROLE_COLORS.Viewer)}>
      {role}
    </span>
  )
}

// ── User Form Modal ───────────────────────────────────────────────────────────

interface UserFormProps {
  user?: AppUser | null
  token: string | null
  onSave: (u: AppUser) => void
  onClose: () => void
}

function UserFormModal({ user, token, onSave, onClose }: UserFormProps) {
  const isEdit = !!user
  const [fullName, setFullName] = useState(user?.fullName ?? '')
  const [userName, setUserName] = useState(user?.userName ?? '')
  const [password, setPassword] = useState('')
  const [role, setRole] = useState(user?.role ?? 'Shunter')
  const [language, setLanguage] = useState(user?.language ?? 'fr')
  const [isActive, setIsActive] = useState(user?.isActive ?? true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const { t } = useTranslation()

  const handleSave = async () => {
    if (!fullName.trim()) { setError('Nom complet requis'); return }
    if (!isEdit && !userName.trim()) { setError('Nom utilisateur requis'); return }
    if (!isEdit && !password.trim()) { setError('Mot de passe requis'); return }

    setSaving(true)
    setError('')
    try {
      const url = isEdit ? `${API}/users/${user!.id}` : `${API}/users`
      const method = isEdit ? 'PUT' : 'POST'
      const body = isEdit
        ? { fullName, role, language, isActive, password: password || undefined }
        : { fullName, userName, password, role, language }

      const r = await fetch(url, {
        method,
        headers: {
          'Content-Type': 'application/json',
          ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
        body: JSON.stringify(body),
      })

      if (!r.ok) {
        const err = await r.json().catch(() => ({}))
        setError(err.message ?? `Erreur ${r.status}`)
        return
      }

      const saved: AppUser = await r.json()
      onSave(saved)
    } catch {
      setError('Erreur réseau — réessayez')
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="fixed inset-0 bg-black/70 z-50 flex items-center justify-center p-4">
      <div className=" bg-[#162010]
 border border-[#1f3020]
 rounded-xl p-5 w-full max-w-sm flex flex-col gap-4">
        <div className="flex items-center justify-between">
          <div className="condensed text-base font-black text-white uppercase tracking-wider">
            {isEdit ? t('admin.modal_edit') : t('admin.modal_create')}
          </div>
          <button onClick={onClose} className="text-slate-500 hover:text-white text-lg">✕</button>
        </div>

        {error && (
          <div className="text-xs text-red-400 bg-red-900/20 border border-red-700/30 rounded px-3 py-2">
            ⚠️ {error}
          </div>
        )}

        <div className="flex flex-col gap-3">
          <div>
            <label>{t('admin.field_fullname')}</label>
            <input value={fullName} onChange={e => setFullName(e.target.value)}
              className="qt-input" placeholder="Marie Tremblay" />
          </div>

          {!isEdit && (
            <div>
              <label>{t('admin.field_username')}</label>
              <input value={userName} onChange={e => setUserName(e.target.value.toLowerCase())}
                className="qt-input" placeholder="lgagnon" />
            </div>
          )}

          <div>
            <label>{isEdit ? t('admin.field_password_edit') : t('admin.field_password')}</label>
            <input type="password" value={password} onChange={e => setPassword(e.target.value)}
              className="qt-input" placeholder="••••••••" />
          </div>

          <div>
            <label>{t('admin.field_role')}</label>
            <div className="grid grid-cols-3 gap-1">
              {ROLES.map(r => (
                <button key={r} onClick={() => setRole(r)}
                  className={clsx('qt-btn text-[9px] py-1.5', role === r && 'bg-[#1a7a4a]/20 border-[#1a7a4a] text-[#a3e635]')}>
                  {r}
                </button>
              ))}
            </div>
          </div>

          <div>
            <label>{t('admin.field_lang')}</label>
            <div className="grid grid-cols-2 gap-1">
              {LANGUAGES.map(l => (
                <button key={l.code} onClick={() => setLanguage(l.code)}
                  className={clsx('qt-btn text-[9px] py-1.5', language === l.code && 'bg-[#1a7a4a]/20 border-[#1a7a4a] text-[#a3e635]')}>
                  {l.label}
                </button>
              ))}
            </div>
          </div>

          {isEdit && (
            <div className="flex items-center gap-2">
              <button onClick={() => setIsActive(!isActive)}
                className={clsx('w-10 h-5 rounded-full transition-colors relative', isActive ? 'bg-emerald-500' : 'bg-slate-700')}>
                <span className={clsx('absolute top-0.5 w-4 h-4 rounded-full bg-white transition-all', isActive ? 'left-5' : 'left-0.5')} />
              </button>
              <span>{isActive ? t('admin.status_active') : t('admin.status_inactive')}</span>
            </div>
          )}
        </div>

        <div className="flex gap-2 mt-1">
          <button onClick={handleSave} disabled={saving}
            className="flex-1 py-2.5 bg-red-600 hover:bg-red-500 disabled:opacity-40 condensed text-xs font-black uppercase tracking-wider text-white rounded-lg transition-colors">
            {saving ? '...' : isEdit ? t('admin.btn_save') : t('admin.btn_create')}
          </button>
          <button onClick={onClose}
            className="px-4 py-2.5 bg-[#162010]
 hover:bg-[#1f3020]
condensed text-xs font-bold uppercase tracking-wider text-slate-400 rounded-lg transition-colors">
            {t('admin.btn_cancel')}
          </button>
        </div>
      </div>
    </div>
  )
}

// ── Users Tab ─────────────────────────────────────────────────────────────────

function UsersTab({ token }: { token: string | null }) {
  const { show: showToast, ToastEl } = useToast()
  const [users, setUsers] = useState<AppUser[]>([])
  const [loading, setLoading] = useState(true)
  const [showForm, setShowForm] = useState(false)
  const [editUser, setEditUser] = useState<AppUser | null>(null)
  const [filter, setFilter] = useState('')
  const { t } = useTranslation()

  const load = async () => {
    try {
      const r = await fetch(`${API}/users`, {
        headers: token ? { Authorization: `Bearer ${token}` } : {},
      })
      setUsers(await r.json())
    } catch { showToast('⚠️ Erreur chargement') }
    finally { setLoading(false) }
  }

  useEffect(() => { load() }, [])

  const handleSave = (u: AppUser) => {
    setUsers(prev => {
      const exists = prev.find(x => x.id === u.id)
      return exists ? prev.map(x => x.id === u.id ? u : x) : [u, ...prev]
    })
    showToast(editUser ? `✅ ${u.fullName} modifié` : `✅ ${u.fullName} créé`)
    setShowForm(false)
    setEditUser(null)
  }

  const handleDeactivate = async (u: AppUser) => {
    if (!confirm(`Désactiver ${u.fullName}?`)) return
    try {
      await fetch(`${API}/users/${u.id}`, {
        method: 'DELETE',
        headers: token ? { Authorization: `Bearer ${token}` } : {},
      })
      setUsers(prev => prev.map(x => x.id === u.id ? { ...x, isActive: false } : x))
      showToast(`⚠️ ${u.fullName} désactivé`)
    } catch { showToast('⚠️ Erreur') }
  }

  const filtered = users.filter(u =>
    u.fullName.toLowerCase().includes(filter.toLowerCase()) ||
    u.userName.toLowerCase().includes(filter.toLowerCase()) ||
    u.role.toLowerCase().includes(filter.toLowerCase())
  )

  const grouped = ROLES.map(role => ({
    role,
    users: filtered.filter(u => u.role === role),
  })).filter(g => g.users.length > 0)

  return (
    <div className="flex flex-col gap-3">
      {ToastEl}

      {/* Header actions */}
      <div className="flex gap-2">
        <input placeholder={t('admin.search')}
          value={filter} onChange={e => setFilter(e.target.value)}
          className="flex-1 bg-[#162010]
border border-[#1f3020]
 rounded px-3 py-2 text-xs text-white placeholder-slate-600 focus:outline-none focus:border-red-500"
        />
        <button onClick={() => { setEditUser(null); setShowForm(true) }}
          className="qt-btn-danger text-xs px-4 py-2 whitespace-nowrap">
          {t('admin.new_user')}
        </button>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-3 gap-2">
        {[
          { label: t('admin.total'), value: users.length, color: 'text-white' },
          { label: t('admin.active'), value: users.filter(u => u.isActive).length, color: 'text-emerald-400' },
          { label: t('admin.inactive'), value: users.filter(u => !u.isActive).length, color: 'text-red-400' },

        ].map(s => (
          <div key={s.label} className="qt-card p-3 text-center">
            <div className={clsx('condensed text-2xl font-black', s.color)}>{s.value}</div>
            <div className="text-[9px] text-slate-500 uppercase tracking-wider">{s.label}</div>
          </div>
        ))}
      </div>

      {loading && (
        <div className="text-center py-8 ...">
          {t('admin.loading')}
        </div>
      )}

      {/* Users grouped by role */}
      {!loading && grouped.map(({ role, users: roleUsers }) => (
        <div key={role} className="qt-card overflow-visible">
          <div className="px-3 py-2 bg-[#162010]
 border-b border-[#1f3020]
 flex items-center justify-between">
            <div className="flex items-center gap-2">
              <RoleBadge role={role} />
              <span className="mono text-[9px] text-slate-500">{roleUsers.length}</span>
            </div>
          </div>
          <div className="divide-y divide-[#1f3020]/40">
            {roleUsers.map(u => (
              <div key={u.id} className={clsx('px-3 py-3 flex items-center gap-3', !u.isActive && 'opacity-40')}>
                <div className="w-9 h-9 rounded-full bg-[#162010]
 border border-[#1f3020]
 flex items-center justify-center condensed text-sm font-black text-white shrink-0">
                  {u.fullName.split(' ').map(n => n[0]).join('').toUpperCase().slice(0, 2)}
                </div>
                <div className="flex-1 min-w-0">
                  <div className="flex items-center gap-2">
                    <span className="condensed text-sm font-bold text-white">{u.fullName}</span>
                    {!u.isActive && <span className="condensed text-[8px] text-red-400 bg-red-900/20 border border-red-700/30 px-1 rounded">INACTIF</span>}
                  </div>
                  <div className="flex items-center gap-2 mt-0.5">
                    <span className="mono text-[9px] text-slate-500">@{u.userName}</span>
                    <span className="text-[9px] text-slate-600">·</span>
                    <span className="text-[9px] text-slate-500">{LANGUAGES.find(l => l.code === u.language)?.label ?? u.language}</span>
                  </div>
                </div>
                <div className="flex gap-1 shrink-0">
                  <button
                    onClick={() => { setEditUser(u); setShowForm(true) }}
                    className="qt-btn text-[9px] py-1 px-2 text-[#a3e635] border-[#a3e635]/30">
                    ✏️
                  </button>
                  {u.isActive && (
                    <button
                      onClick={() => handleDeactivate(u)}
                      className="qt-btn text-[9px] py-1 px-2 text-red-400 border-red-400/30">
                      🚫
                    </button>
                  )}
                </div>
              </div>
            ))}
          </div>
        </div>
      ))}

      {showForm && (
        <UserFormModal
          user={editUser}
          token={token}
          onSave={handleSave}
          onClose={() => { setShowForm(false); setEditUser(null) }}
        />
      )}
    </div>
  )
}

// ═════════════════════════════════════════════════════════════════════════════
// ADMIN PAGE
// ═════════════════════════════════════════════════════════════════════════════

type AdminTab = 'users'

interface AdminPageProps {
  token: string | null
}

export default function AdminPage({ token }: AdminPageProps) {
  const [tab, setTab] = useState<AdminTab>('users')
  const { t } = useTranslation()


  const TABS: { id: AdminTab; label: string; emoji: string }[] = [
    { id: 'users', label: t('admin.tab_users'), emoji: '' },
  ]

  return (
    <div className="flex flex-col h-full overflow-hidden">
      {/* Tab bar */}
      <div className="flex  bg-[#162010]
 border-b border-[#1f3020]
 shrink-0">
        {TABS.map(t => (
          <button
            key={t.id}
            onClick={() => setTab(t.id)}
            className={clsx(
              'flex-1 py-2.5 condensed text-xs font-bold uppercase tracking-wider border-b-2 transition-colors -mb-px',
              tab === t.id ? 'border-[#a3e635] text-[#a3e635]' : 'border-transparent text-slate-500 hover:text-slate-300'
            )}>
            {t.emoji} {t.label}
          </button>
        ))}
      </div>

      {/* Content */}
      <div className="flex-1 overflow-y-auto p-3">
        <UsersTab token={token} />
      </div>
    </div>
  )
}