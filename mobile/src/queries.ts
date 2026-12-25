import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from './api'
import type { Product } from './types'

// Początek klucza wszystkich zapytań o produkty: po zapisie unieważnia się po nim całą grupę.
export const productsKey = ['products'] as const

export function useProducts({ search, includeInactive }: { search: string; includeInactive: boolean }) {
  return useQuery({
    queryKey: [...productsKey, { search, includeInactive }],
    queryFn: ({ signal }) => {
      // includeInactive zawsze, search tylko gdy nie jest pusty.
      const params = new URLSearchParams({ includeInactive: String(includeInactive) })
      if (search.trim()) params.set('search', search.trim())
      return api<Product[]>(`/products?${params}`, { signal })
    },
    // Przy zmianie filtra stara lista zostaje na ekranie, dopóki nie przyjdzie nowa.
    placeholderData: keepPreviousData,
  })
}
