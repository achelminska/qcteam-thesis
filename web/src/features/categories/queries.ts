import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { Category } from './types'

// Początek klucza wszystkich zapytań o kategorie: po zapisie unieważniamy po nim całą grupę.
export const categoriesKey = ['categories'] as const

export function useCategories(includeInactive: boolean) {
  return useQuery({
    queryKey: [...categoriesKey, { includeInactive }],
    queryFn: ({ signal }) => api<Category[]>(`/categories?includeInactive=${includeInactive}`, { signal }),
    // Przy zmianie filtra stara lista zostaje na ekranie, dopóki nie przyjdzie nowa.
    placeholderData: keepPreviousData,
  })
}
