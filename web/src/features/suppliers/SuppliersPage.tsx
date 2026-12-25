import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { useDebouncedValue } from '../../lib/useDebouncedValue'
import { suppliersKey, useSuppliers } from './queries'
import type { Supplier, SupplierRequest } from './types'

type Form = { name: string; contactPerson: string; email: string; phone: string; address: string }

const emptyForm: Form = { name: '', contactPerson: '', email: '', phone: '', address: '' }

const toForm = (s: Supplier): Form => ({
  name: s.name,
  contactPerson: s.contactPerson ?? '',
  email: s.email ?? '',
  phone: s.phone ?? '',
  address: s.address ?? '',
})

// Puste pole to brak wartości (null), reszta po przycięciu spacji.
const orNull = (value: string) => value.trim() || null

export default function SuppliersPage() {
  const [search, setSearch] = useState('')
  const [includeInactive, setIncludeInactive] = useState(false)
  // null = formularz zamknięty, 'new' = dodawanie, inaczej id edytowanego dostawcy
  const [editing, setEditing] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<Form>(emptyForm)
  // Błąd ostatniego zapisu lub zmiany statusu; błąd pobierania listy bierzemy z samego zapytania.
  const [actionError, setActionError] = useState<string | null>(null)
  const queryClient = useQueryClient()

  // Zapytanie leci po 300 ms przerwy w pisaniu, żeby nie wołać API przy każdej literze.
  const debouncedSearch = useDebouncedValue(search)
  const suppliersQuery = useSuppliers({ search: debouncedSearch, includeInactive })
  const suppliers = suppliersQuery.data ?? []
  const loading = suppliersQuery.isFetching
  const error = actionError ?? suppliersQuery.error?.message ?? null

  // Po zapisie lub zmianie statusu unieważniamy zapytania o dostawców, więc lista pobiera się sama.
  const refreshSuppliers = () => queryClient.invalidateQueries({ queryKey: suppliersKey })

  const saveSupplier = useMutation({
    mutationFn: (body: SupplierRequest) =>
      editing === 'new'
        ? api('/suppliers', { method: 'POST', body: JSON.stringify(body) })
        : api(`/suppliers/${editing}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: () => {
      setEditing(null)
      return refreshSuppliers()
    },
    onError: (e) => setActionError(e.message),
  })
  const saving = saveSupplier.isPending

  const changeStatus = useMutation({
    mutationFn: (supplier: Supplier) =>
      api(`/suppliers/${supplier.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !supplier.isActive }) }),
    onSuccess: refreshSuppliers,
    onError: (e) => setActionError(e.message),
  })

  const openNew = () => {
    setForm(emptyForm)
    setEditing('new')
    setActionError(null)
  }

  const openEdit = (supplier: Supplier) => {
    setForm(toForm(supplier))
    setEditing(supplier.id)
    setActionError(null)
  }

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const save = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    saveSupplier.mutate({
      name: form.name.trim(),
      contactPerson: orNull(form.contactPerson),
      email: orNull(form.email),
      phone: orNull(form.phone),
      address: orNull(form.address),
    })
  }

  const toggleActive = (supplier: Supplier) => {
    setActionError(null)
    changeStatus.mutate(supplier)
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <h1>Suppliers</h1>
        {editing === null && (
          <button type="button" onClick={openNew} className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white">
            New supplier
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
              Contact person
              <input value={form.contactPerson} onChange={(e) => set('contactPerson', e.target.value)} className="w-full" />
            </label>
            <label className="space-y-1 text-sm">
              Email
              <input type="email" value={form.email} onChange={(e) => set('email', e.target.value)} className="w-full" />
            </label>
            <label className="space-y-1 text-sm">
              Phone
              <input value={form.phone} onChange={(e) => set('phone', e.target.value)} className="w-full" />
            </label>
            <label className="space-y-1 text-sm sm:col-span-2">
              Address
              <input value={form.address} onChange={(e) => set('address', e.target.value)} className="w-full" />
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

      <div className="flex flex-wrap items-center gap-4">
        <input
          type="search"
          placeholder="Search suppliers"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-80 max-w-full"
        />
        <label className="flex items-center gap-2 text-sm">
          <input type="checkbox" checked={includeInactive} onChange={(e) => setIncludeInactive(e.target.checked)} />
          Show inactive
        </label>
      </div>

      {error && <p className="text-bad">{error}</p>}

      <div className="overflow-x-auto rounded-2xl border border-line bg-surface shadow-lift">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="px-4 py-3">Name</th>
              <th className="px-4 py-3">Contact person</th>
              <th className="px-4 py-3">Email</th>
              <th className="px-4 py-3">Phone</th>
              <th className="px-4 py-3">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {suppliers.map((s) => (
              <tr key={s.id} className="border-b border-line last:border-0">
                <td className="px-4 py-3 font-medium">{s.name}</td>
                <td className="px-4 py-3 text-muted">{s.contactPerson}</td>
                <td className="px-4 py-3 text-muted">{s.email}</td>
                <td className="px-4 py-3 text-muted">{s.phone}</td>
                <td className="px-4 py-3">
                  <span
                    className={`rounded-full px-2 py-0.5 text-[11px] ${s.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                  >
                    {s.isActive ? 'Active' : 'Inactive'}
                  </span>
                </td>
                <td className="space-x-3 px-4 py-3 text-right text-xs">
                  <button type="button" onClick={() => openEdit(s)} className="text-muted">
                    Edit
                  </button>
                  <button type="button" onClick={() => toggleActive(s)} className="text-muted">
                    {s.isActive ? 'Deactivate' : 'Activate'}
                  </button>
                </td>
              </tr>
            ))}
            {!loading && suppliers.length === 0 && !error && (
              <tr>
                <td colSpan={6} className="px-4 py-6 text-center text-muted">
                  No suppliers.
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
