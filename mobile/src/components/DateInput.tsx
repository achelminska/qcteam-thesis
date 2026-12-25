import { Feather } from '@expo/vector-icons'
import { useState } from 'react'
import { Modal, Pressable, StyleSheet, Text, TextInput, View } from 'react-native'
import { colors } from '../theme'

type Props = {
  // Wartość w formacie yyyy-mm-dd (tak trafia do API); puste, gdy daty nie ma albo jest niepełna
  value: string
  onChange: (iso: string) => void
  disabled?: boolean
}

const pad = (n: number) => String(n).padStart(2, '0')
const toIso = (d: number, m: number, y: number) => `${y}-${pad(m)}-${pad(d)}`

// "2026-12-25" -> "25.12.2026"
function toDisplay(iso: string): string {
  const [y, m, d] = iso.split('-')
  return y && m && d ? `${d}.${m}.${y}` : ''
}

// Wpisywane cyfry układamy w maskę dd.mm.yyyy (kropki same się dodają).
function mask(raw: string): string {
  const digits = raw.replace(/\D/g, '').slice(0, 8)
  return [digits.slice(0, 2), digits.slice(2, 4), digits.slice(4)].filter(Boolean).join('.')
}

// Poprawna data kalendarzowa (odrzuca np. 31.02.2026).
function parse(text: string): string | null {
  const m = /^(\d{2})\.(\d{2})\.(\d{4})$/.exec(text)
  if (!m) return null
  const [d, mo, y] = [Number(m[1]), Number(m[2]), Number(m[3])]
  const date = new Date(y, mo - 1, d)
  return date.getFullYear() === y && date.getMonth() === mo - 1 && date.getDate() === d ? toIso(d, mo, y) : null
}

const monthNames = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December']
const weekdays = ['Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa', 'Su']

export default function DateInput({ value, onChange, disabled }: Props) {
  const [text, setText] = useState(toDisplay(value))
  const [open, setOpen] = useState(false)
  const initial = value ? new Date(value) : new Date()
  const [view, setView] = useState({ year: initial.getFullYear(), month: initial.getMonth() })

  const type = (raw: string) => {
    const masked = mask(raw)
    setText(masked)
    onChange(parse(masked) ?? '')
  }

  const pick = (day: number) => {
    const iso = toIso(day, view.month + 1, view.year)
    setText(toDisplay(iso))
    onChange(iso)
    setOpen(false)
  }

  const shift = (delta: number) => {
    const d = new Date(view.year, view.month + delta, 1)
    setView({ year: d.getFullYear(), month: d.getMonth() })
  }

  // Pierwszy dzień miesiąca w układzie od poniedziałku
  const offset = (new Date(view.year, view.month, 1).getDay() + 6) % 7
  const days = new Date(view.year, view.month + 1, 0).getDate()
  const cells: (number | null)[] = [...Array(offset).fill(null), ...Array.from({ length: days }, (_, i) => i + 1)]
  const selected = value ? new Date(value) : null

  return (
    <>
      <View style={[styles.field, disabled && styles.disabled]}>
        <TextInput
          style={styles.input}
          value={text}
          onChangeText={type}
          editable={!disabled}
          keyboardType="number-pad"
          placeholder="dd.mm.yyyy"
          placeholderTextColor={colors.muted}
          maxLength={10}
        />
        <Pressable onPress={() => setOpen(true)} disabled={disabled} hitSlop={8}>
          <Feather name="calendar" size={18} color={colors.muted} />
        </Pressable>
      </View>

      <Modal visible={open} transparent animationType="fade" onRequestClose={() => setOpen(false)}>
        <Pressable style={styles.backdrop} onPress={() => setOpen(false)}>
          <Pressable style={styles.sheet}>
            <View style={styles.head}>
              <Pressable onPress={() => shift(-1)} hitSlop={10}>
                <Feather name="chevron-left" size={22} color={colors.ink} />
              </Pressable>
              <Text style={styles.month}>
                {monthNames[view.month]} {view.year}
              </Text>
              <Pressable onPress={() => shift(1)} hitSlop={10}>
                <Feather name="chevron-right" size={22} color={colors.ink} />
              </Pressable>
            </View>
            <View style={styles.grid}>
              {weekdays.map((w) => (
                <Text key={w} style={[styles.cell, styles.weekday]}>
                  {w}
                </Text>
              ))}
              {cells.map((day, i) => {
                const isSelected =
                  day !== null &&
                  selected !== null &&
                  selected.getFullYear() === view.year &&
                  selected.getMonth() === view.month &&
                  selected.getDate() === day
                return day === null ? (
                  <View key={i} style={styles.cell} />
                ) : (
                  <Pressable key={i} style={[styles.cell, isSelected && styles.cellActive]} onPress={() => pick(day)}>
                    <Text style={[styles.day, isSelected && { color: colors.onDark }]}>{day}</Text>
                  </Pressable>
                )
              })}
            </View>
          </Pressable>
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
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.surface,
    paddingHorizontal: 10,
    gap: 8,
  },
  disabled: { backgroundColor: colors.bg },
  input: { flex: 1, minHeight: 40, fontSize: 15, color: colors.ink },
  backdrop: { flex: 1, backgroundColor: 'rgba(0,0,0,0.35)', justifyContent: 'center', padding: 24 },
  sheet: { backgroundColor: colors.surface, borderRadius: 16, padding: 14, gap: 8 },
  head: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' },
  month: { fontSize: 16, fontWeight: '600', color: colors.ink },
  grid: { flexDirection: 'row', flexWrap: 'wrap' },
  cell: { width: `${100 / 7}%`, aspectRatio: 1, alignItems: 'center', justifyContent: 'center', borderRadius: 999 },
  cellActive: { backgroundColor: colors.accent },
  weekday: { fontSize: 12, color: colors.muted, textAlign: 'center', textAlignVertical: 'center', aspectRatio: undefined, height: 28 },
  day: { fontSize: 15, color: colors.ink },
})
