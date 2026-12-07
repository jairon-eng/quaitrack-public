import { clsx } from 'clsx'
import type { Dock } from '../../types'
import { getTrailerOwner } from '../../utils/trailerUtils'

interface DockCellProps {
  dock: Dock
  isSelected: boolean
  onClick: () => void
}

const STATUS_STYLES: Record<string, {
  door: string
  panel: string
  window: string
  windowOpen: boolean
  border: string
  numColor: string
}> = {
  Libre: {
    door: 'bg-[#eef2f6]',
    panel: 'bg-[#dde4ec]',
    window: 'bg-[#b8cfe8] border-[#8aaac8]',
    windowOpen: false,
    border: 'border-[#c5ced8]',
    numColor: 'text-[#1a2a3a]',
  },
  Ocupado: {
    door: 'bg-[#eef2f6]',
    panel: 'bg-[#dde4ec]',
    window: 'bg-[#b8cfe8] border-[#8aaac8]',
    windowOpen: true,
    border: 'border-[#8a9aaa]',
    numColor: 'text-[#1a2a3a]',
  },
  EnDechargement: {
    door: 'bg-[#d4a830]',
    panel: 'bg-[#b88a18]',
    window: 'bg-[#8a6010] border-[#6a4800]',
    windowOpen: true,
    border: 'border-[#a07820]',
    numColor: 'text-[#1a2a3a]',
  },
  AContinuer: {
    door: 'bg-[#e8d8f8]',
    panel: 'bg-[#d8c8f0]',
    window: 'bg-[#9878d0] border-[#7858b0]',
    windowOpen: true,
    border: 'border-[#b898e0]',
    numColor: 'text-[#1a2a3a]',
  },
  Brise: {
    door: 'bg-[#eef2f6]',
    panel: 'bg-[#dde4ec]',
    window: 'bg-[#b8cfe8] border-[#8aaac8]',
    windowOpen: false,
    border: 'border-[#f5c400]',
    numColor: 'text-[#1a2a3a]',
  },
  EnRoute: {
    door: 'bg-[#c0e8f8]',
    panel: 'bg-[#a0d8f0]',
    window: 'bg-[#50a8d0] border-[#2888b0]',
    windowOpen: true,
    border: 'border-[#50b8e0]',
    numColor: 'text-[#1a2a3a]',
  },
  SortiPending: {
    door: 'bg-[#f8dda0]',
    panel: 'bg-[#f0c870]',
    window: 'bg-[#d09030] border-[#b07010]',
    windowOpen: true,
    border: 'border-[#e09030]',
    numColor: 'text-[#1a2a3a]',
  },
  EnReparation: {
    door: 'bg-[#f8d0d0]',
    panel: 'bg-[#f0b0b0]',
    window: 'bg-[#e05050] border-[#c03030]',
    windowOpen: false,
    border: 'border-[#e05050]',
    numColor: 'text-[#800000]',
  },
  Special: {
    door: 'bg-[#d8e8f8]',
    panel: 'bg-[#c0d8f0]',
    window: 'bg-[#6898d0] border-[#4878b0]',
    windowOpen: false,
    border: 'border-[#6898d0]',
    numColor: 'text-[#1a3060]',
  },
}

const TEMP_ICON: Record<string, string> = {
  MultiANorm: '🥬❄️',
  MultiAInv: '❄️🥬',
  MultiBNorm: '🌡️❄️',
  MultiBInv: '❄️🌡️',
  F75: '🌡️',
  Familiprix: '💊',
  Colis: '📦',
  Custom: '🌡️',
}

export function DockCell({ dock, isSelected, onClick }: DockCellProps) {
  const s = STATUS_STYLES[dock.status] ?? STATUS_STYLES.Libre
  const isRep = dock.status === 'EnReparation'
  const owner = dock.trailerNumber ? getTrailerOwner(dock.trailerNumber) : null

  return (
    <div
      onClick={onClick}
      className={clsx(
        'relative cursor-pointer select-none overflow-hidden',
        'rounded-t-sm border-2 border-b-[5px]',
        'transition-all duration-200 w-full',
        s.door,
        s.border,
        isSelected && 'ring-2 ring-[#a3e635] ring-offset-1 ring-offset-[#0f1a14]',
        'hover:brightness-105 hover:-translate-y-0.5',
      )}
      style={{
        borderBottomColor: 'rgba(0,0,0,0.2)',
        aspectRatio: '40 / 120',
        maxHeight: '90px',
        minWidth: '0',
      }}
    >
      {/* Panel superior */}
      <div
        className={clsx('absolute top-0 left-0 right-0 border-b-2', s.panel, 'h-[38%]')}
        style={{ borderBottomColor: 'rgba(0,0,0,0.12)' }}
      />

      {/* Dos ventanitas */}
      <div className={clsx(
        'absolute left-[10%] w-[32%] h-[20%]',
        'border-2 rounded-sm shadow-inner',
        'transition-all duration-500 ease-in-out',
        s.window,
        s.windowOpen ? 'top-[5%]' : 'top-[48%]',
      )} />
      <div className={clsx(
        'absolute right-[10%] w-[32%] h-[20%]',
        'border-2 rounded-sm shadow-inner',
        'transition-all duration-500 ease-in-out',
        s.window,
        s.windowOpen ? 'top-[5%]' : 'top-[48%]',
      )} />

      {/* Número cuando abierta */}
      {s.windowOpen && !dock.isSpecial && (
        <div className="absolute inset-x-0 z-20 flex justify-center" style={{ top: '22%' }}>
          <span className="font-black text-[#1a2a3a]" style={{ fontSize: 'clamp(8px, 1.2vw, 12px)' }}>
            {dock.dockNumber}
          </span>
        </div>
      )}

      {/* Zona negra inferior — abierta */}
      {s.windowOpen && !dock.isSpecial && (
        <div
          className="absolute bottom-0 left-0 right-0 z-20 bg-[#0a0a0a] flex flex-col items-center justify-center overflow-hidden"
          style={{ height: '62%', gap: '1px', padding: '1px 0' }}
        >
          {dock.trailerNumber && (
            <div
              className="font-black text-white leading-none truncate w-full text-center px-0.5"
              style={{ fontSize: 'clamp(6px, 1.1vw, 10px)' }}
            >
              {dock.trailerNumber}
            </div>
          )}
          {owner && (
            <div
              className={clsx('leading-none font-black', owner === 'Flotte' ? 'text-red-400' : 'text-slate-500')}
              style={{ fontSize: 'clamp(5px, 0.8vw, 7px)' }}
            >
              {owner}
            </div>
          )}
          {dock.content && (
            <div
              className="text-center truncate w-full px-0.5 text-slate-300"
              style={{ fontSize: 'clamp(4px, 0.75vw, 6px)', lineHeight: 1 }}
            >
              {dock.content}
            </div>
          )}
          {dock.temperatureType && (
            <div style={{ fontSize: 'clamp(6px, 1vw, 9px)', lineHeight: 1 }}>
              {TEMP_ICON[dock.temperatureType]}
            </div>
          )}
        </div>
      )}

      {/* EnReparation overlay */}
      {isRep && (
        <>
          <div className="absolute inset-0 flex items-center justify-center z-10 pointer-events-none">
            <span className="text-red-600/30 font-black" style={{ fontSize: 'clamp(20px, 3vw, 36px)' }}>✕</span>
          </div>
          <div className="absolute top-[40%] left-1/2 -translate-x-1/2 z-20 bg-red-600 text-white rounded px-1 whitespace-nowrap"
            style={{ fontSize: '6px', fontWeight: 900, letterSpacing: '0.5px' }}>
            🔧 RÉPAR.
          </div>
        </>
      )}

      {/* Brise overlay */}
      {dock.status === 'Brise' && (
        <div className="absolute inset-0 z-10 pointer-events-none overflow-hidden rounded-sm">
          <svg width="100%" height="100%" viewBox="0 0 100 100" preserveAspectRatio="none" xmlns="http://www.w3.org/2000/svg">
            <defs>
              <pattern id="hazard" x="0" y="0" width="10" height="10" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
                <rect width="5" height="10" fill="#f5c400" />
                <rect x="5" width="5" height="10" fill="#1a1a1a" />
              </pattern>
            </defs>
            <rect x="0" y="0" width="100" height="8" fill="url(#hazard)" />
            <rect x="0" y="92" width="100" height="8" fill="url(#hazard)" />
            <rect x="0" y="0" width="8" height="100" fill="url(#hazard)" />
            <rect x="92" y="0" width="8" height="100" fill="url(#hazard)" />
            <text x="50" y="35" textAnchor="middle" dominantBaseline="middle"
              fill="#000000" fontSize="13" fontWeight="900"
              fontFamily="Arial, sans-serif" letterSpacing="1">
              BRISÉ
            </text>
          </svg>
        </div>
      )}

      {/* Número cuando cerrada */}
      {!s.windowOpen && (
        <div className={clsx(
          'absolute left-0 right-0 flex flex-col items-center z-20 overflow-hidden',
          dock.isSpecial ? 'inset-0 justify-center' : 'bottom-0 justify-end pb-1'
        )}>
          {dock.trailerNumber && !dock.isSpecial && (
            <div
              className="bg-white/70 rounded px-0.5 mb-0.5 leading-none truncate max-w-full"
              style={{ fontSize: 'clamp(6px, 1.1vw, 9px)', fontWeight: 900, color: '#1a2a3a' }}
            >
              {dock.trailerNumber}
            </div>
          )}
          {owner && !dock.isSpecial && (
            <div
              className={clsx('font-black leading-none', owner === 'Flotte' ? 'text-red-500' : 'text-slate-500')}
              style={{ fontSize: 'clamp(4px, 0.7vw, 6px)', marginBottom: '1px' }}
            >
              {owner}
            </div>
          )}
          {dock.isSpecial ? (
            <>
              <div className="absolute top-2.5 left-0 right-0 flex justify-center z-20">
                <span style={{ fontSize: 'clamp(4px, 0.6vw, 6px)', fontWeight: 700 }} className="text-[#1a3060] text-center px-0.5 leading-tight">
                  {dock.specialLabel}
                </span>
              </div>
              <div className="absolute bottom-0.5 left-0 right-0 flex justify-center z-20">
                <span style={{ fontSize: 'clamp(12px, 2vw, 18px)', fontWeight: 900 }} className="text-[#1a3060]">
                  {dock.dockNumber}
                </span>
              </div>
            </>
          ) : (
            <div
              className={clsx('font-black leading-none', s.numColor)}
              style={{ fontSize: 'clamp(12px, 2vw, 18px)' }}
            >
              {dock.dockNumber}
            </div>
          )}
          {dock.temperatureType && !dock.isSpecial && (
            <div style={{ fontSize: 'clamp(6px, 1vw, 8px)', lineHeight: 1 }}>
              {TEMP_ICON[dock.temperatureType]}
            </div>
          )}
          {dock.content && !dock.isSpecial && (
            <div
              className="text-center truncate w-full px-0.5 text-slate-600"
              style={{ fontSize: 'clamp(4px, 0.75vw, 6px)', lineHeight: 1 }}
            >
              {dock.content}
            </div>
          )}
        </div>
      )}

      {/* Status dot */}
      <span className={clsx(
        'absolute top-1 right-1 rounded-full z-20 w-1.5 h-1.5',
        dock.status === 'Libre' && 'bg-slate-400/40',
        dock.status === 'Ocupado' && 'bg-red-500',
        dock.status === 'EnDechargement' && 'bg-amber-500 animate-pulse',
        dock.status === 'AContinuer' && 'bg-purple-500',
        dock.status === 'EnRoute' && 'bg-[#2ec97a] animate-pulse',
        dock.status === 'SortiPending' && 'bg-orange-400 animate-pulse',
        dock.status === 'EnReparation' && 'bg-red-600',
        dock.status === 'Special' && 'bg-[#1a7a4a]',
        dock.status === 'Brise' && 'bg-red-700',
      )} />
    </div>
  )
}