import type { ReactNode } from 'react'
import { ApiFel } from '../api/klient'

/** NFR-1: en vy som hämtar data ska säga att den gör det. */
export function Laddar({ text = 'Hämtar…' }: { text?: string }) {
  return (
    <div className="tillstand" role="status" aria-live="polite">
      <span className="snurra" aria-hidden="true" />
      {text}
    </div>
  )
}

/**
 * Ett nekande ska se ut som ett nekande, inte som ett tekniskt fel. Det är
 * skillnaden mellan "du har inte behörighet" och "något gick sönder", och
 * missbruksberättelserna handlar om den första sorten.
 */
export function Felruta({ fel, laddaOm }: { fel: ApiFel; laddaOm?: () => void }) {
  const nekat = fel.ärBehörighetsfel

  return (
    <div className={`tillstand fel ${nekat ? 'nekat' : ''}`} role="alert">
      <strong>{nekat ? 'Nekad' : 'Det gick inte'}</strong>
      <span>{fel.message}</span>
      {fel.status > 0 && <code className="statuskod">HTTP {fel.status}</code>}
      {laddaOm && !nekat && (
        <button type="button" className="knapp liten" onClick={laddaOm}>
          Försök igen
        </button>
      )}
    </div>
  )
}

export function Tomt({ children }: { children: ReactNode }) {
  return <div className="tillstand tomt">{children}</div>
}

/**
 * Laddar, fel eller innehåll – i den ordningen, varje gång. En vy som visar
 * både "Hämtar…" och en tom lista har glömt ordningen.
 */
export function Hämtat<T>({
  tillstånd,
  tomText,
  children,
}: {
  tillstånd: { data: T | null; laddar: boolean; fel: ApiFel | null; laddaOm: () => void }
  tomText?: string
  children: (data: T) => ReactNode
}) {
  if (tillstånd.laddar) return <Laddar />
  if (tillstånd.fel) return <Felruta fel={tillstånd.fel} laddaOm={tillstånd.laddaOm} />
  if (tillstånd.data === null) return <Tomt>{tomText ?? 'Inget att visa.'}</Tomt>

  if (Array.isArray(tillstånd.data) && tillstånd.data.length === 0)
    return <Tomt>{tomText ?? 'Inget att visa.'}</Tomt>

  return <>{children(tillstånd.data)}</>
}
