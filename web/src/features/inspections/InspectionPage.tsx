import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import Button from '../../components/Button'
import { api } from '../../lib/api'
import { formatDate } from '../../lib/dates'
import { formatLimits, inRange } from '../../lib/limits'
import { useAuth } from '../auth/auth'
import { useDefectTypes } from '../defect-types/queries'
import { pathOf } from '../forms/defects'
import { moduleItems } from '../forms/moduleItems'
import InspectionPhotos from './InspectionPhotos'
import { inspectionsKey, useInspection } from './queries'
import { isOverTolerance, remarkText } from './remarks'
import StatusBadge from './StatusBadge'
import type { Inspection, InspectionField, Remark } from './types'

const average = (values: number[]) => values.reduce((a, b) => a + b, 0) / values.length

export default function InspectionPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const { isHead } = useAuth()
  const [confirmDelete, setConfirmDelete] = useState(false)

  const inspectionQuery = useInspection(id)
  const defectTypesQuery = useDefectTypes(true)
  const inspection = inspectionQuery.data
  const defectTypes = defectTypesQuery.data ?? []
  const error = inspectionQuery.error?.message ?? defectTypesQuery.error?.message ?? null

  const deleteInspection = useMutation({
    mutationFn: () => api(`/inspections/${id}`, { method: 'DELETE' }),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: inspectionsKey })
      navigate('/inspections')
    },
  })

  const backLink = (
    <Link to="/inspections" className="text-sm text-muted">
      ← Inspections
    </Link>
  )

  if (!inspection) {
    return (
      <div className="space-y-4">
        {backLink}
        {error ? <p className="text-bad">{error}</p> : <p className="text-sm text-muted">Loading…</p>}
      </div>
    )
  }

  const defectById = new Map(defectTypes.map((d) => [d.id, d]))
  const defectLabel = (defectTypeId: string) => {
    const type = defectById.get(defectTypeId)
    return type ? pathOf(type, defectById) : 'Unknown defect type'
  }
  // Tolerancja z nadpisania warstwy formularza, a bez niego z samego typu usterki.
  const toleranceOf = (defectTypeId: string) =>
    inspection.form.tolerances.find((t) => t.defectTypeId === defectTypeId)?.tolerance ??
    defectById.get(defectTypeId)?.tolerance ??
    0

  const fields = inspection.form.modules.flatMap((m) => m.fields)
  const fieldLabels = new Map(fields.map((f) => [f.id, f.label]))
  const answerOf = (fieldId: string) => inspection.answers.find((a) => a.fieldId === fieldId)
  const remarksOf = (sourceId: string) => inspection.remarks.filter((r) => r.fieldId === sourceId)
  const photosOf = (fieldId: string) => inspection.photos.filter((p) => p.fieldId === fieldId)

  // Uwagi, które nie pasują do żadnego elementu formularza z migawki (np. bez pola), żeby żadna nie zginęła.
  const shownIds = new Set([...fields.map((f) => f.id), ...inspection.form.modules.flatMap((m) => m.defects.map((g) => g.id))])
  const otherRemarks = inspection.remarks.filter((r) => r.fieldId === null || !shownIds.has(r.fieldId))

  // Zwykłe funkcje zwracające JSX (nie komponenty), żeby zdjęcia w środku nie traciły stanu podglądu przy odświeżeniu.
  const remarkLine = (remark: Remark) => (
    <li key={remark.id} className="flex flex-wrap items-center gap-2 text-sm">
      <span className="font-medium">{defectLabel(remark.defectTypeId)}</span>
      <span className={isOverTolerance(remark, toleranceOf(remark.defectTypeId)) ? 'text-bad' : 'text-muted'}>
        {remarkText(remark)} (tolerance {toleranceOf(remark.defectTypeId)}%)
      </span>
      {remark.isAuto && <span className="rounded-full bg-bg px-2 py-0.5 text-[11px] text-muted">Auto</span>}
    </li>
  )

  const remarkList = (remarks: Remark[]) => (remarks.length === 0 ? null : <ul className="space-y-1">{remarks.map(remarkLine)}</ul>)

  const answerValue = (field: InspectionField) => {
    const answer = answerOf(field.id)

    switch (field.type) {
      case 'Number': {
        const values = (answer?.measurements ?? []).map((m) => m.value)
        if (values.length === 0) return <span className="text-muted">–</span>
        const avg = Math.round(average(values) * 100) / 100
        const hasLimits = field.min !== null || field.max !== null
        const ok = hasLimits ? inRange(avg, field.min, field.max) : null
        return (
          <div className="space-y-1">
            <p>{values.join(', ')}</p>
            <p className="flex flex-wrap items-center gap-2 text-xs">
              <span
                className={`rounded-full px-2 py-0.5 font-semibold ${ok === null ? 'bg-bg' : ok ? 'bg-ok-soft text-ok' : 'bg-bad-soft text-bad'}`}
              >
                Avg {avg}
                {ok === null ? '' : ok ? ' · in range' : ' · out of range'}
              </span>
              {hasLimits && <span className="text-muted">norm {formatLimits(field.min, field.max, field.specUnit ?? '').trim()}</span>}
              {field.specName && <span className="text-muted">{field.specName}</span>}
            </p>
          </div>
        )
      }
      case 'SampleSize':
        return (
          <p>
            {inspection.sampleTu ?? '–'} TU · {inspection.sampleCusPerTu ?? '–'} CU/TU · {inspection.samplePiecesPerCu ?? '–'} pcs/CU ·{' '}
            {inspection.sampleWeightPerCu ?? '–'} weight/CU
          </p>
        )
      case 'Pallet':
        return <PalletList inspection={inspection} />
      case 'Photos':
        return <InspectionPhotos photos={photosOf(field.id)} />
      default:
        return answer?.valueText ? <p>{answer.valueText}</p> : <span className="text-muted">–</span>
    }
  }

  return (
    <div className="space-y-4">
      {backLink}

      <div className="flex flex-wrap items-center gap-3">
        <h1 className="flex-1">
          <Link to={`/products/${inspection.productId}`} className="underline-offset-2 hover:underline">
            {inspection.productName}
          </Link>
        </h1>
        <StatusBadge status={inspection.status} result={inspection.result} />
        {isHead &&
          (confirmDelete ? (
            <span className="flex items-center gap-3 text-xs">
              <Button variant="danger" type="button" onClick={() => deleteInspection.mutate()}>
                Delete inspection
              </Button>
              <Button variant="link" type="button" onClick={() => setConfirmDelete(false)}>
                Cancel
              </Button>
            </span>
          ) : (
            <button type="button" onClick={() => setConfirmDelete(true)} className="rounded-md border border-line px-2.5 py-1 text-xs">
              Delete
            </button>
          ))}
      </div>

      {(error || deleteInspection.error) && <p className="text-bad">{error ?? deleteInspection.error?.message}</p>}

      <div className="space-y-2 rounded-2xl border border-line bg-surface p-5 shadow-lift">
        <dl className="grid grid-cols-1 gap-x-6 gap-y-2 text-sm sm:grid-cols-2">
          <Detail label="Inspection type" value={inspection.inspectionTypeName} />
          <Detail label="Controller" value={inspection.controllerName} />
          <Detail label="Started" value={formatDate(inspection.startedAt)} />
          <Detail label="Completed" value={inspection.completedAt ? formatDate(inspection.completedAt) : '–'} />
          <Detail label="Purchase order" value={inspection.purchaseOrder ?? '–'} />
          <Detail label="Finish reason" value={inspection.finishReason ?? '–'} />
        </dl>
        {inspection.comment && <p className="border-t border-line pt-2 text-sm">{inspection.comment}</p>}
        {inspection.missingRequired.length > 0 && (
          <p className="text-sm text-warn">
            Missing required: {inspection.missingRequired.map((f) => fieldLabels.get(f) ?? f).join(', ')}
          </p>
        )}
      </div>

      {[...inspection.form.modules]
        .sort((a, b) => a.sortOrder - b.sortOrder)
        .map((module) => (
          <section key={module.id} className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
            <h2>{module.name}</h2>
            {moduleItems(module).map((item) =>
              item.kind === 'field' ? (
                item.field.type === 'ProductInfo' || item.field.type === 'Escalate' ? null : (
                  <div key={item.id} className="space-y-1.5">
                    <p className="text-xs font-semibold text-muted">
                      {item.field.label}
                      {item.field.required ? ' *' : ''}
                    </p>
                    {answerValue(item.field as InspectionField)}
                    {remarkList(remarksOf(item.field.id))}
                    {item.field.allowPhotos && item.field.type !== 'Photos' && <InspectionPhotos photos={photosOf(item.field.id)} />}
                  </div>
                )
              ) : (
                <div key={item.id} className="space-y-1.5">
                  <p className="text-xs font-semibold text-muted">{defectLabel(item.group.defectTypeId)}</p>
                  {remarksOf(item.group.id).length === 0 ? (
                    <p className="text-sm text-muted">No problems reported.</p>
                  ) : (
                    remarkList(remarksOf(item.group.id))
                  )}
                </div>
              ),
            )}
          </section>
        ))}

      {otherRemarks.length > 0 && (
        <section className="space-y-3 rounded-2xl border border-line bg-surface p-5 shadow-lift">
          <h2>Other problems</h2>
          {remarkList(otherRemarks)}
        </section>
      )}
    </div>
  )
}

function Detail({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <dt className="text-xs text-muted">{label}</dt>
      <dd>{value}</dd>
    </div>
  )
}

function PalletList({ inspection }: { inspection: Inspection }) {
  if (inspection.pallets.length === 0) return <span className="text-muted">–</span>

  return (
    <div className="space-y-1.5">
      <ul className="flex flex-wrap gap-2">
        {inspection.pallets.map((number) => (
          <li
            key={number}
            className={`rounded-full border px-3 py-1 text-sm font-medium ${
              inspection.palletDuplicates.some((d) => d.palletNumber === number) ? 'border-warn bg-warn-soft' : 'border-line bg-surface'
            }`}
          >
            {number}
          </li>
        ))}
      </ul>
      {inspection.palletDuplicates.map((d) => (
        <p key={`${d.palletNumber}-${d.inspectionId}`} className="text-xs text-warn">
          {d.palletNumber} was also in{' '}
          <Link to={`/inspections/${d.inspectionId}`} className="underline">
            another inspection
          </Link>
          : {d.productName} · {d.inspectionTypeName} · {formatDate(d.startedAt)} ({d.status}).
        </p>
      ))}
    </div>
  )
}
