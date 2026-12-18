import { Outlet } from 'react-router-dom'
import { useAuth } from './auth'

export default function Layout() {
  const { logout } = useAuth()

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="flex items-center justify-between bg-white px-6 py-3 shadow-sm">
        <span className="text-lg font-semibold">QCteam</span>
        <button onClick={logout} className="text-sm text-slate-600 hover:text-slate-900">
          Wyloguj
        </button>
      </header>
      <main className="mx-auto max-w-5xl p-6">
        <Outlet />
      </main>
    </div>
  )
}
