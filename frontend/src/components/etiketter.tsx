import type { Prioritet, Status, Utfallsvärde } from '../api/typer'

/** Statusen som den heter i domänen – ingen egen översättningstabell i vyn. */
export function Statusetikett({ status }: { status: Status }) {
  return <span className={`etikett status-${status.toLowerCase()}`}>{status}</span>
}

export function Prioritetsetikett({ prioritet }: { prioritet: Prioritet }) {
  return <span className={`etikett prio-${prioritet.toLowerCase()}`}>{prioritet}</span>
}

const utfallstext: Record<Utfallsvärde, string> = {
  FelBekräftat: 'Fel bekräftat',
  IngetFelHittat: 'Inget fel hittat',
  KundeInteUtföra: 'Kunde inte utföra',
}

/**
 * Ett negativt utfall ska se lika normalt ut som ett positivt (05, vy 1).
 * Därför har `IngetFelHittat` ingen röd färg – det är ett svar, inte ett fel.
 */
export function Utfallsetikett({ utfall }: { utfall: Utfallsvärde }) {
  return <span className={`etikett utfall-${utfall.toLowerCase()}`}>{utfallstext[utfall]}</span>
}

export function utfallsNamn(utfall: Utfallsvärde) {
  return utfallstext[utfall]
}

/** Försenat är ett eget tillstånd, inte en status (docs/04, AK-05.3). */
export function Förseningsetikett() {
  return <span className="etikett forsenat">Försenat</span>
}
