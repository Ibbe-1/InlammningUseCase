import { useState } from 'react'
import { api, ApiFel } from '../api/klient'
import { useHämta } from '../api/useHamta'
import type { Serviceråd, Utfallsvärde } from '../api/typer'
import { Felruta, Laddar, Tomt } from '../components/tillstand'
import { Förseningsetikett, Prioritetsetikett } from '../components/etiketter'
import { visaDatum } from '../components/format'

/**
 * Vy 5: teknikerns arbetslista och utfallsformuläret, ritad för mobil först –
 * teknikern står vid motorn (NFR-3). Stora träffytor, tre fält, inget mer.
 *
 * Det här är *mina uppdrag*, inte verkstadens inkorg: bara råd som är tilldelade
 * mig (AK-15.5). Att jag dessutom **får läsa** verkstadens öppna råd är en annan
 * sak, och att få läsa ett råd är inte att få rapportera på det (AK-13.7, MB-5).
 */
export function MinaUppdrag() {
  const uppdrag = useHämta(() => api.minaUppdrag(), [])
  const [öppet, setÖppet] = useState<string | null>(null)

  return (
    <div className="sida smal">
      <h1>Mina uppdrag</h1>
      <p className="ingress">
        Serviceråd som är inbokade på dig. Verkstadens övriga råd ligger hos chefen – kvittera,
        fördela och återsända är inte teknikerns beslut.
      </p>

      {uppdrag.laddar && <Laddar text="Hämtar dina uppdrag…" />}
      {uppdrag.fel && <Felruta fel={uppdrag.fel} laddaOm={uppdrag.laddaOm} />}

      {!uppdrag.laddar && !uppdrag.fel && (uppdrag.data ?? []).length === 0 && (
        <Tomt>Inga inbokade uppdrag just nu.</Tomt>
      )}

      <ul className="radlista">
        {(uppdrag.data ?? []).map((r) => (
          <li key={r.id} className={r.isOverdue ? 'kort rad forsenad' : 'kort rad'}>
            <div className="radtopp">
              <span className="radrubrik">{r.engineSerial}</span>
              <Prioritetsetikett prioritet={r.priority} />
              <span className="etikett">{r.advisoryType}</span>
              {r.isOverdue && <Förseningsetikett />}
            </div>

            <dl className="radfakta">
              <div>
                <dt>Motor</dt>
                <dd>{r.engine ? r.engine.model + ' · ' + r.engine.segment : '–'}</dd>
              </div>
              <div>
                <dt>Slutkund</dt>
                <dd>{r.engine?.customerId ?? '–'}</dd>
              </div>
              <div>
                <dt>Inbokat</dt>
                <dd>{visaDatum(r.scheduledDate)}</dd>
              </div>
              <div>
                <dt>Förfaller</dt>
                <dd>{visaDatum(r.dueDate)}</dd>
              </div>
            </dl>

            <h2 className="underrubrik-liten">Vad datan visar</h2>
            <p className="observation">{r.observation}</p>

            {r.recommendedAction && (
              <>
                <h2 className="underrubrik-liten">Rekommenderad åtgärd</h2>
                <p className="observation">{r.recommendedAction}</p>
              </>
            )}

            {öppet === r.id ? (
              <Utfallsformulär
                råd={r}
                avbryt={() => setÖppet(null)}
                klart={() => {
                  setÖppet(null)
                  uppdrag.laddaOm()
                }}
              />
            ) : (
              <button type="button" className="knapp primar stor" onClick={() => setÖppet(r.id)}>
                Registrera utfall
              </button>
            )}
          </li>
        ))}
      </ul>
    </div>
  )
}

/**
 * Kundens tre värden ur svar 6. Vår första version hade Ja / Nej / Delvis, och
 * "Delvis" blandade ihop en gradering av diagnosen med frågan om arbetet gick
 * att utföra alls. `Kunde inte utföra` är det värde som gör att ett råd som
 * inte går att genomföra kan avslutas ärligt i stället för att ligga kvar.
 */
const utfallsval: { värde: Utfallsvärde; text: string; förklaring: string }[] = [
  { värde: 'FelBekräftat', text: 'Fel bekräftat', förklaring: 'felet fanns där datan pekade' },
  { värde: 'IngetFelHittat', text: 'Inget fel hittat', förklaring: 'kontrollerat, inget avvikande' },
  { värde: 'KundeInteUtföra', text: 'Kunde inte utföra', förklaring: 'kom inte åt att titta' },
]

function Utfallsformulär({
  råd,
  avbryt,
  klart,
}: {
  råd: Serviceråd
  avbryt: () => void
  klart: () => void
}) {
  const [utfall, setUtfall] = useState<Utfallsvärde | null>(null)
  const [arbete, setArbete] = useState('')
  const [timmar, setTimmar] = useState('')
  const [fel, setFel] = useState<string | null>(null)
  const [sparar, setSparar] = useState(false)

  // AK-08.2 och AK-08.4: alla tre krävs. Reglerna finns i Outcome-konstruktorn
  // och i statusmaskinen – det här är samma regel sagd en gång till, så att
  // teknikern slipper vänta på ett serversvar för att få veta det.
  function validera(): string | null {
    if (utfall === null) return 'Välj utfall.'
    if (arbete.trim().length === 0) return 'Skriv vad som gjordes.'

    const tal = Number(timmar.replace(',', '.'))
    if (timmar.trim().length === 0 || Number.isNaN(tal) || tal <= 0)
      return 'Ange hur lång tid det tog, i timmar.'

    return null
  }

  async function spara() {
    const problem = validera()

    if (problem !== null) {
      setFel(problem)
      return
    }

    setFel(null)
    setSparar(true)

    try {
      await api.registreraUtfall(
        råd.id,
        utfall as string,
        arbete.trim(),
        Number(timmar.replace(',', '.')),
      )
      klart()
    } catch (e: unknown) {
      setFel(e instanceof ApiFel ? e.message : 'Det gick inte att spara utfallet.')
      setSparar(false)
    }
  }

  return (
    <div className="utfall">
      <h2 className="underrubrik-liten">Utfall</h2>

      <div className="utfallsknappar" role="radiogroup" aria-label="Utfall">
        {utfallsval.map((val) => (
          <button
            key={val.värde}
            type="button"
            role="radio"
            aria-checked={utfall === val.värde}
            className={utfall === val.värde ? 'utfallsknapp vald' : 'utfallsknapp'}
            onClick={() => setUtfall(val.värde)}
          >
            <strong>{val.text}</strong>
            <span>{val.förklaring}</span>
          </button>
        ))}
      </div>

      <label htmlFor={'arbete-' + råd.id}>Vad gjordes?</label>
      <textarea
        id={'arbete-' + råd.id}
        rows={3}
        value={arbete}
        onChange={(e) => setArbete(e.target.value)}
        placeholder="Bytte kylvätskepump och tryckprovade systemet."
      />

      <label htmlFor={'timmar-' + råd.id}>Hur lång tid tog det? (timmar)</label>
      <input
        id={'timmar-' + råd.id}
        type="number"
        inputMode="decimal"
        min="0"
        step="0.5"
        value={timmar}
        onChange={(e) => setTimmar(e.target.value)}
        placeholder="3,5"
      />

      <p className="dampad liten">
        Tre uppgifter, inga fler. Inget fält för artikelnummer – det behövs inte i första
        versionen (svar 6).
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
        <button type="button" className="knapp primar" onClick={spara} disabled={sparar}>
          {sparar ? 'Sparar…' : 'Spara utfall'}
        </button>
      </div>
    </div>
  )
}
