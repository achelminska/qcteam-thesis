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

// Body dla POST i PUT /suppliers (odpowiednik SupplierRequest z backendu).
export type SupplierRequest = {
  name: string
  contactPerson: string | null
  email: string | null
  phone: string | null
  address: string | null
}
