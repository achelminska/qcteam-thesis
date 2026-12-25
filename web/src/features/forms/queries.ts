import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import type { Specification } from '../products/types'
import type { EffectiveForm, FormTemplate, FormTemplateSummary } from './types'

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

// Dla czego składamy formularz: produktu, kategorii albo (bez obu) samej warstwy globalnej.
export type FormTarget = { categoryId?: string; productId?: string }

// Formularz złożony z warstw, taki jak widzi go kontroler; enabled = false wyłącza zapytanie.
export function useEffectiveForm(inspectionTypeId: string | null, target: FormTarget, enabled = true) {
  const params = new URLSearchParams({ inspectionTypeId: inspectionTypeId ?? '' })
  if (target.categoryId) params.set('categoryId', target.categoryId)
  if (target.productId) params.set('productId', target.productId)

  return useQuery({
    queryKey: [...formTemplatesKey, 'effective', inspectionTypeId, target.categoryId ?? null, target.productId ?? null],
    queryFn: ({ signal }) => api<EffectiveForm>(`/forms/effective?${params}`, { signal }),
    enabled: enabled && inspectionTypeId !== null,
  })
}
