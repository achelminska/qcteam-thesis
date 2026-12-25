import type { InspectionForm, Inspection, RemarkMode, SaveInspectionRequest } from '../types'

// Stan edytowanego szkicu trzymamy jako tekst, bo tak działają pola tekstowe; na liczby zamieniamy przy zapisie.
export type DraftAnswer = { text: string; measurements: string[] }
export type DraftRemark = { key: string; defectTypeId: string; fieldId: string | null; mode: RemarkMode; raw: string }

export type Draft = {
  purchaseOrder: string
  comment: string
  sample: { tu: string; cusPerTu: string; piecesPerCu: string; weightPerCu: string }
  answers: Record<string, DraftAnswer>
  remarks: DraftRemark[]
  pallets: string[]
}

const str = (value: number | null) => (value === null ? '' : String(value))

export function draftFrom(inspection: Inspection): Draft {
  const answers: Record<string, DraftAnswer> = {}

  for (const a of inspection.answers) {
    const measurements: string[] = []
    for (const m of a.measurements) measurements[m.seriesIndex] = String(m.value)
    answers[a.fieldId] = { text: a.valueText ?? '', measurements: Array.from(measurements, (m) => m ?? '') }
  }

  return {
    purchaseOrder: inspection.purchaseOrder ?? '',
    comment: inspection.comment ?? '',
    sample: {
      tu: str(inspection.sampleTu),
      cusPerTu: str(inspection.sampleCusPerTu),
      piecesPerCu: str(inspection.samplePiecesPerCu),
      weightPerCu: str(inspection.sampleWeightPerCu),
    },
    answers,
    pallets: inspection.pallets,
    // usterki automatyczne (z norm pomiarów) wylicza API przy zapisie, więc nie są częścią edytowanego szkicu
    remarks: inspection.remarks
      .filter((r) => !r.isAuto)
      .map((r) => ({
      key: r.id,
      defectTypeId: r.defectTypeId,
      fieldId: r.fieldId,
      mode: r.mode,
      raw: String(r.rawValue),
    })),
  }
}

// Liczba z pola tekstowego; przecinek też jest dozwolony (klawiatura telefonu). Puste albo błędne to null.
export function toNumber(text: string): number | null {
  const value = Number(text.trim().replace(',', '.'))
  return text.trim() === '' || !Number.isFinite(value) ? null : value
}

export function toRequest(draft: Draft): SaveInspectionRequest {
  const answers = Object.entries(draft.answers)
    .map(([fieldId, a]) => ({
      fieldId,
      valueText: a.text.trim() || null,
      measurements: a.measurements.flatMap((m, seriesIndex) => {
        const value = toNumber(m)
        return value === null ? [] : [{ seriesIndex, value }]
      }),
    }))
    .filter((a) => a.valueText !== null || a.measurements.length > 0)

  const remarks = draft.remarks.flatMap((r) => {
    // Presence nie ma wielkości, więc wartość jest zawsze 0
    const rawValue = r.mode === 'Presence' ? 0 : toNumber(r.raw)
    return rawValue === null ? [] : [{ defectTypeId: r.defectTypeId, fieldId: r.fieldId, mode: r.mode, rawValue }]
  })

  return {
    purchaseOrder: draft.purchaseOrder.trim() || null,
    comment: draft.comment.trim() || null,
    sampleTu: toNumber(draft.sample.tu),
    sampleCusPerTu: toNumber(draft.sample.cusPerTu),
    samplePiecesPerCu: toNumber(draft.sample.piecesPerCu),
    sampleWeightPerCu: toNumber(draft.sample.weightPerCu),
    answers,
    remarks,
    pallets: draft.pallets,
  }
}

// Ten sam wzór co RemarkPercent w API: sumy próbki z TU, CU/TU, sztuk/CU i wagi/CU.
export function remarkPercent(mode: RemarkMode, raw: number, sample: Draft['sample']): number {
  const tu = toNumber(sample.tu)
  const cusPerTu = toNumber(sample.cusPerTu)
  const totalCus = tu === null || cusPerTu === null ? null : tu * cusPerTu
  const pieces = toNumber(sample.piecesPerCu)
  const weight = toNumber(sample.weightPerCu)

  const total =
    mode === 'WholeUnitCount'
      ? totalCus
      : mode === 'PieceCount'
        ? totalCus === null || pieces === null
          ? null
          : totalCus * pieces
        : mode === 'DirectWeight'
          ? totalCus === null || weight === null
            ? null
            : totalCus * weight
          : null

  return total === null || total <= 0 ? 0 : Math.round((raw / total) * 10000) / 100
}

export type AutoRemark = { defectTypeId: string; fieldId: string }

// Podgląd usterek z przekroczonych norm pomiarów (to samo co AutoRemarks w API, które liczy je przy zapisie):
// średnia serii poniżej Min daje usterkę "below", powyżej Max "above"; "mismatch" zastępuje brakującą z nich.
export function autoRemarks(form: InspectionForm, draft: Draft): AutoRemark[] {
  const result: AutoRemark[] = []
  const manual = new Set(draft.remarks.map((r) => r.defectTypeId))

  for (const field of form.modules.flatMap((m) => m.fields)) {
    if (field.type !== 'Number' || (field.min === null && field.max === null)) continue

    const values = (draft.answers[field.id]?.measurements ?? []).map(toNumber).filter((v): v is number => v !== null)
    if (values.length === 0) continue

    const average = values.reduce((a, b) => a + b, 0) / values.length
    const defectTypeId =
      field.min !== null && average < field.min
        ? (field.defectBelowId ?? field.defectMismatchId)
        : field.max !== null && average > field.max
          ? (field.defectAboveId ?? field.defectMismatchId)
          : null

    // ręcznie dodana ta sama usterka ma pierwszeństwo, tak jak w API
    if (defectTypeId && !manual.has(defectTypeId)) result.push({ defectTypeId, fieldId: field.id })
  }

  return result
}
