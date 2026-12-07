import i18n from 'i18next'
import { initReactI18next } from 'react-i18next'

import fr from './locales/fr.json'
import es from './locales/es.json'
import en from './locales/en.json'

i18n
  .use(initReactI18next)
  .init({
    resources: {
      fr: { translation: fr },
      es: { translation: es },
      en: { translation: en },
    },
    lng: localStorage.getItem('qt_lang') ?? 'fr',
    fallbackLng: 'fr',
    supportedLngs: ['fr', 'es', 'en'],
    interpolation: { escapeValue: false },
  })
export default i18n