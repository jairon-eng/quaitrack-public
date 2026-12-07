import jsPDF from 'jspdf'
import autoTable from 'jspdf-autotable'
import type { Dock, PatioEntry, GarageEntry } from '../types'
import { GARAGE_STATUS_LABELS } from '../types'

// ── Tipos ─────────────────────────────────────────────────────────────────────
interface DieselLog {
  id: number
  camion: string
  kilometrage: number
  litres: number
  notes?: string
  shunterName: string
  createdAt: string
}

// ── Colores ───────────────────────────────────────────────────────────────────
const DARK_BG    = [14, 32, 56]    as [number, number, number]
const RED        = [220, 38, 38]   as [number, number, number]
const ACCENT     = [0, 180, 216]   as [number, number, number]
const AMBER      = [217, 119, 6]   as [number, number, number]
const EMERALD    = [16, 185, 129]  as [number, number, number]
const PURPLE     = [139, 92, 246]  as [number, number, number]
const WHITE      = [255, 255, 255] as [number, number, number]
const GRAY_DARK  = [30, 41, 59]    as [number, number, number]
const GRAY_MID   = [71, 85, 105]   as [number, number, number]
const GRAY_LIGHT = [148, 163, 184] as [number, number, number]

// ── Labels ────────────────────────────────────────────────────────────────────
const STATUS_LABELS: Record<string, string> = {
  Libre:         'Libre',
  Ocupado:       'Occupe',
  EnDechargement:'En dechargement',
  AContinuer:    'A continuer',
  EnRoute:       'En route',
  SortiPending:  'Sorti en cours',
  EnReparation:  'En reparation',
  Special:       'Special',
  Brise:         'Brise',
}

const TRAILER_STATUS_LABELS: Record<string, string> = {
  Vide:      'Vide',
  Charge:    'Charge',
  AContinuer:'A continuer',
  Garage:    'Garage',
}

const TEMP_LABELS_CLEAN: Record<string, string> = {
  MultiANorm: '+34/-10 Multi A',
  MultiAInv:  '-10/+34 Multi A',
  MultiBNorm: '+40/-10 Multi B',
  MultiBInv:  '-10/+40 Multi B',
  F75:        '75F',
  Familiprix: 'Medicaments',
  Colis:      'Colis',
  Custom:     'Perso.',
}

// ── Helpers ───────────────────────────────────────────────────────────────────
const FLEET_PREFIXES = ['100-', '100T', '200-', '300-']
const isFleetTrailer = (t: string) => FLEET_PREFIXES.some(p => t.startsWith(p))

function turnoFromHour(): string {
  const h = new Date().getHours()
  if (h >= 6  && h < 14) return 'Jour'
  if (h >= 14 && h < 22) return 'Soir'
  return 'Nuit'
}

function fmtTime(iso: string): string {
  return new Date(iso).toLocaleTimeString('fr-CA', { hour: '2-digit', minute: '2-digit' })
}

function fmtDate(iso: string): string {
  return new Date(iso).toLocaleDateString('fr-CA', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

function fmtDateTime(iso: string): string {
  const d = new Date(iso)
  return d.toLocaleDateString('fr-CA', { day: '2-digit', month: '2-digit' }) +
    ' ' + d.toLocaleTimeString('fr-CA', { hour: '2-digit', minute: '2-digit' })
}

function statusColor(status: string): [number, number, number] {
  switch (status) {
    case 'Libre':          return EMERALD
    case 'Ocupado':        return RED
    case 'EnDechargement': return AMBER
    case 'AContinuer':     return PURPLE
    case 'EnRoute':        return ACCENT
    case 'SortiPending':   return AMBER
    case 'EnReparation':   return RED
    case 'Brise':          return RED
    default:               return GRAY_LIGHT
  }
}

// ── Layout helpers ────────────────────────────────────────────────────────────
function sectionHeader(
  doc: jsPDF, y: number,
  title: string, subtitle: string,
  pageW: number,
  color: [number, number, number] = ACCENT
): number {
  doc.setFillColor(...DARK_BG)
  doc.rect(10, y, pageW - 20, 8, 'F')
  doc.setFillColor(...color)
  doc.rect(10, y, 3, 8, 'F')
  doc.setTextColor(...color)
  doc.setFontSize(8)
  doc.setFont('helvetica', 'bold')
  doc.text(title.toUpperCase(), 16, y + 5.5)
  doc.setTextColor(...GRAY_LIGHT)
  doc.setFont('helvetica', 'normal')
  doc.setFontSize(7)
  doc.text(subtitle, pageW - 14, y + 5.5, { align: 'right' })
  return y + 10
}

function emptyNote(doc: jsPDF, y: number, msg: string): number {
  doc.setTextColor(...GRAY_MID)
  doc.setFontSize(7)
  doc.setFont('helvetica', 'italic')
  doc.text(msg, 16, y + 4)
  return y + 9
}

function kpiBox(
  doc: jsPDF, x: number, y: number, w: number,
  value: string, label: string,
  color: [number, number, number]
) {
  doc.setFillColor(...GRAY_DARK)
  doc.roundedRect(x, y, w, 14, 2, 2, 'F')
  doc.setTextColor(...color)
  doc.setFontSize(14)
  doc.setFont('helvetica', 'bold')
  doc.text(value, x + w / 2, y + 8, { align: 'center' })
  doc.setTextColor(...GRAY_LIGHT)
  doc.setFontSize(6)
  doc.setFont('helvetica', 'normal')
  doc.text(label.toUpperCase(), x + w / 2, y + 12.5, { align: 'center' })
}

function checkPageBreak(
  doc: jsPDF, y: number,
  pageH: number, pageW: number, now: Date,
  minSpace = 50
): number {
  if (y > pageH - minSpace) {
    doc.addPage()
    doc.setFillColor(...DARK_BG)
    doc.rect(0, 0, pageW, 10, 'F')
    doc.setFillColor(...RED)
    doc.rect(0, 0, 4, 10, 'F')
    doc.setTextColor(...GRAY_LIGHT)
    doc.setFontSize(7)
    doc.setFont('helvetica', 'normal')
    doc.text(
      `QuaiTrack — Plan de contingence — ${fmtDate(now.toISOString())} ${fmtTime(now.toISOString())}`,
      pageW / 2, 6.5, { align: 'center' }
    )
    return 14
  }
  return y
}

function patioTable(
  doc: jsPDF, y: number,
  entries: PatioEntry[],
  pageW: number,
): number {
  autoTable(doc, {
    startY: y,
    margin: { left: 10, right: 10 },
    head: [['Remorque', 'Contenu', 'Temp.', 'Diesel', 'Ajoute par', 'Date / Heure', 'Notes']],
    body: entries.map(e => [
      e.trailerNumber,
      e.content ?? '—',
      e.temperatureType ? TEMP_LABELS_CLEAN[e.temperatureType] ?? e.temperatureType : '—',
      e.needsDiesel ? 'OUI' : '—',
      e.createdByUserName,
      fmtDateTime(e.createdAt),
      e.notes ?? '—',
    ]),
    headStyles: { fillColor: GRAY_DARK, textColor: ACCENT, fontSize: 7, fontStyle: 'bold', halign: 'center' },
    bodyStyles: { fontSize: 7, textColor: WHITE, fillColor: [15, 23, 42] },
    alternateRowStyles: { fillColor: [22, 33, 55] },
    columnStyles: {
      0: { fontStyle: 'bold', halign: 'center', cellWidth: 22 },
      3: { halign: 'center', cellWidth: 14 },
      5: { halign: 'center', cellWidth: 22 },
    },
    tableLineColor: GRAY_DARK,
    tableLineWidth: 0.1,
  })
  return (doc as any).lastAutoTable.finalY + 4
}

// ── EXPORT PRINCIPAL ──────────────────────────────────────────────────────────
export async function generateContingencyPdf(
  docks: Dock[],
  patioEntries: PatioEntry[],
  garageEntries: GarageEntry[],
  dieselLogs: DieselLog[],
  fullName: string
) {
  const doc   = new jsPDF({ orientation: 'portrait', unit: 'mm', format: 'letter' })
  const pageW = doc.internal.pageSize.getWidth()
  const pageH = doc.internal.pageSize.getHeight()
  const now   = new Date()
  const turno = turnoFromHour()

  // ── HEADER ────────────────────────────────────────────────────────────────
  doc.setFillColor(...DARK_BG)
  doc.rect(0, 0, pageW, 28, 'F')
  doc.setFillColor(...RED)
  doc.rect(0, 0, 4, 28, 'F')

  doc.setTextColor(...WHITE)
  doc.setFontSize(18)
  doc.setFont('helvetica', 'bold')
  doc.text('QuaiTrack', 10, 12)
  doc.setTextColor(...ACCENT)
  doc.setFontSize(9)
  doc.text('GESTION DE QUAI', 10, 18)

  doc.setTextColor(...WHITE)
  doc.setFontSize(13)
  doc.setFont('helvetica', 'bold')
  doc.text('PLAN DE CONTINGENCE', pageW / 2, 12, { align: 'center' })
  doc.setTextColor(...GRAY_LIGHT)
  doc.setFontSize(8)
  doc.setFont('helvetica', 'normal')
  doc.text('Snapshot operationnel — debut de quart', pageW / 2, 18, { align: 'center' })

  doc.setTextColor(...GRAY_LIGHT)
  doc.setFontSize(7)
  doc.text([
    `Date    : ${fmtDate(now.toISOString())}`,
    `Heure   : ${fmtTime(now.toISOString())}`,
    `Quart   : ${turno}`,
    `Genere par : ${fullName}`,
  ], pageW - 12, 8, { align: 'right' })

  let y = 32

  // ── KPIs ──────────────────────────────────────────────────────────────────
  const patioVide       = patioEntries.filter(e => e.status === 'Vide')
  const patioVideFlotte    = patioVide.filter(e => isFleetTrailer(e.trailerNumber))
  const patioPartenaire = patioVide.filter(e => !isFleetTrailer(e.trailerNumber))
  const patioCharge     = patioEntries.filter(e => e.status === 'Charge')
  const patioAContinuer = patioEntries.filter(e => e.status === 'AContinuer')
  const dockOccupes     = docks.filter(d => d.status !== 'Libre' && d.trailerNumber)
  const turnoStart      = new Date(now.getTime() - 8 * 60 * 60 * 1000)
  const dieselTurno     = dieselLogs.filter(d => new Date(d.createdAt) >= turnoStart)
  const totalLitres     = dieselTurno.reduce((s, d) => s + d.litres, 0)

  const kpiW = (pageW - 20 - 6 * 3) / 7
  kpiBox(doc, 10,               y, kpiW, String(dockOccupes.length),     'Dock a vider',    RED)
  kpiBox(doc, 10 + (kpiW+3), y, kpiW, String(patioVideFlotte.length), 'Vides QT', EMERALD)
  kpiBox(doc, 10 + (kpiW+3)*2, y, kpiW, String(patioPartenaire.length), 'Partenaires',     AMBER)
  kpiBox(doc, 10 + (kpiW+3)*3, y, kpiW, String(patioCharge.length),     'Charges',         ACCENT)
  kpiBox(doc, 10 + (kpiW+3)*4, y, kpiW, String(patioAContinuer.length), 'A continuer',     PURPLE)
  kpiBox(doc, 10 + (kpiW+3)*5, y, kpiW, String(garageEntries.length),   'Garage',          AMBER)
  kpiBox(doc, 10 + (kpiW+3)*6, y, kpiW, `${totalLitres.toFixed(0)}L`,   'Diesel quart',    EMERALD)

  y += 18

  // ── 1. DOCK A VIDER ───────────────────────────────────────────────────────
  y = checkPageBreak(doc, y, pageH, pageW, now)
  y = sectionHeader(doc, y, 'DOCK A VIDER', `${dockOccupes.length} remorque(s) aux portes`, pageW, RED)

  if (dockOccupes.length === 0) {
    y = emptyNote(doc, y, 'Aucune remorque aux portes')
  } else {
    autoTable(doc, {
      startY: y,
      margin: { left: 10, right: 10 },
      head: [['Porte', 'Statut', 'Remorque', 'Contenu', 'Temp.', 'Mis a jour par', 'Date / Heure']],
      body: dockOccupes
        .sort((a, b) => a.dockNumber - b.dockNumber)
        .map(d => [
          `P.${d.dockNumber}`,
          STATUS_LABELS[d.status] ?? d.status,
          d.trailerNumber ?? '—',
          d.content ?? '—',
          d.temperatureType ? TEMP_LABELS_CLEAN[d.temperatureType] ?? d.temperatureType : '—',
          d.updatedByUserName ?? '—',
          fmtDateTime(d.updatedAt),
        ]),
      headStyles: { fillColor: GRAY_DARK, textColor: ACCENT, fontSize: 7, fontStyle: 'bold', halign: 'center' },
      bodyStyles: { fontSize: 7, textColor: WHITE, fillColor: [15, 23, 42] },
      alternateRowStyles: { fillColor: [22, 33, 55] },
      columnStyles: {
        0: { halign: 'center', fontStyle: 'bold', cellWidth: 14 },
        1: { cellWidth: 28 },
        2: { halign: 'center', cellWidth: 20 },
        5: { cellWidth: 25 },
        6: { halign: 'center', cellWidth: 22 },
      },
      didParseCell: (data) => {
        if (data.section === 'body' && data.column.index === 1) {
          const dock = dockOccupes.sort((a,b) => a.dockNumber - b.dockNumber)[data.row.index]
          if (dock) data.cell.styles.textColor = statusColor(dock.status)
        }
      },
      tableLineColor: GRAY_DARK,
      tableLineWidth: 0.1,
    })
    y = (doc as any).lastAutoTable.finalY + 4
  }

  // ── 2. VIDE FLOTTE ───────────────────────────────────────────────────────────
  y = checkPageBreak(doc, y, pageH, pageW, now)
  y = sectionHeader(doc, y, 'VIDE — Remorques de la flotte', `${patioVideFlotte.length} remorque(s)`, pageW, EMERALD)
  if (patioVideFlotte.length === 0) {
    y = emptyNote(doc, y, 'Aucune remorque vide de la flotte en patio')
  } else {
    y = patioTable(doc, y, patioVideFlotte, pageW)
  }

  // ── 3. PARTENAIRES ────────────────────────────────────────────────────────
  y = checkPageBreak(doc, y, pageH, pageW, now)
  y = sectionHeader(doc, y, 'PARTENAIRES — Remorques vides (UPS, Amazon, etc.)', `${patioPartenaire.length} remorque(s)`, pageW, AMBER)
  if (patioPartenaire.length === 0) {
    y = emptyNote(doc, y, 'Aucune remorque partenaire en patio')
  } else {
    y = patioTable(doc, y, patioPartenaire, pageW)
  }

  // ── 4. CHARGE DANS LA COUR ────────────────────────────────────────────────
  y = checkPageBreak(doc, y, pageH, pageW, now)
  y = sectionHeader(doc, y, 'CHARGE DANS LA COUR', `${patioCharge.length} remorque(s)`, pageW, ACCENT)
  if (patioCharge.length === 0) {
    y = emptyNote(doc, y, 'Aucune remorque chargee en patio')
  } else {
    y = patioTable(doc, y, patioCharge, pageW)
  }

  // ── 5. A CONTINUER ────────────────────────────────────────────────────────
  y = checkPageBreak(doc, y, pageH, pageW, now)
  y = sectionHeader(doc, y, 'A CONTINUER', `${patioAContinuer.length} remorque(s)`, pageW, PURPLE)
  if (patioAContinuer.length === 0) {
    y = emptyNote(doc, y, 'Aucune remorque a continuer')
  } else {
    y = patioTable(doc, y, patioAContinuer, pageW)
  }

  // ── 6. GARAGE ─────────────────────────────────────────────────────────────
  y = checkPageBreak(doc, y, pageH, pageW, now)
  y = sectionHeader(doc, y, 'GARAGE', `${garageEntries.length} remorque(s)`, pageW, AMBER)
  if (garageEntries.length === 0) {
    y = emptyNote(doc, y, 'Aucune remorque en garage')
  } else {
    autoTable(doc, {
      startY: y,
      margin: { left: 10, right: 10 },
      head: [['Remorque', 'Probleme', 'Statut', 'Ticket', 'Jours', 'Entre le', 'Ajoute par', 'Notes']],
      body: garageEntries.map(e => [
        e.trailerNumber,
        e.problem,
        GARAGE_STATUS_LABELS[e.status] ?? e.status,
        e.ticketNumber ?? '—',
        String(e.daysInGarage),
        fmtDate(e.enteredAt),
        e.createdByUserName ?? '—',
        e.notes ?? '—',
      ]),
      headStyles: { fillColor: GRAY_DARK, textColor: ACCENT, fontSize: 7, fontStyle: 'bold', halign: 'center' },
      bodyStyles: { fontSize: 7, textColor: WHITE, fillColor: [15, 23, 42] },
      alternateRowStyles: { fillColor: [22, 33, 55] },
      columnStyles: {
        0: { fontStyle: 'bold', halign: 'center', cellWidth: 20 },
        2: { cellWidth: 26 },
        3: { halign: 'center', cellWidth: 16 },
        4: { halign: 'center', cellWidth: 12 },
        5: { halign: 'center', cellWidth: 20 },
      },
      tableLineColor: GRAY_DARK,
      tableLineWidth: 0.1,
    })
    y = (doc as any).lastAutoTable.finalY + 4
  }

  // ── 7. DIESEL ─────────────────────────────────────────────────────────────
  y = checkPageBreak(doc, y, pageH, pageW, now)
  y = sectionHeader(doc, y, 'DIESEL — Ravitaillement du quart', `${dieselTurno.length} entree(s)`, pageW, EMERALD)

  if (dieselTurno.length === 0) {
    y = emptyNote(doc, y, 'Aucun ravitaillement enregistre ce quart')
  } else {
    // Resumen por camión
    const camions  = [...new Set(dieselTurno.map(d => d.camion))]
    const resumen  = camions.map(c => {
      const logs       = dieselTurno.filter(d => d.camion === c)
      const totalL     = logs.reduce((s, d) => s + d.litres, 0)
      const lastKm     = logs[logs.length - 1]?.kilometrage ?? 0
      return { camion: c, totalLitres: totalL, lastKm, count: logs.length }
    })

    autoTable(doc, {
      startY: y,
      margin: { left: 10, right: 10 },
      head: [['Camion', 'Plein(s)', 'Litres totaux', 'Dernier km']],
      body: resumen.map(r => [
        r.camion,
        String(r.count),
        `${r.totalLitres.toFixed(1)} L`,
        `${r.lastKm.toLocaleString()} km`,
      ]),
      headStyles: { fillColor: GRAY_DARK, textColor: ACCENT, fontSize: 7, fontStyle: 'bold', halign: 'center' },
      bodyStyles: { fontSize: 8, textColor: WHITE, fillColor: [15, 23, 42] },
      alternateRowStyles: { fillColor: [22, 33, 55] },
      columnStyles: {
        0: { fontStyle: 'bold', cellWidth: 50 },
        1: { halign: 'center', cellWidth: 20 },
        2: { halign: 'center', cellWidth: 35 },
        3: { halign: 'center', cellWidth: 35 },
      },
      tableLineColor: GRAY_DARK,
      tableLineWidth: 0.1,
    })
    y = (doc as any).lastAutoTable.finalY + 4

    // Detalle completo
    autoTable(doc, {
      startY: y,
      margin: { left: 10, right: 10 },
      head: [['Camion', 'Kilometrage', 'Litres', 'Shunter', 'Date / Heure', 'Notes']],
      body: dieselTurno
        .sort((a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime())
        .map(d => [
          d.camion,
          `${d.kilometrage.toLocaleString()} km`,
          `${d.litres.toFixed(1)} L`,
          d.shunterName,
          fmtDateTime(d.createdAt),
          d.notes ?? '—',
        ]),
      headStyles: { fillColor: GRAY_DARK, textColor: ACCENT, fontSize: 7, fontStyle: 'bold', halign: 'center' },
      bodyStyles: { fontSize: 7, textColor: WHITE, fillColor: [15, 23, 42] },
      alternateRowStyles: { fillColor: [22, 33, 55] },
      columnStyles: {
        0: { fontStyle: 'bold', cellWidth: 35 },
        1: { halign: 'center', cellWidth: 28 },
        2: { halign: 'center', cellWidth: 20 },
        3: { cellWidth: 30 },
        4: { halign: 'center', cellWidth: 25 },
      },
      tableLineColor: GRAY_DARK,
      tableLineWidth: 0.1,
    })
    y = (doc as any).lastAutoTable.finalY + 4
  }

  // ── FOOTER ────────────────────────────────────────────────────────────────
  const totalPages = (doc as any).internal.getNumberOfPages()
  for (let i = 1; i <= totalPages; i++) {
    doc.setPage(i)
    doc.setFillColor(...GRAY_DARK)
    doc.rect(0, pageH - 8, pageW, 8, 'F')
    doc.setTextColor(...GRAY_MID)
    doc.setFontSize(6)
    doc.setFont('helvetica', 'normal')
    doc.text(
      'QuaiTrack · Systeme de gestion des quais · En cas de panne, utiliser ce document comme reference operationnelle',
      pageW / 2, pageH - 3.5, { align: 'center' }
    )
    doc.text(`Page ${i} / ${totalPages}`, pageW - 12, pageH - 3.5, { align: 'right' })
  }

  // ── SAVE ──────────────────────────────────────────────────────────────────
  const filename = `QuaiTrack-Contingence-${now.toISOString().slice(0, 10)}-${fmtTime(now.toISOString()).replace(':', 'h')}.pdf`
  doc.save(filename)
}