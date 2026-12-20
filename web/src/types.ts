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
