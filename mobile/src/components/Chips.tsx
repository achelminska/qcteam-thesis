import { Pressable, StyleSheet, Text, View } from 'react-native'
import { colors } from '../theme'

type Props<T extends string> = {
  options: { value: T; label: string }[]
  selected: T | null
  onSelect: (value: T) => void
  disabled?: boolean
}

// Wybór jednej wartości z kilku przycisków w rzędzie (zawijanych).
export default function Chips<T extends string>({ options, selected, onSelect, disabled }: Props<T>) {
  return (
    <View style={styles.row}>
      {options.map((o) => {
        const active = o.value === selected
        return (
          <Pressable
            key={o.value}
            disabled={disabled}
            onPress={() => onSelect(o.value)}
            style={[styles.chip, active && styles.chipActive]}
          >
            <Text style={[styles.text, active && styles.textActive]}>{o.label}</Text>
          </Pressable>
        )
      })}
    </View>
  )
}

const styles = StyleSheet.create({
  row: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  chip: {
    borderWidth: 1,
    borderColor: colors.line,
    backgroundColor: colors.surface,
    borderRadius: 999,
    paddingHorizontal: 12,
    paddingVertical: 7,
  },
  chipActive: { backgroundColor: colors.accent, borderColor: colors.accent },
  text: { fontSize: 14, color: colors.ink },
  textActive: { color: colors.onDark },
})
