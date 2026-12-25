import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { DefectType } from './types'

export const defectTypesKey = ['defect-types'] as const

export function useDefectTypes(includeInactive: boolean) {
  return useQuery({
    queryKey: [...defectTypesKey, { includeInactive }],
    queryFn: ({ signal }) => api<DefectType[]>(`/defect-types?includeInactive=${includeInactive}`, { signal }),
    placeholderData: keepPreviousData,
  })
}
