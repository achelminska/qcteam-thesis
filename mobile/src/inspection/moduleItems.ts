import type { FormField, FormModule, FormModuleDefect } from '../types'

export type ModuleItem =
  | { kind: 'field'; id: string; sortOrder: number; field: FormField }
  | { kind: 'defect'; id: string; sortOrder: number; group: FormModuleDefect }

// Pola i grupy usterek modułu w jednej kolejności (po SortOrder), tak jak w podglądzie na webie.
export function moduleItems(module: FormModule): ModuleItem[] {
  return [
    ...module.fields.map((field): ModuleItem => ({ kind: 'field', id: field.id, sortOrder: field.sortOrder, field })),
    ...module.defects.map((group): ModuleItem => ({ kind: 'defect', id: group.id, sortOrder: group.sortOrder, group })),
  ].sort((a, b) => a.sortOrder - b.sortOrder)
}
