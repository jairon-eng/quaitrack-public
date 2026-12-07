import { useState } from 'react'
import { patioApi, garageApi, dieselApi } from '../services/api'
import { generateContingencyPdf } from '../utils/generateContingencyPdf'
import type { Dock } from '../types'

interface Props {
  docks: Dock[]
}

export function ContingencyPdfButton({ docks }: Props) {
  const [loading, setLoading] = useState(false)

  const handleGenerate = async () => {
    setLoading(true)
    try {
      const user = JSON.parse(localStorage.getItem('qt_user') ?? '{}')
      const userName = user.fullName ?? user.userName ?? 'Inconnu'

      const [patio, garage, diesel] = await Promise.all([
        patioApi.getAll(),
        garageApi.getAll(),
        dieselApi.getAll(),
      ])

      await generateContingencyPdf(docks, patio, garage, diesel, userName)
    } catch (err) {
      console.error('Erreur génération PDF:', err)
      alert('Erreur lors de la génération du PDF.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <button
      onClick={handleGenerate}
      disabled={loading}
      title="Générer PDF Contingence"
      className="flex items-center gap-2 px-4 py-2.5 rounded-full bg-red-700 hover:bg-red-600 disabled:opacity-50 disabled:cursor-not-allowed transition-all shadow-lg shadow-red-900/40 condensed text-xs font-bold uppercase tracking-wider text-white border border-red-500/40"
    >
      🛡️ {loading ? 'Génération…' : 'Contingence'}
    </button>
  )
}