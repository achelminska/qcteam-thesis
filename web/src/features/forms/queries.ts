import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { Specification } from '../products/types'
import type { FormTemplate, FormTemplateSummary } from './types'

// Lista szablonów i cały szablon zaczynają się tak samo, więc jedno unieważnienie odświeża oba.
export const formTemplatesKey = ['form-templates'] as const

// Szablony wybranego typu inspekcji; dopóki typ nie jest wybrany (null), zapytanie nie leci.
export function useFormTemplates(inspectionTypeId: string | null) {
  return useQuery({
    queryKey: [...formTemplatesKey, 'list', inspectionTypeId],
    queryFn: ({ signal }) =>
      api<FormTemplateSummary[]>(`/form-templates?inspectionTypeId=${inspectionTypeId}`, { signal }),
    enabled: inspectionTypeId !== null,
    placeholderData: keepPreviousData,
  })
}

// Cały szablon (moduły z polami); dopóki szablonu nie ma (null), zapytanie nie leci.
export function useFormTemplate(templateId: string | null) {
  return useQuery({
    queryKey: [...formTemplatesKey, 'tree', templateId],
    queryFn: ({ signal }) => api<FormTemplate>(`/form-templates/${templateId}`, { signal }),
    enabled: templateId !== null,
  })
}

// Nazwy istniejących norm (bez powtórzeń), do podpowiedzi przy polu Number.
export function useSpecificationNames() {
  return useQuery({
    queryKey: ['specifications', 'names'],
    queryFn: ({ signal }) => api<Specification[]>('/specifications?includeInactive=false', { signal }),
    select: (specs) => [...new Set(specs.map((s) => s.name))].sort(),
  })
}
