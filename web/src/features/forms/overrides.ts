import type { FormTemplateOverrides } from './types'

export const emptyOverrides: FormTemplateOverrides = { hidden: [], fields: {}, tolerances: [] }

// Ukrywa element z warstw wyżej albo go odkrywa.
export function toggleHidden(overrides: FormTemplateOverrides, id: string): FormTemplateOverrides {
  const hidden = overrides.hidden.includes(id) ? overrides.hidden.filter((h) => h !== id) : [...overrides.hidden, id]
  return { ...overrides, hidden }
}

// Zmienia "Required" pola z warstwy wyżej; wartość równa odziedziczonej usuwa nadpisanie, żeby nie zostawiać śmieci.
export function setRequired(
  overrides: FormTemplateOverrides,
  fieldId: string,
  required: boolean,
  inherited: boolean,
): FormTemplateOverrides {
  const { [fieldId]: current, ...rest } = overrides.fields
  const next = { ...current, required: required === inherited ? null : required }
  const isEmpty = Object.values(next).every((v) => v === null || v === undefined)

  return { ...overrides, fields: isEmpty ? rest : { ...rest, [fieldId]: next } }
}
