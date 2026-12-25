import { useLocalSearchParams, useRouter } from 'expo-router'
import { useEffect, useState } from 'react'
import { ActivityIndicator, KeyboardAvoidingView, Platform, ScrollView, StyleSheet, Text, TextInput, View } from 'react-native'
import ModuleTabs from '../../src/components/ModuleTabs'
import PrimaryButton from '../../src/components/PrimaryButton'
import Screen from '../../src/components/Screen'
import DefectGroup from '../../src/inspection/DefectList'
import { autoRemarks, draftFrom, toRequest, type Draft } from '../../src/inspection/draft'
import FieldInput from '../../src/inspection/FieldInput'
import { moduleItems } from '../../src/inspection/moduleItems'
import SummaryPanel from '../../src/inspection/SummaryPanel'
import {
  useCompleteInspection,
  useDefectTypes,
  useInspection,
  useInspectionTypes,
  useSaveInspection,
} from '../../src/queries'
import { colors } from '../../src/theme'
import type { InspectionResult } from '../../src/types'

const summaryTabId = 'summary'
const emptyAnswer = { text: '', measurements: [] as string[] }

export default function InspectionScreen() {
  const { id } = useLocalSearchParams<{ id: string }>()
  const router = useRouter()

  const inspectionQuery = useInspection(id)
  const typesQuery = useInspectionTypes()
  const defectsQuery = useDefectTypes()
  const save = useSaveInspection(id)
  const complete = useCompleteInspection(id)

  const [draft, setDraft] = useState<Draft | null>(null)
  const [finishing, setFinishing] = useState(false)
  const [activeTab, setActiveTab] = useState<string | null>(null)
  const [result, setResult] = useState<InspectionResult | null>(null)
  const [reason, setReason] = useState<string | null>(null)

  const inspection = inspectionQuery.data

  // Szkic ustawiamy raz, po pierwszym pobraniu inspekcji; potem edytuje go użytkownik.
  useEffect(() => {
    if (inspection && draft === null) setDraft(draftFrom(inspection))
  }, [inspection, draft])

  const back = () => router.replace('/(tabs)/inspections')

  if (!inspection || !draft) {
    return (
      <Screen title="Inspection" onBack={back}>
        <View style={styles.center}>
          {inspectionQuery.error ? (
            <Text style={styles.error}>{inspectionQuery.error.message}</Text>
          ) : (
            <ActivityIndicator color={colors.accent} />
          )}
        </View>
      </Screen>
    )
  }

  const editable = inspection.status === 'Draft'
  const type = typesQuery.data?.find((t) => t.id === inspection.inspectionTypeId)
  const needsResult = type !== undefined && !type.autoAccept
  const needsReason = type !== undefined && type.reasonMode !== 'None' && type.reasons.length > 0
  const error = save.error?.message ?? complete.error?.message ?? null
  const fieldLabels = new Map(inspection.form.modules.flatMap((m) => m.fields.map((f) => [f.id, f.label])))

  // Zakładki: moduły formularza, a na końcu Summary, jeśli typ inspekcji ma krok podsumowania.
  const hasSummaryStep = type?.hasSummaryStep ?? false
  const modules = [...inspection.form.modules].sort((a, b) => a.sortOrder - b.sortOrder)
  const tabs = [
    ...modules.map((m) => ({ id: m.id, name: m.name })),
    ...(hasSummaryStep ? [{ id: summaryTabId, name: 'Summary' }] : []),
  ]
  const active = tabs.find((t) => t.id === activeTab) ?? tabs[0]
  const activeModule = modules.find((m) => m.id === active?.id)
  // Bez kroku podsumowania panel z komentarzem i wynikiem pojawia się po naciśnięciu Finish.
  const showSummary = hasSummaryStep ? active?.id === summaryTabId : finishing || !editable
  const completing = hasSummaryStep ? showSummary && editable : finishing

  const finish = async () => {
    await save.mutateAsync(toRequest(draft))
    await complete.mutateAsync({ result, finishReason: reason })
    setFinishing(false)
  }


  const canFinish = (!needsResult || result !== null) && (type?.reasonMode !== 'Required' || reason !== null || !needsReason)

  return (
    <Screen title={inspection.productName} onBack={back}>
      <KeyboardAvoidingView style={styles.flex} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
        {tabs.length > 0 && <ModuleTabs tabs={tabs} activeId={active.id} onSelect={setActiveTab} />}
        <ScrollView contentContainerStyle={styles.content} keyboardShouldPersistTaps="handled">
          <Text style={styles.meta}>
            {inspection.inspectionTypeName} · {inspection.status === 'Completed' ? inspection.result : inspection.status}
          </Text>
          {inspection.finishReason && <Text style={styles.meta}>Reason: {inspection.finishReason}</Text>}
          {inspection.status === 'Completed' && inspection.missingRequired.length > 0 && (
            <Text style={styles.warn}>
              Missing required: {inspection.missingRequired.map((f) => fieldLabels.get(f) ?? f).join(', ')}
            </Text>
          )}

          <View style={styles.block}>
            <Text style={styles.label}>Purchase order</Text>
            <TextInput
              style={styles.input}
              value={draft.purchaseOrder}
              onChangeText={(purchaseOrder) => setDraft({ ...draft, purchaseOrder })}
              editable={editable}
              autoCapitalize="characters"
              autoCorrect={false}
            />
          </View>

          {activeModule && (
            <View style={styles.module}>
              <Text style={styles.moduleTitle}>{activeModule.name}</Text>
              {moduleItems(activeModule).map((item) =>
                item.kind === 'field' ? (
                  <FieldInput
                    key={item.id}
                    inspectionId={inspection.id}
                    photos={inspection.photos}
                    pallets={draft.pallets}
                    field={item.field}
                    answer={draft.answers[item.field.id] ?? emptyAnswer}
                    sample={draft.sample}
                    editable={editable}
                    onAnswer={(answer) =>
                      setDraft({ ...draft, answers: { ...draft.answers, [item.field.id]: answer } })
                    }
                    onSample={(sample) => setDraft({ ...draft, sample })}
                    onPallets={(pallets) => setDraft({ ...draft, pallets })}
                  />
                ) : (
                  <DefectGroup
                    key={item.id}
                    group={item.group}
                    defectTypes={defectsQuery.data ?? []}
                    tolerances={inspection.form.tolerances}
                    remarks={draft.remarks}
                    sample={draft.sample}
                    editable={editable}
                    onRemarks={(remarks) => setDraft({ ...draft, remarks })}
                  />
                ),
              )}
            </View>
          )}

          {showSummary && (
            <SummaryPanel
              draft={draft}
              autoRemarks={autoRemarks(inspection.form, draft)}
              defectTypes={defectsQuery.data ?? []}
              tolerances={inspection.form.tolerances}
              type={type}
              editable={editable}
              finishing={completing}
              result={result}
              reason={reason}
              onResult={setResult}
              onReason={setReason}
              onComment={(comment) => setDraft({ ...draft, comment })}
            />
          )}
        </ScrollView>

        {editable && (
          <View style={styles.footer}>
            {error && <Text style={styles.error}>{error}</Text>}
            {completing ? (
              <View style={styles.row}>
                <View style={styles.flex}>
                  <PrimaryButton
                    label="Back"
                    secondary
                    onPress={() => (hasSummaryStep ? setActiveTab(tabs[0].id) : setFinishing(false))}
                  />
                </View>
                <View style={styles.flex}>
                  <PrimaryButton
                    label="Complete"
                    onPress={finish}
                    disabled={!canFinish}
                    loading={save.isPending || complete.isPending}
                  />
                </View>
              </View>
            ) : (
              <View style={styles.row}>
                <View style={styles.flex}>
                  <PrimaryButton
                    label="Save draft"
                    secondary
                    onPress={() => save.mutate(toRequest(draft))}
                    loading={save.isPending}
                  />
                </View>
                <View style={styles.flex}>
                  <PrimaryButton
                    label="Finish"
                    onPress={() => (hasSummaryStep ? setActiveTab(summaryTabId) : setFinishing(true))}
                  />
                </View>
              </View>
            )}
          </View>
        )}
      </KeyboardAvoidingView>
    </Screen>
  )
}

const styles = StyleSheet.create({
  flex: { flex: 1 },
  center: { flex: 1, alignItems: 'center', justifyContent: 'center', padding: 24 },
  content: { padding: 16, gap: 16 },
  meta: { fontSize: 13, color: colors.muted },
  warn: { fontSize: 13, color: colors.warn },
  error: { fontSize: 14, color: colors.bad },
  block: { gap: 6 },
  label: { fontSize: 14, fontWeight: '600', color: colors.ink },
  input: {
    minHeight: 42,
    borderWidth: 1,
    borderColor: colors.line,
    borderRadius: 10,
    backgroundColor: colors.surface,
    paddingHorizontal: 10,
    fontSize: 15,
    color: colors.ink,
  },
  multiline: { minHeight: 80, paddingTop: 10, textAlignVertical: 'top' },
  module: { gap: 14, backgroundColor: colors.surface, borderWidth: 1, borderColor: colors.line, borderRadius: 16, padding: 14 },
  moduleTitle: { fontSize: 16, fontWeight: '700', color: colors.ink },
  footer: { padding: 16, gap: 8, borderTopWidth: 1, borderTopColor: colors.line, backgroundColor: colors.surface },
  row: { flexDirection: 'row', gap: 10 },
})
