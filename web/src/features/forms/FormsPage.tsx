import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import Button from '../../components/Button'
import SelectInput from '../../components/SelectInput'
import { useCategories } from '../categories/queries'
import { useInspectionTypes } from '../inspection-types/queries'
import { useProducts } from '../products/queries'
import FormPreview from './FormPreview'
import InheritedElements from './InheritedElements'
import { categoryChain, categoryOptions, FormLayerContext, productOptions } from './layer'
import ModuleCard from './ModuleCard'
import ModuleTabs from './ModuleTabs'
import { formTemplatesKey, useEffectiveForm, useFormTemplate, useFormTemplates, type FormTarget } from './queries'
import type { FormLayerScope, FormModuleRequest, FormTemplateRequest } from './types'

type View = 'own' | 'inherited' | 'preview'

const scopeLabels: Record<FormLayerScope, string> = { Global: 'All products', Category: 'Category', Product: 'Product' }

export default function FormsPage() {
  const queryClient = useQueryClient()
  const [selectedTypeId, setSelectedTypeId] = useState<string | null>(null)
  const [addingModule, setAddingModule] = useState(false)
  const [view, setView] = useState<View>('own')
  const [scope, setScope] = useState<FormLayerScope>('Global')
  const [categoryId, setCategoryId] = useState('')
  const [productId, setProductId] = useState('')
  // Wybrana zakładka modułu, wspólna dla edycji i podglądu; przy zmianie typu wybór sam wraca na pierwszy moduł.
  const [selectedTabId, setSelectedTabId] = useState<string | null>(null)
  const [moduleName, setModuleName] = useState('')
  const [moduleSortOrder, setModuleSortOrder] = useState('0')
  // Moduł z warstwy wyżej, do którego nowy moduł dokłada pola; pusty = zwykły, osobny moduł.
  const [extendsModuleId, setExtendsModuleId] = useState('')
  // Błąd ostatniej akcji; błędy pobierania bierzemy z samych zapytań.
  const [actionError, setActionError] = useState<string | null>(null)

  const typesQuery = useInspectionTypes({ includeInactive: false })
  const types = typesQuery.data ?? []
  // Dopóki nic nie wybrano, pokazujemy pierwszy typ z listy.
  const typeId = selectedTypeId ?? types[0]?.id ?? null

  const categories = useCategories(false).data ?? []
  const products = useProducts({ includeInactive: false }).data ?? []
  const categoryChoices = categoryOptions(categories)
  const productChoices = productOptions(products)
  const targetId = scope === 'Category' ? categoryId : scope === 'Product' ? productId : ''
  const pickedProduct = products.find((p) => p.id === productId)

  // Dla czego składamy formularz i czyje usterki wolno wybierać w tej warstwie.
  const target: FormTarget =
    scope === 'Category' ? { categoryId } : scope === 'Product' ? { productId } : {}
  const layer = {
    categoryIds: scope === 'Category' ? categoryChain(categories, categoryId) : categoryChain(categories, pickedProduct?.categoryId),
    productId: scope === 'Product' ? productId : null,
  }
  // Co warstwa dziedziczy: formularz złożony z warstw wyżej.
  const parentTarget: FormTarget =
    scope === 'Category'
      ? { categoryId: categories.find((c) => c.id === categoryId)?.parentId ?? undefined }
      : { categoryId: pickedProduct?.categoryId }

  const templatesQuery = useFormTemplates(typeId)
  // Szablon wybranej warstwy: dla typu inspekcji może być po jednym na wszystkie produkty, kategorię i produkt.
  const templateSummary =
    (scope === 'Global' || targetId !== '') && templatesQuery.data
      ? (templatesQuery.data.find(
          (t) =>
            t.scope === scope &&
            (scope === 'Global' || (scope === 'Category' ? t.categoryId === categoryId : t.productId === productId)),
        ) ?? null)
      : null
  const templateQuery = useFormTemplate(templateSummary?.id ?? null)
  const template = templateQuery.data ?? null

  const hasTemplate = templateSummary !== null
  const inheritedQuery = useEffectiveForm(
    typeId,
    parentTarget,
    hasTemplate && scope !== 'Global' && (view === 'inherited' || addingModule),
  )
  const effectiveQuery = useEffectiveForm(typeId, target, hasTemplate && view === 'preview')
  // Moduły z warstw wyżej, do których ta warstwa może jeszcze dołożyć pola (po jednym rozszerzeniu na moduł).
  const extendableModules = (inheritedQuery.data?.modules ?? []).filter(
    (m) => !template?.modules.some((own) => own.extendsModuleId === m.id),
  )
  const hasSummaryStep = types.find((t) => t.id === typeId)?.hasSummaryStep ?? false

  const activeModule = template?.modules.find((m) => m.id === selectedTabId) ?? template?.modules[0] ?? null

  const error =
    actionError ??
    typesQuery.error?.message ??
    templatesQuery.error?.message ??
    templateQuery.error?.message ??
    inheritedQuery.error?.message ??
    effectiveQuery.error?.message ??
    null
  const loading =
    typesQuery.isFetching ||
    templatesQuery.isFetching ||
    templateQuery.isFetching ||
    inheritedQuery.isFetching ||
    effectiveQuery.isFetching

  const refresh = () => queryClient.invalidateQueries({ queryKey: formTemplatesKey })

  const createTemplate = useMutation({
    mutationFn: (body: FormTemplateRequest) => api('/form-templates', { method: 'POST', body: JSON.stringify(body) }),
    onSuccess: refresh,
    onError: (e) => setActionError(e.message),
  })

  // Moduł warstwy, który dokłada pola do odziedziczonego modułu, i czy po przejściu do niego od razu otworzyć nowe pole.
  const [openNewFieldIn, setOpenNewFieldIn] = useState<string | null>(null)

  // Przechodzi do edycji własnego modułu warstwy, od razu z otwartym formularzem nowego pola.
  const goToNewField = (moduleId: string) => {
    setSelectedTabId(moduleId)
    setOpenNewFieldIn(moduleId)
    setView('own')
  }

  const createModule = useMutation({
    mutationFn: (body: FormModuleRequest) =>
      api<{ id: string }>(`/form-templates/${template?.id}/modules`, { method: 'POST', body: JSON.stringify(body) }),
    onSuccess: async (created, body) => {
      setAddingModule(false)
      await refresh()
      if (body.extendsModuleId) goToNewField(created.id)
    },
    onError: (e) => setActionError(e.message),
  })

  const submitModule = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    createModule.mutate({
      name: moduleName.trim(),
      sortOrder: Number(moduleSortOrder),
      extendsModuleId: extendsModuleId || null,
    })
  }

  const selectScope = (next: FormLayerScope) => {
    setScope(next)
    setView('own')
    setAddingModule(false)
    setSelectedTabId(null)
    setActionError(null)
  }

  const selectTarget = (set: (id: string) => void) => (id: string) => {
    set(id)
    setView('own')
    setAddingModule(false)
    setSelectedTabId(null)
    setActionError(null)
  }

  const views: { id: View; label: string }[] = [
    { id: 'own', label: scope === 'Global' ? 'Edit' : 'Own elements' },
    ...(scope === 'Global' ? [] : [{ id: 'inherited' as const, label: 'Inherited' }]),
    { id: 'preview', label: 'Preview' },
  ]

  return (
    <FormLayerContext.Provider value={layer}>
      <div className="space-y-4">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <h1>Forms</h1>
          <div className="flex flex-wrap items-center gap-3">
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

        <div className="flex flex-wrap items-center gap-3 text-sm">
          <label className="flex items-center gap-2">
            Layer
            <SelectInput className="w-40" value={scope} onChange={(e) => selectScope(e.target.value as FormLayerScope)}>
              {(Object.keys(scopeLabels) as FormLayerScope[]).map((s) => (
                <option key={s} value={s}>
                  {scopeLabels[s]}
                </option>
              ))}
            </SelectInput>
          </label>
          {scope !== 'Global' && (
            <SelectInput
              className="w-64"
              value={targetId}
              onChange={(e) => selectTarget(scope === 'Category' ? setCategoryId : setProductId)(e.target.value)}
            >
              <option value="">{scope === 'Category' ? 'Choose a category…' : 'Choose a product…'}</option>
              {(scope === 'Category' ? categoryChoices : productChoices).map((o) => (
                <option key={o.id} value={o.id}>
                  {o.label}
                </option>
              ))}
            </SelectInput>
          )}
        </div>

        {error && <p className="text-bad">{error}</p>}

        {typeId !== null && !loading && templateSummary === null && (scope === 'Global' || targetId !== '') && (
          <div className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
            <p className="text-muted">
              {scope === 'Global'
                ? 'This inspection type has no form yet.'
                : 'This layer has no form yet. It starts empty and inherits everything from the layers above.'}
            </p>
            <Button
              type="button"
              disabled={createTemplate.isPending}
              onClick={() => {
                setActionError(null)
                createTemplate.mutate({
                  inspectionTypeId: typeId,
                  scope,
                  categoryId: scope === 'Category' ? categoryId : null,
                  productId: scope === 'Product' ? productId : null,
                })
              }}
            >
              {createTemplate.isPending ? 'Creating…' : 'Create form'}
            </Button>
          </div>
        )}

        {template && (
          <div className="flex gap-2">
            {views.map((v) => (
              <Button
                key={v.id}
                variant={view === v.id ? 'primary' : 'ghost'}
                type="button"
                onClick={() => {
                  setView(v.id)
                  setAddingModule(false)
                }}
              >
                {v.label}
              </Button>
            ))}
          </div>
        )}

        {template && view === 'preview' && effectiveQuery.data && (
          <FormPreview
            modules={effectiveQuery.data.modules}
            hasSummaryStep={hasSummaryStep}
            activeId={selectedTabId}
            onSelect={setSelectedTabId}
          />
        )}

        {template && view === 'inherited' && inheritedQuery.data && (
          <InheritedElements
            template={template}
            inherited={inheritedQuery.data.modules}
            onError={setActionError}
            onAddField={(moduleId) => {
              setActionError(null)
              const own = template.modules.find((m) => m.extendsModuleId === moduleId)

              if (own) goToNewField(own.id)
              else createModule.mutate({ name: '', sortOrder: 0, extendsModuleId: moduleId })
            }}
          />
        )}

        {template && view === 'own' && (
          <>
            <ModuleTabs
              tabs={template.modules.map((m) => ({ id: m.id, name: m.extendsModuleId ? `${m.name} +` : m.name }))}
              activeId={addingModule ? null : (activeModule?.id ?? null)}
              onSelect={(id) => {
                setAddingModule(false)
                setSelectedTabId(id)
              }}
              onAdd={() => {
                setModuleName('')
                setExtendsModuleId('')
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
              {extendableModules.length > 0 && (
                <label className="block space-y-1 text-sm">
                  Add fields to
                  <SelectInput
                    value={extendsModuleId}
                    onChange={(e) => setExtendsModuleId(e.target.value)}
                  >
                    <option value="">A new module</option>
                    {extendableModules.map((m) => (
                      <option key={m.id} value={m.id}>
                        {m.name} (from the layers above)
                      </option>
                    ))}
                  </SelectInput>
                </label>
              )}
              {extendsModuleId === '' && (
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
              )}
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
            activeModule && (
              <ModuleCard key={activeModule.id} module={activeModule} startAdding={openNewFieldIn === activeModule.id} />
            )
          )}
          </>
        )}

        {loading && <p className="text-sm text-muted">Loading…</p>}
      </div>
    </FormLayerContext.Provider>
  )
}
