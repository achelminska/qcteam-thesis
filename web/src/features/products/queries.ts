import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { api } from '../../lib/api'
import { listParams } from '../../lib/listParams'
import type { Product, ProductPhoto, ProductSupplier, Specification } from './types'

// Klucze wszystkiego, co należy do produktów, zaczynają się tak samo: unieważnienie po productsKey odświeża
// listę, szczegóły produktu, jego zdjęcia i dostawców.
export const productsKey = ['products'] as const
export const productKey = (id: string | undefined) => [...productsKey, id] as const
export const productPhotosKey = (productId: string) => [...productsKey, productId, 'photos'] as const
export const productSuppliersKey = (productId: string) => [...productsKey, productId, 'suppliers'] as const
export const specificationsKey = ['specifications'] as const

export function useProducts({ search = '', includeInactive }: { search?: string; includeInactive: boolean }) {
  return useQuery({
    queryKey: [...productsKey, { search, includeInactive }],
    queryFn: ({ signal }) => api<Product[]>(`/products?${listParams(includeInactive, search)}`, { signal }),
    placeholderData: keepPreviousData,
  })
}

// Jeden produkt; bez id (formularz nowego produktu) zapytanie nie leci.
export function useProduct(id: string | undefined) {
  return useQuery({
    queryKey: productKey(id),
    queryFn: ({ signal }) => api<Product>(`/products/${id}`, { signal }),
    enabled: id !== undefined,
  })
}

export function useProductPhotos(productId: string) {
  return useQuery({
    queryKey: productPhotosKey(productId),
    queryFn: ({ signal }) => api<ProductPhoto[]>(`/products/${productId}/photos`, { signal }),
  })
}

export function useProductSuppliers(productId: string) {
  return useQuery({
    queryKey: productSuppliersKey(productId),
    queryFn: ({ signal }) => api<ProductSupplier[]>(`/products/${productId}/suppliers`, { signal }),
  })
}

// Do kogo należy norma: do jednego produktu albo do całej kategorii.
export type SpecificationOwner = { productId: string } | { categoryId: string }

// Normy (razem z nieaktywnymi): wszystkie albo tylko jednego właściciela; enabled = false wyłącza zapytanie.
export function useSpecifications(owner?: SpecificationOwner, enabled = true) {
  return useQuery({
    queryKey: [...specificationsKey, { owner }],
    queryFn: ({ signal }) => {
      const params = new URLSearchParams({ includeInactive: 'true' })
      if (owner && 'productId' in owner) params.set('productId', owner.productId)
      if (owner && 'categoryId' in owner) params.set('categoryId', owner.categoryId)
      return api<Specification[]>(`/specifications?${params}`, { signal })
    },
    enabled,
  })
}
