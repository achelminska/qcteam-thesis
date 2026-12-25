import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { api, uploadFile } from './api'
import type {
  DefectType,
  DictionaryItem,
  Inspection,
  InspectionPhoto,
  InspectionResult,
  InspectionSummary,
  InspectionType,
  PalletDuplicate,
  Product,
  SaveInspectionRequest,
} from './types'

// Początek klucza wszystkich zapytań o produkty: po zapisie unieważnia się po nim całą grupę.
export const productsKey = ['products'] as const

export function useProducts({ search, includeInactive }: { search: string; includeInactive: boolean }) {
  return useQuery({
    queryKey: [...productsKey, { search, includeInactive }],
    queryFn: ({ signal }) => {
      // includeInactive zawsze, search tylko gdy nie jest pusty.
      const params = new URLSearchParams({ includeInactive: String(includeInactive) })
      if (search.trim()) params.set('search', search.trim())
      return api<Product[]>(`/products?${params}`, { signal })
    },
    // Przy zmianie filtra stara lista zostaje na ekranie, dopóki nie przyjdzie nowa.
    placeholderData: keepPreviousData,
  })
}

export const inspectionsKey = ['inspections'] as const

export function useInspectionTypes() {
  return useQuery({
    queryKey: ['inspection-types'],
    queryFn: ({ signal }) => api<InspectionType[]>('/inspection-types?includeInactive=false', { signal }),
  })
}

export function useInspections() {
  return useQuery({
    queryKey: [...inspectionsKey, 'mine'],
    queryFn: ({ signal }) => api<InspectionSummary[]>('/inspections?mine=true', { signal }),
  })
}

export function useInspection(id: string) {
  return useQuery({
    queryKey: [...inspectionsKey, id],
    queryFn: ({ signal }) => api<Inspection>(`/inspections/${id}`, { signal }),
  })
}

export function useDefectTypes() {
  return useQuery({
    queryKey: ['defect-types'],
    queryFn: ({ signal }) => api<DefectType[]>('/defect-types?includeInactive=false', { signal }),
  })
}

// Pozycje słownika do pola List; bez id (inne rodzaje pól) zapytanie nie leci.
export function useDictionaryItems(dictionaryId: string | null) {
  return useQuery({
    queryKey: ['dictionaries', dictionaryId, 'items'],
    queryFn: ({ signal }) => api<DictionaryItem[]>(`/dictionaries/${dictionaryId}/items?includeInactive=false`, { signal }),
    enabled: dictionaryId !== null,
  })
}

export function useCreateInspection() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (body: { inspectionTypeId: string; productId: string }) =>
      api<Inspection>('/inspections', { method: 'POST', body: JSON.stringify(body) }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: inspectionsKey }),
  })
}

export function useSaveInspection(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (body: SaveInspectionRequest) =>
      api<Inspection>(`/inspections/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
    onSuccess: (inspection) => {
      queryClient.setQueryData([...inspectionsKey, id], inspection)
      return queryClient.invalidateQueries({ queryKey: [...inspectionsKey, 'mine'] })
    },
  })
}

export function useCompleteInspection(id: string) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (body: { result: InspectionResult | null; finishReason: string | null }) =>
      api<Inspection>(`/inspections/${id}/complete`, { method: 'POST', body: JSON.stringify(body) }),
    onSuccess: (inspection) => {
      queryClient.setQueryData([...inspectionsKey, id], inspection)
      return queryClient.invalidateQueries({ queryKey: [...inspectionsKey, 'mine'] })
    },
  })
}

export function useDeleteInspection() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => api<void>(`/inspections/${id}`, { method: 'DELETE' }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: inspectionsKey }),
  })
}

// Ostrzeżenie o duplikacie palety na żywo, zanim szkic zostanie zapisany; pomija samą inspekcję.
export function usePalletDuplicates(inspectionId: string, pallets: string[]) {
  return useQuery({
    queryKey: ['pallet-duplicates', inspectionId, pallets],
    queryFn: ({ signal }) => {
      const params = new URLSearchParams({ exceptInspectionId: inspectionId })
      for (const number of pallets) params.append('numbers', number)
      return api<PalletDuplicate[]>(`/inspections/pallet-duplicates?${params}`, { signal })
    },
    enabled: pallets.length > 0,
    placeholderData: keepPreviousData,
  })
}

// Zdjęcia idą do API od razu (osobno od zapisu szkicu), więc po wysłaniu dopisujemy je do inspekcji w cache.
function useSetPhotos(inspectionId: string) {
  const queryClient = useQueryClient()
  return (change: (photos: InspectionPhoto[]) => InspectionPhoto[]) =>
    queryClient.setQueryData<Inspection>([...inspectionsKey, inspectionId], (old) =>
      old ? { ...old, photos: change(old.photos) } : old,
    )
}

export function useUploadInspectionPhoto(inspectionId: string) {
  const setPhotos = useSetPhotos(inspectionId)
  return useMutation({
    mutationFn: ({ fieldId, uri, mimeType }: { fieldId: string; uri: string; mimeType: string }) =>
      uploadFile<InspectionPhoto>(`/inspections/${inspectionId}/photos`, uri, {
        fieldName: 'File',
        mimeType,
        parameters: { FieldId: fieldId },
      }),
    onSuccess: (photo) => setPhotos((photos) => [...photos, photo]),
  })
}

export function useDeleteInspectionPhoto(inspectionId: string) {
  const setPhotos = useSetPhotos(inspectionId)
  return useMutation({
    mutationFn: (photoId: string) => api<void>(`/inspections/${inspectionId}/photos/${photoId}`, { method: 'DELETE' }),
    onSuccess: (_, photoId) => setPhotos((photos) => photos.filter((p) => p.id !== photoId)),
  })
}
