import { useState, useEffect } from 'react'
import { BrowserRouter, Routes, Route, NavLink, Navigate } from 'react-router-dom'
import CoordPage from './pages/CoordPage'
import ShunterPage from './pages/ShunterPage'
import RapportsPage from './pages/RapportsPage'
import LoginPage from './pages/LoginPage'
import { useClock } from './hooks/useClock'
import i18nInstance from './i18n/index'
import AdminPage from './pages/AdminPage'
import RelèvePage from './pages/RelèvePage'
import GaragePage from './pages/GaragePage'
import { PatioPage } from './pages/PatioPage'
import { LanguageSwitcher } from './components/LanguageSwitcher'
import { useTranslation } from 'react-i18next'

interface QtUser {
  userName: string
  fullName: string
  role: string
  language: string
}

export default function App() {
  const time = useClock()
  const { t } = useTranslation()  // ← aquí, al inicio
  const [token, setToken] = useState<string | null>(null)
  const [user, setUser] = useState<QtUser | null>(null)

  // Recuperar sesión guardada
  useEffect(() => {
    const savedToken = localStorage.getItem('qt_token')
    const savedUser = localStorage.getItem('qt_user')
    if (savedToken && savedUser) {
      const parsed: QtUser = JSON.parse(savedUser)
      setToken(savedToken)
      setUser(parsed)
      i18nInstance.changeLanguage(parsed.language)
      localStorage.setItem('qt_lang', parsed.language)
    }
  }, [])

  const handleLogin = (t: string, u: QtUser) => {
    setToken(t)
    setUser(u)
    i18nInstance.changeLanguage(u.language)
    localStorage.setItem('qt_lang', u.language)
  }

  const handleLogout = () => {
    localStorage.removeItem('qt_token')
    localStorage.removeItem('qt_refresh')
    localStorage.removeItem('qt_user')
    localStorage.removeItem('qt_lang')
    setToken(null)
    setUser(null)
  }

  if (!token || !user) {
    return <LoginPage onLogin={handleLogin} />
  }

  const isShunter = user.role === 'Shunter'
  const initials = user.fullName.split(' ').map(n => n[0]).join('').toUpperCase()

  return (
    <BrowserRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }}>
      <div className="h-screen bg-[#0f1a14] text-[#8aab93] flex flex-col overflow-hidden"
        style={{ paddingTop: 'env(safe-area-inset-top)' }}>

        {!isShunter && (
          <>
            {/* ── HEADER DESKTOP ── */}
            <header className="hidden md:flex bg-[#162010] border-b-2 border-[#1a7a4a] items-center px-4 gap-2 shrink-0 z-50"
              style={{ minHeight: '52px' }}>

              {/* Logo */}
              <div className="flex items-center gap-2 mr-2">
                <svg width="24" height="24" viewBox="0 0 40 40" fill="none">
                  <rect x="4" y="27" width="32" height="6" rx="2" fill="#1a7a4a" />
                  <path d="M20 7 L29 21 H23 V27 H17 V21 H11 Z" fill="#a3e635" />
                </svg>
                <span style={{ fontFamily: "'DM Sans', sans-serif", fontWeight: 800, fontSize: '16px', color: '#f0faf4', letterSpacing: '-0.3px' }}>
                  Quai<span style={{ color: '#a3e635' }}>Track</span>
                </span>
              </div>

              <div className="w-px h-6 bg-[#1f3020] mx-1" />

              <nav className="flex h-full ml-2">
                {[
                  { to: '/', label: t('nav.coordinateur') },
                  { to: '/patio', label: t('nav.patio') },
                  { to: '/rapports', label: t('nav.rapports') },
                  { to: '/releve', label: t('nav.releve') },
                  ...(user.role === 'Admin' ? [{ to: '/admin', label: t('nav.admin') }] : []),
                ].map(({ to, label }) => (
                  <NavLink key={to} to={to} end={to === '/'}
                    className={({ isActive }) =>
                      `flex items-center px-3 h-full text-xs font-bold uppercase tracking-wider border-b-2 transition-colors -mb-0.5 ${isActive
                        ? 'text-[#a3e635] border-[#a3e635]'
                        : 'text-[#8aab93] border-transparent hover:text-[#f0faf4]'
                      }`
                    }>
                    {label}
                  </NavLink>
                ))}
              </nav>

              <div className="ml-auto flex items-center gap-3">
                <div className="flex items-center gap-1 text-[#2ec97a] text-[9px] font-mono">
                  <span className="w-1.5 h-1.5 rounded-full bg-[#2ec97a] animate-pulse" />
                  {t('nav.en_direct')}
                </div>
                <span className="font-mono text-sm text-[#a3e635]">{time}</span>
                <div className="flex items-center gap-2 px-3 py-1 bg-[#0f1a14] border border-[#1f3020] rounded-full">
                  <div className="w-6 h-6 rounded-full bg-[#1a7a4a] flex items-center justify-center text-[11px] font-bold text-[#f0faf4]">
                    {initials}
                  </div>
                  <div>
                    <div className="text-[11px] font-semibold text-[#f0faf4] leading-none">{user.fullName}</div>
                    <div className="text-[8px] text-[#a3e635] uppercase tracking-wider">{user.role}</div>
                  </div>
                </div>
                <LanguageSwitcher variant="dark" />
                <button onClick={handleLogout}
                  className="text-[9px] font-bold uppercase tracking-wider text-[#8aab93] border border-[#1f3020] px-2 py-1 rounded hover:text-red-400 hover:border-red-400/50 transition-colors">
               {t('nav.quitter')}
                </button>
              </div>
            </header>

            {/* ── HEADER MÓVIL ── */}
            <header className="flex md:hidden bg-[#162010] border-b border-[#1f3020] items-center px-3 shrink-0 z-50 gap-1"
              style={{ minHeight: '48px' }}>

              <div className="flex items-center gap-1 mr-2">
                <svg width="20" height="20" viewBox="0 0 40 40" fill="none">
                  <rect x="4" y="27" width="32" height="6" rx="2" fill="#1a7a4a" />
                  <path d="M20 7 L29 21 H23 V27 H17 V21 H11 Z" fill="#a3e635" />
                </svg>
                <span style={{ fontFamily: "'DM Sans', sans-serif", fontWeight: 800, fontSize: '14px', color: '#f0faf4' }}>
                  Quai<span style={{ color: '#a3e635' }}>Track</span>
                </span>
              </div>

              <div className="w-px h-5 bg-[#1f3020] mr-1" />
              
              {[
                { to: '/', icon: '🖥️' },
                { to: '/patio', icon: '🅿️' },
                { to: '/rapports', icon: '📄' },
                { to: '/releve', icon: '📋' },
                ...(user.role === 'Admin' ? [{ to: '/admin', icon: '⚙️' }] : []),
              ].map(({ to, icon }) => (
                <NavLink key={to} to={to} end={to === '/'}
                  className={({ isActive }) =>
                    `flex items-center justify-center w-9 h-9 rounded-lg text-lg transition-colors ${isActive ? 'bg-[#1a7a4a]/20 text-[#a3e635]' : 'text-[#8aab93] hover:text-[#f0faf4]'
                    }`
                  }>
                  {icon}
                </NavLink>
              ))}

              <div className="ml-auto flex items-center gap-2">
                <span className="font-mono text-xs text-[#a3e635]">{time}</span>
                <div className="w-7 h-7 rounded-full bg-[#1a7a4a] flex items-center justify-center text-[10px] font-bold text-[#f0faf4]">
                  {initials}
                </div>
                <LanguageSwitcher variant="dark" />
                <button onClick={handleLogout}
                  className="text-[9px] font-bold uppercase tracking-wider text-red-400 border border-red-400/40 px-2 py-1 rounded">
               {t('nav.quitter')}
                </button>
              </div>
            </header>
          </>
        )}

        {/* ── CONTENT ── */}
        <main className="flex-1 overflow-hidden">
          <Routes>
            {isShunter ? (
              <>
                <Route path="*" element={<ShunterPage onLogout={handleLogout} user={user!} />} />
              </>
            ) : (
              <>
                <Route path="/" element={<CoordPage />} />
                <Route path="/patio" element={<PatioPage />} />
                <Route path="/rapports" element={<RapportsPage token={token} />} />
                <Route path="/admin" element={<AdminPage token={token} />} />
                <Route path="/garage" element={<GaragePage />} />
                <Route path="/releve" element={<RelèvePage />} />
                <Route path="*" element={<Navigate to="/" />} />
              </>
            )}
          </Routes>
        </main>

      </div>
    </BrowserRouter>
  )
}