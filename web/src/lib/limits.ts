// Zakres normy w jednej linijce: "1 – 5 kg", "≥ 1 kg", "≤ 5 kg".
export function formatLimits(min: number | null, max: number | null, unit: string): string {
  if (min !== null && max !== null) return `${min} – ${max} ${unit}`
  if (min !== null) return `≥ ${min} ${unit}`
  if (max !== null) return `≤ ${max} ${unit}`
  return '–'
}

// Czy wartość mieści się w normie (brak granicy znaczy brak ograniczenia z tej strony).
export function inRange(value: number, min: number | null, max: number | null): boolean {
  return (min === null || value >= min) && (max === null || value <= max)
}

// Puste pole formularza to brak granicy (null), w przeciwnym razie liczba.
export function toNumberOrNull(value: string): number | null {
  const trimmed = value.trim()
  return trimmed === '' ? null : Number(trimmed)
}
