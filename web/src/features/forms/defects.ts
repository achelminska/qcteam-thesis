import { useDefectTypes } from '../defect-types/queries'
import type { DefectType } from '../defect-types/types'

export type DefectOption = { id: string; label: string }

// Ścieżka w drzewie usterek, np. "Quality Problems › Uszkodzenia mechaniczne".
function pathOf(type: DefectType, byId: Map<string, DefectType>): string {
  const parent = type.parentId ? byId.get(type.parentId) : undefined
  return parent ? `${pathOf(parent, byId)} › ${type.name}` : type.name
}

// Usterki do wyboru w formularzu. Szablon globalny dotyczy wszystkich produktów, więc dostaje tylko usterki
// ogólne (bez kategorii i produktu); labelOf zna nazwy wszystkich usterek, także tych już użytych.
export function useDefectOptions() {
  const types = useDefectTypes(false).data ?? []
  const byId = new Map(types.map((t) => [t.id, t]))

  const options: DefectOption[] = types
    .filter((t) => t.categoryId === null && t.productId === null)
    .map((t) => ({ id: t.id, label: pathOf(t, byId) }))
    .sort((a, b) => a.label.localeCompare(b.label))

  const labelOf = (id: string) => {
    const type = byId.get(id)
    return type ? pathOf(type, byId) : 'Unknown defect type'
  }

  return { options, labelOf }
}
