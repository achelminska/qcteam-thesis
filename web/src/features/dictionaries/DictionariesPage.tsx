import { useState, type FormEvent } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { dictionariesKey, useDictionaries, useDictionaryItems } from './queries'
import type { Dictionary, DictionaryItem } from './types'
import Button from '../../components/Button'

const statusChip = (isActive: boolean) => (
  <span className={`rounded-full px-2 py-0.5 text-[11px] ${isActive ? 'bg-ok-soft text-ok' : 'bg-bg text-muted'}`}>
    {isActive ? 'Active' : 'Inactive'}
  </span>
)

export default function DictionariesPage() {
  const [includeInactive, setIncludeInactive] = useState(false)
  const [selectedId, setSelectedId] = useState<string | null>(null)
  // Formularz słownika: null = zamknięty, 'new' = dodawanie, inaczej id edytowanego słownika.
  const [editingDictionary, setEditingDictionary] = useState<string | 'new' | null>(null)
  const [dictionaryName, setDictionaryName] = useState('')
  // Formularz pozycji: tak samo, ale dotyczy wybranego słownika.
  const [editingItem, setEditingItem] = useState<string | 'new' | null>(null)
  const [itemValue, setItemValue] = useState('')
  // Błąd ostatniego zapisu lub zmiany statusu; błędy pobierania list bierzemy z samych zapytań.
  const [actionError, setActionError] = useState<string | null>(null)
  const queryClient = useQueryClient()

  const dictionariesQuery = useDictionaries(includeInactive)
  const itemsQuery = useDictionaryItems(selectedId, includeInactive)
  const dictionaries = dictionariesQuery.data ?? []
  const items = itemsQuery.data ?? []
  const loading = dictionariesQuery.isFetching
  const error = actionError ?? dictionariesQuery.error?.message ?? itemsQuery.error?.message ?? null

  const selected = dictionaries.find((d) => d.id === selectedId) ?? null

  // Klucze słowników i pozycji mają wspólny początek, więc jedno unieważnienie odświeża oba.
  const refreshDictionaries = () => queryClient.invalidateQueries({ queryKey: dictionariesKey })

  const saveDictionary = useMutation({
    mutationFn: async (name: string) => {
      const body = JSON.stringify({ name })
      if (editingDictionary !== 'new') {
        await api(`/dictionaries/${editingDictionary}`, { method: 'PUT', body })
        return null
      }
      return api<Dictionary>('/dictionaries', { method: 'POST', body })
    },
    onSuccess: (created) => {
      // Nowy słownik od razu zaznaczamy.
      if (created) setSelectedId(created.id)
      setEditingDictionary(null)
      return refreshDictionaries()
    },
    onError: (e) => setActionError(e.message),
  })

  const changeDictionaryStatus = useMutation({
    mutationFn: (dictionary: Dictionary) =>
      api(`/dictionaries/${dictionary.id}`, { method: 'PATCH', body: JSON.stringify({ isActive: !dictionary.isActive }) }),
    onSuccess: refreshDictionaries,
    onError: (e) => setActionError(e.message),
  })

  const saveItem = useMutation({
    mutationFn: (value: string) => {
      // Kolejność jest alfabetyczna, więc ręcznego porządku nie używamy (API nadal przyjmuje to pole).
      const body = JSON.stringify({ value, sortOrder: 0 })
      return editingItem === 'new'
        ? api(`/dictionaries/${selectedId}/items`, { method: 'POST', body })
        : api(`/dictionaries/${selectedId}/items/${editingItem}`, { method: 'PUT', body })
    },
    onSuccess: () => {
      setEditingItem(null)
      return refreshDictionaries()
    },
    onError: (e) => setActionError(e.message),
  })

  const changeItemStatus = useMutation({
    mutationFn: (item: DictionaryItem) =>
      api(`/dictionaries/${selectedId}/items/${item.id}`, {
        method: 'PATCH',
        body: JSON.stringify({ isActive: !item.isActive }),
      }),
    onSuccess: refreshDictionaries,
    onError: (e) => setActionError(e.message),
  })

  const saving = saveDictionary.isPending || saveItem.isPending

  const select = (id: string) => {
    setSelectedId(id)
    setEditingItem(null)
    setActionError(null)
  }

  const openNewDictionary = () => {
    setDictionaryName('')
    setEditingDictionary('new')
    setActionError(null)
  }

  const openEditDictionary = (dictionary: Dictionary) => {
    setDictionaryName(dictionary.name)
    setEditingDictionary(dictionary.id)
    setActionError(null)
  }

  const saveDictionaryForm = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    saveDictionary.mutate(dictionaryName.trim())
  }

  const toggleDictionary = (dictionary: Dictionary) => {
    setActionError(null)
    changeDictionaryStatus.mutate(dictionary)
  }

  const openNewItem = () => {
    setItemValue('')
    setEditingItem('new')
    setActionError(null)
  }

  const openEditItem = (item: DictionaryItem) => {
    setItemValue(item.value)
    setEditingItem(item.id)
    setActionError(null)
  }

  const saveItemForm = (event: FormEvent) => {
    event.preventDefault()
    setActionError(null)
    saveItem.mutate(itemValue.trim())
  }

  const toggleItem = (item: DictionaryItem) => {
    setActionError(null)
    changeItemStatus.mutate(item)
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
              <Button type="button" onClick={openNewDictionary}>
                New dictionary
              </Button>
            )}
          </div>

          {editingDictionary !== null && (
            <form onSubmit={saveDictionaryForm} className="flex flex-wrap gap-2">
              <input
                value={dictionaryName}
                onChange={(e) => setDictionaryName(e.target.value)}
                placeholder="Dictionary name"
                className="min-w-0 flex-1"
                required
              />
              <Button type="submit" disabled={saving}>
                {saving ? 'Saving…' : 'Save'}
              </Button>
              <Button variant="ghost" type="button" onClick={() => setEditingDictionary(null)}>
                Cancel
              </Button>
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
                  <Button variant="link" type="button" onClick={() => openEditDictionary(d)}>
                    Edit
                  </Button>
                  <Button variant="link" type="button" onClick={() => toggleDictionary(d)}>
                    {d.isActive ? 'Deactivate' : 'Activate'}
                  </Button>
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
                  <Button type="button" onClick={openNewItem}>
                    New item
                  </Button>
                )}
              </div>

              {editingItem !== null && (
                <form onSubmit={saveItemForm} className="flex flex-wrap gap-2">
                  <input
                    value={itemValue}
                    onChange={(e) => setItemValue(e.target.value)}
                    placeholder="Value"
                    className="min-w-0 flex-1"
                    required
                  />
                  <Button type="submit" disabled={saving}>
                    {saving ? 'Saving…' : 'Save'}
                  </Button>
                  <Button variant="ghost" type="button" onClick={() => setEditingItem(null)}>
                    Cancel
                  </Button>
                </form>
              )}

              <ul>
                {items.map((item) => (
                  <li key={item.id} className="flex items-center gap-3 border-b border-line py-2 last:border-0">
                    <span className="min-w-0 flex-1 truncate">{item.value}</span>
                    {statusChip(item.isActive)}
                    <span className="space-x-3 text-xs">
                      <Button variant="link" type="button" onClick={() => openEditItem(item)}>
                        Edit
                      </Button>
                      <Button variant="link" type="button" onClick={() => toggleItem(item)}>
                        {item.isActive ? 'Deactivate' : 'Activate'}
                      </Button>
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
