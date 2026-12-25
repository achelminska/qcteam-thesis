import { useEffect, useState } from 'react'

// Zwraca wartość z opóźnieniem: zmienia się dopiero po przerwie w pisaniu (domyślnie 300 ms).
// Dzięki temu zapytanie do API nie leci przy każdej literze.
export function useDebouncedValue<T>(value: T, delayMs = 300) {
  const [debounced, setDebounced] = useState(value)

  useEffect(() => {
    const timer = setTimeout(() => setDebounced(value), delayMs)
    return () => clearTimeout(timer)
  }, [value, delayMs])

  return debounced
}
