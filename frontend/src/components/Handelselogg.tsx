import { useState } from 'react'
import { api } from '../api/klient'
import { useHämta } from '../api/useHamta'
import { Hämtat } from './tillstand'
import { visaDatumTid } from './format'

const händelsetext: Record<string, string> = {
  Skapat: 'Skapat',
  Publicerat: 'Publicerat och routat',
  Kvitterat: 'Kvitterat av verkstaden',
  Tilldelat: 'Tilldelat tekniker',
  Omtilldelat: 'Omtilldelat till annan tekniker',
  UtfallRegistrerat: 'Utfall registrerat',
  Återsänt: 'Återsänt till analytikern',
  Omroutat: 'Omroutat till annan verkstad',
  MottagareÅsidosatt: 'Mottagaren åsidosatt',
}

/**
 * US-14: en oföränderlig händelselogg per råd. Det finns ingen knapp för att
 * redigera eller radera en rad, och det är inte en utelämnad funktion – API:t
 * har ingen `PUT` eller `DELETE` på händelser (AK-14.2). En rättelse blir en
 * ny händelse, och den ursprungliga står kvar.
 */
export function Händelselogg({ id }: { id: string }) {
  const [öppen, setÖppen] = useState(false)
  const händelser = useHämta(() => (öppen ? api.händelser(id) : Promise.resolve([])), [id, öppen])

  return (
    <section className="kort logg">
      <button
        type="button"
        className="loggknapp"
        aria-expanded={öppen}
        onClick={() => setÖppen(!öppen)}
      >
        <span>{öppen ? '▾' : '▸'}</span> Händelselogg
        <span className="dampad liten">vem som gjorde vad och när</span>
      </button>

      {öppen && (
        <Hämtat tillstånd={händelser} tomText="Inga händelser.">
          {(rader) => (
            <ol className="handelser">
              {rader.map((h, index) => (
                <li key={h.timestamp + index}>
                  <time dateTime={h.timestamp}>{visaDatumTid(h.timestamp)}</time>
                  <strong>{händelsetext[h.eventType] ?? h.eventType}</strong>
                  {h.payload && h.payload !== '{}' && <span className="nyttolast">{h.payload}</span>}
                </li>
              ))}
            </ol>
          )}
        </Hämtat>
      )}
    </section>
  )
}
