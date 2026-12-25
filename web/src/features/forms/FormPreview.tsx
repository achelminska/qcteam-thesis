import type { ReactNode } from 'react'
import { Calendar, Camera, ChevronDown, ChevronRight, Plus } from 'lucide-react'
import { formatLimits } from '../../lib/limits'
import { useDefectTypes } from '../defect-types/queries'
import type { DefectType } from '../defect-types/types'
import { useDictionaries } from '../dictionaries/queries'
import { moduleItems } from './moduleItems'
import ModuleTabs from './ModuleTabs'
import { isSystemType, type FormField, type FormModule, type FormTemplate, type systemFieldTypes } from './types'

// Pole do wypełnienia, pokazane na sztywno: ma wyglądać jak kontrolka, ale nic nie robi.
function Control({ children, icon, className = '' }: { children?: ReactNode; icon?: ReactNode; className?: string }) {
  return (
    <div
      className={`flex min-h-9 items-center justify-between gap-2 rounded-[10px] border border-line bg-surface px-3 py-2 text-muted ${className}`}
    >
      <span className="truncate">{children}</span>
      {icon}
    </div>
  )
}

function Chip({ children }: { children: ReactNode }) {
  return <span className="rounded-full bg-accent-soft px-2 py-0.5 text-xs text-accent">{children}</span>
}

function PhotoButton() {
  return (
    <div className="flex items-center justify-center gap-2 rounded-[10px] border border-dashed border-line py-2 text-sm text-muted">
      <Camera size={16} /> Add photo
    </div>
  )
}

// Liczba w próbce: kartony × CU w kartonie × sztuki w CU. Domyślne wartości kontroler dostaje z produktu.
function SampleSizePreview() {
  const part = (label: string) => (
    <div className="min-w-0 flex-1 space-y-1">
      <p className="truncate text-xs text-muted">{label}</p>
      <Control>from product</Control>
    </div>
  )
  return (
    <div className="space-y-3">
      <div className="flex items-end gap-2">
        {part('Cartons (TU)')}
        <span className="pb-2 text-muted">×</span>
        {part('CUs per TU')}
        <span className="pb-2 text-muted">×</span>
        {part('Pieces per CU')}
      </div>
      <div className="grid grid-cols-2 gap-2">
        <div className="space-y-1">
          <p className="text-xs text-muted">Weight per CU</p>
          <Control>from product</Control>
        </div>
        <div className="space-y-1">
          <p className="text-xs text-muted">Pieces in the sample</p>
          <Control className="font-medium text-ink">TU × CU × pieces</Control>
        </div>
      </div>
    </div>
  )
}

// Makiety bloków systemowych: aplikacja sama je wyświetla, więc tu pokazujemy tylko, jak mniej więcej wyglądają.
const systemPreview: Record<(typeof systemFieldTypes)[number], ReactNode> = {
  ProductInfo: <p className="text-sm text-muted">Product name, article number and barcode, filled in by the app.</p>,
  Escalate: <Control icon={<ChevronRight size={16} />}>Ask the Head a question</Control>,
  Supplier: <Control icon={<ChevronDown size={16} />}>Supplier of this product</Control>,
  Variety: <Control>Variety</Control>,
  DateCode: <Control icon={<Calendar size={16} />}>dd.mm.yyyy</Control>,
  SampleSize: <SampleSizePreview />,
  Pallet: (
    <div className="flex items-center justify-center gap-2 rounded-[10px] border border-dashed border-line py-3 text-sm text-muted">
      <Plus size={16} /> Add pallet
    </div>
  ),
  Photos: <PhotoButton />,
}

function FieldWidget({ field, dictionaryName }: { field: FormField; dictionaryName: string | undefined }) {
  if (isSystemType(field.type)) return <>{systemPreview[field.type as keyof typeof systemPreview]}</>

  switch (field.type) {
    case 'Number': {
      const limits = formatLimits(field.min, field.max, '').trim()
      return (
        <div className="space-y-2">
          <div className="grid grid-cols-3 gap-2">
            {Array.from({ length: field.measurementCount }, (_, i) => (
              <Control key={i}>#{i + 1}</Control>
            ))}
          </div>
          <div className="flex flex-wrap gap-1.5">
            {field.measureBasis && <Chip>per {field.measureBasis}</Chip>}
            {limits !== '–' && <Chip>{limits}</Chip>}
            {field.specName && <Chip>norm: {field.specName}</Chip>}
          </div>
        </div>
      )
    }
    case 'List':
      return <Control icon={<ChevronDown size={16} />}>{dictionaryName ?? 'Choose a value'}</Control>
    case 'Scale':
      return (
        <div className="flex flex-wrap gap-2">
          {Array.from({ length: field.max ?? 0 }, (_, i) => (
            <span
              key={i}
              className="grid size-9 place-items-center rounded-full border border-line bg-surface text-muted"
            >
              {i + 1}
            </span>
          ))}
        </div>
      )
    case 'Date':
      return <Control icon={<Calendar size={16} />}>dd.mm.yyyy</Control>
    default:
      return <Control>Type here</Control>
  }
}

// Gałąź drzewa usterek: węzeł z potomkami rozwija się, liść jest zwykłą pozycją.
function DefectBranch({ type, childrenOf }: { type: DefectType; childrenOf: Map<string | null, DefectType[]> }) {
  const children = childrenOf.get(type.id) ?? []
  if (children.length === 0) {
    return <li className="py-1.5 pl-6">{type.name}</li>
  }
  return (
    <li>
      <details className="group">
        <summary className="flex cursor-pointer list-none items-center gap-1 py-1.5">
          <ChevronRight size={16} className="text-muted transition-transform group-open:rotate-90" />
          {type.name}
        </summary>
        <ul className="ml-3 border-l border-line pl-2">
          {children.map((c) => (
            <DefectBranch key={c.id} type={c} childrenOf={childrenOf} />
          ))}
        </ul>
      </details>
    </li>
  )
}

function ModulePreview({ module }: { module: FormModule }) {
  const dictionaries = useDictionaries(false).data ?? []
  const defectTypes = useDefectTypes(false).data ?? []
  const byId = new Map(defectTypes.map((t) => [t.id, t]))
  const childrenOf = new Map<string | null, DefectType[]>()
  for (const t of defectTypes) childrenOf.set(t.parentId, [...(childrenOf.get(t.parentId) ?? []), t])

  const items = moduleItems(module)

  return (
    <section className="overflow-hidden rounded-2xl border border-line bg-surface shadow-lift">
      <header className="border-b border-line bg-accent-soft px-5 py-3">
        <h2>{module.name}</h2>
      </header>
      <div className="divide-y divide-line">
        {items.map((item) => {
          if (item.kind === 'defect') {
            const type = byId.get(item.group.defectTypeId)
            return (
              <div key={item.id} className="space-y-1 px-5 py-4">
                <div className="flex items-center gap-2">
                  <p className="font-medium">{type?.name ?? 'Unknown defect type'}</p>
                  <Chip>defects</Chip>
                </div>
                {type && (
                  <ul className="text-sm">
                    {(childrenOf.get(type.id) ?? []).map((c) => (
                      <DefectBranch key={c.id} type={c} childrenOf={childrenOf} />
                    ))}
                  </ul>
                )}
              </div>
            )
          }
          const { field } = item
          return (
            <div key={item.id} className="space-y-2 px-5 py-4">
              <div>
                <p className="font-medium">
                  {field.label}
                  {field.required && <span className="text-bad"> *</span>}
                </p>
                {field.helperText && <p className="text-xs text-muted">{field.helperText}</p>}
              </div>
              <FieldWidget field={field} dictionaryName={dictionaries.find((d) => d.id === field.dictionaryId)?.name} />
              {field.allowPhotos && <PhotoButton />}
            </div>
          )
        })}
        {items.length === 0 && <p className="px-5 py-4 text-muted">This module is empty.</p>}
      </div>
    </section>
  )
}

// Krok podsumowania nie jest polem formularza: aplikacja dokłada go na końcu, jeśli typ inspekcji ma HasSummaryStep.
function SummaryPreview() {
  const row = (label: string) => (
    <div key={label} className="flex items-center justify-between gap-3 px-5 py-3 text-sm">
      <span className="text-muted">{label}</span>
      <span>from the answers</span>
    </div>
  )
  return (
    <section className="overflow-hidden rounded-2xl border border-line bg-surface shadow-lift">
      <header className="border-b border-line bg-accent-soft px-5 py-3">
        <h2>Summary</h2>
      </header>
      <div className="divide-y divide-line">
        <div className="space-y-1 px-5 py-4">
          <p className="font-medium">Result</p>
          <p className="text-sm text-muted">The app suggests accepted or rejected, based on the tolerances.</p>
        </div>
        <div className="space-y-1 px-5 py-4">
          <p className="font-medium">Problems overview</p>
          <p className="text-sm text-muted">Defects noted during the inspection, against their tolerances.</p>
        </div>
        {['Supplier', 'Variety', 'Pallets', 'Date code'].map(row)}
        <div className="space-y-2 px-5 py-4">
          <p className="font-medium">Comment</p>
          <Control className="min-h-20 items-start">optional</Control>
        </div>
        <div className="px-5 py-4">
          <div className="rounded-xl bg-ink py-2.5 text-center text-sm font-medium text-white">Finish inspection</div>
        </div>
      </div>
    </section>
  )
}

// Id zakładki podsumowania; nie koliduje z id modułów, bo te są GUID-ami.
export const summaryTabId = 'summary'

type Props = {
  template: FormTemplate
  hasSummaryStep: boolean
  activeId: string | null
  onSelect: (id: string) => void
}

// Podgląd formularza tak, jak zobaczy go kontroler: moduły w zakładkach u góry, po kolei. Tylko do odczytu.
export default function FormPreview({ template, hasSummaryStep, activeId, onSelect }: Props) {
  const tabs = [
    ...template.modules.map((m) => ({ id: m.id, name: m.name })),
    ...(hasSummaryStep ? [{ id: summaryTabId, name: 'Summary' }] : []),
  ]
  // Dopóki nic nie wybrano (albo wybrana zakładka zniknęła), pokazujemy pierwszą.
  const active = tabs.find((t) => t.id === activeId) ?? tabs[0]

  if (!active) return <p className="text-muted">This form has no modules yet.</p>

  const module = template.modules.find((m) => m.id === active.id)

  return (
    <div className="mx-auto max-w-lg space-y-4">
      <ModuleTabs tabs={tabs} activeId={active.id} onSelect={onSelect} />
      {module ? <ModulePreview key={module.id} module={module} /> : <SummaryPreview />}
    </div>
  )
}
