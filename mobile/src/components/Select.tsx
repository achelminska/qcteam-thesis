import { Feather } from '@expo/vector-icons'
import { useState } from 'react'
import { FlatList, Modal, Pressable, StyleSheet, Text, View } from 'react-native'
import { colors } from '../theme'

type Props = {
  options: string[]
  selected: string | null
  onSelect: (value: string) => void
  placeholder?: string
  disabled?: boolean
}

// Lista rozwijana: pole z wybraną wartością, po dotknięciu okno z opcjami do wyboru.
export default function Select({ options, selected, onSelect, placeholder = 'Choose a value', disabled }: Props) {
  const [open, setOpen] = useState(false)

  return (
    <>
      <Pressable
        style={[styles.field, disabled && styles.disabled]}
        onPress={() => setOpen(true)}
        disabled={disabled}
      >
        <Text style={[styles.value, !selected && { color: colors.muted }]}>{selected ?? placeholder}</Text>
        <Feather name="chevron-down" size={18} color={colors.muted} />
      </Pressable>

      <Modal visible={open} transparent animationType="fade" onRequestClose={() => setOpen(false)}>
        <Pressable style={styles.backdrop} onPress={() => setOpen(false)}>
          <View style={styles.sheet}>
            <FlatList
              data={options}
              keyExtractor={(o) => o}
              ListEmptyComponent={<Text style={styles.empty}>No options.</Text>}
              renderItem={({ item }) => (
                <Pressable
                  style={styles.option}
                  onPress={() => {
                    onSelect(item)
                    setOpen(false)
                  }}
                >
                  <Text style={[styles.optionText, item === selected && styles.optionActive]}>{item}</Text>
                  {item === selected && <Feather name="check" size={18} color={colors.accent} />}
                </Pressable>
              )}
            />
          </View>
        </Pressable>
      </Modal>
    </>
  )
}

const styles = StyleSheet.create({
  field: {
    minHeight: 42,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.surface,
    paddingHorizontal: 10,
  },
  disabled: { backgroundColor: colors.bg },
  value: { fontSize: 15, color: colors.ink },
  backdrop: { flex: 1, backgroundColor: 'rgba(0,0,0,0.35)', justifyContent: 'center', padding: 24 },
  sheet: { maxHeight: '60%', backgroundColor: colors.surface, borderRadius: 16, paddingVertical: 6 },
  option: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingHorizontal: 16,
    paddingVertical: 13,
  },
  optionText: { fontSize: 15, color: colors.ink },
  optionActive: { fontWeight: '600', color: colors.accent },
  empty: { textAlign: 'center', color: colors.muted, padding: 16 },
})
