export type ReasonMode = 'None' | 'Optional' | 'Required'

export type InspectionType = {
  id: string
  name: string
  description: string | null
  color: string | null
  sortOrder: number
  autoAccept: boolean
  allowedByDefault: boolean
  hasSummaryStep: boolean
  reasonMode: ReasonMode
  reasons: string[]
  isActive: boolean
  createdAt: string
  updatedAt: string
  deletedAt: string | null
}

// Body dla POST i PUT /inspection-types (odpowiednik InspectionTypeRequest z backendu).
export type InspectionTypeRequest = {
  name: string
  description: string | null
  color: string | null
  sortOrder: number
  autoAccept: boolean
  allowedByDefault: boolean
  hasSummaryStep: boolean
  reasonMode: ReasonMode
  reasons: string[]
}
