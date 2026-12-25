import type { Remark, RemarkMode } from './types'

export const modeLabels: Record<RemarkMode, string> = {
  PieceCount: 'Pieces',
  DirectWeight: 'Weight',
  WholeUnitCount: 'Whole CUs',
  Presence: 'Present',
}

// "Pieces 6 · 5%" albo samo "Present" (obecność nie ma wielkości).
export const remarkText = (r: Remark) =>
  r.mode === 'Presence' ? modeLabels.Presence : `${modeLabels[r.mode]} ${r.rawValue} · ${r.percent}%`

// Ponad tolerancją: udział usterki większy niż tolerancja, a obecność (bez wielkości) przy tolerancji 0.
export const isOverTolerance = (r: Remark, tolerance: number) =>
  r.mode === 'Presence' ? tolerance === 0 : r.percent > tolerance
