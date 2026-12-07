import { useState, useEffect } from 'react'

interface LoginPageProps {
  onLogin: (token: string, user: { userName: string; fullName: string; role: string; language: string }) => void
}

function Loader() {
  const [progress, setProgress] = useState(0)

  useEffect(() => {
    const start = Date.now()
    const duration = 2500
    const tick = setInterval(() => {
      const elapsed = Date.now() - start
      const p = Math.min((elapsed / duration) * 100, 100)
      setProgress(p)
      if (p >= 100) clearInterval(tick)
    }, 16)
    return () => clearInterval(tick)
  }, [])

  return (
    <div style={{ display:'flex', flexDirection:'column', alignItems:'center', gap:'20px', padding:'8px 0' }}>
      <style>{`
        @keyframes qt-pulse {
          0%,100% { opacity:1; transform:scale(1) }
          50%      { opacity:0.6; transform:scale(0.96) }
        }
        @keyframes qt-shimmer {
          0%   { transform:translateX(-100%) }
          100% { transform:translateX(400%) }
        }
        @keyframes qt-dot {
          0%,80%,100% { opacity:0.2; transform:scale(0.8) }
          40%         { opacity:1;   transform:scale(1.2) }
        }
        .qt-logo-pulse { animation: qt-pulse 2s ease-in-out infinite; }
        .qt-shimmer    { animation: qt-shimmer 1.8s ease-in-out infinite; }
        .d1 { animation: qt-dot 1.4s ease-in-out infinite 0s; }
        .d2 { animation: qt-dot 1.4s ease-in-out infinite 0.2s; }
        .d3 { animation: qt-dot 1.4s ease-in-out infinite 0.4s; }
      `}</style>

      <div className="qt-logo-pulse" style={{ textAlign:'center' }}>
        <svg width="36" height="36" viewBox="0 0 40 40" fill="none" style={{ margin:'0 auto 8px' }}>
          <rect x="4" y="27" width="32" height="6" rx="2" fill="#1a7a4a"/>
          <path d="M20 7 L29 21 H23 V27 H17 V21 H11 Z" fill="#a3e635"/>
        </svg>
        <div style={{
          fontFamily:"'DM Sans', sans-serif",
          fontSize:'22px', fontWeight:800,
          color:'#f0faf4', letterSpacing:'-0.5px', lineHeight:1,
        }}>Quai<span style={{ color:'#a3e635' }}>Track</span></div>
        <div style={{ width:'36px', height:'2px', background:'#1a7a4a', margin:'7px auto 5px', borderRadius:'2px' }}/>
        <div style={{ fontSize:'9px', color:'#8aab93', textTransform:'uppercase', letterSpacing:'3px', marginTop:'2px' }}>
          Gestion · Quai · Logistique
        </div>
      </div>

      <div style={{ width:'100%', display:'flex', flexDirection:'column', gap:'8px' }}>
        <div style={{
          width:'100%', height:'3px',
          background:'#1f3020', borderRadius:'999px',
          overflow:'hidden', position:'relative',
        }}>
          <div style={{
            position:'absolute', top:0, left:0, bottom:0,
            width:`${progress}%`,
            background:'linear-gradient(90deg, #1a7a4a, #2ec97a)',
            borderRadius:'999px',
            transition:'width 0.1s linear',
          }}/>
          {progress < 100 && (
            <div className="qt-shimmer" style={{
              position:'absolute', top:0, bottom:0, width:'30%',
              background:'linear-gradient(90deg, transparent, rgba(163,230,53,0.3), transparent)',
            }}/>
          )}
        </div>
        <div style={{ display:'flex', justifyContent:'space-between', alignItems:'center' }}>
          <div style={{ display:'flex', alignItems:'center', gap:'5px' }}>
            <span style={{ fontSize:'9px', color:'#8aab93', textTransform:'uppercase', letterSpacing:'2px' }}>
              Connexion
            </span>
            <span className="d1" style={{ width:'3px', height:'3px', borderRadius:'50%', background:'#1a7a4a', display:'inline-block' }}/>
            <span className="d2" style={{ width:'3px', height:'3px', borderRadius:'50%', background:'#1a7a4a', display:'inline-block' }}/>
            <span className="d3" style={{ width:'3px', height:'3px', borderRadius:'50%', background:'#1a7a4a', display:'inline-block' }}/>
          </div>
          <span style={{ fontSize:'9px', color:'#8aab93', fontFamily:'monospace', letterSpacing:'1px' }}>
            {Math.round(progress)}%
          </span>
        </div>
      </div>

      <div style={{
        fontSize:'9px', color:'#8aab93',
        textTransform:'uppercase', letterSpacing:'2px',
        textAlign:'center', minHeight:'12px',
      }}>
        {progress < 30 ? 'Vérification des identifiants...' :
         progress < 60 ? 'Chargement du tableau de bord...' :
         progress < 90 ? 'Synchronisation des données...' : 'Prêt'}
      </div>
    </div>
  )
}

// ─────────────────────────────────────────────────────────────────────────────
export default function LoginPage({ onLogin }: LoginPageProps) {
  const [userName, setUserName] = useState('')
  const [password, setPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [error, setError]       = useState('')
  const [loading, setLoading]   = useState(false)

  const handleLogin = async () => {
    if (!userName || !password) { setError('Entrez vos identifiants'); return }
    setLoading(true)
    setError('')
    try {
      const res = await fetch(`${import.meta.env.VITE_API_URL}/auth/login`, {
        method:'POST',
        headers:{ 'Content-Type':'application/json' },
        body: JSON.stringify({ userName, password }),
      })
      if (res.status === 429) { setError('Trop de tentatives — réessayez dans 1 minute'); setLoading(false); return }
      if (!res.ok)            { setError('Identifiants incorrects'); setLoading(false); return }
      const data = await res.json()
      localStorage.setItem('qt_token',   data.token)
      localStorage.setItem('qt_refresh', data.refreshToken)
      localStorage.setItem('qt_user',    JSON.stringify(data.user))
      await new Promise(r => setTimeout(r, 2500))
      onLogin(data.token, data.user)
    } catch {
      setError('Erreur de connexion — réessayez')
      setLoading(false)
    }
  }

  return (
    <div className="min-h-screen bg-[#0f1a14] flex items-center justify-center p-4">
      <div className="w-full max-w-[360px]">

        {!loading && (
          <div className="text-center mb-8">
            <svg width="44" height="44" viewBox="0 0 40 40" fill="none" style={{ margin:'0 auto 12px' }}>
              <rect x="4" y="27" width="32" height="6" rx="2" fill="#1a7a4a"/>
              <path d="M20 7 L29 21 H23 V27 H17 V21 H11 Z" fill="#a3e635"/>
            </svg>
            <div style={{
              fontFamily:"'DM Sans', sans-serif",
              fontSize:'28px', fontWeight:800,
              color:'#f0faf4', letterSpacing:'-0.5px',
            }}>
              Quai<span style={{ color:'#a3e635' }}>Track</span>
            </div>
            <div style={{ width:'36px', height:'2px', background:'#1a7a4a', margin:'8px auto', borderRadius:'2px' }}/>
            <div style={{ fontSize:'10px', color:'#8aab93', textTransform:'uppercase', letterSpacing:'2.5px' }}>
              Système de gestion du quai
            </div>
          </div>
        )}

        <div className="bg-[#162010] border border-[#1f3020] rounded-2xl p-6 shadow-2xl">
          {!loading && (
            <div style={{
              fontSize:'10px', color:'#8aab93',
              textTransform:'uppercase', letterSpacing:'3px',
              textAlign:'center', marginBottom:'16px',
            }}>
              Connexion
            </div>
          )}

          {loading ? <Loader /> : (
            <div className="flex flex-col gap-3">
              <input
                className="qt-input text-center"
                placeholder="Utilisateur"
                value={userName}
                onChange={e => setUserName(e.target.value.toLowerCase())}
                onKeyDown={e => e.key === 'Enter' && handleLogin()}
                autoFocus
              />

              <div className="relative">
                <input
                  className="qt-input text-center w-full"
                  type={showPassword ? 'text' : 'password'}
                  placeholder="••••••••"
                  value={password}
                  onChange={e => setPassword(e.target.value)}
                  onKeyDown={e => e.key === 'Enter' && handleLogin()}
                  style={{ paddingRight: '40px' }}
                />
                <button
                  type="button"
                  onClick={() => setShowPassword(p => !p)}
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-[#8aab93] hover:text-[#f0faf4] transition-colors"
                  tabIndex={-1}
                >
                  {showPassword ? (
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                      <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/>
                      <circle cx="12" cy="12" r="3"/>
                    </svg>
                  ) : (
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                      <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/>
                      <path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/>
                      <line x1="1" y1="1" x2="23" y2="23"/>
                    </svg>
                  )}
                </button>
              </div>

              {error && (
                <div className="text-red-400 text-[10px] uppercase tracking-wider text-center">
                  ⚠️ {error}
                </div>
              )}

              <button
                className="w-full py-2.5 mt-1 flex items-center justify-center gap-2 font-bold uppercase tracking-wider text-[#f0faf4] text-sm rounded-lg transition-colors"
                style={{ background:'#1a7a4a' }}
                onMouseEnter={e => (e.currentTarget.style.background = '#21a05e')}
                onMouseLeave={e => (e.currentTarget.style.background = '#1a7a4a')}
                onClick={handleLogin}
                disabled={loading}
              >
                <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor"
                  strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                  <path d="M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4"/>
                  <polyline points="10 17 15 12 10 7"/>
                  <line x1="15" y1="12" x2="3" y2="12"/>
                </svg>
                Connexion
              </button>
            </div>
          )}
        </div>

        {!loading && (
          <div style={{
            textAlign:'center', marginTop:'16px',
            fontSize:'9px', color:'#3a6b50',
            textTransform:'uppercase', letterSpacing:'2px',
          }}>
            QuaiTrack · Gestion de quai
          </div>
        )}
      </div>
    </div>
  )
}