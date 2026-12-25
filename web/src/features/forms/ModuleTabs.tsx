import { Plus } from 'lucide-react'

export type ModuleTab = { id: string; name: string }

type Props = {
  tabs: ModuleTab[]
  // null = żadna zakładka nie jest wybrana (np. gdy pokazujemy formularz nowego modułu)
  activeId: string | null
  onSelect: (id: string) => void
  // jeśli podane, na końcu paska jest przycisk "+" dodający moduł
  onAdd?: () => void
}

// Zakładki modułów u góry, wspólne dla edycji i podglądu.
export default function ModuleTabs({ tabs, activeId, onSelect, onAdd }: Props) {
  return (
    <div className="flex justify-center">
      <div
        role="tablist"
        className="flex max-w-full gap-1 overflow-x-auto rounded-xl border border-line bg-surface p-1 shadow-lift"
      >
        {tabs.map((t) => (
          <button
            key={t.id}
            type="button"
            role="tab"
            aria-selected={t.id === activeId}
            onClick={() => onSelect(t.id)}
            className={`shrink-0 rounded-lg px-4 py-2 text-sm ${
              t.id === activeId ? 'bg-ink font-medium text-white' : 'text-muted'
            }`}
          >
            {t.name}
          </button>
        ))}
        {onAdd && (
          <button
            type="button"
            aria-label="Add module"
            title="Add module"
            onClick={onAdd}
            className="grid shrink-0 place-items-center rounded-lg px-3 py-2 text-muted"
          >
            <Plus size={16} />
          </button>
        )}
      </div>
    </div>
  )
}
