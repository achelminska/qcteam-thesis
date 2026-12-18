import { Pressable, StyleSheet, Text, View } from 'react-native'
import Screen from '../../src/components/Screen'
import { useAuth } from '../../src/auth'
import { colors } from '../../src/theme'

export default function MenuScreen() {
  const { user, logout } = useAuth()

  const initials = (user?.name ?? '?')
    .split(' ')
    .map((part) => part[0])
    .join('')
    .slice(0, 2)

  return (
    <Screen title="Menu">
      <View style={styles.content}>
        <View style={styles.card}>
          <View style={styles.avatar}>
            <Text style={styles.avatarText}>{initials}</Text>
          </View>
          <View style={styles.info}>
            <Text style={styles.name}>{user?.name ?? '—'}</Text>
            {user && <Text style={styles.role}>{user.role}</Text>}
          </View>
        </View>

        <Pressable onPress={logout} style={styles.logout}>
          <Text style={styles.logoutText}>Wyloguj</Text>
        </Pressable>
      </View>
    </Screen>
  )
}

const styles = StyleSheet.create({
  content: { padding: 16, gap: 12 },
  card: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 12,
    backgroundColor: colors.surface,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 16,
    padding: 16,
  },
  avatar: {
    width: 40,
    height: 40,
    borderRadius: 20,
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: colors.accentSoft,
  },
  avatarText: { color: colors.accent, fontSize: 13, fontWeight: '600' },
  info: { flex: 1 },
  name: { fontSize: 15, fontWeight: '600', color: colors.ink },
  role: { fontSize: 12, color: colors.muted, marginTop: 2 },
  logout: {
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 12,
    paddingVertical: 12,
    alignItems: 'center',
    backgroundColor: colors.surface,
  },
  logoutText: { color: colors.ink, fontSize: 14, fontWeight: '500' },
})
