// Słownik i jego pozycje (np. lista krajów); odpowiedniki DictionaryResponse i DictionaryItemResponse.
export type Dictionary = {
  id: string
  name: string
  isActive: boolean
}

export type DictionaryItem = {
  id: string
  dictionaryId: string
  value: string
  sortOrder: number
  isActive: boolean
}
