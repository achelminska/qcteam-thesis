import { useEffect, useState, type FormEvent } from 'react'
import { api } from '../../lib/api'
import type { Dictionary, DictionaryItem } from './types'

const statusChip = (isActive: boolean) => (
  <span className={`rounded-full px-2 py-0.5 text-[11px] ${isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}>
    {isActive ? 'Active' : 'Inactive'}
  </span>
)

export default function DictionariesPage() {
  const [includeInactive, setIncludeInactive] = useState(false)
  const [dictionaries, setDictionaries] = useState<Dictionary[]>([])
  const [items, setItems] = useState<DictionaryItem[]>([])
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  // Formularz słownika: null = zamknięty, 'new' = dodawanie, inaczej id edytowanego słownika.
  const [editingDictionary, setEditingDictionary] = useState<string | 'new' | null>(null)
  const [dictionaryName, setDictionaryName] = useState('')
  // Formularz pozycji: tak samo, ale dotyczy wybranego słownika.
  const [editingItem, setEditingItem] = useState<string | 'new' | null>(null)
  const [itemValue, setItemValue] = useState('')
  const [saving, setSaving] = useState(false)
  // Zmiana tych liczb wymusza ponowne pobranie list po zapisie lub zmianie statusu.
  const [dictionariesKey, setDictionariesKey] = useState(0)
  const [itemsKey, setItemsKey] = useState(0)

  const selected = dictionaries.find((d) => d.id === selectedId) ?? null

  useEffect(() => {
    const controller = new AbortController()
    setLoading(true)
    api<Dictionary[]>(`/dictionaries?includeInactive=${includeInactive}`, { signal: controller.signal })
      .then(setDictionaries)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load dictionaries.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
  }, [includeInactive, dictionariesKey])

  useEffect(() => {
    if (!selectedId) {
      setItems([])
      return
    }
    const controller = new AbortController()
    api<DictionaryItem[]>(`/dictionaries/${selectedId}/items?includeInactive=${includeInactive}`, {
      signal: controller.signal,
    })
      .then(setItems)
      .catch((e) => {
        if (!controller.signal.aborted) setError(e instanceof Error ? e.message : 'Could not load dictionary items.')
      })
    return () => controller.abort()
  }, [selectedId, includeInactive, itemsKey])

  const select = (id: string) => {
    setSelectedId(id)
    setEditingItem(null)
    setError(null)
  }

  const openNewDictionary = () => {
    setDictionaryName('')
    setEditingDictionary('new')
    setError(null)
  }

  const openEditDictionary = (dictionary: Dictionary) => {
    setDictionaryName(dictionary.name)
    setEditingDictionary(dictionary.id)
    setError(null)
  }

  const saveDictionary = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      const body = JSON.stringify({ name: dictionaryName.trim() })
      if (editingDictionary === 'new') {
        const created = await api<Dictionary>('/dictionaries', { method: 'POST', body })
        setSelectedId(created.id)
      } else await api(`/dictionaries/${editingDictionary}`, { method: 'PUT', body })
      setEditingDictionary(null)
      setDictionariesKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the dictionary.')
    } finally {
      setSaving(false)
    }
  }

  const toggleDictionary = async (dictionary: Dictionary) => {
    setError(null)
    try {
      await api(`/dictionaries/${dictionary.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !dictionary.isActive }) })
      setDictionariesKey((k) => k + 1)
      setItemsKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not change the dictionary status.')
    }
  }

  const openNewItem = () => {
    setItemValue('')
    setEditingItem('new')
    setError(null)
  }

  const openEditItem = (item: DictionaryItem) => {
    setItemValue(item.value)
    setEditingItem(item.id)
    setError(null)
  }

  const saveItem = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      // Kolejność jest alfabetyczna, więc ręcznego porządku nie używamy (API nadal przyjmuje to pole).
      const body = JSON.stringify({ value: itemValue.trim(), sortOrder: 0 })
      if (editingItem === 'new') await api(`/dictionaries/${selectedId}/items`, { method: 'POST', body })
      else await api(`/dictionaries/${selectedId}/items/${editingItem}`, { method: 'PUT', body })
      setEditingItem(null)
      setItemsKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not save the item.')
    } finally {
      setSaving(false)
    }
  }

  const toggleItem = async (item: DictionaryItem) => {
    setError(null)
    try {
      await api(`/dictionaries/${selectedId}/items/${item.id}`, {
        method: 'PATCH',
        body: JSON.stringify({ isActive: !item.isActive }),
      })
      setItemsKey((k) => k + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Could not change the item status.')
    }
  }

  return (
    <div className="space-y-4">
      <h1>Dictionaries</h1>

      <label className="flex items-center gap-2 text-sm">
        <input type="checkbox" checked={includeInactive} onChange={(e) => setIncludeInactive(e.target.checked)} />
        Show inactive
      </label>

      {error && <p className="text-bad">{error}</p>}

      <div className="grid gap-4 lg:grid-cols-2">
        <section className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
          <div className="flex items-center justify-between gap-3">
            <h2 className="font-medium">Dictionaries</h2>
            {editingDictionary === null && (
              <button type="button" onClick={openNewDictionary} className="rounded-xl bg-ink px-3 py-1.5 text-sm font-medium text-white">
                New dictionary
              </button>
            )}
          </div>

          {editingDictionary !== null && (
            <form onSubmit={saveDictionary} className="flex flex-wrap gap-2">
              <input
                value={dictionaryName}
                onChange={(e) => setDictionaryName(e.target.value)}
                placeholder="Dictionary name"
                className="min-w-0 flex-1"
                required
              />
              <button type="submit" disabled={saving} className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white disabled:opacity-60">
                {saving ? 'Saving…' : 'Save'}
              </button>
              <button type="button" onClick={() => setEditingDictionary(null)} className="rounded-xl px-3 py-2 text-sm text-muted">
                Cancel
              </button>
            </form>
          )}

          <ul>
            {dictionaries.map((d) => (
              <li
                key={d.id}
                className={`flex items-center gap-3 border-b border-line py-2 last:border-0 ${d.id === selectedId ? 'font-medium' : ''}`}
              >
                <button type="button" onClick={() => select(d.id)} className="min-w-0 flex-1 truncate text-left">
                  {d.name}
                </button>
                {statusChip(d.isActive)}
                <span className="space-x-3 text-xs">
                  <button type="button" onClick={() => openEditDictionary(d)} className="text-muted">
                    Edit
                  </button>
                  <button type="button" onClick={() => toggleDictionary(d)} className="text-muted">
                    {d.isActive ? 'Deactivate' : 'Activate'}
                  </button>
                </span>
              </li>
            ))}
            {!loading && dictionaries.length === 0 && !error && <li className="py-4 text-center text-muted">No dictionaries.</li>}
          </ul>
          {loading && <p className="text-sm text-muted">Loading…</p>}
        </section>

        <section className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
          {selected ? (
            <>
              <div className="flex items-center justify-between gap-3">
                <h2 className="font-medium">{selected.name}</h2>
                {editingItem === null && selected.isActive && (
                  <button type="button" onClick={openNewItem} className="rounded-xl bg-ink px-3 py-1.5 text-sm font-medium text-white">
                    New item
                  </button>
                )}
              </div>

              {editingItem !== null && (
                <form onSubmit={saveItem} className="flex flex-wrap gap-2">
                  <input
                    value={itemValue}
                    onChange={(e) => setItemValue(e.target.value)}
                    placeholder="Value"
                    className="min-w-0 flex-1"
                    required
                  />
                  <button type="submit" disabled={saving} className="rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white disabled:opacity-60">
                    {saving ? 'Saving…' : 'Save'}
                  </button>
                  <button type="button" onClick={() => setEditingItem(null)} className="rounded-xl px-3 py-2 text-sm text-muted">
                    Cancel
                  </button>
                </form>
              )}

              <ul>
                {items.map((item) => (
                  <li key={item.id} className="flex items-center gap-3 border-b border-line py-2 last:border-0">
                    <span className="min-w-0 flex-1 truncate">{item.value}</span>
                    {statusChip(item.isActive)}
                    <span className="space-x-3 text-xs">
                      <button type="button" onClick={() => openEditItem(item)} className="text-muted">
                        Edit
                      </button>
                      <button type="button" onClick={() => toggleItem(item)} className="text-muted">
                        {item.isActive ? 'Deactivate' : 'Activate'}
                      </button>
                    </span>
                  </li>
                ))}
                {items.length === 0 && <li className="py-4 text-center text-muted">No items.</li>}
              </ul>
            </>
          ) : (
            <p className="py-6 text-center text-muted">Select a dictionary to see its items.</p>
          )}
        </section>
      </div>
    </div>
  )
}
