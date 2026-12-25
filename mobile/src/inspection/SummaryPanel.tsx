import { StyleSheet, Text, TextInput, View } from 'react-native'
import Chips from '../components/Chips'
import { colors } from '../theme'
import type { DefectType, InspectionResult, InspectionType, ToleranceOverride } from '../types'
import { remarkPercent, toNumber, type AutoRemark, type Draft } from './draft'

type Props = {
  draft: Draft
  autoRemarks: AutoRemark[]
  defectTypes: DefectType[]
  tolerances: ToleranceOverride[]
  type: InspectionType | undefined
  editable: boolean
  // Wynik i powód wybiera się tylko przy kończeniu inspekcji
  finishing: boolean
  result: InspectionResult | null
  reason: string | null
  onResult: (result: InspectionResult) => void
  onReason: (reason: string) => void
  onComment: (comment: string) => void
}

// Podsumowanie: przegląd usterek względem tolerancji, sugestia wyniku, wybór wyniku i powodu oraz komentarz.
export default function SummaryPanel(p: Props) {
  const tolerance = (defectTypeId: string, fallback: number) =>
    p.tolerances.find((t) => t.defectTypeId === defectTypeId)?.tolerance ?? fallback

  const manualRows = p.draft.remarks.map((r) => {
    const defect = p.defectTypes.find((d) => d.id === r.defectTypeId)
    const tol = tolerance(r.defectTypeId, defect?.tolerance ?? 0)
    const percent = remarkPercent(r.mode, r.mode === 'Presence' ? 0 : toNumber(r.raw) ?? 0, p.draft.sample)
    // Obecność (Presence) nie ma wielkości, więc przy tolerancji 0 liczy się jako przekroczenie
    const over = r.mode === 'Presence' ? tol === 0 : percent > tol
    return { key: r.key, name: defect?.name ?? '?', percent, tolerance: tol, over, presence: r.mode === 'Presence' }
  })

  // usterki z przekroczonych norm pomiarów to sama obecność, więc przy tolerancji 0 oznaczają odrzucenie
  const autoRows = p.autoRemarks.map((a) => {
    const defect = p.defectTypes.find((d) => d.id === a.defectTypeId)
    const tol = tolerance(a.defectTypeId, defect?.tolerance ?? 0)
    return { key: `auto-${a.fieldId}`, name: defect?.name ?? '?', percent: 0, tolerance: tol, over: tol === 0, presence: true }
  })

  const rows = [...manualRows, ...autoRows]
  const suggested: InspectionResult = rows.some((r) => r.over) ? 'Rejected' : 'Accepted'
  const needsResult = p.type !== undefined && !p.type.autoAccept
  const needsReason = p.type !== undefined && p.type.reasonMode !== 'None' && p.type.reasons.length > 0

  return (
    <View style={styles.root}>
      <Text style={styles.title}>Problems overview</Text>
      {rows.length === 0 ? (
        <Text style={styles.hint}>No defects noted.</Text>
      ) : (
        rows.map((r) => (
          <View key={r.key} style={styles.row}>
            <Text style={styles.name}>{r.name}</Text>
            <Text style={[styles.value, r.over && { color: colors.bad }]}>
              {r.presence ? 'present' : `${r.percent}%`} / {r.tolerance}%
            </Text>
          </View>
        ))
      )}

      {needsResult && (
        <>
          <Text style={styles.title}>Result</Text>
          <Text style={styles.hint}>Based on the tolerances the app suggests: {suggested}</Text>
          {p.finishing && (
            <Chips
              options={[
                { value: 'Accepted', label: 'Accepted' },
                { value: 'Rejected', label: 'Rejected' },
              ]}
              selected={p.result}
              onSelect={p.onResult}
            />
          )}
        </>
      )}

      {p.finishing && needsReason && p.type && (
        <>
          <Text style={styles.title}>Reason{p.type.reasonMode === 'Required' ? ' *' : ''}</Text>
          <Chips options={p.type.reasons.map((r) => ({ value: r, label: r }))} selected={p.reason} onSelect={p.onReason} />
        </>
      )}

      <Text style={styles.title}>Comment</Text>
      <TextInput
        style={styles.input}
        value={p.draft.comment}
        onChangeText={p.onComment}
        editable={p.editable}
        multiline
        placeholder="optional"
        placeholderTextColor={colors.muted}
      />
    </View>
  )
}

const styles = StyleSheet.create({
  root: { gap: 10, backgroundColor: colors.surface, borderWidth: 1, borderColor: colors.line, borderRadius: 16, padding: 14 },
  title: { fontSize: 14, fontWeight: '700', color: colors.ink },
  hint: { fontSize: 13, color: colors.muted },
  row: { flexDirection: 'row', justifyContent: 'space-between', gap: 8 },
  name: { flex: 1, fontSize: 14, color: colors.ink },
  value: { fontSize: 14, fontWeight: '600', color: colors.ink },
  input: {
    minHeight: 80,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.bg,
    paddingHorizontal: 10,
    paddingTop: 10,
    fontSize: 15,
    color: colors.ink,
    textAlignVertical: 'top',
  },
})
