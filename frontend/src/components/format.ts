const datumtid = new Intl.DateTimeFormat('sv-SE', {
  dateStyle: 'short',
  timeStyle: 'short',
})

const datum = new Intl.DateTimeFormat('sv-SE', { dateStyle: 'short' })

export const visaDatumTid = (iso: string | null) => (iso ? datumtid.format(new Date(iso)) : '–')

export const visaDatum = (iso: string | null) => (iso ? datum.format(new Date(iso)) : '–')

/**
 * Tom nämnare ger "–", inte "0 %". Ingen data är inte samma sak som ett
 * dåligt resultat – samma regel som i AdvisoryMetrics.OutcomeRate.
 */
export const visaProcent = (andel: number | null) =>
  andel === null ? '–' : `${Math.round(andel * 100)} %`

export const visaTimmar = (timmar: number) =>
  `${timmar.toLocaleString('sv-SE', { maximumFractionDigits: 1 })} h`

/** Hur lång tid kvar till förfallodatumet, eller hur länge sedan det passerades. */
export function tidTillFörfall(dueDate: string | null): string {
  if (!dueDate) return '–'

  const timmar = Math.round((new Date(dueDate).getTime() - Date.now()) / 3_600_000)

  if (timmar < 0) return `${Math.abs(timmar)} h sedan`
  if (timmar < 48) return `om ${timmar} h`
  return `om ${Math.round(timmar / 24)} dygn`
}
