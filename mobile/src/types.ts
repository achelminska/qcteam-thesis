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

export type ReasonMode = 'None' | 'Optional' | 'Required'

export type InspectionType = {
  id: string
  name: string
  color: string | null
  autoAccept: boolean
  hasSummaryStep: boolean
  reasonMode: ReasonMode
  reasons: string[]
  isActive: boolean
}

export type DefectType = {
  id: string
  parentId: string | null
  name: string
  tolerance: number
  categoryId: string | null
  productId: string | null
  isActive: boolean
}

export type DictionaryItem = {
  id: string
  dictionaryId: string
  value: string
  sortOrder: number
  isActive: boolean
}

export type FieldType =
  | 'Text'
  | 'Number'
  | 'List'
  | 'Date'
  | 'Scale'
  | 'ProductInfo'
  | 'Escalate'
  | 'Supplier'
  | 'Variety'
  | 'DateCode'
  | 'SampleSize'
  | 'Pallet'
  | 'Photos'

export type FormField = {
  id: string
  type: FieldType
  label: string
  helperText: string | null
  required: boolean
  sortOrder: number
  measurementCount: number
  measureBasis: 'Piece' | 'Cu' | null
  specName: string | null
  specUnit: string | null
  min: number | null
  max: number | null
  defectBelowId: string | null
  defectAboveId: string | null
  defectMismatchId: string | null
  dictionaryId: string | null
  allowPhotos: boolean
}

export type FormModuleDefect = { id: string; defectTypeId: string; sortOrder: number }

export type FormModule = { id: string; name: string; sortOrder: number; fields: FormField[]; defects: FormModuleDefect[] }

// Formularz zapisany w inspekcji (migawka z dnia jej rozpoczęcia).
export type ToleranceOverride = { defectTypeId: string; tolerance: number }

export type InspectionForm = { inspectionTypeId: string; modules: FormModule[]; tolerances: ToleranceOverride[] }

export type InspectionStatus = 'Draft' | 'Completed' | 'Cancelled'
export type InspectionResult = 'Accepted' | 'Rejected'
export type RemarkMode = 'PieceCount' | 'DirectWeight' | 'WholeUnitCount' | 'Presence'

export type InspectionSummary = {
  id: string
  inspectionTypeId: string
  inspectionTypeName: string
  productId: string
  productName: string
  status: InspectionStatus
  result: InspectionResult | null
  startedAt: string
  completedAt: string | null
  purchaseOrder: string | null
}

export type Remark = {
  id: string
  defectTypeId: string
  fieldId: string | null
  mode: RemarkMode
  rawValue: number
  isAuto: boolean
  percent: number
}

export type Answer = {
  fieldId: string
  valueText: string | null
  measurements: { seriesIndex: number; value: number }[]
}

export type InspectionPhoto = {
  id: string
  inspectionId: string
  fieldId: string
  fileUrl: string
  thumbnailUrl: string
  takenAt: string
}

// Ta sama paleta była już w innej inspekcji (ostrzeżenie, nie błąd).
export type PalletDuplicate = {
  palletNumber: string
  inspectionId: string
  productName: string
  inspectionTypeName: string
  status: InspectionStatus
  startedAt: string
}

export type Inspection = InspectionSummary & {
  comment: string | null
  sampleTu: number | null
  sampleCusPerTu: number | null
  samplePiecesPerCu: number | null
  sampleWeightPerCu: number | null
  finishReason: string | null
  missingRequired: string[]
  form: InspectionForm
  answers: Answer[]
  remarks: Remark[]
  pallets: string[]
  photos: InspectionPhoto[]
}

// Body dla PUT /inspections/{id} (odpowiednik SaveInspectionRequest).
export type SaveInspectionRequest = {
  purchaseOrder: string | null
  comment: string | null
  sampleTu: number | null
  sampleCusPerTu: number | null
  samplePiecesPerCu: number | null
  sampleWeightPerCu: number | null
  answers: { fieldId: string; valueText: string | null; measurements: { seriesIndex: number; value: number }[] }[]
  remarks: { defectTypeId: string; fieldId: string | null; mode: RemarkMode; rawValue: number }[]
  pallets: string[]
}
