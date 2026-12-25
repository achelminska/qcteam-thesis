import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { TemporarySpecification } from './types'

export const temporarySpecsKey = ['temporary-specifications'] as const

// Normy tymczasowe: wszystkie albo tylko jednego produktu; zakończone tylko na życzenie.
export function useTemporarySpecs({ productId, includeEnded }: { productId?: string; includeEnded: boolean }) {
  return useQuery({
    queryKey: [...temporarySpecsKey, { productId, includeEnded }],
    queryFn: ({ signal }) => {
      const params = new URLSearchParams({ includeEnded: String(includeEnded) })
      if (productId) params.set('productId', productId)
      return api<TemporarySpecification[]>(`/temporary-specifications?${params}`, { signal })
    },
    placeholderData: keepPreviousData,
  })
}
