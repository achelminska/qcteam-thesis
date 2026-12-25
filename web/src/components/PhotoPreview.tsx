import AuthImage from './AuthImage'

// Zdjęcie na całym ekranie; kliknięcie gdziekolwiek zamyka podgląd.
export default function PhotoPreview({ url, alt, onClose }: { url: string; alt: string; onClose: () => void }) {
  return (
    <div className="fixed inset-0 z-30 flex items-center justify-center bg-ink/70 p-6" onClick={onClose}>
      <AuthImage url={url} alt={alt} className="max-h-full max-w-full rounded-xl bg-surface object-contain" />
    </div>
  )
}
