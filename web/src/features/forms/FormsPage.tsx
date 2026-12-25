import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import Button from '../../components/Button'
import SelectInput from '../../components/SelectInput'
import { useInspectionTypes } from '../inspection-types/queries'
import ModuleCard from './ModuleCard'
import { formTemplatesKey, useFormTemplate, useFormTemplates } from './queries'
import type { FormModuleRequest } from './types'

export default function FormsPage() {
  const queryClient = useQueryClient()
  const [selectedTypeId, setSelectedTypeId] = useState<string | null>(null)
  const [addingModule, setAddingModule] = useState(false)
  const [moduleName, setModuleName] = useState('')
  const [moduleSortOrder, setModuleSortOrder] = useState('0')
  // Błąd ostatniej akcji; błędy pobierania bierzemy z samych zapytań.
  const [actionError, setActionError] = useState<string | null>(null)

  const typesQuery = useInspectionTypes({ includeInactive: false })
  const types = typesQuery.data ?? []
  // Dopóki nic nie wybrano, pokazujemy pierwszy typ z listy.
  const typeId = selectedTypeId ?? types[0]?.id ?? null

  const templatesQuery = useFormTemplates(typeId)
  // Na razie jest tylko szablon globalny, więc to zawsze jeden szablon na typ.
  const templateSummary = templatesQuery.data?.[0] ?? null
  const templateQuery = useFormTemplate(templateSummary?.id ?? null)
  const template = templateQuery.data ?? null

  const error =
    actionError ?? typesQuery.error?.message ?? templatesQuery.error?.message ?? templateQuery.error?.message ?? null
  const loading = typesQuery.isFetching || templatesQuery.isFetching || templateQuery.isFetching

  const refresh = () => queryClient.invalidateQueries({ queryKey: formTemplatesKey })

  const createTemplate = useMutation({
    mutationFn: () => api('/form-templates', { method: 'POST', body: JSON.stringify({ inspectionTypeId: typeId }) }),
    onSuccess: refresh,
    onError: (e) => setActionError(e.message),
  })

  const createModule = useMutation({
    mutationFn: (body: FormModuleRequest) =>
      api(`/form-templates/${template?.id}/modules`, { method: 'POST', body: JSON.stringify(body) }),
    onSuccess: () => {
      setAddingModule(false)
      return refresh()
    },
    onError: (e) => setActionError(e.message),
  })

  const submitModule = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    createModule.mutate({ name: moduleName.trim(), sortOrder: Number(moduleSortOrder) })
  }

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1>Forms</h1>
        <label className="flex items-center gap-2 text-sm">
          Inspection type
          <SelectInput
            className="w-56"
            value={typeId ?? ''}
            onChange={(e) => {
              setSelectedTypeId(e.target.value)
              setAddingModule(false)
              setActionError(null)
            }}
          >
            {types.map((t) => (
              <option key={t.id} value={t.id}>
                {t.name}
              </option>
            ))}
          </SelectInput>
        </label>
      </div>

      {error && <p className="text-bad">{error}</p>}

      {typeId !== null && !loading && templateSummary === null && (
        <div className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
          <p className="text-muted">This inspection type has no form yet.</p>
          <Button
            type="button"
            disabled={createTemplate.isPending}
            onClick={() => {
              setActionError(null)
              createTemplate.mutate()
            }}
          >
            {createTemplate.isPending ? 'Creating…' : 'Create form'}
          </Button>
        </div>
      )}

      {template && (
        <>
          {template.modules.map((m) => (
            <ModuleCard key={m.id} module={m} />
          ))}

          {addingModule ? (
            <form
              onSubmit={submitModule}
              className="flex flex-wrap items-end gap-3 rounded-2xl border border-line bg-surface p-5 shadow-lift"
            >
              <label className="space-y-1 text-sm">
                Module name
                <input value={moduleName} onChange={(e) => setModuleName(e.target.value)} maxLength={200} required />
              </label>
              <label className="space-y-1 text-sm">
                Sort order
                <input
                  type="number"
                  min={0}
                  value={moduleSortOrder}
                  onChange={(e) => setModuleSortOrder(e.target.value)}
                  className="w-24"
                  required
                />
              </label>
              <Button type="submit" disabled={createModule.isPending}>
                {createModule.isPending ? 'Saving…' : 'Save'}
              </Button>
              <Button variant="ghost" type="button" onClick={() => setAddingModule(false)}>
                Cancel
              </Button>
            </form>
          ) : (
            <Button
              type="button"
              onClick={() => {
                setModuleName('')
                setModuleSortOrder(String(template.modules.length))
                setActionError(null)
                setAddingModule(true)
              }}
            >
              Add module
            </Button>
          )}
        </>
      )}

      {loading && <p className="text-sm text-muted">Loading…</p>}
    </div>
  )
}
