import { createContext, useContext } from 'react'
import type { Category } from '../categories/types'
import type { Product } from '../products/types'

// Warstwa, którą edytujemy: kategorie, z których wolno brać usterki (kategoria warstwy i jej nadrzędna), oraz produkt.
export type FormLayer = { categoryIds: string[]; productId: string | null }

export const FormLayerContext = createContext<FormLayer>({ categoryIds: [], productId: null })

export const useFormLayer = () => useContext(FormLayerContext)

export type TargetOption = { id: string; label: string }

// Kategorie do wyboru; podkategoria z nazwą kategorii nadrzędnej ("Fruit › Bananas").
export function categoryOptions(categories: Category[]): TargetOption[] {
  const byId = new Map(categories.map((c) => [c.id, c]))

  return categories
    .map((c) => {
      const parent = c.parentId ? byId.get(c.parentId) : undefined
      return { id: c.id, label: parent ? `${parent.name} › ${c.name}` : c.name }
    })
    .sort((a, b) => a.label.localeCompare(b.label))
}

export const productOptions = (products: Product[]): TargetOption[] =>
  products.map((p) => ({ id: p.id, label: p.name })).sort((a, b) => a.label.localeCompare(b.label))

// Kategoria i jej kategoria nadrzędna; puste, gdy kategorii nie ma.
export function categoryChain(categories: Category[], categoryId: string | undefined): string[] {
  const category = categories.find((c) => c.id === categoryId)
  return category ? [category.id, ...(category.parentId ? [category.parentId] : [])] : []
}
