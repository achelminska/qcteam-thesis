import { useRouter } from 'expo-router'
import { useState } from 'react'
import { ActivityIndicator, FlatList, Pressable, StyleSheet, Text, TextInput, View } from 'react-native'
import Chips from '../../src/components/Chips'
import PrimaryButton from '../../src/components/PrimaryButton'
import Screen from '../../src/components/Screen'
import { useCreateInspection, useInspectionTypes, useProducts } from '../../src/queries'
import { colors } from '../../src/theme'
import { useDebouncedValue } from '../../src/useDebouncedValue'

// Początek inspekcji: wybór typu i produktu. Formularz składa API i zapisuje go w inspekcji.
export default function NewInspectionScreen() {
  const router = useRouter()
  const [typeId, setTypeId] = useState<string | null>(null)
  const [productId, setProductId] = useState<string | null>(null)
  const [search, setSearch] = useState('')

  const types = useInspectionTypes()
  const products = useProducts({ search: useDebouncedValue(search), includeInactive: false })
  const create = useCreateInspection()

  const start = () => {
    if (!typeId || !productId) return
    create.mutate(
      { inspectionTypeId: typeId, productId },
      { onSuccess: (inspection) => router.replace(`/inspection/${inspection.id}`) },
    )
  }

  const error = types.error?.message ?? products.error?.message ?? create.error?.message ?? null

  return (
    <Screen title="New inspection" onBack={() => router.back()}>
      <FlatList
        data={products.data ?? []}
        keyExtractor={(p) => p.id}
        contentContainerStyle={styles.list}
        keyboardShouldPersistTaps="handled"
        ListHeaderComponent={
          <View style={styles.header}>
            <Text style={styles.label}>Inspection type</Text>
            {types.isLoading ? (
              <ActivityIndicator color={colors.accent} />
            ) : (
              <Chips
                options={(types.data ?? []).map((t) => ({ value: t.id, label: t.name }))}
                selected={typeId}
                onSelect={setTypeId}
              />
            )}
            <Text style={styles.label}>Product</Text>
            <TextInput
              style={styles.input}
              placeholder="Search by name or article ID"
              placeholderTextColor={colors.muted}
              value={search}
              onChangeText={setSearch}
              autoCapitalize="none"
              autoCorrect={false}
            />
          </View>
        }
        renderItem={({ item }) => (
          <Pressable
            style={[styles.card, item.id === productId && styles.cardActive]}
            onPress={() => setProductId(item.id)}
          >
            <Text style={styles.name}>{item.name}</Text>
            <Text style={styles.article}>{item.articleId}</Text>
          </Pressable>
        )}
      />
      <View style={styles.footer}>
        {error && <Text style={styles.error}>{error}</Text>}
        <PrimaryButton label="Start inspection" onPress={start} disabled={!typeId || !productId} loading={create.isPending} />
      </View>
    </Screen>
  )
}

const styles = StyleSheet.create({
  list: { padding: 16, gap: 8 },
  header: { gap: 10, marginBottom: 4 },
  label: { fontSize: 13, fontWeight: '600', color: colors.muted },
  input: {
    minHeight: 40,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.surface,
    paddingHorizontal: 10,
    fontSize: 15,
    color: colors.ink,
  },
  card: { backgroundColor: colors.surface, borderWidth: 1, borderColor: colors.line, borderRadius: 14, padding: 12 },
  cardActive: { borderColor: colors.accent, backgroundColor: colors.accentSoft },
  name: { fontSize: 15, fontWeight: '600', color: colors.ink },
  article: { fontSize: 12, color: colors.muted, marginTop: 2 },
  footer: { padding: 16, gap: 8, borderTopWidth: 1, borderTopColor: colors.line, backgroundColor: colors.surface },
  error: { color: colors.bad, fontSize: 14 },
})
