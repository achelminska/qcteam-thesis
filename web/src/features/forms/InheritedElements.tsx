import { useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '../../lib/api'
import Button from '../../components/Button'
import { moduleItems } from './moduleItems'
import { useDefectOptions } from './defects'
import { setRequired, toggleHidden } from './overrides'
import { formTemplatesKey } from './queries'
import { fieldTypeLabel, type FormModule, type FormTemplate, type FormTemplateOverrides } from './types'

type Props = {
  template: FormTemplate
  // Formularz z warstw wyżej (bez tej warstwy): to, co warstwa dziedziczy.
  inherited: FormModule[]
  onError: (message: string | null) => void
  // Dołożenie własnego pola do odziedziczonego modułu.
  onAddField: (moduleId: string) => void
}

// Elementy z warstw wyżej. Warstwa nie zmienia ich w tamtych szablonach, tylko zapisuje u siebie nadpisania
// (ukrycie, "Required"), więc inne produkty i kategorie nic na tym nie tracą.
export default function InheritedElements({ template, inherited, onError, onAddField }: Props) {
  const queryClient = useQueryClient()
  const { labelOf } = useDefectOptions()
  const { overrides } = template

  const save = useMutation({
    mutationFn: (next: FormTemplateOverrides) =>
      api(`/form-templates/${template.id}/overrides`, { method: 'PUT', body: JSON.stringify(next) }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: formTemplatesKey }),
    onError: (e) => onError(e.message),
  })

  const apply = (next: FormTemplateOverrides) => {
    onError(null)
    save.mutate(next)
  }

  const hiddenButton = (id: string) => (
    <Button variant="link" type="button" disabled={save.isPending} onClick={() => apply(toggleHidden(overrides, id))}>
      {overrides.hidden.includes(id) ? 'Show' : 'Hide'}
    </Button>
  )

  if (inherited.length === 0) return <p className="text-muted">Nothing is inherited from the layers above.</p>

  return (
    <div className="space-y-4">
      {inherited.map((module) => {
        const moduleHidden = overrides.hidden.includes(module.id)

        return (
          <section key={module.id} className="rounded-2xl border border-line bg-surface p-5 shadow-lift">
            <div className="flex items-center justify-between gap-3">
              <h2 className={moduleHidden ? 'text-muted line-through' : ''}>{module.name}</h2>
              <span className="space-x-3 text-xs">
                {!moduleHidden && (
                  <Button variant="link" type="button" onClick={() => onAddField(module.id)}>
                    Add field
                  </Button>
                )}
                {hiddenButton(module.id)}
              </span>
            </div>
            <table className="mt-3 w-full text-left text-sm">
              <tbody>
                {moduleItems(module).map((row) => {
                  const hidden = moduleHidden || overrides.hidden.includes(row.id)
                  const muted = hidden ? 'text-muted line-through' : ''

                  if (row.kind === 'defect') {
                    return (
                      <tr key={row.id} className="border-t border-line">
                        <td className={`py-2 font-medium ${muted}`}>{labelOf(row.group.defectTypeId)}</td>
                        <td className="py-2 text-muted">Defect group</td>
                        <td />
                        <td className="py-2 text-right text-xs">{!moduleHidden && hiddenButton(row.id)}</td>
                      </tr>
                    )
                  }

                  const field = row.field
                  const required = overrides.fields[field.id]?.required ?? field.required

                  return (
                    <tr key={row.id} className="border-t border-line">
                      <td className={`py-2 font-medium ${muted}`}>{field.label}</td>
                      <td className="py-2 text-muted">{fieldTypeLabel(field.type)}</td>
                      <td className="py-2">
                        {field.type !== 'ProductInfo' && !hidden && (
                          <label className="flex items-center gap-2">
                            <input
                              type="checkbox"
                              checked={required}
                              disabled={save.isPending}
                              onChange={(e) => apply(setRequired(overrides, field.id, e.target.checked, field.required))}
                            />
                            Required
                          </label>
                        )}
                      </td>
                      <td className="py-2 text-right text-xs">{!moduleHidden && hiddenButton(field.id)}</td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </section>
        )
      })}
    </div>
  )
}

