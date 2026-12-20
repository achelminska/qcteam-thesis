import { useEffect, useState, type FormEvent } from 'react'
import { api } from '../../lib/api'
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
  const [suppliers, setSuppliers] = useState<Supplier[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  // null = formularz zamknięty, 'new' = dodawanie, inaczej id edytowanego dostawcy
  const [editing, setEditing] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<Form>(emptyForm)
  const [saving, setSaving] = useState(false)
  // Zmiana tej liczby wymusza ponowne pobranie listy po zapisie lub zmianie statusu.
  const [reloadKey, setReloadKey] = useState(0)

  // Zapytanie leci po 300 ms przerwy w pisaniu, żeby nie wołać API przy każdej literze.
  useEffect(() => {
    const controller = new AbortController()
    const timer = setTimeout(async () => {
      setLoading(true)
      try {
        const query = new URLSearchParams({ includeInactive: String(includeInactive) })
        if (search.trim()) query.set('search', search.trim())
        setSuppliers(await api<Supplier[]>(`/suppliers?${query}`, { signal: controller.signal }))
      } catch (e) {
        if (controller.signal.aborted) return
        setError(e instanceof Error ? e.message : 'Could not load suppliers.')
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }, 300)

    return () => {
      clearTimeout(timer)
      controller.abort()
    }
  }, [search, includeInactive, reloadKey])

  const openNew = () => {
    setForm(emptyForm)
    setEditing('new')
    setError(null)
  }

  const openEdit = (supplier: Supplier) => {
    setForm(toForm(supplier))
    setEditing(supplier.id)
    setError(null)
  }

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const save = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      const body: SupplierRequest = {
        name: form.name.trim(),
        contactPerson: orNull(form.contactPerson),
        email: orNull(form.email),
        phone: orNull(form.phone),
        address: orNull(form.address),
      }
      if (editing === 'new') await api('/suppliers', { method: 'POST', body: JSON.stringify(body) })
      else await api(`/suppliers/${editing}`, { method: 'PUT', body: JSON.stringify(body) })
      setEditing(null)
      setReloadKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the supplier.')
    } finally {
      setSaving(false)
    }
  }

  const toggleActive = async (supplier: Supplier) => {
    setError(null)
    try {
      await api(`/suppliers/${supplier.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !supplier.isActive }) })
      setReloadKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not change the supplier status.')
    }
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
