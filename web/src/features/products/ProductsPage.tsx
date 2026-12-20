import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api } from '../../lib/api'
import { categoryLabel } from '../categories/categories'
import type { Category } from '../categories/types'
import type { Product } from './types'

export default function ProductsPage() {
  const [search, setSearch] = useState('')
  const [includeInactive, setIncludeInactive] = useState(false)
  const [products, setProducts] = useState<Product[]>([])
  const [categories, setCategories] = useState<Category[]>([])
  const navigate = useNavigate()
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  // Kategorie pobieramy raz, żeby w tabeli pokazać nazwy zamiast identyfikatorów.
  useEffect(() => {
    const controller = new AbortController()
    api<Category[]>('/categories?includeInactive=true', { signal: controller.signal })
      .then(setCategories)
      .catch(() => {
        // Bez kategorii lista nadal działa, tylko kolumna Category jest pusta.
      })
    return () => controller.abort()
  }, [])

  const categoryName = (id: string) => {
    const category = categories.find((c) => c.id === id)
    return category ? categoryLabel(categories, category) : ''
  }

  // Zapytanie leci po 300 ms przerwy w pisaniu, żeby nie wołać API przy każdej literze.
  useEffect(() => {
    const controller = new AbortController()
    const timer = setTimeout(async () => {
      setLoading(true)
      setError(null)
      try {
        const query = new URLSearchParams({ includeInactive: String(includeInactive) })
        if (search.trim()) query.set('search', search.trim())
        setProducts(await api<Product[]>(`/products?${query}`, { signal: controller.signal }))
      } catch (e) {
        if (controller.signal.aborted) return
        setError(e instanceof Error ? e.message : 'Could not load products.')
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }, 300)

    return () => {
      clearTimeout(timer)
      controller.abort()
    }
  }, [search, includeInactive])

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <h1>Products</h1>
        <Link to="/products/new" className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white">
          New product
        </Link>
      </div>

      <div className="flex flex-wrap items-center gap-4">
        <input
          type="search"
          placeholder="Search by name, article ID or barcode"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-80 max-w-full"
        />
        <label className="flex items-center gap-2 text-sm">
          <input
            type="checkbox"
            checked={includeInactive}
            onChange={(e) => setIncludeInactive(e.target.checked)}
          />
          Show inactive
        </label>
      </div>

      {error && <p className="text-bad">{error}</p>}

      <div className="overflow-x-auto rounded-2xl border border-line bg-surface shadow-lift">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="px-4 py-3">Article ID</th>
              <th className="px-4 py-3">Name</th>
              <th className="px-4 py-3">Category</th>
              <th className="px-4 py-3">Bio</th>
              <th className="px-4 py-3">Status</th>
            </tr>
          </thead>
          <tbody>
            {products.map((p) => (
              <tr
                key={p.id}
                onClick={() => navigate(`/products/${p.id}`)}
                className="cursor-pointer border-b border-line last:border-0 hover:bg-bg"
              >
                <td className="px-4 py-3 font-mono">{p.articleId}</td>
                <td className="px-4 py-3">
                  <Link to={`/products/${p.id}`} className="font-medium text-accent">
                    {p.name}
                  </Link>
                </td>
                <td className="px-4 py-3 text-muted">{categoryName(p.categoryId)}</td>
                <td className="px-4 py-3">{p.isBio ? 'Yes' : 'No'}</td>
                <td className="px-4 py-3">
                  <span
                    className={`rounded-full px-2 py-0.5 text-[11px] ${p.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                  >
                    {p.isActive ? 'Active' : 'Inactive'}
                  </span>
                </td>
              </tr>
            ))}
            {!loading && products.length === 0 && !error && (
              <tr>
                <td colSpan={5} className="px-4 py-6 text-center text-muted">
                  No products.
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
