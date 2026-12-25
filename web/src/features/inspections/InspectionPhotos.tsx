import { useState } from 'react'
import AuthImage from '../../components/AuthImage'
import PhotoPreview from '../../components/PhotoPreview'
import type { InspectionPhoto } from './types'

// Miniatury zdjęć z inspekcji; kliknięcie otwiera zdjęcie na całym ekranie.
export default function InspectionPhotos({ photos }: { photos: InspectionPhoto[] }) {
  const [preview, setPreview] = useState<InspectionPhoto | null>(null)

  if (photos.length === 0) return <p className="text-xs text-muted">No photos.</p>

  return (
    <>
      <ul className="grid grid-cols-3 gap-2 sm:grid-cols-6">
        {photos.map((photo) => (
          <li key={photo.id}>
            <button type="button" onClick={() => setPreview(photo)} className="block w-full">
              <AuthImage
                url={photo.thumbnailUrl}
                alt="Inspection photo"
                className="aspect-square w-full rounded-xl border border-line object-cover"
              />
            </button>
          </li>
        ))}
      </ul>
      {preview && <PhotoPreview url={preview.fileUrl} alt="Inspection photo" onClose={() => setPreview(null)} />}
    </>
  )
}
