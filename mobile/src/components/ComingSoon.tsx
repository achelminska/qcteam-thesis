import { Feather } from '@expo/vector-icons'
import { StyleSheet, Text, View } from 'react-native'
import { colors } from '../theme'

type Props = { icon: keyof typeof Feather.glyphMap; title: string; hint: string }

// Pusty stan dla widoków, których jeszcze nie ma.
export default function ComingSoon({ icon, title, hint }: Props) {
  return (
    <View style={styles.root}>
      <View style={styles.circle}>
        <Feather name={icon} size={22} color={colors.muted} />
      </View>
      <Text style={styles.title}>{title}</Text>
      <Text style={styles.hint}>{hint}</Text>
    </View>
  )
}

const styles = StyleSheet.create({
  root: { flex: 1, alignItems: 'center', justifyContent: 'center', paddingHorizontal: 32 },
  circle: {
    width: 56,
    height: 56,
    borderRadius: 28,
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: colors.surface,
    borderWidth: 1,
    borderColor: colors.line,
    marginBottom: 12,
  },
  title: { fontSize: 15, fontWeight: '600', color: colors.ink, marginBottom: 4 },
  hint: { fontSize: 14, color: colors.muted, textAlign: 'center' },
})
