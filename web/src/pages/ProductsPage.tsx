import { useEffect, useState } from 'react'
import { api } from '../api'
import type { Product } from '../types'

export default function ProductsPage() {
  const [search, setSearch] = useState('')
  const [includeInactive, setIncludeInactive] = useState(false)
  const [products, setProducts] = useState<Product[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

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
        setError(e instanceof Error ? e.message : 'Nie udało się pobrać produktów.')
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
      <h1>Produkty</h1>

      <div className="flex flex-wrap items-center gap-4">
        <input
          type="search"
          placeholder="Szukaj po nazwie lub numerze artykułu"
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
          Pokaż nieaktywne
        </label>
      </div>

      {error && <p className="text-bad">{error}</p>}

      <div className="overflow-x-auto rounded-2xl border border-line bg-surface shadow-lift">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="px-4 py-3">Nr artykułu</th>
              <th className="px-4 py-3">Nazwa</th>
              <th className="px-4 py-3">Bio</th>
              <th className="px-4 py-3">Status</th>
            </tr>
          </thead>
          <tbody>
            {products.map((p) => (
              <tr key={p.id} className="border-b border-line last:border-0">
                <td className="px-4 py-3 font-mono">{p.articleId}</td>
                <td className="px-4 py-3">{p.name}</td>
                <td className="px-4 py-3">{p.isBio ? 'Tak' : 'Nie'}</td>
                <td className="px-4 py-3">
                  <span
                    className={`rounded-full px-2 py-0.5 text-[11px] ${p.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
                  >
                    {p.isActive ? 'Aktywny' : 'Nieaktywny'}
                  </span>
                </td>
              </tr>
            ))}
            {!loading && products.length === 0 && !error && (
              <tr>
                <td colSpan={4} className="px-4 py-6 text-center text-muted">
                  Brak produktów.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {loading && <p className="text-sm text-muted">Ładowanie…</p>}
    </div>
  )
}
