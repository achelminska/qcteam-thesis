import { Feather } from '@expo/vector-icons'
import { useState } from 'react'
import { Pressable, StyleSheet, Text, TextInput, View } from 'react-native'
import PrimaryButton from '../components/PrimaryButton'
import { usePalletDuplicates } from '../queries'
import { colors } from '../theme'

type Props = {
  inspectionId: string
  pallets: string[]
  editable: boolean
  onChange: (pallets: string[]) => void
}

const maxLength = 50

// Numery palet jak w API (PalletNumbers.Normalize): bez spacji na brzegach, wielkie litery, bez powtórzeń.
const normalize = (text: string) => text.trim().toUpperCase()

export default function PalletInput({ inspectionId, pallets, editable, onChange }: Props) {
  const [text, setText] = useState('')
  const duplicates = usePalletDuplicates(inspectionId, pallets)

  const add = () => {
    const number = normalize(text)
    if (number && !pallets.includes(number)) onChange([...pallets, number])
    setText('')
  }

  // ostrzeżenie nie blokuje niczego: ta sama paleta mogła wrócić do kontroli
  const found = pallets.length === 0 ? [] : (duplicates.data ?? [])

  return (
    <View style={styles.root}>
      {editable && (
        <View style={styles.row}>
          <TextInput
            style={styles.input}
            value={text}
            onChangeText={setText}
            onSubmitEditing={add}
            maxLength={maxLength}
            placeholder="Pallet number"
            placeholderTextColor={colors.muted}
            autoCapitalize="characters"
            autoCorrect={false}
            returnKeyType="done"
          />
          <View style={styles.add}>
            <PrimaryButton label="Add" onPress={add} disabled={normalize(text) === ''} />
          </View>
        </View>
      )}

      <View style={styles.chips}>
        {pallets.map((number) => (
          <View key={number} style={[styles.chip, found.some((d) => d.palletNumber === number) && styles.chipWarn]}>
            <Text style={styles.chipText}>{number}</Text>
            {editable && (
              <Pressable hitSlop={8} onPress={() => onChange(pallets.filter((p) => p !== number))}>
                <Feather name="x" size={14} color={colors.muted} />
              </Pressable>
            )}
          </View>
        ))}
        {pallets.length === 0 && <Text style={styles.hint}>No pallets added.</Text>}
      </View>

      {found.map((d) => (
        <Text key={`${d.palletNumber}-${d.inspectionId}`} style={styles.warn}>
          {d.palletNumber} was already in another inspection: {d.productName} · {d.inspectionTypeName} ·{' '}
          {new Date(d.startedAt).toLocaleDateString()} ({d.status}).
        </Text>
      ))}
    </View>
  )
}

const styles = StyleSheet.create({
  root: { gap: 8 },
  row: { flexDirection: 'row', gap: 8, alignItems: 'center' },
  input: {
    flex: 1,
    minHeight: 42,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.surface,
    paddingHorizontal: 10,
    fontSize: 15,
    color: colors.ink,
  },
  add: { width: 90 },
  chips: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  chip: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    borderWidth: 1,
    borderColor: colors.line,
    backgroundColor: colors.surface,
    borderRadius: 999,
    paddingHorizontal: 12,
    paddingVertical: 6,
  },
  chipWarn: { borderColor: colors.warn, backgroundColor: colors.warnSoft },
  chipText: { fontSize: 14, fontWeight: '600', color: colors.ink },
  hint: { fontSize: 12, color: colors.muted },
  warn: { fontSize: 13, color: colors.warn },
})
