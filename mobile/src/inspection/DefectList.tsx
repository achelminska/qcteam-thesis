import { Feather } from '@expo/vector-icons'
import { useState } from 'react'
import { Pressable, StyleSheet, Text, TextInput, View } from 'react-native'
import Chips from '../components/Chips'
import { colors } from '../theme'
import type { DefectType, FormModuleDefect, RemarkMode, ToleranceOverride } from '../types'
import { remarkPercent, toNumber, type Draft, type DraftRemark } from './draft'

const modeOptions: { value: RemarkMode; label: string }[] = [
  { value: 'PieceCount', label: 'Pieces' },
  { value: 'DirectWeight', label: 'Weight' },
  { value: 'WholeUnitCount', label: 'Whole CUs' },
  { value: 'Presence', label: 'Present' },
]

type Shared = {
  childrenOf: Map<string, DefectType[]>
  tolerances: ToleranceOverride[]
  remarks: DraftRemark[]
  sample: Draft['sample']
  editable: boolean
  onRemarks: (remarks: DraftRemark[]) => void
}

// Ile usterek z poddrzewa ma już wpis (żeby zwinięta gałąź pokazywała, że coś w niej jest).
function countRemarks(type: DefectType, s: Shared): number {
  const own = s.remarks.some((r) => r.defectTypeId === type.id) ? 1 : 0
  return own + (s.childrenOf.get(type.id) ?? []).reduce((sum, c) => sum + countRemarks(c, s), 0)
}

// Liść drzewa: usterka, którą kontroler może dodać; po dodaniu pokazuje tryb, ilość i procent.
function DefectLeaf({ type, s }: { type: DefectType; s: Shared }) {
  const remark = s.remarks.find((r) => r.defectTypeId === type.id)
  const tolerance = s.tolerances.find((t) => t.defectTypeId === type.id)?.tolerance ?? type.tolerance
  const percent = remark
    ? remarkPercent(remark.mode, remark.mode === 'Presence' ? 0 : (toNumber(remark.raw) ?? 0), s.sample)
    : 0

  const update = (patch: Partial<DraftRemark>) =>
    s.onRemarks(s.remarks.map((r) => (r.defectTypeId === type.id ? { ...r, ...patch } : r)))
  const add = () =>
    s.onRemarks([
      ...s.remarks,
      { key: `new-${type.id}`, defectTypeId: type.id, fieldId: null, mode: 'PieceCount', raw: '' },
    ])
  const remove = () => s.onRemarks(s.remarks.filter((r) => r.defectTypeId !== type.id))

  return (
    <View style={styles.leaf}>
      <View style={styles.head}>
        <Text style={styles.name}>{type.name}</Text>
        <Text style={styles.hint}>tolerance {tolerance}%</Text>
      </View>
      {remark ? (
        <View style={styles.body}>
          <Chips options={modeOptions} selected={remark.mode} onSelect={(mode) => update({ mode })} disabled={!s.editable} />
          {remark.mode !== 'Presence' && (
            <TextInput
              style={styles.input}
              value={remark.raw}
              onChangeText={(raw) => update({ raw })}
              editable={s.editable}
              keyboardType="decimal-pad"
              placeholder="Amount"
              placeholderTextColor={colors.muted}
            />
          )}
          <View style={styles.head}>
            {remark.mode !== 'Presence' && (
              <Text style={[styles.percent, percent > tolerance && { color: colors.bad }]}>{percent}%</Text>
            )}
            {s.editable && (
              <Pressable onPress={remove}>
                <Text style={styles.remove}>Remove</Text>
              </Pressable>
            )}
          </View>
        </View>
      ) : (
        s.editable && (
          <Pressable onPress={add}>
            <Text style={styles.add}>+ Add</Text>
          </Pressable>
        )
      )}
    </View>
  )
}

// Gałąź drzewa: węzeł z potomkami rozwija się (jak w podglądzie na webie), liść jest usterką do wpisania.
function DefectBranch({ type, s }: { type: DefectType; s: Shared }) {
  const children = s.childrenOf.get(type.id) ?? []
  const count = countRemarks(type, s)
  const [open, setOpen] = useState(count > 0)

  if (children.length === 0) return <DefectLeaf type={type} s={s} />

  return (
    <View>
      <Pressable style={styles.branchHead} onPress={() => setOpen(!open)}>
        <Feather name={open ? 'chevron-down' : 'chevron-right'} size={18} color={colors.muted} />
        <Text style={styles.branchName}>{type.name}</Text>
        {count > 0 && (
          <View style={styles.badge}>
            <Text style={styles.badgeText}>{count}</Text>
          </View>
        )}
      </Pressable>
      {open && (
        <View style={styles.children}>
          {children.map((c) => (
            <DefectBranch key={c.id} type={c} s={s} />
          ))}
        </View>
      )}
    </View>
  )
}

type Props = Omit<Shared, 'childrenOf'> & {
  group: FormModuleDefect
  defectTypes: DefectType[]
}

// Grupa usterek w module: tytuł to wybrany węzeł drzewa, pod nim jego poddrzewo.
export default function DefectGroup({ group, defectTypes, ...rest }: Props) {
  const childrenOf = new Map<string, DefectType[]>()
  for (const d of defectTypes) {
    if (d.parentId) childrenOf.set(d.parentId, [...(childrenOf.get(d.parentId) ?? []), d])
  }
  const type = defectTypes.find((d) => d.id === group.defectTypeId)
  if (!type) return null

  const s: Shared = { childrenOf, ...rest }
  const children = childrenOf.get(type.id) ?? []

  return (
    <View style={styles.root}>
      <Text style={styles.title}>{type.name}</Text>
      {children.length === 0 ? <DefectLeaf type={type} s={s} /> : children.map((c) => <DefectBranch key={c.id} type={c} s={s} />)}
    </View>
  )
}

const styles = StyleSheet.create({
  root: { gap: 6 },
  title: { fontSize: 14, fontWeight: '600', color: colors.ink },
  branchHead: { flexDirection: 'row', alignItems: 'center', gap: 4, paddingVertical: 8 },
  branchName: { fontSize: 14, color: colors.ink },
  badge: { backgroundColor: colors.accent, borderRadius: 999, minWidth: 20, paddingHorizontal: 6, alignItems: 'center' },
  badgeText: { fontSize: 11, color: colors.onDark, fontWeight: '600' },
  children: { marginLeft: 9, paddingLeft: 8, borderLeftWidth: 1, borderLeftColor: colors.line, gap: 6 },
  leaf: { borderWidth: 1, borderColor: colors.line, borderRadius: 12, backgroundColor: colors.surface, padding: 10, gap: 8 },
  head: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: 8 },
  name: { flex: 1, fontSize: 14, color: colors.ink },
  hint: { fontSize: 12, color: colors.muted },
  body: { gap: 8 },
  input: {
    minHeight: 40,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.bg,
    paddingHorizontal: 10,
    fontSize: 15,
    color: colors.ink,
  },
  percent: { fontSize: 15, fontWeight: '600', color: colors.ink },
  remove: { fontSize: 13, color: colors.bad },
  add: { fontSize: 14, fontWeight: '600', color: colors.accent },
})
