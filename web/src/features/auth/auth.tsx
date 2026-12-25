import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import { api, setUnauthorizedHandler, tokenStorage } from '../../lib/api'
import { queryClient } from '../../lib/queryClient'
import { readUser, type CurrentUser } from './jwt'
import type { LoginResponse } from './types'

type AuthContextValue = {
  isLoggedIn: boolean
  user: CurrentUser | null
  // Zapisy w katalogu może robić tylko Head. To wygoda w interfejsie: prawdziwą ochronę robi API.
  isHead: boolean
  login: (email: string, password: string) => Promise<void>
  logout: () => void
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(tokenStorage.get())
  const user = token ? readUser(token) : null

  async function login(email: string, password: string) {
    const response = await api<LoginResponse>('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    })
    tokenStorage.set(response.token)
    setToken(response.token)
  }

  function logout() {
    tokenStorage.clear()
    // Dane poprzedniego użytkownika nie mogą zostać w cache po wylogowaniu.
    queryClient.clear()
    setToken(null)
  }

  useEffect(() => setUnauthorizedHandler(logout), [])

  return (
    <AuthContext.Provider value={{ isLoggedIn: token !== null, user, isHead: user?.role === 'Head', login, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used inside AuthProvider.')
  return context
}