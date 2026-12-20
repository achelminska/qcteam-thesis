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

// Body dla POST i PUT /categories (odpowiednik CategoryRequest z backendu).
export type CategoryRequest = {
  name: string
  parentId: string | null
  sortOrder: number
}
