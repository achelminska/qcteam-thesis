// Odczyt danych użytkownika z tokenu JWT (tylko do wyświetlania imienia i roli).
// Token nie jest tu sprawdzany: prawdziwą weryfikację podpisu robi API.

export type Role = 'Head' | 'Controller'

export type CurrentUser = {
  name: string
  role: Role
}

export function readUser(token: string): CurrentUser | null {
  try {
    const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    // atob zwraca znaki bajtowe, więc zamieniamy je na %XX, żeby poprawnie odczytać polskie litery (UTF-8).
    const json = decodeURIComponent(
      atob(payload)
        .split('')
        .map((c) => '%' + c.charCodeAt(0).toString(16).padStart(2, '0'))
        .join(''),
    )
    const claims = JSON.parse(json)
    return { name: claims.name, role: claims.role }
  } catch {
    return null
  }
}
