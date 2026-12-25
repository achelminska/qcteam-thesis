import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { inspectionTypesKey, useInspectionTypes } from './queries'
import type { InspectionType, InspectionTypeRequest, ReasonMode } from './types'
import Button from '../../components/Button'
import SelectInput from '../../components/SelectInput'

type Form = {
  name: string
  description: string
  color: string
  sortOrder: string
  autoAccept: boolean
  allowedByDefault: boolean
  hasSummaryStep: boolean
  reasonMode: ReasonMode
  // jeden powód w linijce
  reasons: string
}

const emptyForm: Form = {
  name: '',
  description: '',
  color: '',
  sortOrder: '0',
  autoAccept: false,
  allowedByDefault: true,
  hasSummaryStep: true,
  reasonMode: 'None',
  reasons: '',
}

const toForm = (t: InspectionType): Form => ({
  name: t.name,
  description: t.description ?? '',
  color: t.color ?? '',
  sortOrder: String(t.sortOrder),
  autoAccept: t.autoAccept,
  allowedByDefault: t.allowedByDefault,
  hasSummaryStep: t.hasSummaryStep,
  reasonMode: t.reasonMode,
  reasons: t.reasons.join('\n'),
})

const reasonModes: { value: ReasonMode; label: string }[] = [
  { value: 'None', label: 'No reason' },
  { value: 'Optional', label: 'Reason optional' },
  { value: 'Required', label: 'Reason required' },
]

export default function InspectionTypesPage() {
  const [includeInactive, setIncludeInactive] = useState(false)
  // null = formularz zamknięty, 'new' = dodawanie, inaczej id edytowanego typu
  const [editing, setEditing] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<Form>(emptyForm)
  // Błąd ostatniego zapisu lub zmiany statusu; błąd pobierania listy bierzemy z samego zapytania.
  const [actionError, setActionError] = useState<string | null>(null)
  const queryClient = useQueryClient()

  const typesQuery = useInspectionTypes({ includeInactive })
  const types = typesQuery.data ?? []
  const loading = typesQuery.isFetching
  const error = actionError ?? typesQuery.error?.message ?? null

  // Po zapisie lub zmianie statusu unieważniamy zapytania o typy, więc lista pobiera się sama.
  const refreshTypes = () => queryClient.invalidateQueries({ queryKey: inspectionTypesKey })

  const saveType = useMutation({
    mutationFn: (body: InspectionTypeRequest) =>
      editing === 'new'
        ? api('/inspection-types', { method: 'POST', body: JSON.stringify(body) })
        : api(`/inspection-types/${editing}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: () => {
      setEditing(null)
      return refreshTypes()
    },
    onError: (e) => setActionError(e.message),
  })
  const saving = saveType.isPending

  const changeStatus = useMutation({
    mutationFn: (type: InspectionType) =>
      api(`/inspection-types/${type.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !type.isActive }) }),
    onSuccess: refreshTypes,
    onError: (e) => setActionError(e.message),
  })

  const openNew = () => {
    setForm(emptyForm)
    setEditing('new')
    setActionError(null)
  }

  const openEdit = (type: InspectionType) => {
    setForm(toForm(type))
    setEditing(type.id)
    setActionError(null)
  }

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const save = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    saveType.mutate({
      name: form.name.trim(),
      description: form.description.trim() || null,
      color: form.color || null,
      sortOrder: Number(form.sortOrder),
      autoAccept: form.autoAccept,
      allowedByDefault: form.allowedByDefault,
      hasSummaryStep: form.hasSummaryStep,
      reasonMode: form.reasonMode,
      // przy trybie "No reason" powodów nie wysyłamy, nawet jeśli zostały w polu
      reasons:
        form.reasonMode === 'None'
          ? []
          : form.reasons
              .split('\n')
              .map((line) => line.trim())
              .filter(Boolean),
    })
  }

  const toggleActive = (type: InspectionType) => {
    setActionError(null)
    changeStatus.mutate(type)
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <h1>Inspection types</h1>
        {editing === null && (
          <Button type="button" onClick={openNew}>
            New inspection type
          </Button>
        )}
      </div>

      {editing !== null && (
        <form onSubmit={save} className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
          <div className="grid gap-3 sm:grid-cols-2">
            <label className="space-y-1 text-sm">
              Name
              <input
                value={form.name}
                onChange={(e) => set('name', e.target.value)}
                className="w-full"
                maxLength={200}
                required
              />
            </label>
            <label className="space-y-1 text-sm">
              Sort order
              <input
                type="number"
                min={0}
                value={form.sortOrder}
                onChange={(e) => set('sortOrder', e.target.value)}
                className="w-full"
                required
              />
            </label>
            <label className="space-y-1 text-sm sm:col-span-2">
              Description
              <input
                value={form.description}
                onChange={(e) => set('description', e.target.value)}
                className="w-full"
                maxLength={1000}
              />
            </label>
            <div className="space-y-1 text-sm">
              Color
              <div className="flex items-center gap-3">
                <input
                  type="color"
                  value={form.color || '#cccccc'}
                  onChange={(e) => set('color', e.target.value.toUpperCase())}
                  aria-label="Color"
                />
                {form.color ? (
                  <Button variant="link" type="button" onClick={() => set('color', '')}>
                    No color
                  </Button>
                ) : (
                  <span className="text-muted">No color</span>
                )}
              </div>
            </div>
            <label className="space-y-1 text-sm">
              Reason for finishing
              <SelectInput
                value={form.reasonMode}
                onChange={(e) => set('reasonMode', e.target.value as ReasonMode)}
              >
                {reasonModes.map((m) => (
                  <option key={m.value} value={m.value}>
                    {m.label}
                  </option>
                ))}
              </SelectInput>
            </label>
            {form.reasonMode !== 'None' && (
              <label className="space-y-1 text-sm sm:col-span-2">
                Reasons (one per line)
                <textarea
                  value={form.reasons}
                  onChange={(e) => set('reasons', e.target.value)}
                  className="w-full"
                  rows={4}
                />
              </label>
            )}
          </div>
          <div className="flex flex-wrap gap-x-6 gap-y-2 text-sm">
            <label className="flex items-center gap-2">
              <input type="checkbox" checked={form.autoAccept} onChange={(e) => set('autoAccept', e.target.checked)} />
              Accept automatically
            </label>
            <label className="flex items-center gap-2">
              <input
                type="checkbox"
                checked={form.allowedByDefault}
                onChange={(e) => set('allowedByDefault', e.target.checked)}
              />
              Allowed by default
            </label>
            <label className="flex items-center gap-2">
              <input
                type="checkbox"
                checked={form.hasSummaryStep}
                onChange={(e) => set('hasSummaryStep', e.target.checked)}
              />
              Summary step
            </label>
          </div>
          <div className="flex gap-2">
            <Button type="submit" disabled={saving}>
              {saving ? 'Saving…' : 'Save'}
            </Button>
            <Button variant="ghost" type="button" onClick={() => setEditing(null)}>
              Cancel
            </Button>
          </div>
        </form>
      )}

      <label className="flex items-center gap-2 text-sm">
        <input type="checkbox" checked={includeInactive} onChange={(e) => setIncludeInactive(e.target.checked)} />
        Show inactive
      </label>

      {error && <p className="text-bad">{error}</p>}

      <div className="overflow-x-auto rounded-2xl border border-line bg-surface shadow-lift">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="px-4 py-3">Name</th>
              <th className="px-4 py-3">Description</th>
              <th className="px-4 py-3">Settings</th>
              <th className="px-4 py-3">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {types.map((t) => (
              <tr key={t.id} className="border-b border-line last:border-0">
                <td className="px-4 py-3 font-medium">
                  <span className="flex items-center gap-2">
                    <span
                      className="size-3 shrink-0 rounded-full border border-line"
                      style={{ backgroundColor: t.color ?? 'transparent' }}
                    />
                    {t.name}
                  </span>
                </td>
                <td className="px-4 py-3 text-muted">{t.description}</td>
                <td className="px-4 py-3 text-muted">
                  {[
                    t.autoAccept && 'Auto-accept',
                    t.allowedByDefault && 'Allowed by default',
                    t.hasSummaryStep && 'Summary step',
                    t.reasonMode !== 'None' && `Reason ${t.reasonMode.toLowerCase()} (${t.reasons.length})`,
                  ]
                    .filter(Boolean)
                    .join(' · ') || '–'}
                </td>
                <td className="px-4 py-3">
                  <span
                    className={`rounded-full px-2 py-0.5 text-[11px] ${t.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                  >
                    {t.isActive ? 'Active' : 'Inactive'}
                  </span>
                </td>
                <td className="space-x-3 px-4 py-3 text-right text-xs">
                  <Button variant="link" type="button" onClick={() => openEdit(t)}>
                    Edit
                  </Button>
                  <Button variant="link" type="button" onClick={() => toggleActive(t)}>
                    {t.isActive ? 'Deactivate' : 'Activate'}
                  </Button>
                </td>
              </tr>
            ))}
            {!loading && types.length === 0 && !error && (
              <tr>
                <td colSpan={5} className="px-4 py-6 text-center text-muted">
                  No inspection types.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {loading && <p className="text-sm text-muted">Loading…</p>}
    </div>
  )
}
