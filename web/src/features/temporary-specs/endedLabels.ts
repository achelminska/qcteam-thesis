// Wspólne dla zakładki produktu i strony Temporary specs.
export const endedLabels = { Expired: 'Expired', Replaced: 'Replaced', Cleared: 'Ended manually' } as const

export const formatDate = (iso: string) => new Date(iso).toLocaleString('en-GB', { dateStyle: 'medium', timeStyle: 'short' })
