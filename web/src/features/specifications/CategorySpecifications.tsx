import { formatLimits } from '../../lib/limits'
import { useCategories } from '../categories/queries'
import { useSpecifications } from '../products/queries'

const basisLabels = { Piece: 'Piece', Cu: 'CU', Tu: 'TU' }

// Normy kategorii produktu (i kategorii nadrzędnej), tylko do odczytu: edytuje się je w Categories.
export default function CategorySpecifications({ categoryId }: { categoryId: string }) {
  const categories = useCategories(true).data ?? []
  const category = categories.find((c) => c.id === categoryId)
  const parentId = category?.parentId ?? null

  const own = useSpecifications({ categoryId })
  const parent = useSpecifications(parentId ? { categoryId: parentId } : undefined, parentId !== null)

  const rows = [
    ...(parent.data ?? []).map((s) => ({ spec: s, from: categories.find((c) => c.id === parentId)?.name ?? '' })),
    ...(own.data ?? []).map((s) => ({ spec: s, from: category?.name ?? '' })),
  ].filter((r) => r.spec.isActive)

  if (rows.length === 0) return null

  return (
    <div className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
      <h2 className="text-base font-semibold">Specifications from category</h2>
      <div className="overflow-x-auto">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="py-2 pr-4">Name</th>
              <th className="py-2 pr-4">Applies to</th>
              <th className="py-2 pr-4">Limits</th>
              <th className="py-2">Category</th>
            </tr>
          </thead>
          <tbody>
            {rows.map(({ spec: s, from }) => (
              <tr key={s.id} className="border-b border-line last:border-0">
                <td className="py-2.5 pr-4 font-medium">{s.name}</td>
                <td className="py-2.5 pr-4">{basisLabels[s.basis]}</td>
                <td className="py-2.5 pr-4">{formatLimits(s.min, s.max, s.unit)}</td>
                <td className="py-2.5 text-muted">{from}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
