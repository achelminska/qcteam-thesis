import type { InspectionResult, InspectionStatus } from './types'

// Szkic i anulowana inspekcja są szare, zakończona ma kolor wyniku.
export default function StatusBadge({ status, result }: { status: InspectionStatus; result: InspectionResult | null }) {
  const [label, color] =
    status === 'Completed'
      ? result === 'Rejected'
        ? ['Rejected', 'bg-bad-soft text-bad']
        : ['Accepted', 'bg-ok-soft text-ok']
      : [status, 'bg-bg text-muted']

  return <span className={`rounded-full px-2 py-0.5 text-[11px] ${color}`}>{label}</span>
}
