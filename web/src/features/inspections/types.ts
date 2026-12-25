import type { EffectiveForm, FormField, FormModule } from '../forms/types'

export type InspectionStatus = 'Draft' | 'Completed' | 'Cancelled'
export type InspectionResult = 'Accepted' | 'Rejected'
export type RemarkMode = 'PieceCount' | 'DirectWeight' | 'WholeUnitCount' | 'Presence'

// Odpowiednik InspectionSummary z backendu (wiersz listy).
export type InspectionSummary = {
  id: string
  inspectionTypeId: string
  inspectionTypeName: string
  productId: string
  productName: string
  controllerId: string
  controllerName: string
  status: InspectionStatus
  result: InspectionResult | null
  startedAt: string
  completedAt: string | null
  purchaseOrder: string | null
}

// Pole z migawki formularza: w formularzu dla produktu norma (min, max) i jej jednostka są już wyliczone.
export type InspectionField = FormField & { specUnit: string | null }
export type InspectionModule = Omit<FormModule, 'fields'> & { fields: InspectionField[] }
export type InspectionForm = Omit<EffectiveForm, 'modules'> & { modules: InspectionModule[] }

export type Answer = {
  fieldId: string
  valueText: string | null
  measurements: { seriesIndex: number; value: number }[]
}

export type Remark = {
  id: string
  defectTypeId: string
  fieldId: string | null
  mode: RemarkMode
  rawValue: number
  isAuto: boolean
  // udział usterki w próbce, wyliczony przez API
  percent: number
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

// Odpowiednik InspectionResponse z backendu (szczegóły inspekcji).
export type Inspection = InspectionSummary & {
  comment: string | null
  isReference: boolean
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
  palletDuplicates: PalletDuplicate[]
  photos: InspectionPhoto[]
}
