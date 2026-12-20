import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../../lib/api'
import { categoryLabel } from '../categories/categories'
import { formatLimits } from '../../lib/limits'
import { endedLabels, formatDate } from './endedLabels'
import type { Category } from '../categories/types'
import type { Product, Specification } from '../products/types'
import type { TemporarySpecification } from './types'

export default function TemporarySpecsPage() {
  const [includeEnded, setIncludeEnded] = useState(false)
  const [items, setItems] = useState<TemporarySpecification[]>([])
  const [specs, setSpecs] = useState<Specification[]>([])
  const [products, setProducts] = useState<Product[]>([])
  const [categories, setCategories] = useState<Category[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [confirmEndId, setConfirmEndId] = useState<string | null>(null)
  // Zmiana tej liczby wymusza ponowne pobranie listy po zakończeniu normy.
  const [reloadKey, setReloadKey] = useState(0)

  // Nazwy norm, produktów i kategorii potrzebne tylko do opisu wierszy.
  useEffect(() => {
    const controller = new AbortController()
    const options = { signal: controller.signal }
    Promise.all([
      api<Specification[]>('/specifications?includeInactive=true', options),
      api<Product[]>('/products?includeInactive=true', options),
      api<Category[]>('/categories?includeInactive=true', options),
    ])
      .then(([loadedSpecs, loadedProducts, loadedCategories]) => {
        setSpecs(loadedSpecs)
        setProducts(loadedProducts)
        setCategories(loadedCategories)
      })
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load specifications, products and categories.')
      })
    return () => controller.abort()
  }, [])

  useEffect(() => {
    const controller = new AbortController()
    setLoading(true)
    api<TemporarySpecification[]>(`/temporary-specifications?includeEnded=${includeEnded}`, { signal: controller.signal })
      .then(setItems)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load temporary specifications.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
  }, [includeEnded, reloadKey])

  const nameOf = (t: TemporarySpecification) =>
    t.specName ?? specs.find((s) => s.id === t.specificationId)?.name ?? 'Specification'

  const targetOf = (t: TemporarySpecification) => {
    if (t.productId) {
      const product = products.find((p) => p.id === t.productId)
      return (
        <Link to={`/products/${t.productId}`} className="underline-offset-2 hover:underline">
          {product ? product.name : 'Product'}
        </Link>
      )
    }
    const category = categories.find((c) => c.id === t.categoryId)
    return <span className="text-muted">{category ? `Category: ${categoryLabel(categories, category)}` : 'Category'}</span>
  }

  const end = async (item: TemporarySpecification) => {
    setError(null)
    try {
      await api(`/temporary-specifications/${item.id}/end`, { method: 'POST' })
      setConfirmEndId(null)
      setReloadKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not end the temporary specification.')
    }
  }

  return (
    <div className="space-y-4">
      <h1>Temporary specs</h1>

      <label className="flex items-center gap-2 text-sm">
        <input type="checkbox" checked={includeEnded} onChange={(e) => setIncludeEnded(e.target.checked)} />
        Show ended
      </label>

      {error && <p className="text-bad">{error}</p>}

      <div className="overflow-x-auto rounded-2xl border border-line bg-surface shadow-lift">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="px-4 py-3">Applies to</th>
              <th className="px-4 py-3">Specification</th>
              <th className="px-4 py-3">Limits</th>
              <th className="px-4 py-3">Valid until</th>
              <th className="px-4 py-3">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {items.map((t) => (
              <tr key={t.id} className="border-b border-line last:border-0">
                <td className="px-4 py-3">{targetOf(t)}</td>
                <td className="px-4 py-3 font-medium">
                  {nameOf(t)}
                  {t.note && <span className="block text-xs font-normal text-muted">{t.note}</span>}
                </td>
                <td className="px-4 py-3">{formatLimits(t.min, t.max, t.unit)}</td>
                <td className="px-4 py-3 text-muted">{formatDate(t.endedAt ?? t.expiresAt)}</td>
                <td className="px-4 py-3">
                  <span
                    className={`rounded-full px-2 py-0.5 text-[11px] ${t.isCurrent ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                  >
                    {t.isCurrent ? 'Current' : t.endedHow ? endedLabels[t.endedHow] : 'Ended'}
                  </span>
                </td>
                <td className="px-4 py-3 text-right text-xs">
                  {t.isCurrent &&
                    (confirmEndId === t.id ? (
                      <span className="space-x-3">
                        <button type="button" onClick={() => end(t)} className="font-medium text-bad">
                          End now
                        </button>
                        <button type="button" onClick={() => setConfirmEndId(null)} className="text-muted">
                          Cancel
                        </button>
                      </span>
                    ) : (
                      <button type="button" onClick={() => setConfirmEndId(t.id)} className="text-muted">
                        End
                      </button>
                    ))}
                </td>
              </tr>
            ))}
            {!loading && items.length === 0 && !error && (
              <tr>
                <td colSpan={6} className="px-4 py-6 text-center text-muted">
                  No temporary specifications.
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
