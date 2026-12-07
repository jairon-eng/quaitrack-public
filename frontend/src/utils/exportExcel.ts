import * as XLSX from 'xlsx'

// ── Types ─────────────────────────────────────────────────────────────────────
interface LogEntry {
  id: number
  userName: string
  action: string
  details?: string
  dockNumber?: number
  trailerNumber?: string
  createdAt: string
}

interface PatioEntry {
  id: number
  trailerNumber: string
  status: string
  content?: string
  temperatureType?: string
  needsDiesel: boolean
  notes?: string
  turno: string
  createdAt: string
  createdByUserName: string
}

interface GarageEntry {
  id: number
  trailerNumber: string
  problem: string
  status: string
  notes?: string
  ticketNumber?: string
  daysInGarage: number
  enteredAt: string
  createdByUserName?: string
}

interface DieselLog {
  id: number
  camion: string
  kilometrage: number
  litres: number
  notes?: string
  shunterName: string
  createdAt: string
}

interface Summary {
  from: string
  to: string
  totalEvents: number
  byAction:  { action: string;  count: number }[]
  byUser:    { userName: string; count: number }[]
  byDock:    { dockNumber: number; count: number }[]
  byTrailer: { trailerNumber: string; count: number }[]
}

// ── Helpers ───────────────────────────────────────────────────────────────────
const ACTION_LABELS: Record<string, string> = {
  DOCK_UPDATE:   'Mise à jour porte',
  SORTI:         'Sortie remorque',
  DIESEL:        'Diesel',
  GARAGE_CREATE: 'Entrée garage',
  GARAGE_UPDATE: 'Màj garage',
  PATIO_ADD:     'Ajout patio',
  PATIO_DELETE:  'Retrait patio',
  LOGIN:         'Connexion',
  TRANSFERT:     'Transfert',
}

const TRAILER_STATUS: Record<string, string> = {
  Vide:      'Vide',
  Charge:    'Chargé',
  AContinuer:'À continuer',
  Garage:    'Garage',
}

const GARAGE_STATUS: Record<string, string> = {
  EnReparation:  'En réparation',
  AttentePieces: 'Attente pièces',
  Pret:          'Prêt',
}

const TEMP_LABELS: Record<string, string> = {
  MultiANorm: '+34/-10 Multi A',
  MultiAInv:  '-10/+34 Multi A',
  MultiBNorm: '+40/-10 Multi B',
  MultiBInv:  '-10/+40 Multi B',
  F75:        '75F',
  Familiprix: 'Médicaments',
  Colis:      'Colis',
  Custom:     'Personnalisée',
}

function fmtDT(iso: string) {
  return new Date(iso).toLocaleString('fr-CA', {
    year: 'numeric', month: '2-digit', day: '2-digit',
    hour: '2-digit', minute: '2-digit',
  })
}

// Estilo header
function headerStyle() {
  return {
    font:      { bold: true, color: { rgb: 'FFFFFF' }, sz: 10 },
    fill:      { fgColor: { rgb: '0E2038' } },
    alignment: { horizontal: 'center', vertical: 'center', wrapText: true },
    border: {
      top:    { style: 'thin', color: { rgb: '1C3A60' } },
      bottom: { style: 'thin', color: { rgb: '1C3A60' } },
      left:   { style: 'thin', color: { rgb: '1C3A60' } },
      right:  { style: 'thin', color: { rgb: '1C3A60' } },
    },
  }
}

function cellStyle(even: boolean) {
  return {
    font:      { sz: 9 },
    fill:      { fgColor: { rgb: even ? 'EEF3FA' : 'FFFFFF' } },
    alignment: { vertical: 'center', wrapText: false },
    border: {
      top:    { style: 'thin', color: { rgb: 'DDDDDD' } },
      bottom: { style: 'thin', color: { rgb: 'DDDDDD' } },
      left:   { style: 'thin', color: { rgb: 'DDDDDD' } },
      right:  { style: 'thin', color: { rgb: 'DDDDDD' } },
    },
  }
}

function applyStyles(ws: XLSX.WorkSheet, headers: string[], dataLen: number) {
  // Headers — fila 1
  headers.forEach((_, ci) => {
    const addr = XLSX.utils.encode_cell({ r: 0, c: ci })
    if (ws[addr]) ws[addr].s = headerStyle()
  })
  // Data rows
  for (let ri = 1; ri <= dataLen; ri++) {
    for (let ci = 0; ci < headers.length; ci++) {
      const addr = XLSX.utils.encode_cell({ r: ri, c: ci })
      if (ws[addr]) ws[addr].s = cellStyle(ri % 2 === 0)
    }
  }
}

function setColWidths(ws: XLSX.WorkSheet, widths: number[]) {
  ws['!cols'] = widths.map(w => ({ wch: w }))
}

// ── Hoja 1: RÉSUMÉ ────────────────────────────────────────────────────────────
function buildResume(summary: Summary, from: string, to: string): XLSX.WorkSheet {
  const data: any[][] = [
    ['QuaiTrack — Rapport de quai'],
    [`Période : ${fmtDT(from)} → ${fmtDT(to)}`],
    [`Généré le : ${fmtDT(new Date().toISOString())}`],
    [],
    ['INDICATEURS CLÉS'],
    ['Métrique', 'Valeur'],
    ['Total événements',    summary.totalEvents],
    ['Sorties remorques',   summary.byAction.find(x => x.action === 'SORTI')?.count ?? 0],
    ['Mises à jour portes', summary.byAction.find(x => x.action === 'DOCK_UPDATE')?.count ?? 0],
    ['Entrées garage',      summary.byAction.find(x => x.action === 'GARAGE_CREATE')?.count ?? 0],
    ['Ajouts patio',        summary.byAction.find(x => x.action === 'PATIO_ADD')?.count ?? 0],
    ['Utilisateurs actifs', summary.byUser.length],
    ['Portes actives',      summary.byDock.length],
    [],
    ['TOP UTILISATEURS'],
    ['#', 'Utilisateur', 'Événements'],
    ...summary.byUser.slice(0, 10).map((u, i) => [i + 1, u.userName, u.count]),
    [],
    ['TOP PORTES'],
    ['#', 'Porte', 'Événements'],
    ...summary.byDock.slice(0, 10).map((d, i) => [i + 1, `P.${d.dockNumber}`, d.count]),
    [],
    ['TOP REMORQUES'],
    ['#', 'Remorque', 'Événements'],
    ...summary.byTrailer.slice(0, 10).map((t, i) => [i + 1, t.trailerNumber, t.count]),
    [],
    ['DISTRIBUTION PAR TYPE D\'ACTION'],
    ['Action', 'Événements', '% du total'],
    ...summary.byAction
      .filter(x => x.count > 0)
      .sort((a, b) => b.count - a.count)
      .map(x => [
        ACTION_LABELS[x.action] ?? x.action,
        x.count,
        summary.totalEvents > 0 ? `${Math.round((x.count / summary.totalEvents) * 100)}%` : '0%',
      ]),
  ]

  const ws = XLSX.utils.aoa_to_sheet(data)

  // Título principal — merge A1:C1
  ws['!merges'] = [
    { s: { r: 0, c: 0 }, e: { r: 0, c: 2 } },
    { s: { r: 1, c: 0 }, e: { r: 1, c: 2 } },
    { s: { r: 2, c: 0 }, e: { r: 2, c: 2 } },
  ]

  // Estilo título
  if (ws['A1']) ws['A1'].s = {
    font: { bold: true, sz: 14, color: { rgb: '0E2038' } },
    alignment: { horizontal: 'left' },
  }
  if (ws['A2']) ws['A2'].s = { font: { sz: 9, italic: true, color: { rgb: '666666' } } }
  if (ws['A3']) ws['A3'].s = { font: { sz: 9, italic: true, color: { rgb: '666666' } } }

  setColWidths(ws, [30, 25, 15])
  return ws
}

// ── Hoja 2: ACTIVITÉ ──────────────────────────────────────────────────────────
function buildActivite(logs: LogEntry[]): XLSX.WorkSheet {
  const headers = ['Date / Heure', 'Utilisateur', 'Action', 'Porte', 'Remorque', 'Détails']
  const rows = logs.map(l => [
    fmtDT(l.createdAt),
    l.userName,
    ACTION_LABELS[l.action] ?? l.action,
    l.dockNumber ? `P.${l.dockNumber}` : '—',
    l.trailerNumber ?? '—',
    l.details ?? '—',
  ])

  const ws = XLSX.utils.aoa_to_sheet([headers, ...rows])
  applyStyles(ws, headers, rows.length)
  setColWidths(ws, [18, 20, 22, 8, 14, 40])
  ws['!freeze'] = { xSplit: 0, ySplit: 1 }
  return ws
}

// ── Hoja 3: PATIO & GARAGE ────────────────────────────────────────────────────
function buildPatioGarage(patio: PatioEntry[], garage: GarageEntry[]): XLSX.WorkSheet {
  const data: any[][] = []

  // Sección Patio
  data.push(['PATIO — Remorques en attente'])
  data.push(['Remorque', 'Statut', 'Contenu', 'Température', 'Diesel', 'Quart', 'Ajouté par', 'Date / Heure', 'Notes'])
  patio.forEach(e => data.push([
    e.trailerNumber,
    TRAILER_STATUS[e.status] ?? e.status,
    e.content ?? '—',
    e.temperatureType ? TEMP_LABELS[e.temperatureType] ?? e.temperatureType : '—',
    e.needsDiesel ? 'OUI' : 'Non',
    e.turno,
    e.createdByUserName,
    fmtDT(e.createdAt),
    e.notes ?? '—',
  ]))

  if (patio.length === 0) data.push(['Aucune remorque en patio'])

  data.push([])
  data.push([])

  // Sección Garage
  const garageStart = data.length
  data.push(['GARAGE — Remorques en réparation'])
  data.push(['Remorque', 'Problème', 'Statut', 'Ticket', 'Jours', 'Entré le', 'Ajouté par', 'Notes'])
  garage.forEach(e => data.push([
    e.trailerNumber,
    e.problem,
    GARAGE_STATUS[e.status] ?? e.status,
    e.ticketNumber ?? '—',
    e.daysInGarage,
    fmtDT(e.enteredAt),
    e.createdByUserName ?? '—',
    e.notes ?? '—',
  ]))

  if (garage.length === 0) data.push(['Aucune remorque en garage'])

  const ws = XLSX.utils.aoa_to_sheet(data)

  // Estilo headers de sección
  const sectionStyle = {
    font: { bold: true, sz: 11, color: { rgb: 'FFFFFF' } },
    fill: { fgColor: { rgb: '1F3864' } },
  }
  if (ws['A1']) ws['A1'].s = sectionStyle
  const garageHeaderAddr = XLSX.utils.encode_cell({ r: garageStart, c: 0 })
  if (ws[garageHeaderAddr]) ws[garageHeaderAddr].s = sectionStyle

  // Estilo headers de columnas patio (fila 2)
  const patioColHeaders = ['Remorque','Statut','Contenu','Température','Diesel','Quart','Ajouté par','Date / Heure','Notes']
  patioColHeaders.forEach((_, ci) => {
    const addr = XLSX.utils.encode_cell({ r: 1, c: ci })
    if (ws[addr]) ws[addr].s = headerStyle()
  })

  // Estilo headers de columnas garage
  const garageColHeaders = ['Remorque','Problème','Statut','Ticket','Jours','Entré le','Ajouté par','Notes']
  garageColHeaders.forEach((_, ci) => {
    const addr = XLSX.utils.encode_cell({ r: garageStart + 1, c: ci })
    if (ws[addr]) ws[addr].s = headerStyle()
  })

  // Filas de datos patio
  for (let ri = 2; ri < 2 + patio.length; ri++) {
    for (let ci = 0; ci < 9; ci++) {
      const addr = XLSX.utils.encode_cell({ r: ri, c: ci })
      if (ws[addr]) ws[addr].s = cellStyle(ri % 2 === 0)
    }
  }

  // Filas de datos garage
  for (let ri = garageStart + 2; ri < garageStart + 2 + garage.length; ri++) {
    for (let ci = 0; ci < 8; ci++) {
      const addr = XLSX.utils.encode_cell({ r: ri, c: ci })
      if (ws[addr]) ws[addr].s = cellStyle(ri % 2 === 0)
    }
  }

  setColWidths(ws, [16, 22, 18, 18, 8, 12, 20, 18, 25])
  return ws
}

// ── Hoja 4: DIESEL ────────────────────────────────────────────────────────────
function buildDiesel(diesel: DieselLog[]): XLSX.WorkSheet {
  // Resumen por camión primero
  const camions  = [...new Set(diesel.map(d => d.camion))]
  const resumen  = camions.map(c => {
    const logs      = diesel.filter(d => d.camion === c)
    const totalL    = logs.reduce((s, d) => s + d.litres, 0)
    const lastKm    = logs[logs.length - 1]?.kilometrage ?? 0
    return { camion: c, count: logs.length, totalLitres: totalL, lastKm }
  })

  const data: any[][] = [
    ['RÉSUMÉ PAR CAMION'],
    ['Camion', 'Nb. pleins', 'Litres totaux', 'Dernier km'],
    ...resumen.map(r => [r.camion, r.count, r.totalLitres, r.lastKm]),
    [],
    [],
    ['DÉTAIL — Tous les ravitaillements'],
    ['Date / Heure', 'Camion', 'Kilométrage', 'Litres', 'Shunter', 'Notes'],
    ...diesel
      .sort((a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime())
      .map(d => [fmtDT(d.createdAt), d.camion, d.kilometrage, d.litres, d.shunterName, d.notes ?? '—']),
  ]

  if (diesel.length === 0) {
    data.push(['Aucun ravitaillement enregistré'])
  }

  const ws = XLSX.utils.aoa_to_sheet(data)

  // Sección headers
  const sectionStyle = {
    font: { bold: true, sz: 11, color: { rgb: 'FFFFFF' } },
    fill: { fgColor: { rgb: '1F3864' } },
  }
  if (ws['A1']) ws['A1'].s = sectionStyle

  const detailRow = 5 + resumen.length
  const detailAddr = XLSX.utils.encode_cell({ r: detailRow, c: 0 })
  if (ws[detailAddr]) ws[detailAddr].s = sectionStyle

  // Col headers resumen
  ;['Camion','Nb. pleins','Litres totaux','Dernier km'].forEach((_, ci) => {
    const addr = XLSX.utils.encode_cell({ r: 1, c: ci })
    if (ws[addr]) ws[addr].s = headerStyle()
  })

  // Col headers detalle
  ;['Date / Heure','Camion','Kilométrage','Litres','Shunter','Notes'].forEach((_, ci) => {
    const addr = XLSX.utils.encode_cell({ r: detailRow + 1, c: ci })
    if (ws[addr]) ws[addr].s = headerStyle()
  })

  // Filas resumen
  for (let ri = 2; ri < 2 + resumen.length; ri++) {
    for (let ci = 0; ci < 4; ci++) {
      const addr = XLSX.utils.encode_cell({ r: ri, c: ci })
      if (ws[addr]) ws[addr].s = cellStyle(ri % 2 === 0)
    }
  }

  // Filas detalle
  for (let ri = detailRow + 2; ri < detailRow + 2 + diesel.length; ri++) {
    for (let ci = 0; ci < 6; ci++) {
      const addr = XLSX.utils.encode_cell({ r: ri, c: ci })
      if (ws[addr]) ws[addr].s = cellStyle(ri % 2 === 0)
    }
  }

  setColWidths(ws, [18, 16, 14, 10, 20, 30])
  return ws
}

// ── EXPORT PRINCIPAL ──────────────────────────────────────────────────────────
export async function exportReportExcel(
  summary: Summary,
  logs: LogEntry[],
  patio: PatioEntry[],
  garage: GarageEntry[],
  diesel: DieselLog[],
  from: string,
  to: string
) {
  const wb = XLSX.utils.book_new()

  XLSX.utils.book_append_sheet(wb, buildResume(summary, from, to),        'Résumé')
  XLSX.utils.book_append_sheet(wb, buildActivite(logs),                   'Activité')
  XLSX.utils.book_append_sheet(wb, buildPatioGarage(patio, garage),       'Patio & Garage')
  XLSX.utils.book_append_sheet(wb, buildDiesel(diesel),                   'Diesel')

  const date = new Date().toISOString().slice(0, 10)
  XLSX.writeFile(wb, `QuaiTrack-Rapport-${date}.xlsx`)
}