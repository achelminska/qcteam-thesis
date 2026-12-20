import { useEffect, useState } from 'react'
import { apiBlob } from '../lib/api'

// Obrazek z adresu chronionego tokenem: pobieramy go z naglowkiem Authorization i pokazujemy przez adres blob.
export default function AuthImage({ url, alt, className = '' }: { url: string; alt: string; className?: string }) {
  const [src, setSrc] = useState<string | null>(null)
  const [failed, setFailed] = useState(false)

  useEffect(() => {
    const controller = new AbortController()
    let objectUrl: string | null = null
    setSrc(null)
    setFailed(false)

    apiBlob(url, { signal: controller.signal })
      .then((blob) => {
        objectUrl = URL.createObjectURL(blob)
        setSrc(objectUrl)
      })
      .catch(() => {
        if (!controller.signal.aborted) setFailed(true)
      })

    return () => {
      controller.abort()
      if (objectUrl) URL.revokeObjectURL(objectUrl)
    }
  }, [url])

  if (src) return <img src={src} alt={alt} className={className} />
  return (
    <div className={`flex items-center justify-center bg-bg text-xs text-muted ${className}`}>
      {failed ? 'Could not load' : ''}
    </div>
  )
}
