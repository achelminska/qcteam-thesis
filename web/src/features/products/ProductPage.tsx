import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api } from '../../lib/api'
import ProductPhotos from './ProductPhotos'
import CategorySpecifications from '../specifications/CategorySpecifications'
import Specifications from '../specifications/Specifications'
import ProductSuppliers from './ProductSuppliers'
import SelectInput from '../../components/SelectInput'
import { categoryLabel } from '../categories/categories'
import { useCategories } from '../categories/queries'
import { productKey, productsKey, useProduct } from './queries'
import type { Product, ProductRequest } from './types'
import Button from '../../components/Button'
import { useAuth } from '../auth/auth'

// Pola formularza trzymamy jako tekst, bo tak działają inputy. Na liczby zamieniamy dopiero przy wysyłce.
type Form = {
  articleId: string
  name: string
  categoryId: string
  isBio: boolean
  barcodeCu: string
  barcodeTu: string
  cusPerTu: string
  piecesPerCu: string
  weightPerCu: string
  consumerAppUrl: string
}

const emptyForm: Form = {
  articleId: '',
  name: '',
  categoryId: '',
  isBio: false,
  barcodeCu: '',
  barcodeTu: '',
  cusPerTu: '',
  piecesPerCu: '',
  weightPerCu: '',
  consumerAppUrl: '',
}

const toForm = (p: Product): Form => ({
  articleId: p.articleId,
  name: p.name,
  categoryId: p.categoryId,
  isBio: p.isBio,
  barcodeCu: p.barcodeCu ?? '',
  barcodeTu: p.barcodeTu ?? '',
  cusPerTu: p.cusPerTu?.toString() ?? '',
  piecesPerCu: p.piecesPerCu?.toString() ?? '',
  weightPerCu: p.weightPerCu?.toString() ?? '',
  consumerAppUrl: p.consumerAppUrl ?? '',
})

// Pusty tekst to brak wartosci (null), reszta idzie do API bez zmian, walidacja jest po stronie backendu.
const text = (value: string) => value.trim() || null
const number = (value: string) => (value.trim() === '' ? null : Number(value))

const toRequest = (f: Form): ProductRequest => ({
  articleId: f.articleId.trim(),
  name: f.name.trim(),
  categoryId: f.categoryId,
  isBio: f.isBio,
  barcodeCu: text(f.barcodeCu),
  barcodeTu: text(f.barcodeTu),
  cusPerTu: number(f.cusPerTu),
  piecesPerCu: number(f.piecesPerCu),
  weightPerCu: number(f.weightPerCu),
  consumerAppUrl: text(f.consumerAppUrl),
})

export default function ProductPage() {
  const { isHead } = useAuth()
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const isNew = id === undefined

  // Trzymamy tylko to, co użytkownik zmienił w formularzu. Dopóki nic nie zmienił (null), pola pokazują produkt z serwera.
  const [edits, setEdits] = useState<Form | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const [saved, setSaved] = useState(false)
  const [tab, setTab] = useState<'profile' | 'photos' | 'suppliers' | 'specifications'>('profile')

  // Kategorie (do listy wyboru) i, przy edycji, sam produkt.
  const categoriesQuery = useCategories(true)
  const productQuery = useProduct(id)
  const categories = categoriesQuery.data ?? []
  const product = productQuery.data ?? null
  const form = edits ?? (product ? toForm(product) : emptyForm)
  const loading = productQuery.isLoading || categoriesQuery.isPending
  const error = actionError ?? productQuery.error?.message ?? categoriesQuery.error?.message ?? null

  // Po zapisie lub zmianie statusu odświeżamy produkty: listę, szczegóły, zdjęcia i dostawców naraz.
  const refreshProducts = () => queryClient.invalidateQueries({ queryKey: productsKey })

  const saveProduct = useMutation({
    mutationFn: (body: ProductRequest) =>
      isNew
        ? api<Product>('/products', { method: 'POST', body: JSON.stringify(body) })
        : api<Product>(`/products/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: (savedProduct) => {
      // Zapisana wersja trafia od razu do cache, a formularz wraca do wartości z serwera.
      queryClient.setQueryData(productKey(savedProduct.id), savedProduct)
      setEdits(null)
      if (isNew) navigate(`/products/${savedProduct.id}`, { replace: true })
      else setSaved(true)
      return refreshProducts()
    },
    onError: (e) => setActionError(e.message),
  })
  const saving = saveProduct.isPending

  const changeStatus = useMutation({
    mutationFn: (target: Product) =>
      api(`/products/${target.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !target.isActive }) }),
    onSuccess: refreshProducts,
    onError: (e) => setActionError(e.message),
  })

  const set = <K extends keyof Form>(key: K, value: Form[K]) => {
    setEdits({ ...form, [key]: value })
    setSaved(false)
  }

  // "Parent › Child" dla podkategorii. Wybrac mozna tylko aktywna kategorie (albo ta, ktora produkt juz ma).
  const categoryOptions = categories
    .filter((c) => c.isActive || c.id === form.categoryId)
    .map((c) => ({ id: c.id, label: categoryLabel(categories, c) }))
    .sort((a, b) => a.label.localeCompare(b.label))

  const save = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    saveProduct.mutate(toRequest(form))
  }

  const toggleActive = () => {
    if (!product) return
    setActionError(null)
    changeStatus.mutate(product)
  }

  if (loading) return <p className="text-sm text-muted">Loading…</p>

  return (
    <div className="max-w-3xl space-y-4">
      <Link to="/products" className="text-sm text-muted">
        ← Products
      </Link>

      <div className="flex flex-wrap items-center gap-3">
        <h1 className="flex-1">{isNew ? 'New product' : (product?.name ?? 'Product')}</h1>
        {product && (
          <>
            <span
              className={`rounded-full px-2 py-0.5 text-[11px] ${product.isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}
            >
              {product.isActive ? 'Active' : 'Inactive'}
            </span>
            {isHead && (
              <button type="button" onClick={toggleActive} className="rounded-md border border-line px-2.5 py-1 text-xs">
                {product.isActive ? 'Deactivate' : 'Activate'}
              </button>
            )}
          </>
        )}
      </div>

      {product && (
        <div className="flex gap-1 border-b border-line">
          {(['profile', 'photos', 'suppliers', 'specifications'] as const).map((key) => (
            <button
              key={key}
              type="button"
              onClick={() => setTab(key)}
              className={`-mb-px border-b-2 px-3 py-2 text-[13px] capitalize ${
                tab === key ? 'border-accent font-semibold text-ink' : 'border-transparent text-muted'
              }`}
            >
              {key}
            </button>
          ))}
        </div>
      )}

      {product && tab === 'photos' && <ProductPhotos productId={product.id} />}
      {product && tab === 'suppliers' && <ProductSuppliers productId={product.id} />}
      {product && tab === 'specifications' && (
        <>
          <CategorySpecifications categoryId={product.categoryId} />
          <Specifications owner={{ productId: product.id }} />
        </>
      )}

      {/* Formularz tylko chowamy (nie odmontowujemy), zeby niezapisane zmiany nie znikaly po przejsciu do zdjec. */}
      <form
        onSubmit={save}
        className={`space-y-6 rounded-2xl border border-line bg-surface p-5 shadow-lift ${tab === 'profile' ? '' : 'hidden'}`}
      >
        <fieldset disabled={!isHead} className="grid gap-3 sm:grid-cols-6">
          <legend className="mb-2 text-sm font-medium">Identity</legend>
          <label className="block text-sm sm:col-span-4">
            Name
            <input required value={form.name} onChange={(e) => set('name', e.target.value)} className="mt-1 w-full" />
          </label>
          <label className="block text-sm sm:col-span-2">
            Article ID
            <input
              required
              value={form.articleId}
              onChange={(e) => set('articleId', e.target.value)}
              className="mt-1 w-full font-mono"
            />
          </label>
          <label className="block text-sm sm:col-span-3">
            Category
            <SelectInput
              required
              value={form.categoryId}
              onChange={(e) => set('categoryId', e.target.value)}
              className="mt-1 w-full"
            >
              <option value="">Select a category</option>
              {categoryOptions.map((o) => (
                <option key={o.id} value={o.id}>
                  {o.label}
                </option>
              ))}
            </SelectInput>
          </label>
          <label className="block text-sm sm:col-span-3">
            Consumer app link
            <input
              value={form.consumerAppUrl}
              onChange={(e) => set('consumerAppUrl', e.target.value)}
              placeholder="https://…"
              className="mt-1 w-full"
            />
          </label>
          <label className="flex items-center gap-2 text-sm sm:col-span-6">
            <input type="checkbox" checked={form.isBio} onChange={(e) => set('isBio', e.target.checked)} />
            Bio
          </label>
        </fieldset>

        <fieldset disabled={!isHead} className="grid gap-3 sm:grid-cols-2">
          <legend className="mb-2 text-sm font-medium">Codes</legend>
          <label className="block text-sm">
            Barcode CU · consumer pack
            <input
              value={form.barcodeCu}
              onChange={(e) => set('barcodeCu', e.target.value)}
              className="mt-1 w-full font-mono"
            />
          </label>
          <label className="block text-sm">
            Barcode TU · box / case
            <input
              value={form.barcodeTu}
              onChange={(e) => set('barcodeTu', e.target.value)}
              className="mt-1 w-full font-mono"
            />
          </label>
        </fieldset>

        <fieldset disabled={!isHead} className="grid gap-3 sm:grid-cols-3">
          <legend className="mb-2 text-sm font-medium">Packaging</legend>
          <label className="block text-sm">
            CU per TU
            <input
              type="number"
              min="1"
              step="1"
              value={form.cusPerTu}
              onChange={(e) => set('cusPerTu', e.target.value)}
              className="mt-1 w-full"
            />
          </label>
          <label className="block text-sm">
            Pieces per CU
            <input
              type="number"
              min="1"
              step="1"
              value={form.piecesPerCu}
              onChange={(e) => set('piecesPerCu', e.target.value)}
              className="mt-1 w-full"
            />
          </label>
          <label className="block text-sm">
            Weight per CU · g
            <input
              type="number"
              min="0"
              step="any"
              value={form.weightPerCu}
              onChange={(e) => set('weightPerCu', e.target.value)}
              className="mt-1 w-full"
            />
          </label>
        </fieldset>

        {error && <p className="text-sm text-bad">{error}</p>}

        {isHead && (
          <div className="flex items-center gap-3">
            <Button type="submit" disabled={saving}>
              {saving ? 'Saving…' : isNew ? 'Create product' : 'Save changes'}
            </Button>
            {saved && <span className="text-sm text-ok">Saved.</span>}
          </div>
        )}
      </form>
    </div>
  )
}
