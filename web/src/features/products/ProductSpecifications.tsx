import { useEffect, useState, type FormEvent } from 'react'
import { api } from '../../lib/api'
import { formatLimits, toNumberOrNull } from '../../lib/limits'
import type { Specification, SpecificationBasis, SpecificationRequest } from './types'
import SelectInput from '../../components/SelectInput'
import TemporarySpecifications from '../temporary-specs/TemporarySpecifications'

type Form = { name: string; unit: string; basis: SpecificationBasis; min: string; max: string }

const emptyForm: Form = { name: '', unit: '', basis: 'Piece', min: '', max: '' }

const basisLabels: Record<SpecificationBasis, string> = { Piece: 'Piece', Cu: 'CU', Tu: 'TU' }

const toForm = (s: Specification): Form => ({
  name: s.name,
  unit: s.unit,
  basis: s.basis,
  min: s.min === null ? '' : String(s.min),
  max: s.max === null ? '' : String(s.max),
})

export default function ProductSpecifications({ productId }: { productId: string }) {
  const [specs, setSpecs] = useState<Specification[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  // null = formularz zamknięty, 'new' = dodawanie, inaczej id edytowanej normy
  const [editing, setEditing] = useState<string | 'new' | null>(null)
  const [form, setForm] = useState<Form>(emptyForm)
  const [saving, setSaving] = useState(false)

  const load = async (signal?: AbortSignal) => {
    setSpecs(await api<Specification[]>(`/specifications?productId=${productId}&includeInactive=true`, { signal }))
  }

  useEffect(() => {
    const controller = new AbortController()
    load(controller.signal)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load specifications.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [productId])

  const openNew = () => {
    setForm(emptyForm)
    setEditing('new')
    setError(null)
  }

  const openEdit = (spec: Specification) => {
    setForm(toForm(spec))
    setEditing(spec.id)
    setError(null)
  }

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const save = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      const body: SpecificationRequest = {
        productId,
        categoryId: null,
        name: form.name.trim(),
        unit: form.unit.trim(),
        basis: form.basis,
        min: toNumberOrNull(form.min),
        max: toNumberOrNull(form.max),
      }
      if (editing === 'new') await api('/specifications', { method: 'POST', body: JSON.stringify(body) })
      else await api(`/specifications/${editing}`, { method: 'PUT', body: JSON.stringify(body) })
      await load()
      setEditing(null)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the specification.')
    } finally {
      setSaving(false)
    }
  }

  const toggleActive = async (spec: Specification) => {
    setError(null)
    try {
      await api(`/specifications/${spec.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !spec.isActive }) })
      await load()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not change the specification status.')
    }
  }

  if (loading) return <p className="text-sm text-muted">Loading…</p>

  return (
    <div className="space-y-6">
      <div className="space-y-4 rounded-2xl border border-line bg-surface p-5 shadow-lift">
        <div className="flex items-center justify-between gap-3">
          <h2 className="text-base font-semibold">Specifications</h2>
          {editing === null && (
            <button type="button" onClick={openNew} className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white">
              Add specification
            </button>
          )}
        </div>

        {editing !== null && (
          <form onSubmit={save} className="space-y-3 rounded-xl border border-line p-4">
            <div className="grid gap-3 sm:grid-cols-2">
              <label className="space-y-1 text-sm">
                Name
                <input value={form.name} onChange={(e) => set('name', e.target.value)} className="w-full" required />
              </label>
              <label className="space-y-1 text-sm">
                Unit
                <input value={form.unit} onChange={(e) => set('unit', e.target.value)} className="w-full" required />
              </label>
              <label className="space-y-1 text-sm">
                Applies to
                <SelectInput value={form.basis} onChange={(e) => set('basis', e.target.value as SpecificationBasis)}>
                  {(Object.keys(basisLabels) as SpecificationBasis[]).map((b) => (
                    <option key={b} value={b}>
                      {basisLabels[b]}
                    </option>
                  ))}
                </SelectInput>
              </label>
              <div className="grid grid-cols-2 gap-3">
                <label className="space-y-1 text-sm">
                  Min
                  <input type="number" step="any" value={form.min} onChange={(e) => set('min', e.target.value)} className="w-full" />
                </label>
                <label className="space-y-1 text-sm">
                  Max
                  <input type="number" step="any" value={form.max} onChange={(e) => set('max', e.target.value)} className="w-full" />
                </label>
              </div>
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

        {error && <p className="text-sm text-bad">{error}</p>}

        {specs.length === 0 ? (
          <p className="py-6 text-center text-sm text-muted">No specifications yet.</p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-line text-muted">
                <tr>
                  <th className="py-2 pr-4">Name</th>
                  <th className="py-2 pr-4">Applies to</th>
                  <th className="py-2 pr-4">Limits</th>
                  <th className="py-2 pr-4">Status</th>
                  <th className="py-2" />
                </tr>
              </thead>
              <tbody>
                {specs.map((s) => (
                  <tr key={s.id} className="border-b border-line last:border-0">
                    <td className="py-2.5 pr-4 font-medium">{s.name}</td>
                    <td className="py-2.5 pr-4">{basisLabels[s.basis]}</td>
                    <td className="py-2.5 pr-4">{formatLimits(s.min, s.max, s.unit)}</td>
                    <td className="py-2.5 pr-4">
                      <span
                        className={`rounded-full px-2 py-0.5 text-[11px] ${s.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                      >
                        {s.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>
                    <td className="space-x-3 py-2.5 text-right text-xs">
                      <button type="button" onClick={() => openEdit(s)} className="text-muted">
                        Edit
                      </button>
                      <button type="button" onClick={() => toggleActive(s)} className="text-muted">
                        {s.isActive ? 'Deactivate' : 'Activate'}
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      <TemporarySpecifications productId={productId} specs={specs.filter((s) => s.isActive)} />
    </div>
  )
}
