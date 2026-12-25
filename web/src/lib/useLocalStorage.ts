import { useState } from 'react'

// Działa jak useState, ale wartość jest też zapamiętywana w przeglądarce pod podanym kluczem.
// Dzięki temu po odświeżeniu strony stan wraca do ostatnio zapisanej wartości.
export function useLocalStorage<T>(key: string, initial: T) {
  const [value, setValue] = useState<T>(() => {
    try {
      const saved = localStorage.getItem(key)
      return saved === null ? initial : (JSON.parse(saved) as T)
    } catch {
      return initial
    }
  })

  function set(next: T) {
    setValue(next)
    try {
      localStorage.setItem(key, JSON.stringify(next))
    } catch {
      // Zapis się nie udał (np. tryb prywatny): stan w pamięci i tak działa.
    }
  }

  return [value, set] as const
}
