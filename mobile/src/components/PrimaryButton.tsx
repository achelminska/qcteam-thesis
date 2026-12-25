import { ActivityIndicator, Pressable, StyleSheet, Text } from 'react-native'
import { colors } from '../theme'

type Props = { label: string; onPress: () => void; loading?: boolean; disabled?: boolean; secondary?: boolean }

export default function PrimaryButton({ label, onPress, loading, disabled, secondary }: Props) {
  const inactive = disabled || loading
  return (
    <Pressable
      onPress={onPress}
      disabled={inactive}
      style={[styles.button, secondary ? styles.secondary : styles.primary, inactive && styles.inactive]}
    >
      {loading ? (
        <ActivityIndicator color={secondary ? colors.accent : colors.onDark} />
      ) : (
        <Text style={[styles.label, secondary && { color: colors.accent }]}>{label}</Text>
      )}
    </Pressable>
  )
}

const styles = StyleSheet.create({
  button: { minHeight: 46, borderRadius: 12, alignItems: 'center', justifyContent: 'center', paddingHorizontal: 16 },
  primary: { backgroundColor: colors.accent },
  secondary: { backgroundColor: colors.surface, borderWidth: 1, borderColor: colors.accent },
  inactive: { opacity: 0.5 },
  label: { fontSize: 15, fontWeight: '600', color: colors.onDark },
})
