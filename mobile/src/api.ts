import * as SecureStore from 'expo-secure-store'

// Adres API bierzemy z .env (EXPO_PUBLIC_API_URL). Na telefonie "localhost" to sam telefon,
// więc tam trzeba podać adres komputera w sieci, np. http://192.168.1.20:5133.
const API_URL = process.env.EXPO_PUBLIC_API_URL ?? 'http://localhost:5133'

const TOKEN_KEY = 'qcteam.token'

// Token trzymamy w SecureStore (Keychain na iOS, Keystore na Androidzie), a nie w zwykłej pamięci aplikacji.
export const tokenStorage = {
  get: () => SecureStore.getItemAsync(TOKEN_KEY),
  set: (token: string) => SecureStore.setItemAsync(TOKEN_KEY, token),
  clear: () => SecureStore.deleteItemAsync(TOKEN_KEY),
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

  const token = await tokenStorage.get()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  let response: Response
  try {
    response = await fetch(`${API_URL}/api${path}`, { ...init, headers })
  } catch (e) {
    // Przerwane przez nas zapytanie (AbortController) przepuszczamy dalej bez zmian.
    if (init.signal?.aborted) throw e
    throw new ApiError(0, 'Cannot reach the server. Check your internet connection and the API address.')
  }

  if (!response.ok) {
    // Backend zwraca ProblemDetails: w polu title jest komunikat dla użytkownika.
    const problem = await response.json().catch(() => null)
    if (response.status === 401 && token) onUnauthorized()
    throw new ApiError(response.status, problem?.title ?? 'Something went wrong. Please try again.')
  }

  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}
