import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import { api, setUnauthorizedHandler, tokenStorage } from './api'
import { readUser, type CurrentUser } from './jwt'
import { queryClient } from './queryClient'
import type { LoginResponse } from './types'

type AuthContextValue = {
  isLoading: boolean
  isLoggedIn: boolean
  user: CurrentUser | null
  login: (email: string, password: string) => Promise<void>
  logout: () => Promise<void>
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(null)
  // SecureStore odczytuje się asynchronicznie, więc na starcie chwilę nie wiemy, czy ktoś jest zalogowany.
  const [isLoading, setIsLoading] = useState(true)

  useEffect(() => {
    tokenStorage.get().then((saved) => {
      setToken(saved)
      setIsLoading(false)
    })
  }, [])

  async function login(email: string, password: string) {
    const response = await api<LoginResponse>('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    })
    await tokenStorage.set(response.token)
    setToken(response.token)
  }

  async function logout() {
    await tokenStorage.clear()
    // Dane poprzedniego użytkownika nie mogą zostać w cache po wylogowaniu.
    queryClient.clear()
    setToken(null)
  }

  useEffect(() => setUnauthorizedHandler(logout), [])

  return (
    <AuthContext.Provider
      value={{ isLoading, isLoggedIn: token !== null, user: token ? readUser(token) : null, login, logout }}
    >
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used inside AuthProvider.')
  return context
}
