import { useDefectTypes } from '../defect-types/queries'
import type { DefectType } from '../defect-types/types'
import { useFormLayer } from './layer'

export type DefectOption = { id: string; label: string }

// Ścieżka w drzewie usterek, np. "Quality Problems › Uszkodzenia mechaniczne".
export function pathOf(type: DefectType, byId: Map<string, DefectType>): string {
  const parent = type.parentId ? byId.get(type.parentId) : undefined
  return parent ? `${pathOf(parent, byId)} › ${type.name}` : type.name
}

// Usterki do wyboru w formularzu: ogólne (bez kategorii i produktu) pasują do każdej warstwy, a usterka kategorii
// albo produktu tylko do warstwy tej kategorii (lub jej podkategorii) albo tego produktu. labelOf zna nazwy
// wszystkich usterek, także tych już użytych.
export function useDefectOptions() {
  const layer = useFormLayer()
  const types = useDefectTypes(false).data ?? []
  const byId = new Map(types.map((t) => [t.id, t]))

  const options: DefectOption[] = types
    .filter(
      (t) =>
        (t.categoryId === null && t.productId === null) ||
        (t.categoryId !== null && layer.categoryIds.includes(t.categoryId)) ||
        (t.productId !== null && t.productId === layer.productId),
    )
    .map((t) => ({ id: t.id, label: pathOf(t, byId) }))
    .sort((a, b) => a.label.localeCompare(b.label))

  const labelOf = (id: string) => {
    const type = byId.get(id)
    return type ? pathOf(type, byId) : 'Unknown defect type'
  }

  return { options, labelOf }
}
