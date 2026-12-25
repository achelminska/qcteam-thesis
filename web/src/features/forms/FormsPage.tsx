import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import Button from '../../components/Button'
import SelectInput from '../../components/SelectInput'
import { useInspectionTypes } from '../inspection-types/queries'
import FormPreview from './FormPreview'
import ModuleCard from './ModuleCard'
import ModuleTabs from './ModuleTabs'
import { formTemplatesKey, useFormTemplate, useFormTemplates } from './queries'
import type { FormModuleRequest } from './types'

export default function FormsPage() {
  const queryClient = useQueryClient()
  const [selectedTypeId, setSelectedTypeId] = useState<string | null>(null)
  const [addingModule, setAddingModule] = useState(false)
  const [previewing, setPreviewing] = useState(false)
  // Wybrana zakładka modułu, wspólna dla edycji i podglądu; przy zmianie typu wybór sam wraca na pierwszy moduł.
  const [selectedTabId, setSelectedTabId] = useState<string | null>(null)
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

  const activeModule = template?.modules.find((m) => m.id === selectedTabId) ?? template?.modules[0] ?? null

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
        <div className="flex flex-wrap items-center gap-3">
          {template && (
            <Button variant="ghost" type="button" onClick={() => setPreviewing((p) => !p)}>
              {previewing ? 'Back to editing' : 'Preview'}
            </Button>
          )}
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

      {template && previewing && <FormPreview
          template={template}
          hasSummaryStep={types.find((t) => t.id === typeId)?.hasSummaryStep ?? false}
          activeId={selectedTabId}
          onSelect={setSelectedTabId}
        />}

      {template && !previewing && (
        <>
          <ModuleTabs
            tabs={template.modules.map((m) => ({ id: m.id, name: m.name }))}
            activeId={addingModule ? null : (activeModule?.id ?? null)}
            onSelect={(id) => {
              setAddingModule(false)
              setSelectedTabId(id)
            }}
            onAdd={() => {
              setModuleName('')
              setModuleSortOrder(String(template.modules.length))
              setActionError(null)
              setAddingModule(true)
            }}
          />

          {addingModule ? (
            <form
              onSubmit={submitModule}
              className="space-y-4 rounded-2xl border border-line bg-surface p-5 shadow-lift"
            >
              <h2>New module</h2>
              <div className="grid gap-3 sm:grid-cols-[1fr_8rem]">
                <label className="space-y-1 text-sm">
                  Name
                  <input
                    value={moduleName}
                    onChange={(e) => setModuleName(e.target.value)}
                    className="w-full"
                    maxLength={200}
                    required
                    autoFocus
                  />
                </label>
                <label className="space-y-1 text-sm">
                  Sort order
                  <input
                    type="number"
                    min={0}
                    value={moduleSortOrder}
                    onChange={(e) => setModuleSortOrder(e.target.value)}
                    className="w-full"
                    required
                  />
                </label>
              </div>
              <div className="flex gap-2">
                <Button type="submit" disabled={createModule.isPending}>
                  {createModule.isPending ? 'Saving…' : 'Create module'}
                </Button>
                <Button variant="ghost" type="button" onClick={() => setAddingModule(false)}>
                  Cancel
                </Button>
              </div>
            </form>
          ) : (
            activeModule && <ModuleCard key={activeModule.id} module={activeModule} />
          )}
        </>
      )}

      {loading && <p className="text-sm text-muted">Loading…</p>}
    </div>
  )
}
