import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { formatLimits } from '../../lib/limits'
import Button from '../../components/Button'
import { useDictionaries } from '../dictionaries/queries'
import { useDefectOptions } from './defects'
import DefectGroupForm from './DefectGroupForm'
import FieldForm from './FieldForm'
import { formTemplatesKey } from './queries'
import {
  isSystemType,
  systemTypeLabels,
  type FieldType,
  type FormField,
  type FormFieldRequest,
  type FormModule,
  type FormModuleDefect,
  type FormModuleDefectRequest,
  type FormModuleRequest,
} from './types'

// Opis pola w jednej linijce: co kontroler zobaczy i jakie ma granice.
function describe(field: FormField, dictionaryName: string | undefined): string {
  if (isSystemType(field.type)) return 'System block'

  switch (field.type) {
    case 'Number': {
      const limits = formatLimits(field.min, field.max, '').trim()
      return [
        `${field.measurementCount}×`,
        field.measureBasis,
        limits === '–' ? null : limits,
        field.specName && `norm: ${field.specName}`,
      ]
        .filter(Boolean)
        .join(' ')
    }
    case 'List':
      return dictionaryName ?? ''
    case 'Scale':
      return `1 – ${field.max}`
    default:
      return ''
  }
}

type Row =
  | { kind: 'field'; id: string; sortOrder: number; field: FormField }
  | { kind: 'defect'; id: string; sortOrder: number; group: FormModuleDefect }

export default function ModuleCard({ module }: { module: FormModule }) {
  const queryClient = useQueryClient()
  const dictionaries = useDictionaries(false).data ?? []
  const { labelOf } = useDefectOptions()

  const [renaming, setRenaming] = useState(false)
  const [name, setName] = useState(module.name)
  const [sortOrder, setSortOrder] = useState(String(module.sortOrder))
  // null = formularz pola zamknięty, 'new' = dodawanie, inaczej id edytowanego pola
  const [editingField, setEditingField] = useState<string | 'new' | null>(null)
  // to samo dla grupy usterek: null = zamknięty, 'new' = dodawanie, inaczej id edytowanej grupy
  const [editingDefect, setEditingDefect] = useState<string | 'new' | null>(null)
  // rodzaj wstępnie wybrany w formularzu nowego pola po przełączeniu z formularza grupy usterek
  const [newFieldType, setNewFieldType] = useState<FieldType | undefined>(undefined)
  const [confirmDelete, setConfirmDelete] = useState<string | 'module' | null>(null)
  const [error, setError] = useState<string | null>(null)

  const refresh = () => queryClient.invalidateQueries({ queryKey: formTemplatesKey })

  const saveModule = useMutation({
    mutationFn: (body: FormModuleRequest) =>
      api(`/form-modules/${module.id}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: () => {
      setRenaming(false)
      return refresh()
    },
    onError: (e) => setError(e.message),
  })

  const deleteModule = useMutation({
    mutationFn: () => api(`/form-modules/${module.id}`, { method: 'DELETE' }),
    onSuccess: refresh,
    onError: (e) => setError(e.message),
  })

  const saveField = useMutation({
    mutationFn: (body: FormFieldRequest) =>
      editingField === 'new'
        ? api(`/form-modules/${module.id}/fields`, { method: 'POST', body: JSON.stringify(body) })
        : api(`/form-fields/${editingField}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: () => {
      setEditingField(null)
      return refresh()
    },
    onError: (e) => setError(e.message),
  })

  const deleteField = useMutation({
    mutationFn: (fieldId: string) => api(`/form-fields/${fieldId}`, { method: 'DELETE' }),
    onSuccess: refresh,
    onError: (e) => setError(e.message),
  })

  const saveDefect = useMutation({
    mutationFn: (body: FormModuleDefectRequest) =>
      editingDefect === 'new'
        ? api(`/form-modules/${module.id}/defects`, { method: 'POST', body: JSON.stringify(body) })
        : api(`/form-module-defects/${editingDefect}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: () => {
      setEditingDefect(null)
      return refresh()
    },
    onError: (e) => setError(e.message),
  })

  const deleteDefect = useMutation({
    mutationFn: (groupId: string) => api(`/form-module-defects/${groupId}`, { method: 'DELETE' }),
    onSuccess: refresh,
    onError: (e) => setError(e.message),
  })

  const submitModule = (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    saveModule.mutate({ name: name.trim(), sortOrder: Number(sortOrder) })
  }

  const editedField = module.fields.find((f) => f.id === editingField) ?? null
  const editedDefect = module.defects.find((g) => g.id === editingDefect) ?? null

  // Pola i grupy usterek w jednej tabeli, w kolejności z sortOrder.
  const rows: Row[] = [
    ...module.fields.map((field): Row => ({ kind: 'field', id: field.id, sortOrder: field.sortOrder, field })),
    ...module.defects.map((group): Row => ({ kind: 'defect', id: group.id, sortOrder: group.sortOrder, group })),
  ].sort((a, b) => a.sortOrder - b.sortOrder)

  const open = (kind: 'field' | 'defect', id: string | 'new') => {
    setError(null)
    setNewFieldType(undefined)
    setEditingField(kind === 'field' ? id : null)
    setEditingDefect(kind === 'defect' ? id : null)
  }

  return (
    <section className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
      {renaming ? (
        <form onSubmit={submitModule} className="flex flex-wrap items-end gap-3">
          <label className="space-y-1 text-sm">
            Module name
            <input value={name} onChange={(e) => setName(e.target.value)} maxLength={200} required />
          </label>
          <label className="space-y-1 text-sm">
            Sort order
            <input
              type="number"
              min={0}
              value={sortOrder}
              onChange={(e) => setSortOrder(e.target.value)}
              className="w-24"
              required
            />
          </label>
          <Button type="submit" disabled={saveModule.isPending}>
            {saveModule.isPending ? 'Saving…' : 'Save'}
          </Button>
          <Button variant="ghost" type="button" onClick={() => setRenaming(false)}>
            Cancel
          </Button>
        </form>
      ) : (
        <div className="flex items-center justify-between gap-3">
          <h2>{module.name}</h2>
          <div className="space-x-3 text-xs">
            <Button
              variant="link"
              type="button"
              onClick={() => {
                setName(module.name)
                setSortOrder(String(module.sortOrder))
                setError(null)
                setRenaming(true)
              }}
            >
              Edit module
            </Button>
            {confirmDelete === 'module' ? (
              <>
                <Button variant="danger" type="button" onClick={() => deleteModule.mutate()}>
                  Delete module and its fields
                </Button>
                <Button variant="link" type="button" onClick={() => setConfirmDelete(null)}>
                  Cancel
                </Button>
              </>
            ) : (
              <Button variant="link" type="button" onClick={() => setConfirmDelete('module')}>
                Delete module
              </Button>
            )}
          </div>
        </div>
      )}

      {error && <p className="text-bad">{error}</p>}

      <div className="overflow-x-auto">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="px-3 py-2">Label</th>
              <th className="px-3 py-2">Type</th>
              <th className="px-3 py-2">Details</th>
              <th className="px-3 py-2" />
            </tr>
          </thead>
          <tbody>
            {rows.map((row) => (
              <tr key={row.id} className="border-b border-line last:border-0">
                {row.kind === 'field' ? (
                  <>
                    <td className="px-3 py-2 font-medium">
                      {row.field.label}
                      {row.field.required && <span className="text-bad"> *</span>}
                    </td>
                    <td className="px-3 py-2 text-muted">
                      {isSystemType(row.field.type)
                        ? systemTypeLabels[row.field.type as keyof typeof systemTypeLabels]
                        : row.field.type}
                    </td>
                    <td className="px-3 py-2 text-muted">
                      {describe(row.field, dictionaries.find((d) => d.id === row.field.dictionaryId)?.name)}
                      {row.field.allowPhotos && ' · photos'}
                    </td>
                  </>
                ) : (
                  <>
                    <td className="px-3 py-2 font-medium">{labelOf(row.group.defectTypeId)}</td>
                    <td className="px-3 py-2 text-muted">Defect group</td>
                    <td className="px-3 py-2 text-muted">System block</td>
                  </>
                )}
                <td className="space-x-3 px-3 py-2 text-right text-xs">
                  <Button variant="link" type="button" onClick={() => open(row.kind, row.id)}>
                    Edit
                  </Button>
                  {confirmDelete === row.id ? (
                    <>
                      <Button
                        variant="danger"
                        type="button"
                        onClick={() => (row.kind === 'field' ? deleteField : deleteDefect).mutate(row.id)}
                      >
                        Confirm delete
                      </Button>
                      <Button variant="link" type="button" onClick={() => setConfirmDelete(null)}>
                        Cancel
                      </Button>
                    </>
                  ) : (
                    <Button variant="link" type="button" onClick={() => setConfirmDelete(row.id)}>
                      Delete
                    </Button>
                  )}
                </td>
              </tr>
            ))}
            {rows.length === 0 && (
              <tr>
                <td colSpan={4} className="px-3 py-4 text-center text-muted">
                  No fields yet.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {editingField === null && editingDefect === null ? (
        <Button type="button" onClick={() => open('field', 'new')}>
          Add field
        </Button>
      ) : editingDefect !== null ? (
        <DefectGroupForm
          key={editingDefect}
          group={editedDefect}
          saving={saveDefect.isPending}
          onSave={(body) => {
            setError(null)
            saveDefect.mutate(body)
          }}
          onCancel={() => setEditingDefect(null)}
          onPickField={(type) => {
            open('field', 'new')
            setNewFieldType(type)
          }}
        />
      ) : (
        // key resetuje formularz przy przejściu na inne pole, bo jego stan startuje z wartości początkowych
        <FieldForm
          key={`${editingField}-${newFieldType ?? ''}`}
          field={editedField}
          initialType={newFieldType}
          onPickDefectGroup={editingField === 'new' ? () => open('defect', 'new') : undefined}
          saving={saveField.isPending}
          onSave={(body) => {
            setError(null)
            saveField.mutate(body)
          }}
          onCancel={() => setEditingField(null)}
        />
      )}
    </section>
  )
}
