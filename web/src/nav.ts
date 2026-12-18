import {
  BarChart3,
  Bell,
  ClipboardList,
  Clock,
  FolderTree,
  LayoutDashboard,
  LayoutTemplate,
  List,
  ListTree,
  Megaphone,
  MessageSquare,
  Package,
  SlidersHorizontal,
  Truck,
  User,
  Users,
  type LucideIcon,
} from 'lucide-react'
import type { Role } from './jwt'

// Pozycja bez "to" to widok, którego jeszcze nie ma: w menu jest widoczna, ale wyszarzona.
export type NavItem = { label: string; icon: LucideIcon; to?: string }
export type NavGroup = { title: string | null; items: NavItem[] }

const head: NavGroup[] = [
  {
    title: null,
    items: [
      { label: 'Dashboard', icon: LayoutDashboard },
      { label: 'Kontrole', icon: ClipboardList },
      { label: 'Analityka', icon: BarChart3 },
      { label: 'Powiadomienia', icon: Bell },
    ],
  },
  {
    title: 'Katalog',
    items: [
      { label: 'Kategorie', icon: FolderTree },
      { label: 'Typy problemów', icon: ListTree },
      { label: 'Produkty', icon: Package, to: '/products' },
      { label: 'Normy tymczasowe', icon: Clock },
      { label: 'Formularze', icon: LayoutTemplate },
    ],
  },
  {
    title: 'Dane referencyjne',
    items: [
      { label: 'Dostawcy', icon: Truck },
      { label: 'Słowniki', icon: List },
    ],
  },
  {
    title: 'Komunikacja',
    items: [
      { label: 'Ogłoszenia', icon: Megaphone },
      { label: 'Wiadomości', icon: MessageSquare },
    ],
  },
  {
    title: 'Administracja',
    items: [
      { label: 'Ustawienia', icon: SlidersHorizontal },
      { label: 'Użytkownicy', icon: Users },
    ],
  },
]

const controller: NavGroup[] = [
  {
    title: null,
    items: [
      { label: 'Dashboard', icon: LayoutDashboard },
      { label: 'Produkty', icon: Package, to: '/products' },
      { label: 'Historia', icon: ClipboardList },
    ],
  },
  {
    title: 'Komunikacja',
    items: [
      { label: 'Ogłoszenia', icon: Megaphone },
      { label: 'Wiadomości', icon: MessageSquare },
      { label: 'Powiadomienia', icon: Bell },
    ],
  },
  { title: 'Ja', items: [{ label: 'Profil', icon: User }] },
]

export const navFor = (role: Role | undefined): NavGroup[] => (role === 'Head' ? head : controller)
