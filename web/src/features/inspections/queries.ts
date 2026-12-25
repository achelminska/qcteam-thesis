import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { Inspection, InspectionStatus, InspectionSummary } from './types'

// Klucze szczegółów zaczynają się tak samo jak klucz listy, więc unieważnienie po inspectionsKey odświeża jedno i drugie.
export const inspectionsKey = ['inspections'] as const
export const inspectionKey = (id: string | undefined) => [...inspectionsKey, id] as const

export function useInspections({ status, inspectionTypeId }: { status: InspectionStatus | ''; inspectionTypeId: string }) {
  return useQuery({
    queryKey: [...inspectionsKey, { status, inspectionTypeId }],
    queryFn: ({ signal }) => {
      const params = new URLSearchParams()
      if (status) params.set('status', status)
      if (inspectionTypeId) params.set('inspectionTypeId', inspectionTypeId)
      return api<InspectionSummary[]>(`/inspections?${params}`, { signal })
    },
    placeholderData: keepPreviousData,
  })
}

export function useInspection(id: string | undefined) {
  return useQuery({
    queryKey: inspectionKey(id),
    queryFn: ({ signal }) => api<Inspection>(`/inspections/${id}`, { signal }),
    enabled: id !== undefined,
  })
}
