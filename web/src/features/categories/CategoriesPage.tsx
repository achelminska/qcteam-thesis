import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useNavigate } from 'react-router-dom'
import { api } from '../../lib/api'
import SelectInput from '../../components/SelectInput'
import { categoriesKey, useCategories } from './queries'
import type { Category, CategoryRequest } from './types'
import Button from '../../components/Button'

type Form = { name: string; parentId: string }

const emptyForm: Form = { name: '', parentId: '' }

const toForm = (c: Category): Form => ({ name: c.name, parentId: c.parentId ?? '' })

export default function CategoriesPage() {
  const [includeInactive, setIncludeInactive] = useState(false)
  // null = formularz zamknięty, 'new' = dodawanie, inaczej id edytowanej kategorii
  const [editing, setEditing] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<Form>(emptyForm)
  // Błąd ostatniego zapisu lub zmiany statusu; błąd pobierania listy bierzemy z samego zapytania.
  const [actionError, setActionError] = useState<string | null>(null)
  const queryClient = useQueryClient()
  const navigate = useNavigate()

  const categoriesQuery = useCategories(includeInactive)
  const categories = categoriesQuery.data ?? []
  const loading = categoriesQuery.isFetching
  const error = actionError ?? categoriesQuery.error?.message ?? null

  // Po zapisie lub zmianie statusu unieważniamy zapytania o kategorie, więc lista pobiera się sama.
  const refreshCategories = () => queryClient.invalidateQueries({ queryKey: categoriesKey })

  const saveCategory = useMutation({
    mutationFn: (body: CategoryRequest) =>
      editing === 'new'
        ? api('/categories', { method: 'POST', body: JSON.stringify(body) })
        : api(`/categories/${editing}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: () => {
      setEditing(null)
      return refreshCategories()
    },
    onError: (e) => setActionError(e.message),
  })
  const saving = saveCategory.isPending

  const changeStatus = useMutation({
    mutationFn: (category: Category) =>
      api(`/categories/${category.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !category.isActive }) }),
    onSuccess: refreshCategories,
    onError: (e) => setActionError(e.message),
  })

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
    setActionError(null)
  }

  const openEdit = (category: Category) => {
    setForm(toForm(category))
    setEditing(category.id)
    setActionError(null)
  }

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const save = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    saveCategory.mutate({
      name: form.name.trim(),
      parentId: form.parentId || null,
      // Kolejność jest alfabetyczna, więc ręcznego porządku nie używamy (API nadal przyjmuje to pole).
      sortOrder: 0,
    })
  }

  const toggleActive = (category: Category) => {
    setActionError(null)
    changeStatus.mutate(category)
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <h1>Categories</h1>
        {editing === null && (
          <Button type="button" onClick={openNew}>
            New category
          </Button>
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
                  <Button variant="link" type="button" onClick={() => openEdit(c)}>
                    Edit
                  </Button>
                  <Button variant="link" type="button" onClick={() => navigate(`/categories/${c.id}/specifications`)}>
                    Specifications
                  </Button>
                  <Button variant="link" type="button" onClick={() => toggleActive(c)}>
                    {c.isActive ? 'Deactivate' : 'Activate'}
                  </Button>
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
