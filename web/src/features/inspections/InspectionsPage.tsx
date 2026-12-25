import { useState } from 'react'
import { Link } from 'react-router-dom'
import SelectInput from '../../components/SelectInput'
import { formatDate } from '../../lib/dates'
import { useInspectionTypes } from '../inspection-types/queries'
import { useInspections } from './queries'
import StatusBadge from './StatusBadge'
import type { InspectionStatus } from './types'

const statuses: InspectionStatus[] = ['Draft', 'Completed', 'Cancelled']

export default function InspectionsPage() {
  const [status, setStatus] = useState<InspectionStatus | ''>('')
  const [inspectionTypeId, setInspectionTypeId] = useState('')
  const [search, setSearch] = useState('')

  const typesQuery = useInspectionTypes({ includeInactive: true })
  const inspectionsQuery = useInspections({ status, inspectionTypeId })
  const types = typesQuery.data ?? []
  const loading = inspectionsQuery.isFetching
  const error = inspectionsQuery.error?.message ?? typesQuery.error?.message ?? null

  // API zwraca najnowsze 200 inspekcji; tekst zawęża je już w przeglądarce.
  const needle = search.trim().toLowerCase()
  const items = (inspectionsQuery.data ?? []).filter(
    (i) =>
      needle === '' ||
      [i.productName, i.controllerName, i.purchaseOrder ?? ''].some((text) => text.toLowerCase().includes(needle)),
  )

  return (
    <div className="space-y-4">
      <h1>Inspections</h1>

      <div className="flex flex-wrap items-center gap-4">
        <input
          type="search"
          placeholder="Search by product, controller or purchase order"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-80 max-w-full"
        />
        <SelectInput value={status} onChange={(e) => setStatus(e.target.value as InspectionStatus | '')}>
          <option value="">All statuses</option>
          {statuses.map((s) => (
            <option key={s} value={s}>
              {s}
            </option>
          ))}
        </SelectInput>
        <SelectInput value={inspectionTypeId} onChange={(e) => setInspectionTypeId(e.target.value)}>
          <option value="">All inspection types</option>
          {types.map((t) => (
            <option key={t.id} value={t.id}>
              {t.name}
            </option>
          ))}
        </SelectInput>
      </div>

      {error && <p className="text-bad">{error}</p>}

      <div className="overflow-x-auto rounded-2xl border border-line bg-surface shadow-lift">
        <table className="w-full text-left text-sm">
          <thead className="border-b border-line text-muted">
            <tr>
              <th className="px-4 py-3">Started</th>
              <th className="px-4 py-3">Product</th>
              <th className="px-4 py-3">Inspection type</th>
              <th className="px-4 py-3">Controller</th>
              <th className="px-4 py-3">Purchase order</th>
              <th className="px-4 py-3">Status</th>
            </tr>
          </thead>
          <tbody>
            {items.map((i) => (
              <tr key={i.id} className="border-b border-line last:border-0">
                <td className="px-4 py-3 text-muted">{formatDate(i.startedAt)}</td>
                <td className="px-4 py-3 font-medium">
                  <Link to={`/inspections/${i.id}`} className="underline-offset-2 hover:underline">
                    {i.productName}
                  </Link>
                </td>
                <td className="px-4 py-3">{i.inspectionTypeName}</td>
                <td className="px-4 py-3">{i.controllerName}</td>
                <td className="px-4 py-3 text-muted">{i.purchaseOrder ?? '–'}</td>
                <td className="px-4 py-3">
                  <StatusBadge status={i.status} result={i.result} />
                </td>
              </tr>
            ))}
            {!loading && items.length === 0 && !error && (
              <tr>
                <td colSpan={6} className="px-4 py-6 text-center text-muted">
                  No inspections.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {loading && <p className="text-sm text-muted">Loading…</p>}
    </div>
  )
}
