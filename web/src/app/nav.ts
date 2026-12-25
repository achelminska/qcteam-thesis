import {
  BarChart3,
  Bell,
  ClipboardCheck,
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
import type { Role } from '../features/auth/jwt'

// Pozycja bez "to" to widok, którego jeszcze nie ma: w menu jest widoczna, ale wyszarzona.
export type NavItem = { label: string; icon: LucideIcon; to?: string }
export type NavGroup = { title: string | null; items: NavItem[] }

const head: NavGroup[] = [
  {
    title: null,
    items: [
      { label: 'Dashboard', icon: LayoutDashboard },
      { label: 'Inspections', icon: ClipboardList, to: '/inspections' },
      { label: 'Analytics', icon: BarChart3 },
      { label: 'Notifications', icon: Bell },
    ],
  },
  {
    title: 'Catalog',
    items: [
      { label: 'Categories', icon: FolderTree, to: '/categories' },
      { label: 'Problem types', icon: ListTree, to: '/defect-types' },
      { label: 'Products', icon: Package, to: '/products' },
      { label: 'Temporary specs', icon: Clock, to: '/temporary-specs' },
      { label: 'Inspection types', icon: ClipboardCheck, to: '/inspection-types' },
      { label: 'Forms', icon: LayoutTemplate, to: '/forms' },
    ],
  },
  {
    title: 'Reference data',
    items: [
      { label: 'Suppliers', icon: Truck, to: '/suppliers' },
      { label: 'Dictionaries', icon: List, to: '/dictionaries' },
    ],
  },
  {
    title: 'Communication',
    items: [
      { label: 'Announcements', icon: Megaphone },
      { label: 'Messages', icon: MessageSquare },
    ],
  },
  {
    title: 'Administration',
    items: [
      { label: 'Settings', icon: SlidersHorizontal },
      { label: 'Users', icon: Users },
    ],
  },
]

const controller: NavGroup[] = [
  {
    title: null,
    items: [
      { label: 'Dashboard', icon: LayoutDashboard },
      { label: 'Products', icon: Package, to: '/products' },
      { label: 'History', icon: ClipboardList },
    ],
  },
  {
    title: 'Communication',
    items: [
      { label: 'Announcements', icon: Megaphone },
      { label: 'Messages', icon: MessageSquare },
      { label: 'Notifications', icon: Bell },
    ],
  },
  { title: 'Me', items: [{ label: 'Profile', icon: User }] },
]

export const navFor = (role: Role | undefined): NavGroup[] => (role === 'Head' ? head : controller)
