import { useEffect, useState } from 'react'
import { api } from '../../lib/api'
import type { ProductSupplier } from './types'
import type { Supplier } from '../suppliers/types'
import SelectInput from '../../components/SelectInput'

export default function ProductSuppliers({ productId }: { productId: string }) {
  const [assigned, setAssigned] = useState<ProductSupplier[]>([])
  const [suppliers, setSuppliers] = useState<Supplier[]>([])
  const [selectedId, setSelectedId] = useState('')
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [confirmRemoveId, setConfirmRemoveId] = useState<string | null>(null)

  const base = `/products/${productId}/suppliers`

  // Przypisani dostawcy produktu i lista aktywnych dostawców do wyboru.
  useEffect(() => {
    const controller = new AbortController()
    Promise.all([
      api<ProductSupplier[]>(base, { signal: controller.signal }),
      api<Supplier[]>('/suppliers', { signal: controller.signal }),
    ])
      .then(([linked, all]) => {
        setAssigned(linked)
        setSuppliers(all)
      })
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load suppliers.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
  }, [base])

  // Do wyboru tylko aktywni dostawcy, którzy nie są jeszcze przypisani.
  const available = suppliers
    .filter((s) => !assigned.some((a) => a.supplierId === s.id))
    .sort((a, b) => a.name.localeCompare(b.name))

  const add = async () => {
    if (!selectedId) return
    setBusy(true)
    setError(null)
    try {
      const created = await api<ProductSupplier>(base, {
        method: 'POST',
        body: JSON.stringify({ supplierId: selectedId }),
      })
      setAssigned((current) => [...current, created])
      setSelectedId('')
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not add the supplier.')
    } finally {
      setBusy(false)
    }
  }

  const remove = async (link: ProductSupplier) => {
    setError(null)
    try {
      await api(`${base}/${link.supplierId}`, { method: 'DELETE' })
      setAssigned((current) => current.filter((a) => a.id !== link.id))
      setConfirmRemoveId(null)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not remove the supplier.')
    }
  }

  if (loading) return <p className="text-sm text-muted">Loading…</p>

  return (
    <div className="space-y-4 rounded-2xl border border-line bg-surface p-5 shadow-lift">
      <div className="flex flex-wrap items-center gap-3">
        <SelectInput
          value={selectedId}
          onChange={(e) => setSelectedId(e.target.value)}
          className="w-72 max-w-full"
          aria-label="Supplier"
        >
          <option value="">Select a supplier</option>
          {available.map((s) => (
            <option key={s.id} value={s.id}>
              {s.name}
            </option>
          ))}
        </SelectInput>
        <button
          type="button"
          onClick={add}
          disabled={!selectedId || busy}
          className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white disabled:opacity-60"
        >
          Add supplier
        </button>
      </div>

      {error && <p className="text-sm text-bad">{error}</p>}

      {assigned.length === 0 ? (
        <p className="py-6 text-center text-sm text-muted">No suppliers assigned.</p>
      ) : (
        <ul className="divide-y divide-line">
          {assigned.map((link) => (
            <li key={link.id} className="flex items-center gap-3 py-2.5 text-sm">
              <span className="flex-1 font-medium">{link.supplierName}</span>
              {!link.supplierIsActive && (
                <span className="rounded-full bg-bg px-2 py-0.5 text-[11px] text-muted">Inactive</span>
              )}
              {confirmRemoveId === link.id ? (
                <span className="flex items-center gap-2 text-xs">
                  <button type="button" onClick={() => remove(link)} className="font-medium text-bad">
                    Remove
                  </button>
                  <button type="button" onClick={() => setConfirmRemoveId(null)} className="text-muted">
                    Cancel
                  </button>
                </span>
              ) : (
                <button type="button" onClick={() => setConfirmRemoveId(link.id)} className="text-xs text-muted">
                  Remove
                </button>
              )}
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
