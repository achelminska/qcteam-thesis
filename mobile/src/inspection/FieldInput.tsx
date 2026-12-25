import { StyleSheet, Text, TextInput, View } from 'react-native'
import Chips from '../components/Chips'
import DateInput from '../components/DateInput'
import Select from '../components/Select'
import { useDictionaryItems } from '../queries'
import { formatLimits, inRange } from '../limits'
import { colors } from '../theme'
import type { FormField, InspectionPhoto } from '../types'
import { toNumber, type Draft, type DraftAnswer } from './draft'
import PalletInput from './PalletInput'
import PhotoField from './PhotoField'

type Props = {
  inspectionId: string
  photos: InspectionPhoto[]
  pallets: string[]
  field: FormField
  answer: DraftAnswer
  sample: Draft['sample']
  editable: boolean
  onAnswer: (answer: DraftAnswer) => void
  onSample: (sample: Draft['sample']) => void
  onPallets: (pallets: string[]) => void
}

// Bloki systemowe, których aplikacja jeszcze nie obsługuje (eskalacja do Head).
const unsupported = new Set(['Escalate'])

export default function FieldInput({
  inspectionId,
  photos,
  pallets,
  field,
  answer,
  sample,
  editable,
  onAnswer,
  onSample,
  onPallets,
}: Props) {
  const items = useDictionaryItems(field.type === 'List' ? field.dictionaryId : null)

  if (field.type === 'ProductInfo') return null

  const setText = (text: string) => onAnswer({ ...answer, text })
  const textInput = (value: string, onChange: (v: string) => void, keyboard?: 'decimal-pad' | 'numeric') => (
    <TextInput
      style={[styles.input, !editable && styles.readonly]}
      value={value}
      onChangeText={onChange}
      editable={editable}
      keyboardType={keyboard}
      placeholderTextColor={colors.muted}
      autoCorrect={false}
    />
  )

  let body: React.ReactNode
  switch (field.type) {
    case 'Number': {
      const count = Math.max(field.measurementCount, 1)
      const values = answer.measurements.map(toNumber).filter((v): v is number => v !== null)
      const average = values.length === 0 ? null : values.reduce((a, b) => a + b, 0) / values.length
      const hasLimits = field.min !== null || field.max !== null
      const avgOk = average !== null && hasLimits ? inRange(average, field.min, field.max) : null
      body = (
        <View style={styles.numberBox}>
          <View style={styles.series}>
            {Array.from({ length: count }, (_, i) => {
              const value = toNumber(answer.measurements[i] ?? '')
              const out = value !== null && hasLimits && !inRange(value, field.min, field.max)
              return (
                <View key={i} style={styles.seriesItem}>
                  <TextInput
                    style={[styles.input, !editable && styles.readonly, out && styles.inputBad]}
                    value={answer.measurements[i] ?? ''}
                    onChangeText={(v) => {
                      const measurements = Array.from({ length: count }, (_, j) => answer.measurements[j] ?? '')
                      measurements[i] = v
                      onAnswer({ ...answer, measurements })
                    }}
                    editable={editable}
                    keyboardType="decimal-pad"
                    placeholder={`#${i + 1}`}
                    placeholderTextColor={colors.muted}
                  />
                </View>
              )
            })}
          </View>
          <View style={styles.statsRow}>
            {average !== null && (
              <View style={[styles.stat, avgOk === true && styles.statOk, avgOk === false && styles.statBad]}>
                <Text style={[styles.statText, avgOk === true && { color: colors.ok }, avgOk === false && { color: colors.bad }]}>
                  Avg {Math.round(average * 100) / 100}
                  {avgOk === true ? ' · in range' : avgOk === false ? ' · out of range' : ''}
                </Text>
              </View>
            )}
            {field.measureBasis && <Text style={styles.hint}>per {field.measureBasis}</Text>}
            {hasLimits && <Text style={styles.hint}>norm {formatLimits(field.min, field.max)}{field.specUnit ? ` ${field.specUnit}` : ''}</Text>}
            {field.specName && <Text style={styles.hint}>{field.specName}</Text>}
          </View>
        </View>
      )
      break
    }
    case 'List':
      body = (
        <Select
          options={(items.data ?? []).map((i) => i.value)}
          selected={answer.text || null}
          onSelect={setText}
          disabled={!editable}
        />
      )
      break
    case 'Scale':
      body = (
        <Chips
          options={Array.from({ length: field.max ?? 0 }, (_, i) => ({ value: String(i + 1), label: String(i + 1) }))}
          selected={answer.text || null}
          onSelect={setText}
          disabled={!editable}
        />
      )
      break
    case 'Date':
    case 'DateCode':
      body = <DateInput value={answer.text} onChange={setText} disabled={!editable} />
      break
    case 'Pallet':
      body = <PalletInput inspectionId={inspectionId} pallets={pallets} editable={editable} onChange={onPallets} />
      break
    case 'Photos':
      body = <PhotoField inspectionId={inspectionId} fieldId={field.id} photos={photos} editable={editable} />
      break
    case 'SampleSize':
      body = (
        <View style={styles.sampleGrid}>
          {(
            [
              ['tu', 'TU in sample'],
              ['cusPerTu', 'CU per TU'],
              ['piecesPerCu', 'Pieces per CU'],
              ['weightPerCu', 'Weight per CU'],
            ] as const
          ).map(([key, label]) => (
            <View key={key} style={styles.sampleItem}>
              <Text style={styles.hint}>{label}</Text>
              {textInput(sample[key], (v) => onSample({ ...sample, [key]: v }), 'decimal-pad')}
            </View>
          ))}
        </View>
      )
      break
    default:
      body = unsupported.has(field.type) ? (
        <Text style={styles.hint}>Not available in the app yet.</Text>
      ) : (
        textInput(answer.text, setText)
      )
  }

  return (
    <View style={styles.root}>
      <Text style={styles.label}>
        {field.label}
        {field.required ? ' *' : ''}
      </Text>
      {field.helperText && <Text style={styles.hint}>{field.helperText}</Text>}
      {body}
      {/* pole z włączonym AllowPhotos ma własne zdjęcia pod odpowiedzią (blok Photos już je pokazuje) */}
      {field.allowPhotos && field.type !== 'Photos' && (
        <PhotoField inspectionId={inspectionId} fieldId={field.id} photos={photos} editable={editable} />
      )}
    </View>
  )
}

const styles = StyleSheet.create({
  root: { gap: 6 },
  label: { fontSize: 14, fontWeight: '600', color: colors.ink },
  hint: { fontSize: 12, color: colors.muted },
  input: {
    minHeight: 42,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.surface,
    paddingHorizontal: 10,
    fontSize: 15,
    color: colors.ink,
  },
  readonly: { backgroundColor: colors.bg },
  numberBox: { gap: 6 },
  inputBad: { borderColor: colors.bad, backgroundColor: colors.badSoft },
  statsRow: { flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', gap: 8 },
  stat: { borderRadius: 999, paddingHorizontal: 10, paddingVertical: 3, backgroundColor: colors.bg },
  statOk: { backgroundColor: colors.okSoft },
  statBad: { backgroundColor: colors.badSoft },
  statText: { fontSize: 13, fontWeight: '600', color: colors.ink },
  series: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  seriesItem: { width: '31%' },
  sampleGrid: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  sampleItem: { width: '48%', gap: 4 },
})
