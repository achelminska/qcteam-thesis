import { useEffect, useState, type FormEvent } from 'react'
import { api } from '../api'
import { formatLimits, toNumberOrNull } from '../limits'
import type { Specification, TemporarySpecification } from '../types'
import SelectInput from './SelectInput'

type Form = { specificationId: string; specName: string; unit: string; min: string; max: string; note: string; expiresAt: string }

const emptyForm: Form = { specificationId: '', specName: '', unit: '', min: '', max: '', note: '', expiresAt: '' }

const endedLabels = { Expired: 'Expired', Replaced: 'Replaced', Cleared: 'Ended manually' } as const

const formatDate = (iso: string) => new Date(iso).toLocaleString('en-GB', { dateStyle: 'medium', timeStyle: 'short' })

export default function TemporarySpecifications({ productId, specs }: { productId: string; specs: Specification[] }) {
  const [items, setItems] = useState<TemporarySpecification[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [adding, setAdding] = useState(false)
  const [form, setForm] = useState<Form>(emptyForm)
  const [saving, setSaving] = useState(false)
  const [confirmEndId, setConfirmEndId] = useState<string | null>(null)

  const load = async (signal?: AbortSignal) => {
    setItems(await api<TemporarySpecification[]>(`/temporary-specifications?productId=${productId}&includeEnded=true`, { signal }))
  }

  useEffect(() => {
    const controller = new AbortController()
    load(controller.signal)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load temporary specifications.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [productId])

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  // Wybór istniejącej normy podpowiada jednostkę; nazwa wolna jest wtedy niepotrzebna.
  const pickSpecification = (id: string) => {
    const spec = specs.find((s) => s.id === id)
    setForm((current) => ({ ...current, specificationId: id, specName: '', unit: spec ? spec.unit : current.unit }))
  }

  const nameOf = (t: TemporarySpecification) =>
    t.specName ?? specs.find((s) => s.id === t.specificationId)?.name ?? 'Specification'

  const save = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      await api('/temporary-specifications', {
        method: 'POST',
        body: JSON.stringify({
          specificationId: form.specificationId || null,
          specName: form.specificationId ? null : form.specName.trim() || null,
          productId,
          categoryId: null,
          min: toNumberOrNull(form.min),
          max: toNumberOrNull(form.max),
          unit: form.unit.trim(),
          note: form.note.trim() || null,
          expiresAt: new Date(form.expiresAt).toISOString(),
        }),
      })
      await load()
      setAdding(false)
      setForm(emptyForm)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the temporary specification.')
    } finally {
      setSaving(false)
    }
  }

  const end = async (item: TemporarySpecification) => {
    setError(null)
    try {
      await api(`/temporary-specifications/${item.id}/end`, { method: 'POST' })
      await load()
      setConfirmEndId(null)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not end the temporary specification.')
    }
  }

  if (loading) return <p className="text-sm text-muted">Loading…</p>

  return (
    <div className="space-y-4 rounded-2xl border border-line bg-surface p-5 shadow-lift">
      <div className="flex items-center justify-between gap-3">
        <h2 className="text-base font-semibold">Temporary specifications</h2>
        {!adding && (
          <button
            type="button"
            onClick={() => {
              setAdding(true)
              setError(null)
            }}
            className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white"
          >
            Add temporary specification
          </button>
        )}
      </div>

      {adding && (
        <form onSubmit={save} className="space-y-3 rounded-xl border border-line p-4">
          <div className="grid gap-3 sm:grid-cols-2">
            <label className="space-y-1 text-sm">
              Specification
              <SelectInput value={form.specificationId} onChange={(e) => pickSpecification(e.target.value)}>
                <option value="">Other (enter a name)</option>
                {specs.map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.name}
                  </option>
                ))}
              </SelectInput>
            </label>
            {!form.specificationId && (
              <label className="space-y-1 text-sm">
                Name
                <input value={form.specName} onChange={(e) => set('specName', e.target.value)} className="w-full" />
              </label>
            )}
            <label className="space-y-1 text-sm">
              Unit
              <input value={form.unit} onChange={(e) => set('unit', e.target.value)} className="w-full" required />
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
            <label className="space-y-1 text-sm">
              Expires
              <input
                type="datetime-local"
                value={form.expiresAt}
                onChange={(e) => set('expiresAt', e.target.value)}
                className="w-full"
                required
              />
            </label>
            <label className="space-y-1 text-sm">
              Note
              <input value={form.note} onChange={(e) => set('note', e.target.value)} className="w-full" />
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
            <button type="button" onClick={() => setAdding(false)} className="rounded-xl px-4 py-2 text-sm text-muted">
              Cancel
            </button>
          </div>
        </form>
      )}

      {error && <p className="text-sm text-bad">{error}</p>}

      {items.length === 0 ? (
        <p className="py-6 text-center text-sm text-muted">No temporary specifications.</p>
      ) : (
        <ul className="divide-y divide-line">
          {items.map((t) => (
            <li key={t.id} className="space-y-1 py-3 text-sm">
              <div className="flex flex-wrap items-center gap-3">
                <span className="font-medium">{nameOf(t)}</span>
                <span>{formatLimits(t.min, t.max, t.unit)}</span>
                <span
                  className={`rounded-full px-2 py-0.5 text-[11px] ${t.isCurrent ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                >
                  {t.isCurrent ? 'Current' : t.endedHow ? endedLabels[t.endedHow] : 'Ended'}
                </span>
                <span className="flex-1" />
                {t.isCurrent &&
                  (confirmEndId === t.id ? (
                    <span className="flex items-center gap-2 text-xs">
                      <button type="button" onClick={() => end(t)} className="font-medium text-bad">
                        End now
                      </button>
                      <button type="button" onClick={() => setConfirmEndId(null)} className="text-muted">
                        Cancel
                      </button>
                    </span>
                  ) : (
                    <button type="button" onClick={() => setConfirmEndId(t.id)} className="text-xs text-muted">
                      End
                    </button>
                  ))}
              </div>
              <p className="text-xs text-muted">
                {t.endedAt ? `Ended ${formatDate(t.endedAt)}` : `Expires ${formatDate(t.expiresAt)}`}
                {t.note ? ` · ${t.note}` : ''}
              </p>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
