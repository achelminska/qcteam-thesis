import { Feather } from '@expo/vector-icons'
import type { ReactNode } from 'react'
import { Pressable, StyleSheet, Text, View } from 'react-native'
import { SafeAreaView } from 'react-native-safe-area-context'
import { colors } from '../theme'

// Wspólna rama ekranu: pasek z tytułem u góry (jak TopBar w prototypie) i treść pod spodem.
export default function Screen({ title, onBack, children }: { title: string; onBack?: () => void; children: ReactNode }) {
  return (
    <SafeAreaView style={styles.root} edges={['top']}>
      <View style={styles.topBar}>
        {onBack && (
          <Pressable onPress={onBack} hitSlop={10} accessibilityLabel="Back">
            <Feather name="chevron-left" size={22} color={colors.ink} />
          </Pressable>
        )}
        <Text style={styles.title}>{title}</Text>
      </View>
      <View style={styles.body}>{children}</View>
    </SafeAreaView>
  )
}

const styles = StyleSheet.create({
  root: { flex: 1, backgroundColor: colors.surface },
  topBar: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    paddingHorizontal: 16,
    paddingTop: 8,
    paddingBottom: 12,
    borderBottomWidth: 1,
    borderBottomColor: colors.line,
  },
  title: { fontSize: 16, fontWeight: '600', color: colors.ink },
  body: { flex: 1, backgroundColor: colors.bg },
})
