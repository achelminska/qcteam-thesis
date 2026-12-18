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
