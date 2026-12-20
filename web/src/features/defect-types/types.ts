// Typ problemu (usterki); może być ogólny albo przypisany do kategorii lub produktu.
export type DefectType = {
  id: string
  parentId: string | null
  name: string
  tolerance: number
  categoryId: string | null
  productId: string | null
  isActive: boolean
}

// Body dla POST i PUT /defect-types (odpowiednik DefectTypeRequest z backendu).
export type DefectTypeRequest = {
  parentId: string | null
  name: string
  tolerance: number
  categoryId: string | null
  productId: string | null
}
