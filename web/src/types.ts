// Odpowiedzi API (odpowiedniki rekordów *Response z backendu).

export type LoginResponse = {
  token: string
}

export type Product = {
  id: string
  articleId: string
  name: string
  categoryId: string
  isBio: boolean
  barcodeCu: string | null
  barcodeTu: string | null
  cusPerTu: number | null
  piecesPerCu: number | null
  weightPerCu: number | null
  consumerAppUrl: string | null
  isActive: boolean
  createdAt: string
  updatedAt: string
  deletedAt: string | null
}

export type Category = {
  id: string
  name: string
  parentId: string | null
  sortOrder: number
  isActive: boolean
  createdAt: string
  updatedAt: string
  deletedAt: string | null
}

// Body dla POST i PUT /products (odpowiednik ProductRequest z backendu).
export type ProductRequest = {
  articleId: string
  name: string
  categoryId: string
  isBio: boolean
  barcodeCu: string | null
  barcodeTu: string | null
  cusPerTu: number | null
  piecesPerCu: number | null
  weightPerCu: number | null
  consumerAppUrl: string | null
}

export type ProductPhoto = {
  id: string
  productId: string
  sortOrder: number
  fileUrl: string
  thumbnailUrl: string
  createdAt: string
}

export type Supplier = {
  id: string
  name: string
  contactPerson: string | null
  email: string | null
  phone: string | null
  address: string | null
  isActive: boolean
  createdAt: string
  updatedAt: string
  deletedAt: string | null
}

export type ProductSupplier = {
  id: string
  productId: string
  supplierId: string
  supplierName: string
  supplierIsActive: boolean
  createdAt: string
}

export type SpecificationBasis = 'Piece' | 'Cu' | 'Tu'

export type Specification = {
  id: string
  productId: string | null
  categoryId: string | null
  name: string
  unit: string
  basis: SpecificationBasis
  min: number | null
  max: number | null
  isActive: boolean
  createdAt: string
  updatedAt: string
  deletedAt: string | null
}

// Body dla POST i PUT /specifications (odpowiednik SpecificationRequest z backendu).
export type SpecificationRequest = {
  productId: string | null
  categoryId: string | null
  name: string
  unit: string
  basis: SpecificationBasis
  min: number | null
  max: number | null
}

export type TemporarySpecification = {
  id: string
  specificationId: string | null
  specName: string | null
  productId: string | null
  categoryId: string | null
  min: number | null
  max: number | null
  unit: string
  note: string | null
  expiresAt: string
  endedAt: string | null
  endedHow: 'Expired' | 'Replaced' | 'Cleared' | null
  isCurrent: boolean
  createdAt: string
  updatedAt: string
}

// Body dla POST i PUT /suppliers (odpowiednik SupplierRequest z backendu).
export type SupplierRequest = {
  name: string
  contactPerson: string | null
  email: string | null
  phone: string | null
  address: string | null
}

// Body dla POST i PUT /categories (odpowiednik CategoryRequest z backendu).
export type CategoryRequest = {
  name: string
  parentId: string | null
  sortOrder: number
}
