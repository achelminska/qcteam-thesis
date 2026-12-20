import { Feather } from '@expo/vector-icons'
import { Tabs } from 'expo-router'
import { colors } from '../../src/theme'

type IconName = keyof typeof Feather.glyphMap

// Dolny pasek jak w prototypie: Dashboard, Products, Inspections, Menu.
const tabs: { name: string; title: string; icon: IconName }[] = [
  { name: 'index', title: 'Dashboard', icon: 'home' },
  { name: 'products', title: 'Products', icon: 'package' },
  { name: 'inspections', title: 'Inspections', icon: 'clipboard' },
  { name: 'menu', title: 'Menu', icon: 'menu' },
]

export default function TabsLayout() {
  return (
    <Tabs
      screenOptions={{
        headerShown: false,
        tabBarActiveTintColor: colors.accent,
        tabBarInactiveTintColor: colors.muted,
        tabBarStyle: { backgroundColor: colors.surface, borderTopColor: colors.line },
        tabBarLabelStyle: { fontSize: 10, fontWeight: '500' },
      }}
    >
      {tabs.map(({ name, title, icon }) => (
        <Tabs.Screen
          key={name}
          name={name}
          options={{
            title,
            tabBarIcon: ({ focused, size }) => (
              <Feather name={icon} size={size - 3} color={focused ? colors.accent : colors.muted} />
            ),
          }}
        />
      ))}
    </Tabs>
  )
}
