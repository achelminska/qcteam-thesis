import { Feather } from '@expo/vector-icons'
import { useRouter } from 'expo-router'
import { ActivityIndicator, Alert, FlatList, Pressable, StyleSheet, Text, View } from 'react-native'
import PrimaryButton from '../../src/components/PrimaryButton'
import Screen from '../../src/components/Screen'
import { useDeleteInspection, useInspections } from '../../src/queries'
import { colors } from '../../src/theme'
import type { InspectionSummary } from '../../src/types'

// Napis i kolor znaczka: szkic, przyjęta, odrzucona albo anulowana.
function badge(i: InspectionSummary) {
  if (i.status === 'Draft') return { label: 'Draft', color: colors.warn, bg: colors.bg }
  if (i.status === 'Cancelled') return { label: 'Cancelled', color: colors.muted, bg: colors.bg }
  return i.result === 'Accepted'
    ? { label: 'Accepted', color: colors.ok, bg: colors.okSoft }
    : { label: 'Rejected', color: colors.bad, bg: colors.badSoft }
}

export default function InspectionsScreen() {
  const router = useRouter()
  const query = useInspections()
  const remove = useDeleteInspection()
  const inspections = query.data ?? []
  const error = query.error?.message ?? remove.error?.message ?? null

  // Szkic usuwamy po potwierdzeniu; to usunięcie miękkie, ale z poziomu aplikacji nie da się go cofnąć.
  const confirmDelete = (i: InspectionSummary) =>
    Alert.alert('Delete draft?', `${i.productName} · ${i.inspectionTypeName}`, [
      { text: 'Cancel', style: 'cancel' },
      { text: 'Delete', style: 'destructive', onPress: () => remove.mutate(i.id) },
    ])

  return (
    <Screen title="Inspections">
      <View style={styles.actions}>
        <PrimaryButton label="New inspection" onPress={() => router.push('/inspection/new')} />
      </View>

      {error && <Text style={styles.error}>{error}</Text>}

      <FlatList
        data={inspections}
        keyExtractor={(i) => i.id}
        contentContainerStyle={styles.list}
        refreshing={query.isRefetching}
        onRefresh={() => query.refetch()}
        ListHeaderComponent={query.isLoading ? <ActivityIndicator color={colors.accent} /> : undefined}
        ListEmptyComponent={!query.isLoading && !query.error ? <Text style={styles.empty}>No inspections yet.</Text> : undefined}
        renderItem={({ item }) => {
          const b = badge(item)
          return (
            <Pressable style={styles.card} onPress={() => router.push(`/inspection/${item.id}`)}>
              <View style={styles.row}>
                <Text style={styles.name}>{item.productName}</Text>
                <View style={styles.right}>
                  <View style={[styles.chip, { backgroundColor: b.bg }]}>
                    <Text style={[styles.chipText, { color: b.color }]}>{b.label}</Text>
                  </View>
                  {item.status === 'Draft' && (
                    <Pressable onPress={() => confirmDelete(item)} hitSlop={10} accessibilityLabel="Delete draft">
                      <Feather name="trash-2" size={18} color={colors.bad} />
                    </Pressable>
                  )}
                </View>
              </View>
              <Text style={styles.meta}>
                {item.inspectionTypeName} · {new Date(item.startedAt).toLocaleString()}
              </Text>
            </Pressable>
          )
        }}
      />
    </Screen>
  )
}

const styles = StyleSheet.create({
  actions: { paddingHorizontal: 16, paddingTop: 12 },
  error: { color: colors.bad, fontSize: 14, paddingHorizontal: 16, paddingTop: 8 },
  list: { padding: 16, gap: 10 },
  empty: { textAlign: 'center', color: colors.muted, paddingVertical: 24 },
  card: { backgroundColor: colors.surface, borderWidth: 1, borderColor: colors.line, borderRadius: 16, padding: 14 },
  row: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: 8 },
  name: { flex: 1, fontSize: 15, fontWeight: '600', color: colors.ink },
  meta: { fontSize: 12, color: colors.muted, marginTop: 4 },
  right: { flexDirection: 'row', alignItems: 'center', gap: 12 },
  chip: { borderRadius: 999, paddingHorizontal: 8, paddingVertical: 2 },
  chipText: { fontSize: 11 },
})
