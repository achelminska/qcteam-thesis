import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { InspectionType } from './types'

export const inspectionTypesKey = ['inspection-types'] as const

export function useInspectionTypes({ includeInactive }: { includeInactive: boolean }) {
  return useQuery({
    queryKey: [...inspectionTypesKey, { includeInactive }],
    queryFn: ({ signal }) =>
      api<InspectionType[]>(`/inspection-types?includeInactive=${includeInactive}`, { signal }),
    placeholderData: keepPreviousData,
  })
}
