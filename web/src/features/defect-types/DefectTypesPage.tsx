import { useEffect, useState, type FormEvent } from 'react'
import { api } from '../../lib/api'
import { categoryLabel } from '../categories/categories'
import SelectInput from '../../components/SelectInput'
import { toNumberOrNull } from '../../lib/limits'
import type { Category } from '../categories/types'
import type { DefectType, DefectTypeRequest } from './types'
import type { Product } from '../products/types'

type Scope = 'all' | 'category' | 'product'
type Form = { name: string; parentId: string; tolerance: string; scope: Scope; categoryId: string; productId: string }

const emptyForm: Form = { name: '', parentId: '', tolerance: '0', scope: 'all', categoryId: '', productId: '' }

const toForm = (d: DefectType): Form => ({
  name: d.name,
  parentId: d.parentId ?? '',
  tolerance: String(d.tolerance),
  scope: d.productId ? 'product' : d.categoryId ? 'category' : 'all',
  categoryId: d.categoryId ?? '',
  productId: d.productId ?? '',
})

export default function DefectTypesPage() {
  const [includeInactive, setIncludeInactive] = useState(false)
  const [defectTypes, setDefectTypes] = useState<DefectType[]>([])
  const [categories, setCategories] = useState<Category[]>([])
  const [products, setProducts] = useState<Product[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  // null = formularz zamknięty, 'new' = dodawanie, inaczej id edytowanego typu
  const [editing, setEditing] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<Form>(emptyForm)
  const [saving, setSaving] = useState(false)
  // Zmiana tej liczby wymusza ponowne pobranie listy po zapisie lub zmianie statusu.
  const [reloadKey, setReloadKey] = useState(0)

  // Kategorie i produkty potrzebne tylko do list wyboru oraz do nazw w tabeli.
  useEffect(() => {
    const controller = new AbortController()
    Promise.all([
      api<Category[]>('/categories?includeInactive=true', { signal: controller.signal }),
      api<Product[]>('/products?includeInactive=true', { signal: controller.signal }),
    ])
      .then(([loadedCategories, loadedProducts]) => {
        setCategories(loadedCategories)
        setProducts(loadedProducts)
      })
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load categories and products.')
      })
    return () => controller.abort()
  }, [])

  useEffect(() => {
    const controller = new AbortController()
    setLoading(true)
    api<DefectType[]>(`/defect-types?includeInactive=${includeInactive}`, { signal: controller.signal })
      .then(setDefectTypes)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load problem types.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
  }, [includeInactive, reloadKey])

  // Drzewo na płasko, na dowolną głębokość: każdy typ, a zaraz pod nim jego podtypy (API zwraca je alfabetycznie).
  const ids = new Set(defectTypes.map((d) => d.id))
  const rows: { defectType: DefectType; depth: number }[] = []
  const addWithChildren = (defectType: DefectType, depth: number) => {
    rows.push({ defectType, depth })
    defectTypes.filter((d) => d.parentId === defectType.id).forEach((child) => addWithChildren(child, depth + 1))
  }
  // Typ, którego rodzica nie ma na liście, traktujemy jak główny, żeby nie zniknął z tabeli.
  defectTypes.filter((d) => d.parentId === null || !ids.has(d.parentId)).forEach((root) => addWithChildren(root, 0))

  // Rodzicem może być aktywny typ inny niż edytowany; cykle i resztę reguł sprawdza API.
  const parentOptions = defectTypes.filter((d) => d.isActive && d.id !== editing)
  const activeCategories = categories.filter((c) => c.isActive)
  const activeProducts = products.filter((p) => p.isActive)

  const scopeLabel = (d: DefectType) => {
    if (d.productId) {
      const product = products.find((p) => p.id === d.productId)
      return product ? `Product: ${product.name}` : 'Product'
    }
    if (d.categoryId) {
      const category = categories.find((c) => c.id === d.categoryId)
      return category ? `Category: ${categoryLabel(categories, category)}` : 'Category'
    }
    return 'All products'
  }

  const openNew = () => {
    setForm(emptyForm)
    setEditing('new')
    setError(null)
  }

  const openEdit = (defectType: DefectType) => {
    setForm(toForm(defectType))
    setEditing(defectType.id)
    setError(null)
  }

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const save = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      const body: DefectTypeRequest = {
        name: form.name.trim(),
        parentId: form.parentId || null,
        tolerance: toNumberOrNull(form.tolerance) ?? 0,
        categoryId: form.scope === 'category' ? form.categoryId || null : null,
        productId: form.scope === 'product' ? form.productId || null : null,
      }
      if (editing === 'new') await api('/defect-types', { method: 'POST', body: JSON.stringify(body) })
      else await api(`/defect-types/${editing}`, { method: 'PUT', body: JSON.stringify(body) })
      setEditing(null)
      setReloadKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the problem type.')
    } finally {
      setSaving(false)
    }
  }

  const toggleActive = async (defectType: DefectType) => {
    setError(null)
    try {
      await api(`/defect-types/${defectType.id}`, {
        method: 'PATCH',
        body: JSON.stringify({ isActive: !defectType.isActive }),
      })
      setReloadKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not change the problem type status.')
    }
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <h1>Problem types</h1>
        {editing === null && (
          <button type="button" onClick={openNew} className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white">
            New problem type
          </button>
        )}
      </div>

      {editing !== null && (
        <form onSubmit={save} className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
          <div className="grid gap-3 sm:grid-cols-2">
            <label className="space-y-1 text-sm">
              Name
              <input value={form.name} onChange={(e) => set('name', e.target.value)} className="w-full" required />
            </label>
            <label className="space-y-1 text-sm">
              Parent problem type
              <SelectInput value={form.parentId} onChange={(e) => set('parentId', e.target.value)}>
                <option value="">None (top level)</option>
                {parentOptions.map((d) => (
                  <option key={d.id} value={d.id}>
                    {d.name}
                  </option>
                ))}
              </SelectInput>
            </label>
            <label className="space-y-1 text-sm">
              Tolerance
              <input
                type="number"
                min="0"
                step="any"
                value={form.tolerance}
                onChange={(e) => set('tolerance', e.target.value)}
                className="w-full"
                required
              />
            </label>
            <label className="space-y-1 text-sm">
              Applies to
              <SelectInput value={form.scope} onChange={(e) => set('scope', e.target.value as Scope)}>
                <option value="all">All products</option>
                <option value="category">A category</option>
                <option value="product">A product</option>
              </SelectInput>
            </label>
            {form.scope === 'category' && (
              <label className="space-y-1 text-sm">
                Category
                <SelectInput value={form.categoryId} onChange={(e) => set('categoryId', e.target.value)} required>
                  <option value="">Select a category</option>
                  {activeCategories.map((c) => (
                    <option key={c.id} value={c.id}>
                      {categoryLabel(categories, c)}
                    </option>
                  ))}
                </SelectInput>
              </label>
            )}
            {form.scope === 'product' && (
              <label className="space-y-1 text-sm">
                Product
                <SelectInput value={form.productId} onChange={(e) => set('productId', e.target.value)} required>
                  <option value="">Select a product</option>
                  {activeProducts.map((p) => (
                    <option key={p.id} value={p.id}>
                      {p.name}
                    </option>
                  ))}
                </SelectInput>
              </label>
            )}
          </div>
          <div className="flex gap-2">
            <button
              type="submit"
              disabled={saving}
              className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white disabled:opacity-60"
            >
              {saving ? 'Saving…' : 'Save'}
            </button>
            <button type="button" onClick={() => setEditing(null)} className="rounded-xl px-4 py-2 text-sm text-muted">
              Cancel
            </button>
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
              <th className="px-4 py-3">Tolerance</th>
              <th className="px-4 py-3">Applies to</th>
              <th className="px-4 py-3">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {rows.map(({ defectType: d, depth }) => (
              <tr key={d.id} className="border-b border-line last:border-0">
                <td
                  className={`px-4 py-3 ${depth === 0 ? 'font-medium' : 'text-muted'}`}
                  style={{ paddingLeft: `${1 + depth * 1.5}rem` }}
                >
                  {d.name}
                </td>
                <td className="px-4 py-3">{d.tolerance}</td>
                <td className="px-4 py-3 text-muted">{scopeLabel(d)}</td>
                <td className="px-4 py-3">
                  <span
                    className={`rounded-full px-2 py-0.5 text-[11px] ${d.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                  >
                    {d.isActive ? 'Active' : 'Inactive'}
                  </span>
                </td>
                <td className="space-x-3 px-4 py-3 text-right text-xs">
                  <button type="button" onClick={() => openEdit(d)} className="text-muted">
                    Edit
                  </button>
                  <button type="button" onClick={() => toggleActive(d)} className="text-muted">
                    {d.isActive ? 'Deactivate' : 'Activate'}
                  </button>
                </td>
              </tr>
            ))}
            {!loading && rows.length === 0 && !error && (
              <tr>
                <td colSpan={5} className="px-4 py-6 text-center text-muted">
                  No problem types.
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
