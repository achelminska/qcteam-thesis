// Parametry listy z wyszukiwaniem: includeInactive zawsze, search tylko gdy nie jest pusty.
export function listParams(includeInactive: boolean, search = '') {
  const params = new URLSearchParams({ includeInactive: String(includeInactive) })
  if (search.trim()) params.set('search', search.trim())
  return params
}
