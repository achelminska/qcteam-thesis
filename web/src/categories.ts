import type { Category } from './types'

// "Parent › Child" dla podkategorii, sama nazwa dla głównej. Używane w liście i w formularzu produktu.
export function categoryLabel(categories: Category[], category: Category): string {
  const parent = categories.find((p) => p.id === category.parentId)
  return parent ? `${parent.name} › ${category.name}` : category.name
}
