import { Link, useParams } from 'react-router-dom'
import Specifications from '../specifications/Specifications'
import { categoryLabel } from './categories'
import { useCategories } from './queries'

// Normy całej kategorii: obowiązują każdy produkt z tej kategorii.
export default function CategorySpecificationsPage() {
  const { id } = useParams()
  const categories = useCategories(true).data ?? []
  const category = categories.find((c) => c.id === id)

  if (!id) return null

  return (
    <div className="space-y-4">
      <Link to="/categories" className="text-sm text-muted">
        ← Categories
      </Link>
      <h1>{category ? categoryLabel(categories, category) : 'Category'}: specifications</h1>
      <p className="text-sm text-muted">These specifications apply to every product in this category.</p>
      <Specifications owner={{ categoryId: id }} />
    </div>
  )
}
