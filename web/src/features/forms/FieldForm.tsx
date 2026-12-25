import { useState, type FormEvent } from 'react'
import Button from '../../components/Button'
import SelectInput from '../../components/SelectInput'
import { toNumberOrNull } from '../../lib/limits'
import { useDictionaries } from '../dictionaries/queries'
import { useSpecificationNames } from './queries'
import type { FieldType, FormField, FormFieldRequest, MeasureBasis } from './types'

type Form = {
  type: FieldType
  label: string
  helperText: string
  required: boolean
  sortOrder: string
  allowPhotos: boolean
  measurementCount: string
  measureBasis: MeasureBasis | ''
  min: string
  max: string
  specName: string
  dictionaryId: string
}

const emptyForm: Form = {
  type: 'Text',
  label: '',
  helperText: '',
  required: false,
  sortOrder: '0',
  allowPhotos: false,
  measurementCount: '1',
  measureBasis: '',
  min: '',
  max: '',
  specName: '',
  dictionaryId: '',
}

const toForm = (f: FormField): Form => ({
  type: f.type,
  label: f.label,
  helperText: f.helperText ?? '',
  required: f.required,
  sortOrder: String(f.sortOrder),
  allowPhotos: f.allowPhotos,
  measurementCount: String(f.measurementCount),
  measureBasis: f.measureBasis ?? '',
  min: f.min === null ? '' : String(f.min),
  max: f.max === null ? '' : String(f.max),
  specName: f.specName ?? '',
  dictionaryId: f.dictionaryId ?? '',
})

const fieldTypes: FieldType[] = ['Text', 'Number', 'List', 'Date', 'Scale']

type Props = {
  field: FormField | null
  saving: boolean
  onSave: (body: FormFieldRequest) => void
  onCancel: () => void
}

// Formularz pola. Pokazuje tylko to, co pasuje do wybranego rodzaju pola; reszta idzie do API jako null.
export default function FieldForm({ field, saving, onSave, onCancel }: Props) {
  const [form, setForm] = useState<Form>(field ? toForm(field) : emptyForm)
  const dictionaries = useDictionaries(false).data ?? []
  const specNames = useSpecificationNames().data ?? []

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const submit = (event: FormEvent) => {
    event.preventDefault()
    const isNumber = form.type === 'Number'
    onSave({
      type: form.type,
      label: form.label.trim(),
      helperText: form.helperText.trim() || null,
      required: form.required,
      sortOrder: Number(form.sortOrder),
      measurementCount: isNumber ? Number(form.measurementCount) : 1,
      measureBasis: isNumber ? form.measureBasis || null : null,
      min: isNumber ? toNumberOrNull(form.min) : null,
      max: isNumber || form.type === 'Scale' ? toNumberOrNull(form.max) : null,
      specificationId: null,
      specName: isNumber ? form.specName.trim() || null : null,
      dictionaryId: form.type === 'List' ? form.dictionaryId || null : null,
      allowPhotos: form.allowPhotos,
    })
  }

  return (
    <form onSubmit={submit} className="space-y-3 rounded-xl border border-line bg-bg p-4">
      <div className="grid gap-3 sm:grid-cols-2">
        <label className="space-y-1 text-sm">
          Type
          <SelectInput value={form.type} onChange={(e) => set('type', e.target.value as FieldType)}>
            {fieldTypes.map((t) => (
              <option key={t} value={t}>
                {t}
              </option>
            ))}
          </SelectInput>
        </label>
        <label className="space-y-1 text-sm">
          Sort order
          <input
            type="number"
            min={0}
            value={form.sortOrder}
            onChange={(e) => set('sortOrder', e.target.value)}
            className="w-full"
            required
          />
        </label>
        <label className="space-y-1 text-sm sm:col-span-2">
          Label
          <input
            value={form.label}
            onChange={(e) => set('label', e.target.value)}
            className="w-full"
            maxLength={200}
            required
          />
        </label>
        <label className="space-y-1 text-sm sm:col-span-2">
          Helper text
          <input
            value={form.helperText}
            onChange={(e) => set('helperText', e.target.value)}
            className="w-full"
            maxLength={500}
          />
        </label>

        {form.type === 'Number' && (
          <>
            <label className="space-y-1 text-sm">
              Measurements
              <input
                type="number"
                min={1}
                max={100}
                value={form.measurementCount}
                onChange={(e) => set('measurementCount', e.target.value)}
                className="w-full"
                required
              />
            </label>
            <label className="space-y-1 text-sm">
              Measured per
              <SelectInput
                value={form.measureBasis}
                onChange={(e) => set('measureBasis', e.target.value as MeasureBasis | '')}
              >
                <option value="">Not set</option>
                <option value="Piece">Piece</option>
                <option value="Cu">Consumer unit (CU)</option>
              </SelectInput>
            </label>
            <label className="space-y-1 text-sm">
              Min
              <input type="number" step="any" value={form.min} onChange={(e) => set('min', e.target.value)} className="w-full" />
            </label>
            <label className="space-y-1 text-sm">
              Max
              <input type="number" step="any" value={form.max} onChange={(e) => set('max', e.target.value)} className="w-full" />
            </label>
            <label className="space-y-1 text-sm sm:col-span-2">
              Specification name
              <input
                list="spec-names"
                value={form.specName}
                onChange={(e) => set('specName', e.target.value)}
                className="w-full"
                maxLength={200}
              />
              <datalist id="spec-names">
                {specNames.map((name) => (
                  <option key={name} value={name} />
                ))}
              </datalist>
            </label>
          </>
        )}

        {form.type === 'List' && (
          <label className="space-y-1 text-sm sm:col-span-2">
            Dictionary
            <SelectInput value={form.dictionaryId} onChange={(e) => set('dictionaryId', e.target.value)} required>
              <option value="">Choose a dictionary</option>
              {dictionaries.map((d) => (
                <option key={d.id} value={d.id}>
                  {d.name}
                </option>
              ))}
            </SelectInput>
          </label>
        )}

        {form.type === 'Scale' && (
          <label className="space-y-1 text-sm">
            Top of the scale (2–10)
            <input
              type="number"
              min={2}
              max={10}
              step={1}
              value={form.max}
              onChange={(e) => set('max', e.target.value)}
              className="w-full"
              required
            />
          </label>
        )}
      </div>
      <div className="flex flex-wrap gap-x-6 gap-y-2 text-sm">
        <label className="flex items-center gap-2">
          <input type="checkbox" checked={form.required} onChange={(e) => set('required', e.target.checked)} />
          Required
        </label>
        <label className="flex items-center gap-2">
          <input type="checkbox" checked={form.allowPhotos} onChange={(e) => set('allowPhotos', e.target.checked)} />
          Allow photos
        </label>
      </div>
      <div className="flex gap-2">
        <Button type="submit" disabled={saving}>
          {saving ? 'Saving…' : 'Save field'}
        </Button>
        <Button variant="ghost" type="button" onClick={onCancel}>
          Cancel
        </Button>
      </div>
    </form>
  )
}
