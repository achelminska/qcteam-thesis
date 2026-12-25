// Data i godzina z API (UTC) w czasie lokalnym przeglądarki, np. "25 Dec 2026, 22:40".
export const formatDate = (iso: string) => new Date(iso).toLocaleString('en-GB', { dateStyle: 'medium', timeStyle: 'short' })
