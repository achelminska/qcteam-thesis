import SelectInput from '../../components/SelectInput'
import {
  defectGroupType,
  ordinaryFieldTypes,
  systemFieldTypes,
  systemTypeLabels,
  type FieldType,
  type FormItemType,
} from './types'

type Props = {
  value: FormItemType
  onChange: (type: FormItemType) => void
  // grupę usterek można dodać tylko jako nową pozycję; istniejącej pozycji nie zmienia się w inny rodzaj
  allowDefectGroup: boolean
  disabled?: boolean
}

// Lista rodzajów pozycji modułu, wspólna dla formularza pola i formularza grupy usterek.
export default function FieldTypeSelect({ value, onChange, allowDefectGroup, disabled }: Props) {
  return (
    <label className="space-y-1 text-sm">
      Type
      <SelectInput value={value} disabled={disabled} onChange={(e) => onChange(e.target.value as FormItemType)}>
        <optgroup label="Fields">
          {ordinaryFieldTypes.map((t: FieldType) => (
            <option key={t} value={t}>
              {t}
            </option>
          ))}
        </optgroup>
        <optgroup label="System blocks">
          {systemFieldTypes.map((t) => (
            <option key={t} value={t}>
              {systemTypeLabels[t]}
            </option>
          ))}
          {allowDefectGroup && <option value={defectGroupType}>Defect group</option>}
        </optgroup>
      </SelectInput>
    </label>
  )
}
