// Odczyt danych użytkownika z tokenu JWT (tylko do wyświetlania imienia i wyboru menu).
// Token nie jest tu sprawdzany: prawdziwą weryfikację podpisu robi API.

export type Role = 'Head' | 'Controller'

export type CurrentUser = {
  name: string
  role: Role
}

export function readUser(token: string): CurrentUser | null {
  try {
    const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const bytes = Uint8Array.from(atob(payload), (c) => c.charCodeAt(0))
    const claims = JSON.parse(new TextDecoder().decode(bytes))
    return { name: claims.name, role: claims.role }
  } catch {
    return null
  }
}
