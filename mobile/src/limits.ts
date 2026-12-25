// Zakres normy w jednej linijce: "1 – 5", "≥ 1", "≤ 5" (to samo co formatLimits na webie).
export function formatLimits(min: number | null, max: number | null): string {
  if (min !== null && max !== null) return `${min} – ${max}`
  if (min !== null) return `≥ ${min}`
  if (max !== null) return `≤ ${max}`
  return '–'
}

// Czy wartość mieści się w normie; brak granicy oznacza brak ograniczenia z tej strony.
export const inRange = (value: number, min: number | null, max: number | null) =>
  (min === null || value >= min) && (max === null || value <= max)
