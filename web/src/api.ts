// Jedno miejsce, przez które idą wszystkie zapytania do API.
// Dokleja token JWT i zamienia ProblemDetails z backendu na zwykły Error z polskim komunikatem.

const TOKEN_KEY = 'qcteam.token'

export const tokenStorage = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (token: string) => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY),
}

export class ApiError extends Error {
  status: number

  constructor(status: number, message: string) {
    super(message)
    this.status = status
  }
}

// Wywoływane, gdy API odpowie 401 na zapytanie z tokenem (token wygasł albo jest zły).
let onUnauthorized: () => void = () => {}
export const setUnauthorizedHandler = (handler: () => void) => {
  onUnauthorized = handler
}

export async function api<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers)
  if (init.body) headers.set('Content-Type', 'application/json')

  const token = tokenStorage.get()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const response = await fetch(`/api${path}`, { ...init, headers })

  if (!response.ok) {
    // Backend zwraca ProblemDetails: w polu title jest komunikat dla użytkownika.
    const problem = await response.json().catch(() => null)
    if (response.status === 401 && token) onUnauthorized()
    throw new ApiError(response.status, problem?.title ?? 'Something went wrong. Please try again.')
  }

  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}
