import { useTranslation } from 'react-i18next'
import { clsx } from 'clsx'

const LANGS = [
  { code: 'fr', label: 'FR' },
  { code: 'en', label: 'EN' },
  { code: 'es', label: 'ES' },
]

interface LanguageSwitcherProps {
  variant?: 'dark' | 'light' // dark = header coord/admin, light = header shunter (verde)
}

export function LanguageSwitcher({ variant = 'dark' }: LanguageSwitcherProps) {
  const { i18n } = useTranslation()

  const change = (code: string) => {
    i18n.changeLanguage(code)
    localStorage.setItem('qt_lang', code)
  }

  return (
    <div className="flex gap-1">
      {LANGS.map(lang => (
        <button
          key={lang.code}
          onClick={() => change(lang.code)}
          className={clsx(
            'condensed text-[8px] font-bold px-1.5 py-0.5 rounded transition-colors',
            i18n.language === lang.code
              ? variant === 'light'
                ? 'bg-[#a3e635] text-[#0f1a14]'
                : 'bg-[#1a7a4a] text-[#a3e635] border border-[#a3e635]/40'
              : variant === 'light'
                ? 'bg-white/20 text-white hover:bg-white/30'
                : 'text-[#8aab93] border border-[#1f3020] hover:text-white'
          )}
        >
          {lang.label}
        </button>
      ))}
    </div>
  )
}