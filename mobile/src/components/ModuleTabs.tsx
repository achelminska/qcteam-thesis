import { Pressable, ScrollView, StyleSheet, Text } from 'react-native'
import { colors } from '../theme'

export type ModuleTab = { id: string; name: string }

type Props = { tabs: ModuleTab[]; activeId: string; onSelect: (id: string) => void }

// Zakładki modułów u góry formularza (jak ModuleTabs w podglądzie na webie).
export default function ModuleTabs({ tabs, activeId, onSelect }: Props) {
  return (
    <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={styles.bar} style={styles.wrap}>
      {tabs.map((t) => {
        const active = t.id === activeId
        return (
          <Pressable key={t.id} onPress={() => onSelect(t.id)} style={[styles.tab, active && styles.tabActive]}>
            <Text style={[styles.text, active && styles.textActive]}>{t.name}</Text>
          </Pressable>
        )
      })}
    </ScrollView>
  )
}

const styles = StyleSheet.create({
  wrap: {
    flexGrow: 0,
    borderBottomWidth: 1,
    borderBottomColor: colors.line,
    backgroundColor: colors.surface,
  },
  bar: { padding: 8, gap: 6 },
  tab: { borderRadius: 10, paddingHorizontal: 14, paddingVertical: 8 },
  tabActive: { backgroundColor: colors.ink },
  text: { fontSize: 14, color: colors.muted },
  textActive: { color: colors.onDark, fontWeight: '600' },
})
