import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { listParams } from '../../lib/listParams'
import type { Supplier } from './types'

export const suppliersKey = ['suppliers'] as const

export function useSuppliers({ search = '', includeInactive }: { search?: string; includeInactive: boolean }) {
  return useQuery({
    queryKey: [...suppliersKey, { search, includeInactive }],
    queryFn: ({ signal }) => api<Supplier[]>(`/suppliers?${listParams(includeInactive, search)}`, { signal }),
    placeholderData: keepPreviousData,
  })
}
