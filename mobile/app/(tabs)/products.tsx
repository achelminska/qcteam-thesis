import { Feather } from '@expo/vector-icons'
import { useEffect, useState } from 'react'
import { ActivityIndicator, FlatList, StyleSheet, Switch, Text, TextInput, View } from 'react-native'
import Screen from '../../src/components/Screen'
import { api } from '../../src/api'
import { colors } from '../../src/theme'
import type { Product } from '../../src/types'

export default function ProductsScreen() {
  const [search, setSearch] = useState('')
  const [includeInactive, setIncludeInactive] = useState(false)
  const [products, setProducts] = useState<Product[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  // Zapytanie leci po 300 ms przerwy w pisaniu, żeby nie wołać API przy każdej literze.
  useEffect(() => {
    const controller = new AbortController()
    const timer = setTimeout(async () => {
      setLoading(true)
      setError(null)
      try {
        const query = new URLSearchParams({ includeInactive: String(includeInactive) })
        if (search.trim()) query.set('search', search.trim())
        setProducts(await api<Product[]>(`/products?${query}`, { signal: controller.signal }))
      } catch (e) {
        if (controller.signal.aborted) return
        setError(e instanceof Error ? e.message : 'Nie udało się pobrać produktów.')
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }, 300)

    return () => {
      clearTimeout(timer)
      controller.abort()
    }
  }, [search, includeInactive])

  return (
    <Screen title="Produkty">
      <View style={styles.filters}>
        <View style={styles.searchBox}>
          <Feather name="search" size={15} color={colors.muted} />
          <TextInput
            style={styles.searchInput}
            placeholder="Szukaj po nazwie lub numerze artykułu"
            placeholderTextColor={colors.muted}
            value={search}
            onChangeText={setSearch}
            autoCapitalize="none"
            autoCorrect={false}
            returnKeyType="search"
          />
        </View>
        <View style={styles.switchRow}>
          <Text style={styles.switchLabel}>Pokaż nieaktywne</Text>
          <Switch
            value={includeInactive}
            onValueChange={setIncludeInactive}
            trackColor={{ true: colors.accent }}
          />
        </View>
      </View>

      {error && <Text style={styles.error}>{error}</Text>}

      <FlatList
        data={products}
        keyExtractor={(p) => p.id}
        contentContainerStyle={styles.list}
        keyboardShouldPersistTaps="handled"
        ListHeaderComponent={loading ? <ActivityIndicator color={colors.accent} style={styles.loader} /> : undefined}
        ListEmptyComponent={!loading && !error ? <Text style={styles.empty}>Brak produktów.</Text> : undefined}
        renderItem={({ item }) => (
          <View style={styles.card}>
            <Text style={styles.name}>{item.name}</Text>
            <Text style={styles.article}>{item.articleId}</Text>
            <View style={styles.chips}>
              {item.isBio && (
                <View style={[styles.chip, { backgroundColor: colors.accentSoft }]}>
                  <Text style={[styles.chipText, { color: colors.accent }]}>Bio</Text>
                </View>
              )}
              <View style={[styles.chip, { backgroundColor: item.isActive ? colors.okSoft : colors.bg }]}>
                <Text style={[styles.chipText, { color: item.isActive ? colors.ok : colors.muted }]}>
                  {item.isActive ? 'Aktywny' : 'Nieaktywny'}
                </Text>
              </View>
            </View>
          </View>
        )}
      />
    </Screen>
  )
}

const styles = StyleSheet.create({
  filters: { paddingHorizontal: 16, paddingTop: 12, gap: 8 },
  searchBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.surface,
    paddingHorizontal: 10,
  },
  searchInput: { flex: 1, minHeight: 40, fontSize: 15, color: colors.ink },
  switchRow: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' },
  switchLabel: { fontSize: 14, color: colors.ink },
  error: { color: colors.bad, fontSize: 14, paddingHorizontal: 16, paddingTop: 8 },
  list: { padding: 16, gap: 10 },
  loader: { marginBottom: 8 },
  empty: { textAlign: 'center', color: colors.muted, paddingVertical: 24 },
  card: {
    backgroundColor: colors.surface,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 16,
    padding: 14,
  },
  name: { fontSize: 15, fontWeight: '600', color: colors.ink },
  article: { fontSize: 12, color: colors.muted, marginTop: 2 },
  chips: { flexDirection: 'row', gap: 6, marginTop: 8 },
  chip: { borderRadius: 999, paddingHorizontal: 8, paddingVertical: 2 },
  chipText: { fontSize: 11 },
})
