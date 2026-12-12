import { useState } from 'react'
import { ApiFel } from '../api/klient'

/**
 * AK-06.3: en retur utan kommentar avbryts. Regeln bor i statusmaskinen –
 * `Advisory.Return` kastar på tom kommentar – och den här dialogen upprepar
 * den så att chefen slipper ett serversvar för något gränssnittet redan vet.
 *
 * Knappen är avstängd tills det står något, men det är inte skyddet: ett
 * direkt API-anrop med tom kommentar nekas likadant.
 */
export function AtersandDialog({
  rubrik,
  avbryt,
  skicka,
}: {
  rubrik: string
  avbryt: () => void
  skicka: (kommentar: string) => Promise<void>
}) {
  const [kommentar, setKommentar] = useState('')
  const [fel, setFel] = useState<string | null>(null)
  const [sparar, setSparar] = useState(false)

  async function bekräfta() {
    setFel(null)
    setSparar(true)

    try {
      await skicka(kommentar.trim())
    } catch (e: unknown) {
      setFel(e instanceof ApiFel ? e.message : 'Det gick inte att återsända rådet.')
      setSparar(false)
    }
  }

  return (
    <div className="overlagg" role="dialog" aria-modal="true" aria-labelledby="atersand-rubrik">
      <div className="kort dialog">
        <h2 id="atersand-rubrik">Återsänd till analytikern</h2>
        <p className="dampad">{rubrik}</p>

        <label htmlFor="kommentar">Varför hör rådet inte hemma hos er?</label>
        <textarea
          id="kommentar"
          rows={4}
          value={kommentar}
          placeholder="Till exempel: motorn servas av verkstaden i Rostock sedan ägarbytet."
          onChange={(e) => setKommentar(e.target.value)}
        />

        <p className="dampad liten">
          Rådet stängs inte – det går tillbaka till analytikern med sin historik kvar och kan
          routas om. En eventuell teknikertilldelning tas bort och loggas (AK-06.5).
        </p>

        {fel && (
          <div className="tillstand fel" role="alert">
            <span>{fel}</span>
          </div>
        )}

        <div className="dialogknappar">
          <button type="button" className="knapp" onClick={avbryt} disabled={sparar}>
            Avbryt
          </button>
          <button
            type="button"
            className="knapp primar"
            onClick={bekräfta}
            disabled={sparar || kommentar.trim().length === 0}
          >
            {sparar ? 'Återsänder…' : 'Återsänd'}
          </button>
        </div>
      </div>
    </div>
  )
}
