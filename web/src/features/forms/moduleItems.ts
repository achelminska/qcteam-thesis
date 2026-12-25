import type { FormField, FormModule, FormModuleDefect } from './types'

// Pozycja modułu: pole albo grupa usterek. W API to dwa zasoby, a w formularzu jedna lista w kolejności sortOrder.
export type ModuleItem =
  | { kind: 'field'; id: string; sortOrder: number; field: FormField }
  | { kind: 'defect'; id: string; sortOrder: number; group: FormModuleDefect }

export function moduleItems(module: FormModule): ModuleItem[] {
  return [
    ...module.fields.map((field): ModuleItem => ({ kind: 'field', id: field.id, sortOrder: field.sortOrder, field })),
    ...module.defects.map((group): ModuleItem => ({ kind: 'defect', id: group.id, sortOrder: group.sortOrder, group })),
  ].sort((a, b) => a.sortOrder - b.sortOrder)
}
