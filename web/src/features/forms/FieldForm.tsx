import { useState, type FormEvent } from 'react'
import Button from '../../components/Button'
import SelectInput from '../../components/SelectInput'
import { toNumberOrNull } from '../../lib/limits'
import { useDictionaries } from '../dictionaries/queries'
import { useDefectOptions } from './defects'
import { useSpecificationNames } from './queries'
import FieldTypeSelect from './FieldTypeSelect'
import {
  defectGroupType,
  isSystemType,
  type FieldType,
  type FormField,
  type FormFieldRequest,
  type MeasureBasis,
} from './types'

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
  key: string
  defectBelowId: string
  defectAboveId: string
  defectMismatchId: string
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
  key: '',
  defectBelowId: '',
  defectAboveId: '',
  defectMismatchId: '',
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
  key: f.key ?? '',
  defectBelowId: f.defectBelowId ?? '',
  defectAboveId: f.defectAboveId ?? '',
  defectMismatchId: f.defectMismatchId ?? '',
})

// Lista usterek z pustym wyborem "None".
function DefectSelect({
  value,
  options,
  onChange,
}: {
  value: string
  options: { id: string; label: string }[]
  onChange: (value: string) => void
}) {
  return (
    <SelectInput value={value} onChange={(e) => onChange(e.target.value)}>
      <option value="">None</option>
      {options.map((o) => (
        <option key={o.id} value={o.id}>
          {o.label}
        </option>
      ))}
    </SelectInput>
  )
}

type Props = {
  field: FormField | null
  // rodzaj wstępnie wybrany przy dodawaniu (np. po przełączeniu z formularza grupy usterek)
  initialType?: FieldType
  // jest tylko przy dodawaniu nowej pozycji; wybór "Defect group" przełącza na jej formularz
  onPickDefectGroup?: () => void
  saving: boolean
  onSave: (body: FormFieldRequest) => void
  onCancel: () => void
}

// Formularz pola. Pokazuje tylko to, co pasuje do wybranego rodzaju pola; reszta idzie do API jako null.
export default function FieldForm({ field, initialType, onPickDefectGroup, saving, onSave, onCancel }: Props) {
  const [form, setForm] = useState<Form>(field ? toForm(field) : { ...emptyForm, type: initialType ?? emptyForm.type })
  const dictionaries = useDictionaries(false).data ?? []
  const specNames = useSpecificationNames().data ?? []
  const { options: defectOptions } = useDefectOptions()

  const set = <K extends keyof Form>(key: K, value: Form[K]) => setForm((current) => ({ ...current, [key]: value }))

  const submit = (event: FormEvent) => {
    event.preventDefault()
    const isNumber = form.type === 'Number'
    onSave({
      type: form.type,
      label: form.label.trim(),
      helperText: form.helperText.trim() || null,
      required: form.type === 'ProductInfo' ? false : form.required,
      sortOrder: Number(form.sortOrder),
      measurementCount: isNumber ? Number(form.measurementCount) : 1,
      measureBasis: isNumber ? form.measureBasis || null : null,
      min: isNumber ? toNumberOrNull(form.min) : null,
      max: isNumber || form.type === 'Scale' ? toNumberOrNull(form.max) : null,
      // usterki: progi tylko przy Number, niezgodność z normą tylko przy List
      defectBelowId: isNumber ? form.defectBelowId || null : null,
      defectAboveId: isNumber ? form.defectAboveId || null : null,
      defectMismatchId: form.type === 'List' ? form.defectMismatchId || null : null,
      specificationId: null,
      specName: isNumber ? form.specName.trim() || null : null,
      dictionaryId: form.type === 'List' ? form.dictionaryId || null : null,
      // zdjęcia przy polu mają tylko pola zwykłe; w bloku systemowym od zdjęć jest blok Photos
      allowPhotos: isSystemType(form.type) ? false : form.allowPhotos,
      key: form.key.trim() || null,
    })
  }

  return (
    <form onSubmit={submit} className="space-y-3 rounded-xl border border-line bg-bg p-4">
      <div className="grid gap-3 sm:grid-cols-2">
        <FieldTypeSelect
          value={form.type}
          allowDefectGroup={onPickDefectGroup !== undefined}
          onChange={(t) => (t === defectGroupType ? onPickDefectGroup?.() : set('type', t))}
        />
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
        <label className="space-y-1 text-sm sm:col-span-2">
          Key (optional, a stable identifier that does not change when the label does)
          <input value={form.key} onChange={(e) => set('key', e.target.value)} className="w-full" maxLength={100} />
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
            <label className="space-y-1 text-sm">
              Defect when below the minimum
              <DefectSelect value={form.defectBelowId} options={defectOptions} onChange={(v) => set('defectBelowId', v)} />
            </label>
            <label className="space-y-1 text-sm">
              Defect when above the maximum
              <DefectSelect value={form.defectAboveId} options={defectOptions} onChange={(v) => set('defectAboveId', v)} />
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

        {form.type === 'List' && (
          <label className="space-y-1 text-sm sm:col-span-2">
            Defect when the value does not match the norm
            <DefectSelect
              value={form.defectMismatchId}
              options={defectOptions}
              onChange={(v) => set('defectMismatchId', v)}
            />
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
      {isSystemType(form.type) && (
        <p className="text-sm text-muted">
          A system block is shown and saved by the app itself. Here you only choose its label and place in the form.
        </p>
      )}
      <div className="flex flex-wrap gap-x-6 gap-y-2 text-sm">
        {form.type !== 'ProductInfo' && (
          <label className="flex items-center gap-2">
            <input type="checkbox" checked={form.required} onChange={(e) => set('required', e.target.checked)} />
            Required
          </label>
        )}
        {!isSystemType(form.type) && (
          <label className="flex items-center gap-2">
            <input type="checkbox" checked={form.allowPhotos} onChange={(e) => set('allowPhotos', e.target.checked)} />
            Allow photos
          </label>
        )}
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
