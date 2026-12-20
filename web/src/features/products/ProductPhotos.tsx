import { useEffect, useState, type ChangeEvent } from 'react'
import { api } from '../../lib/api'
import type { ProductPhoto } from './types'
import AuthImage from '../../components/AuthImage'

// Limit z backendu (ProductPhotoService.MaxPhotosPerProduct), tu tylko do wylaczenia przycisku dodawania.
const MAX_PHOTOS = 10

export default function ProductPhotos({ productId }: { productId: string }) {
  const [photos, setPhotos] = useState<ProductPhoto[]>([])
  const [loading, setLoading] = useState(true)
  const [uploading, setUploading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [preview, setPreview] = useState<ProductPhoto | null>(null)
  const [confirmDeleteId, setConfirmDeleteId] = useState<string | null>(null)

  const base = `/products/${productId}/photos`

  useEffect(() => {
    const controller = new AbortController()
    api<ProductPhoto[]>(base, { signal: controller.signal })
      .then(setPhotos)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load photos.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
  }, [base])

  // API przyjmuje jedno zdjecie na zapytanie, wiec kilka wybranych plikow wysylamy po kolei.
  const upload = async (event: ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(event.target.files ?? [])
    event.target.value = ''
    if (files.length === 0) return

    setUploading(true)
    setError(null)
    try {
      for (const file of files) {
        const form = new FormData()
        form.append('file', file)
        const created = await api<ProductPhoto>(base, { method: 'POST', body: form })
        setPhotos((current) => [...current, created])
      }
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not upload the photo.')
    } finally {
      setUploading(false)
    }
  }

  const remove = async (photo: ProductPhoto) => {
    setError(null)
    try {
      await api(`${base}/${photo.id}`, { method: 'DELETE' })
      setPhotos((current) => current.filter((p) => p.id !== photo.id))
      setConfirmDeleteId(null)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not delete the photo.')
    }
  }

  if (loading) return <p className="text-sm text-muted">Loading…</p>

  return (
    <div className="space-y-4 rounded-2xl border border-line bg-surface p-5 shadow-lift">
      <div className="flex flex-wrap items-center gap-3">
        <p className="flex-1 text-xs text-muted">
          JPEG, PNG or WebP, up to 5 MB each, up to {MAX_PHOTOS} photos. {photos.length} / {MAX_PHOTOS}
        </p>
        <label
          className={`rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white ${
            uploading || photos.length >= MAX_PHOTOS ? 'pointer-events-none opacity-60' : 'cursor-pointer'
          }`}
        >
          {uploading ? 'Uploading…' : 'Add photos'}
          <input type="file" multiple accept="image/jpeg,image/png,image/webp" onChange={upload} className="hidden" />
        </label>
      </div>

      {error && <p className="text-sm text-bad">{error}</p>}

      {photos.length === 0 ? (
        <p className="py-6 text-center text-sm text-muted">No photos yet.</p>
      ) : (
        <ul className="grid grid-cols-2 gap-3 sm:grid-cols-4">
          {photos.map((photo) => (
            <li key={photo.id} className="space-y-1.5">
              <button type="button" onClick={() => setPreview(photo)} className="block w-full">
                <AuthImage
                  url={photo.thumbnailUrl}
                  alt="Product photo"
                  className="aspect-square w-full rounded-xl border border-line object-contain"
                />
              </button>
              {confirmDeleteId === photo.id ? (
                <div className="flex items-center gap-2 text-xs">
                  <button type="button" onClick={() => remove(photo)} className="font-medium text-bad">
                    Delete
                  </button>
                  <button type="button" onClick={() => setConfirmDeleteId(null)} className="text-muted">
                    Cancel
                  </button>
                </div>
              ) : (
                <button type="button" onClick={() => setConfirmDeleteId(photo.id)} className="text-xs text-muted">
                  Remove
                </button>
              )}
            </li>
          ))}
        </ul>
      )}

      {preview && (
        <div
          className="fixed inset-0 z-30 flex items-center justify-center bg-ink/70 p-6"
          onClick={() => setPreview(null)}
        >
          <AuthImage
            url={preview.fileUrl}
            alt="Product photo"
            className="max-h-full max-w-full rounded-xl bg-surface object-contain"
          />
        </div>
      )}
    </div>
  )
}
