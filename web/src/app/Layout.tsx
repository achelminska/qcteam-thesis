import { useState } from 'react'
import { NavLink, Outlet } from 'react-router-dom'
import { Menu } from 'lucide-react'
import { useAuth } from '../features/auth/auth'
import { QCWordmark } from '../components/brand'
import { navFor } from './nav'

const NAV_OPEN_KEY = 'qcteam.navOpen'

export default function Layout() {
  const { user, logout } = useAuth()
  const [navOpen, setNavOpen] = useState(() => localStorage.getItem(NAV_OPEN_KEY) !== '0')

  function toggleNav() {
    const next = !navOpen
    localStorage.setItem(NAV_OPEN_KEY, next ? '1' : '0')
    setNavOpen(next)
  }

  const initials = (user?.name ?? '?')
    .split(' ')
    .map((part) => part[0])
    .join('')
    .slice(0, 2)

  return (
    <div className="min-h-screen bg-bg text-ink">
      <header className="sticky top-0 z-20 flex h-14 items-center gap-4 border-b border-line bg-surface px-5">
        <button
          onClick={toggleNav}
          className="flex h-8 w-8 flex-shrink-0 items-center justify-center rounded-lg"
          aria-label={navOpen ? 'Collapse menu' : 'Expand menu'}
          title={navOpen ? 'Collapse menu' : 'Expand menu'}
        >
          <Menu size={18} strokeWidth={2} />
        </button>

        <div className="flex items-center gap-2.5">
          <QCWordmark width={104} className="block text-accent" />
          {user && (
            <span className="rounded-md bg-accent-soft px-1.5 py-0.5 text-[11px] text-accent">{user.role}</span>
          )}
        </div>

        <div className="flex-1" />

        <div className="flex items-center gap-2">
          <div className="flex h-8 w-8 items-center justify-center rounded-full bg-accent-soft text-xs font-medium text-accent">
            {initials}
          </div>
          {user && <span className="hidden text-sm font-medium sm:inline">{user.name}</span>}
          <button onClick={logout} className="rounded-lg border border-line px-2 py-1 text-xs text-muted">
            Log out
          </button>
        </div>
      </header>

      <div className="flex">
        <aside
          className={`sticky top-14 z-10 h-[calc(100vh-3.5rem)] flex-shrink-0 self-start overflow-y-auto border-r border-line bg-surface py-3 transition-[width] duration-150 ${
            navOpen ? 'w-56 px-3' : 'w-16 px-2'
          }`}
        >
          {navFor(user?.role).map((group, groupIndex) => (
            <div key={groupIndex} className="mb-3">
              {group.title && navOpen && (
                <p className="mb-1.5 px-3 text-[11.5px] font-semibold text-muted">{group.title}</p>
              )}
              {group.title && !navOpen && groupIndex > 0 && <div className="mx-2 mb-2 border-t border-line" />}

              {group.items.map(({ label, icon: Icon, to }) => {
                const itemClass = `mb-0.5 flex h-[38px] w-full items-center gap-2.5 rounded-xl text-left text-[13.5px] ${
                  navOpen ? 'justify-start px-3' : 'justify-center px-0'
                }`
                const content = (
                  <>
                    <span className="flex w-6 flex-shrink-0 justify-center">
                      <Icon size={17} strokeWidth={2} />
                    </span>
                    {navOpen && <span className="flex-1 truncate">{label}</span>}
                  </>
                )

                // Widok, którego jeszcze nie ma: wyszarzony, bez linku.
                if (!to) {
                  return (
                    <span key={label} title={`${label} (coming soon)`} className={`${itemClass} cursor-default text-muted opacity-50`}>
                      {content}
                    </span>
                  )
                }

                return (
                  <NavLink
                    key={label}
                    to={to}
                    title={label}
                    className={({ isActive }) =>
                      `${itemClass} ${isActive ? 'bg-accent-soft font-semibold text-accent' : 'text-ink'}`
                    }
                  >
                    {content}
                  </NavLink>
                )
              })}
            </div>
          ))}
        </aside>

        <main className="min-w-0 flex-1 px-6 py-6">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
