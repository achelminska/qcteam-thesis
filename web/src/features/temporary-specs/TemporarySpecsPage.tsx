import { useState } from 'react'
import { Link } from 'react-router-dom'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { categoryLabel } from '../categories/categories'
import { useCategories } from '../categories/queries'
import { formatLimits } from '../../lib/limits'
import { useProducts, useSpecifications } from '../products/queries'
import { formatDate } from '../../lib/dates'
import { endedLabels } from './endedLabels'
import { temporarySpecsKey, useTemporarySpecs } from './queries'
import type { TemporarySpecification } from './types'
import Button from '../../components/Button'

export default function TemporarySpecsPage() {
  const [includeEnded, setIncludeEnded] = useState(false)
  const [confirmEndId, setConfirmEndId] = useState<string | null>(null)
  // Błąd ostatniego zakończenia normy; błędy pobierania list bierzemy z samych zapytań.
  const [actionError, setActionError] = useState<string | null>(null)
  const queryClient = useQueryClient()

  // Nazwy norm, produktów i kategorii potrzebne tylko do opisu wierszy.
  const specsQuery = useSpecifications()
  const productsQuery = useProducts({ includeInactive: true })
  const categoriesQuery = useCategories(true)
  const itemsQuery = useTemporarySpecs({ includeEnded })
  const specs = specsQuery.data ?? []
  const products = productsQuery.data ?? []
  const categories = categoriesQuery.data ?? []
  const items = itemsQuery.data ?? []
  const loading = itemsQuery.isFetching
  const error =
    actionError ??
    itemsQuery.error?.message ??
    specsQuery.error?.message ??
    productsQuery.error?.message ??
    categoriesQuery.error?.message ??
    null

  const endItem = useMutation({
    mutationFn: (item: TemporarySpecification) => api(`/temporary-specifications/${item.id}/end`, { method: 'POST' }),
    onSuccess: () => {
      setConfirmEndId(null)
      return queryClient.invalidateQueries({ queryKey: temporarySpecsKey })
    },
    onError: (e) => setActionError(e.message),
  })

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

  const end = (item: TemporarySpecification) => {
    setActionError(null)
    endItem.mutate(item)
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
                        <Button variant="danger" type="button" onClick={() => end(t)}>
                          End now
                        </Button>
                        <Button variant="link" type="button" onClick={() => setConfirmEndId(null)}>
                          Cancel
                        </Button>
                      </span>
                    ) : (
                      <Button variant="link" type="button" onClick={() => setConfirmEndId(t.id)}>
                        End
                      </Button>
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
