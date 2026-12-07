// Préfixes des remorques de la flotte (exemple)
const FLEET_PREFIXES = ['100', '200', '300']

export function isFleetTrailer(trailerNumber: string): boolean {
  return FLEET_PREFIXES.some(p => trailerNumber.startsWith(p))
}

export function getTrailerOwner(trailerNumber: string): 'Flotte' | 'Autres' {
  return isFleetTrailer(trailerNumber) ? 'Flotte' : 'Autres'
}