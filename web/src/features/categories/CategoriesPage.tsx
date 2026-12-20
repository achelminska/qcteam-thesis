import { useEffect, useState, type FormEvent } from 'react'
import { api } from '../../lib/api'
import SelectInput from '../../components/SelectInput'
import type { Category, CategoryRequest } from './types'

type Form = { name: string; parentId: string }

const emptyForm: Form = { name: '', parentId: '' }

const toForm = (c: Category): Form => ({ name: c.name, parentId: c.parentId ?? '' })

export default function CategoriesPage() {
  const [includeInactive, setIncludeInactive] = useState(false)
  const [categories, setCategories] = useState<Category[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  // null = formularz zamknięty, 'new' = dodawanie, inaczej id edytowanej kategorii
  const [editing, setEditing] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<Form>(emptyForm)
  const [saving, setSaving] = useState(false)
  // Zmiana tej liczby wymusza ponowne pobranie listy po zapisie lub zmianie statusu.
  const [reloadKey, setReloadKey] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    setLoading(true)
    api<Category[]>(`/categories?includeInactive=${includeInactive}`, { signal: controller.signal })
      .then(setCategories)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load categories.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
  }, [includeInactive, reloadKey])

  // Drzewo na płasko: kategoria główna, a pod nią jej podkategorie (API zwraca je alfabetycznie).
  const roots = categories.filter((c) => c.parentId === null)
  const rows = roots.flatMap((root) => [
    { category: root, depth: 0 },
    ...categories.filter((c) => c.parentId === root.id).map((category) => ({ category, depth: 1 })),
  ])

  // Rodzicem może być tylko aktywna kategoria główna, i nie ta sama, którą edytujemy.
  const parentOptions = roots.filter((c) => c.isActive && c.id !== editing)

  const openNew = () => {
    setForm(emptyForm)
    setEditing('new')
    setError(null)
  }

  const openEdit = (category: Category) => {
    setForm(toForm(category))
    setEditing(category.id)
    setError(null)
  }

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const save = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      const body: CategoryRequest = {
        name: form.name.trim(),
        parentId: form.parentId || null,
        // Kolejność jest alfabetyczna, więc ręcznego porządku nie używamy (API nadal przyjmuje to pole).
        sortOrder: 0,
      }
      if (editing === 'new') await api('/categories', { method: 'POST', body: JSON.stringify(body) })
      else await api(`/categories/${editing}`, { method: 'PUT', body: JSON.stringify(body) })
      setEditing(null)
      setReloadKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the category.')
    } finally {
      setSaving(false)
    }
  }

  const toggleActive = async (category: Category) => {
    setError(null)
    try {
      await api(`/categories/${category.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !category.isActive }) })
      setReloadKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not change the category status.')
    }
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <h1>Categories</h1>
        {editing === null && (
          <button type="button" onClick={openNew} className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white">
            New category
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
              Parent category
              <SelectInput value={form.parentId} onChange={(e) => set('parentId', e.target.value)}>
                <option value="">None (top level)</option>
                {parentOptions.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.name}
                  </option>
                ))}
              </SelectInput>
            </label>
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
              <th className="px-4 py-3">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {rows.map(({ category: c, depth }) => (
              <tr key={c.id} className="border-b border-line last:border-0">
                <td className={`px-4 py-3 ${depth === 0 ? 'font-medium' : 'pl-10 text-muted'}`}>{c.name}</td>
                <td className="px-4 py-3">
                  <span
                    className={`rounded-full px-2 py-0.5 text-[11px] ${c.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                  >
                    {c.isActive ? 'Active' : 'Inactive'}
                  </span>
                </td>
                <td className="space-x-3 px-4 py-3 text-right text-xs">
                  <button type="button" onClick={() => openEdit(c)} className="text-muted">
                    Edit
                  </button>
                  <button type="button" onClick={() => toggleActive(c)} className="text-muted">
                    {c.isActive ? 'Deactivate' : 'Activate'}
                  </button>
                </td>
              </tr>
            ))}
            {!loading && rows.length === 0 && !error && (
              <tr>
                <td colSpan={3} className="px-4 py-6 text-center text-muted">
                  No categories.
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
