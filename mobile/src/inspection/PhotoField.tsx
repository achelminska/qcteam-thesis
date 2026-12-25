import { Feather } from '@expo/vector-icons'
import { Image } from 'expo-image'
import * as ImagePicker from 'expo-image-picker'
import { useState } from 'react'
import { ActivityIndicator, Alert, Pressable, StyleSheet, Text, View } from 'react-native'
import { API_URL } from '../api'
import { useAuth } from '../auth'
import PrimaryButton from '../components/PrimaryButton'
import { useDeleteInspectionPhoto, useUploadInspectionPhoto } from '../queries'
import { colors } from '../theme'
import type { InspectionPhoto } from '../types'

type Props = {
  inspectionId: string
  fieldId: string
  photos: InspectionPhoto[]
  editable: boolean
}

// Jakość 0.5 trzyma zdjęcie z aparatu poniżej limitu API (5 MB).
const pickerOptions = { mediaTypes: ['images'] as ImagePicker.MediaType[], quality: 0.5 }

export default function PhotoField({ inspectionId, fieldId, photos, editable }: Props) {
  const { token } = useAuth()
  const upload = useUploadInspectionPhoto(inspectionId)
  const remove = useDeleteInspectionPhoto(inspectionId)
  const [permissionError, setPermissionError] = useState<string | null>(null)

  const send = async (result: ImagePicker.ImagePickerResult) => {
    const asset = result.canceled ? null : result.assets[0]
    if (asset) upload.mutate({ fieldId, uri: asset.uri, mimeType: asset.mimeType ?? 'image/jpeg' })
  }

  const takePhoto = async () => {
    const permission = await ImagePicker.requestCameraPermissionsAsync()
    if (!permission.granted) {
      setPermissionError('Allow camera access in the phone settings to take photos.')
      return
    }
    setPermissionError(null)
    await send(await ImagePicker.launchCameraAsync(pickerOptions))
  }

  const choosePhoto = async () => {
    setPermissionError(null)
    await send(await ImagePicker.launchImageLibraryAsync(pickerOptions))
  }

  const confirmDelete = (photo: InspectionPhoto) =>
    Alert.alert('Delete photo?', undefined, [
      { text: 'Cancel', style: 'cancel' },
      { text: 'Delete', style: 'destructive', onPress: () => remove.mutate(photo.id) },
    ])

  const mine = photos.filter((p) => p.fieldId === fieldId)
  const error = permissionError ?? upload.error?.message ?? remove.error?.message ?? null

  return (
    <View style={styles.root}>
      <View style={styles.grid}>
        {mine.map((photo) => (
          <View key={photo.id} style={styles.thumb}>
            {/* expo-image wysyła nagłówki z żądaniem; cacheKey po id zdjęcia, bo sam adres nie zależy od użytkownika */}
            <Image
              source={{
                uri: `${API_URL}${photo.thumbnailUrl}`,
                headers: { Authorization: `Bearer ${token}` },
                cacheKey: photo.id,
              }}
              contentFit="cover"
              style={styles.image}
            />
            {editable && (
              <Pressable style={styles.delete} hitSlop={6} onPress={() => confirmDelete(photo)}>
                <Feather name="trash-2" size={14} color={colors.onDark} />
              </Pressable>
            )}
          </View>
        ))}
        {upload.isPending && (
          <View style={[styles.thumb, styles.loading]}>
            <ActivityIndicator color={colors.accent} />
          </View>
        )}
        {mine.length === 0 && !upload.isPending && <Text style={styles.hint}>No photos.</Text>}
      </View>

      {editable && (
        <View style={styles.row}>
          <View style={styles.flex}>
            <PrimaryButton label="Take photo" secondary onPress={takePhoto} disabled={upload.isPending} />
          </View>
          <View style={styles.flex}>
            <PrimaryButton label="Choose from library" secondary onPress={choosePhoto} disabled={upload.isPending} />
          </View>
        </View>
      )}
      {error && <Text style={styles.error}>{error}</Text>}
    </View>
  )
}

const styles = StyleSheet.create({
  root: { gap: 8 },
  flex: { flex: 1 },
  row: { flexDirection: 'row', gap: 8 },
  grid: { flexDirection: 'row', flexWrap: 'wrap', gap: 8, alignItems: 'center' },
  thumb: { width: 96, height: 96, borderRadius: 10, overflow: 'hidden', backgroundColor: colors.bg },
  loading: { alignItems: 'center', justifyContent: 'center' },
  image: { width: '100%', height: '100%' },
  delete: {
    position: 'absolute',
    top: 4,
    right: 4,
    width: 24,
    height: 24,
    borderRadius: 12,
    backgroundColor: colors.bad,
    alignItems: 'center',
    justifyContent: 'center',
  },
  hint: { fontSize: 12, color: colors.muted },
  error: { fontSize: 13, color: colors.bad },
})
