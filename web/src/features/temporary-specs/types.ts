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
