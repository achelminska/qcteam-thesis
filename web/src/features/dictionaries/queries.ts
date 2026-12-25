import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { Dictionary, DictionaryItem } from './types'

// Klucze słowników i ich pozycji zaczynają się tak samo, więc jedno unieważnienie odświeża oba.
export const dictionariesKey = ['dictionaries'] as const

export function useDictionaries(includeInactive: boolean) {
  return useQuery({
    queryKey: [...dictionariesKey, { includeInactive }],
    queryFn: ({ signal }) => api<Dictionary[]>(`/dictionaries?includeInactive=${includeInactive}`, { signal }),
    placeholderData: keepPreviousData,
  })
}

// Pozycje wybranego słownika; dopóki żaden nie jest wybrany (null), zapytanie nie leci.
export function useDictionaryItems(dictionaryId: string | null, includeInactive: boolean) {
  return useQuery({
    queryKey: [...dictionariesKey, dictionaryId, 'items', { includeInactive }],
    queryFn: ({ signal }) =>
      api<DictionaryItem[]>(`/dictionaries/${dictionaryId}/items?includeInactive=${includeInactive}`, { signal }),
    enabled: dictionaryId !== null,
    placeholderData: keepPreviousData,
  })
}
