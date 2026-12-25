export type FieldType = 'Text' | 'Number' | 'List' | 'Date' | 'Scale'
export type MeasureBasis = 'Piece' | 'Cu'

// Szablon na liście (odpowiednik FormTemplateSummary z backendu).
export type FormTemplateSummary = {
  id: string
  inspectionTypeId: string
  scope: 'Global' | 'Category' | 'Product'
  isActive: boolean
}

export type FormField = {
  id: string
  moduleId: string
  type: FieldType
  label: string
  helperText: string | null
  required: boolean
  sortOrder: number
  measurementCount: number
  measureBasis: MeasureBasis | null
  min: number | null
  max: number | null
  specificationId: string | null
  specName: string | null
  dictionaryId: string | null
  allowPhotos: boolean
}

export type FormModule = {
  id: string
  name: string
  sortOrder: number
  fields: FormField[]
}

// Cały szablon: moduły razem z polami (odpowiednik FormTemplateResponse).
export type FormTemplate = FormTemplateSummary & { modules: FormModule[] }

// Body dla POST i PUT /form-modules (odpowiednik FormModuleRequest).
export type FormModuleRequest = { name: string; sortOrder: number }

// Body dla POST i PUT pól (odpowiednik FormFieldRequest).
export type FormFieldRequest = {
  type: FieldType
  label: string
  helperText: string | null
  required: boolean
  sortOrder: number
  measurementCount: number
  measureBasis: MeasureBasis | null
  min: number | null
  max: number | null
  specificationId: string | null
  specName: string | null
  dictionaryId: string | null
  allowPhotos: boolean
}
