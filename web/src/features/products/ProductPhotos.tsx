import { useState, type ChangeEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { productPhotosKey, useProductPhotos } from './queries'
import type { ProductPhoto } from './types'
import AuthImage from '../../components/AuthImage'
import Button from '../../components/Button'
import { useAuth } from '../auth/auth'

// Limit z backendu (ProductPhotoService.MaxPhotosPerProduct), tu tylko do wylaczenia przycisku dodawania.
const MAX_PHOTOS = 10

export default function ProductPhotos({ productId }: { productId: string }) {
  const { isHead } = useAuth()
  const [actionError, setActionError] = useState<string | null>(null)
  const [preview, setPreview] = useState<ProductPhoto | null>(null)
  const [confirmDeleteId, setConfirmDeleteId] = useState<string | null>(null)
  const queryClient = useQueryClient()

  const base = `/products/${productId}/photos`

  const photosQuery = useProductPhotos(productId)
  const photos = photosQuery.data ?? []
  const loading = photosQuery.isPending
  const error = actionError ?? photosQuery.error?.message ?? null

  const refreshPhotos = () => queryClient.invalidateQueries({ queryKey: productPhotosKey(productId) })

  const uploadPhotos = useMutation({
    // API przyjmuje jedno zdjęcie na zapytanie, więc kilka wybranych plików wysyłamy po kolei.
    mutationFn: async (files: File[]) => {
      for (const file of files) {
        const form = new FormData()
        form.append('file', file)
        await api<ProductPhoto>(base, { method: 'POST', body: form })
      }
    },
    // Lista odświeża się też po błędzie, bo część zdjęć mogła się już zapisać.
    onSettled: refreshPhotos,
    onError: (e) => setActionError(e.message),
  })
  const uploading = uploadPhotos.isPending

  const removePhoto = useMutation({
    mutationFn: (photo: ProductPhoto) => api(`${base}/${photo.id}`, { method: 'DELETE' }),
    onSuccess: () => {
      setConfirmDeleteId(null)
      return refreshPhotos()
    },
    onError: (e) => setActionError(e.message),
  })

  const upload = (event: ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(event.target.files ?? [])
    event.target.value = ''
    if (files.length === 0) return
    setActionError(null)
    uploadPhotos.mutate(files)
  }

  const remove = (photo: ProductPhoto) => {
    setActionError(null)
    removePhoto.mutate(photo)
  }

  if (loading) return <p className="text-sm text-muted">Loading…</p>

  return (
    <div className="space-y-4 rounded-2xl border border-line bg-surface p-5 shadow-lift">
      <div className="flex flex-wrap items-center gap-3">
        <p className="flex-1 text-xs text-muted">
          JPEG, PNG or WebP, up to 5 MB each, up to {MAX_PHOTOS} photos. {photos.length} / {MAX_PHOTOS}
        </p>
        {isHead && (
          <label
            className={`rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white ${
              uploading || photos.length >= MAX_PHOTOS ? 'pointer-events-none opacity-60' : 'cursor-pointer'
            }`}
          >
            {uploading ? 'Uploading…' : 'Add photos'}
            <input type="file" multiple accept="image/jpeg,image/png,image/webp" onChange={upload} className="hidden" />
          </label>
        )}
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
              {isHead &&
                (confirmDeleteId === photo.id ? (
                <div className="flex items-center gap-2 text-xs">
                  <Button variant="danger" type="button" onClick={() => remove(photo)}>
                    Delete
                  </Button>
                  <Button variant="link" type="button" onClick={() => setConfirmDeleteId(null)}>
                    Cancel
                  </Button>
                </div>
              ) : (
                <Button variant="link" className="text-xs" type="button" onClick={() => setConfirmDeleteId(photo.id)}>
                  Remove
                </Button>
              ))}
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
