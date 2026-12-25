import { useState, type FormEvent } from 'react'
import Button from '../../components/Button'
import SelectInput from '../../components/SelectInput'
import { useDefectOptions } from './defects'
import FieldTypeSelect from './FieldTypeSelect'
import {
  defectGroupType,
  type FieldType,
  type FormModuleDefect,
  type FormModuleDefectRequest,
} from './types'

type Props = {
  group: FormModuleDefect | null
  saving: boolean
  onSave: (body: FormModuleDefectRequest) => void
  onCancel: () => void
  // wybór innego rodzaju niż grupa usterek przełącza na formularz pola
  onPickField: (type: FieldType) => void
}

// Formularz grupy usterek: gałąź drzewa usterek, którą kontroler widzi razem z potomkami.
export default function DefectGroupForm({ group, saving, onSave, onCancel, onPickField }: Props) {
  const { options } = useDefectOptions()
  const [defectTypeId, setDefectTypeId] = useState(group?.defectTypeId ?? '')
  const [sortOrder, setSortOrder] = useState(String(group?.sortOrder ?? 0))

  const submit = (event: FormEvent) => {
    event.preventDefault()
    onSave({ defectTypeId, sortOrder: Number(sortOrder) })
  }

  return (
    <form onSubmit={submit} className="space-y-3 rounded-xl border border-line bg-bg p-4">
      <div className="grid gap-3 sm:grid-cols-2">
        <FieldTypeSelect
          value={defectGroupType}
          allowDefectGroup={group === null}
          disabled={group !== null}
          onChange={(t) => t !== defectGroupType && onPickField(t)}
        />
        <label className="space-y-1 text-sm">
          Sort order
          <input
            type="number"
            min={0}
            value={sortOrder}
            onChange={(e) => setSortOrder(e.target.value)}
            className="w-full"
            required
          />
        </label>
        <label className="space-y-1 text-sm sm:col-span-2">
          Defect type
          <SelectInput value={defectTypeId} onChange={(e) => setDefectTypeId(e.target.value)} required>
            <option value="">Choose a defect type</option>
            {options.map((o) => (
              <option key={o.id} value={o.id}>
                {o.label}
              </option>
            ))}
          </SelectInput>
        </label>
      </div>
      <p className="text-sm text-muted">The inspector sees the chosen defect type with everything below it in the defect tree.</p>
      <div className="flex gap-2">
        <Button type="submit" disabled={saving || defectTypeId === ''}>
          {saving ? 'Saving…' : 'Save defect group'}
        </Button>
        <Button variant="ghost" type="button" onClick={onCancel}>
          Cancel
        </Button>
      </div>
    </form>
  )
}
