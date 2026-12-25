// Pola zwykłe: wypełnia je kontroler. Bloki systemowe: aplikacja sama je wyświetla i zapisuje.
export const ordinaryFieldTypes = ['Text', 'Number', 'List', 'Date', 'Scale'] as const
export const systemFieldTypes = [
  'ProductInfo',
  'Escalate',
  'Supplier',
  'Variety',
  'DateCode',
  'SampleSize',
  'Pallet',
  'Photos',
] as const

export type FieldType = (typeof ordinaryFieldTypes)[number] | (typeof systemFieldTypes)[number]

export const isSystemType = (type: FieldType) => (systemFieldTypes as readonly string[]).includes(type)

// Nazwy bloków systemowych w liście wyboru.
export const systemTypeLabels: Record<(typeof systemFieldTypes)[number], string> = {
  ProductInfo: 'Product info (header)',
  Escalate: 'Ask the Head',
  Supplier: 'Supplier',
  Variety: 'Variety',
  DateCode: 'Date code',
  SampleSize: 'Sample size',
  Pallet: 'Pallets',
  Photos: 'Photos',
}

// Nazwa rodzaju pola w tabelach: blok systemowy ma ładniejszą nazwę niż identyfikator.
export const fieldTypeLabel = (type: FieldType) =>
  isSystemType(type) ? systemTypeLabels[type as keyof typeof systemTypeLabels] : type

// Blok systemowy może być w formularzu tylko raz; wyjątek to Photos (kilka nazwanych bloków zdjęć).
export const isSingletonType = (type: FieldType) => isSystemType(type) && type !== 'Photos'
export type MeasureBasis = 'Piece' | 'Cu'

// Warstwa formularza: dla wszystkich produktów, dla kategorii albo dla jednego produktu.
export type FormLayerScope = 'Global' | 'Category' | 'Product'

// Szablon na liście (odpowiednik FormTemplateSummary z backendu).
export type FormTemplateSummary = {
  id: string
  inspectionTypeId: string
  scope: FormLayerScope
  categoryId: string | null
  productId: string | null
  copiedFromTemplateId: string | null
  copiedAt: string | null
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
  defectBelowId: string | null
  defectAboveId: string | null
  defectMismatchId: string | null
  specificationId: string | null
  specName: string | null
  dictionaryId: string | null
  allowPhotos: boolean
  key: string | null
}

// Grupa usterek w module: węzeł drzewa usterek, który kontroler widzi razem z potomkami.
export type FormModuleDefect = {
  id: string
  moduleId: string
  defectTypeId: string
  sortOrder: number
}

export type FormModule = {
  id: string
  name: string
  sortOrder: number
  fields: FormField[]
  defects: FormModuleDefect[]
  // Id modułu z warstwy wyżej, do którego ten moduł dokłada pola (tylko w szablonie warstwy kategorii i produktu).
  extendsModuleId?: string | null
}

// Zmiany warstwy względem warstw wyżej (odpowiednik FormTemplateOverrides z backendu). Pusta wartość = bez zmiany.
export type FieldOverride = {
  required?: boolean | null
  allowPhotos?: boolean | null
  sortOrder?: number | null
  specificationId?: string | null
  specName?: string | null
  defectBelowId?: string | null
  defectAboveId?: string | null
  defectMismatchId?: string | null
}

export type ToleranceOverride = { defectTypeId: string; tolerance: number }

export type FormTemplateOverrides = {
  hidden: string[]
  fields: Record<string, FieldOverride>
  tolerances: ToleranceOverride[]
}

// Cały szablon: moduły razem z polami (odpowiednik FormTemplateResponse).
export type FormTemplate = FormTemplateSummary & { overrides: FormTemplateOverrides; modules: FormModule[] }

// Formularz złożony z warstw, taki jak widzi go kontroler (odpowiednik EffectiveFormResponse).
export type EffectiveForm = {
  inspectionTypeId: string
  templateIds: string[]
  modules: FormModule[]
  tolerances: ToleranceOverride[]
}

// Body dla POST /form-templates (odpowiednik FormTemplateRequest).
export type FormTemplateRequest = {
  inspectionTypeId: string
  scope: FormLayerScope
  categoryId: string | null
  productId: string | null
}

// Body dla POST i PUT /form-modules (odpowiednik FormModuleRequest).
export type FormModuleRequest = { name: string; sortOrder: number; extendsModuleId?: string | null }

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
  defectBelowId: string | null
  defectAboveId: string | null
  defectMismatchId: string | null
  specificationId: string | null
  specName: string | null
  dictionaryId: string | null
  allowPhotos: boolean
  key: string | null
}

// Body dla POST i PUT /form-module-defects (odpowiednik FormModuleDefectRequest).
export type FormModuleDefectRequest = { defectTypeId: string; sortOrder: number }

// W formularzu grupa usterek wygląda jak pole, ale w API to osobny zasób (FormModuleDefects), więc to tylko wartość listy typów.
export const defectGroupType = 'DefectGroup'
export type FormItemType = FieldType | typeof defectGroupType
