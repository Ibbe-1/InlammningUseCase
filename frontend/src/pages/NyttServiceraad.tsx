import { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, ApiFel } from '../api/klient'
import { useHämta } from '../api/useHamta'
import type { MotorUppslag, Prioritet, Rådtyp } from '../api/typer'
import { Felruta } from '../components/tillstand'
import { visaDatum } from '../components/format'

const rådtyper: Rådtyp[] = ['Kontroll', 'Byte', 'Justering']
const prioriteter: Prioritet[] = ['Låg', 'Medel', 'Hög']

/**
 * Tidsgränserna är kundens, ur svar 5. Vi hade gissat tre gånger för kort.
 * Tabellen ligger här bara för att kunna *visa* vad valet betyder – den
 * beräknade sanningen är DueDatePolicy i domänen, och förfallodatumet sätts
 * vid publiceringen, inte här.
 */
const timmarFörPrioritet: Record<Prioritet, number> = {
  Hög: 72,
  Medel: 336,
  Låg: 720,
}

const MINSTA_BESKRIVNING = 20

/**
 * Vy 2. Formuläret är ordnat **motor → rådet → underlag**, i den ordning
 * mottagaren läser det.
 */
export function NyttServiceraad() {
  const navigera = useNavigate()

  const [serienummer, setSerienummer] = useState('')
  const [motor, setMotor] = useState<MotorUppslag | null>(null)
  const [motorfel, setMotorfel] = useState<string | null>(null)
  const [letar, setLetar] = useState(false)

  const [signaltyp, setSignaltyp] = useState('')
  const [rådtyp, setRådtyp] = useState<Rådtyp | null>(null)
  const [prioritet, setPrioritet] = useState<Prioritet | null>(null)
  const [observation, setObservation] = useState('')
  const [åtgärd, setÅtgärd] = useState('')

  const [åsidosätter, setÅsidosätter] = useState(false)
  const [annanVerkstad, setAnnanVerkstad] = useState('')
  const [orsak, setOrsak] = useState('')

  const [fel, setFel] = useState<ApiFel | null>(null)
  const [formulärfel, setFormulärfel] = useState<string | null>(null)
  const [sparar, setSparar] = useState(false)

  const verkstäder = useHämta(() => api.återförsäljare(), [])

  // AK-01.2: serienumret valideras **medan man skriver**, mot de registrerade
  // motorerna. Fel nummer ska ge ett fel vid fältet, inte vid publiceringen.
  useEffect(() => {
    const nummer = serienummer.trim()

    if (nummer.length < 3) {
      setMotor(null)
      setMotorfel(null)
      return
    }

    let avbruten = false
    setLetar(true)

    const id = setTimeout(() => {
      api
        .motor(nummer)
        .then((träff) => {
          if (avbruten) return
          setMotor(träff)
          setMotorfel(null)
        })
        .catch((e: unknown) => {
          if (avbruten) return
          setMotor(null)
          setMotorfel(
            e instanceof ApiFel && e.status === 404
              ? 'Serienumret finns inte bland registrerade motorer'
              : 'Kunde inte slå upp motorn just nu.',
          )
        })
        .finally(() => {
          if (!avbruten) setLetar(false)
        })
    }, 350)

    return () => {
      avbruten = true
      clearTimeout(id)
    }
  }, [serienummer])

  const förfallerOm = useMemo(() => {
    if (prioritet === null) return null

    const timmar = timmarFörPrioritet[prioritet]
    const datum = new Date(Date.now() + timmar * 3_600_000)

    return { timmar, dygn: Math.round(timmar / 24), datum: datum.toISOString() }
  }, [prioritet])

  function validera(): string | null {
    if (serienummer.trim().length === 0) return 'Ange ett serienummer.'
    if (motor === null) return 'Serienumret måste peka på en registrerad motor.'
    if (signaltyp.trim().length === 0) return 'Ange vilken signal rådet bygger på.'
    if (rådtyp === null) return 'Välj rådtyp.'
    if (prioritet === null) return 'Välj prioritet.'

    if (observation.trim().length < MINSTA_BESKRIVNING)
      return 'Beskriv vad datan visar, så att teknikern kan agera utan att ringa tillbaka.'

    if (åsidosätter) {
      if (annanVerkstad === '') return 'Välj vilken verkstad rådet ska till.'
      if (orsak.trim().length === 0) return 'Ange varför mottagaren åsidosätts.'
    }

    return null
  }

  async function spara(publicera: boolean) {
    const problem = validera()

    if (problem !== null) {
      setFormulärfel(problem)
      return
    }

    setFormulärfel(null)
    setFel(null)
    setSparar(true)

    try {
      const skapat = await api.skapaRåd({
        engineSerial: serienummer.trim(),
        signalType: signaltyp.trim(),
        advisoryType: rådtyp as string,
        priority: prioritet as string,
        observation: observation.trim(),
        recommendedAction: åtgärd.trim() === '' ? null : åtgärd.trim(),
        ...(åsidosätter
          ? { overrideDealerId: annanVerkstad, overrideReason: orsak.trim() }
          : {}),
      })

      // Publiceringen är ett eget steg, inte en flagga på skapandet. Det är
      // publiceringen som routar rådet och sätter förfallodatumet, och ett
      // utkast ska kunna finnas utan att ha gjort något av det (AK-02.8).
      if (publicera) await api.publicera(skapat.id)

      navigera('/mina-raad')
    } catch (e: unknown) {
      setFel(e instanceof ApiFel ? e : new ApiFel(0, 'Kunde inte nå servern.'))
      setSparar(false)
    }
  }

  return (
    <div className="sida smal">
      <h1>Nytt serviceråd</h1>
      <p className="ingress">
        Rådet knyts till en registrerad motor och går automatiskt till den verkstad som ansvarar
        för den. Fälten är kundens, ur svar 4.
      </p>

      <form className="kort" onSubmit={(e) => e.preventDefault()}>
        <h2>Motor</h2>

        <label htmlFor="serienummer">Motorns serienummer</label>
        <input
          id="serienummer"
          value={serienummer}
          onChange={(e) => setSerienummer(e.target.value)}
          placeholder="VP-DEMO-GBG"
          autoComplete="off"
          aria-invalid={motorfel !== null}
          aria-describedby={motorfel ? 'serienummerfel' : undefined}
        />

        {letar && <p className="dampad liten">Slår upp motorn…</p>}

        {motorfel && (
          <p className="faltfel" id="serienummerfel" role="alert">
            {motorfel}
          </p>
        )}

        {motor && (
          <dl className="fakta hamtad">
            <dt>Motortyp</dt>
            <dd>{motor.engine.model}</dd>
            <dt>Segment</dt>
            <dd>{motor.engine.segment}</dd>
            <dt>Drifttimmar</dt>
            <dd>{motor.engine.operatingHours.toLocaleString('sv-SE')} h</dd>
            <dt>Slutkund</dt>
            <dd>{motor.engine.customerId}</dd>
            <dt>Ansvarig verkstad</dt>
            <dd>
              {motor.dealerName}
              {motor.dealerRegion ? ' · ' + motor.dealerRegion : ''}
            </dd>
          </dl>
        )}

        {motor && (
          <p className="dampad liten">
            Fälten hämtas med motorn och går inte att skriva i (AK-01.5). Ett autofyllt fält som
            går att ändra är ett fält som kommer att ändras.
          </p>
        )}

        <h2>Rådet</h2>

        <label htmlFor="signaltyp">Signaltyp</label>
        <input
          id="signaltyp"
          value={signaltyp}
          onChange={(e) => setSignaltyp(e.target.value)}
          placeholder="Kylvätsketemperatur"
          autoComplete="off"
        />

        <fieldset className="valgrupp">
          <legend>Rådtyp</legend>
          <div className="knapprad">
            {rådtyper.map((t) => (
              <button
                key={t}
                type="button"
                aria-pressed={rådtyp === t}
                className={rådtyp === t ? 'valknapp vald' : 'valknapp'}
                onClick={() => setRådtyp(t)}
              >
                {t}
              </button>
            ))}
          </div>
        </fieldset>

        <fieldset className="valgrupp">
          <legend>Prioritet</legend>
          <div className="knapprad">
            {prioriteter.map((p) => (
              <button
                key={p}
                type="button"
                aria-pressed={prioritet === p}
                className={prioritet === p ? 'valknapp vald' : 'valknapp'}
                onClick={() => setPrioritet(p)}
              >
                {p}
                <span className="dygn">{Math.round(timmarFörPrioritet[p] / 24)} dygn</span>
              </button>
            ))}
          </div>
        </fieldset>

        {förfallerOm && (
          <div className="notis neutral">
            <strong>Förfallodatum:</strong> {visaDatum(förfallerOm.datum)} – {förfallerOm.timmar} h
            efter publiceringen.
            <span className="dampad liten">
              Datumet följer av prioriteten (svar 5) och är inget inmatningsfält. Vill du ha en
              annan tidsgräns byter du prioritet.
            </span>
          </div>
        )}

        <label htmlFor="observation">Beskrivning av vad datan visar</label>
        <textarea
          id="observation"
          rows={4}
          value={observation}
          onChange={(e) => setObservation(e.target.value)}
          placeholder="Kylvätsketemperaturen ligger 8 grader över normalt vid samma last och varvtal sedan tre veckor."
        />
        <p className={observation.trim().length < MINSTA_BESKRIVNING ? 'dampad liten varnande' : 'dampad liten'}>
          Minst {MINSTA_BESKRIVNING} tecken ({observation.trim().length}). Beskrivningen är allt
          verkstaden får – mätserien visas inte för dem (svar 8), så texten är hela överföringen.
        </p>

        <h2>Underlag</h2>

        <label htmlFor="atgard">
          Rekommenderad åtgärd <span className="valfritt">valfritt – vår utökning</span>
        </label>
        <textarea
          id="atgard"
          rows={2}
          value={åtgärd}
          onChange={(e) => setÅtgärd(e.target.value)}
          placeholder="Kontrollera slangar och intercooler vid nästa serviceintervall."
        />
        <p className="dampad liten">
          Fältet står inte i kundens obligatoriska lista (svar 4) och ska inte låtsas vara beställt.
          Ett råd går att publicera med det tomt.
        </p>

        <details
          className="asidosatt"
          open={åsidosätter}
          onToggle={(e) => setÅsidosätter((e.target as HTMLDetailsElement).open)}
        >
          <summary>Skicka till en annan verkstad än motorns</summary>

          <p className="dampad liten">
            Normalt routas rådet till motorns enda ansvariga verkstad (AK-04.1). Åsidosätter du det
            krävs en orsak, och både den föreslagna och den valda mottagaren skrivs till
            händelseloggen (AK-04.3).
          </p>

          <label htmlFor="annan-verkstad">Verkstad</label>
          <select
            id="annan-verkstad"
            value={annanVerkstad}
            onChange={(e) => setAnnanVerkstad(e.target.value)}
          >
            <option value="">Välj verkstad…</option>
            {(verkstäder.data ?? []).map((v) => (
              <option key={v.id} value={v.id}>
                {v.name} · {v.region}
              </option>
            ))}
          </select>

          <label htmlFor="orsak">Varför?</label>
          <input id="orsak" value={orsak} onChange={(e) => setOrsak(e.target.value)} />
        </details>

        {formulärfel && (
          <div className="tillstand fel" role="alert">
            <span>{formulärfel}</span>
          </div>
        )}

        {fel && <Felruta fel={fel} />}

        <div className="dialogknappar">
          <button type="button" className="knapp" disabled={sparar} onClick={() => spara(false)}>
            Spara utkast
          </button>
          <button
            type="button"
            className="knapp primar"
            disabled={sparar}
            onClick={() => spara(true)}
          >
            {sparar ? 'Sparar…' : 'Publicera'}
          </button>
        </div>

        <p className="dampad liten">
          Ett utkast syns inte i någon verkstads inkorg och utlöser ingen notis (AK-02.8).
        </p>
      </form>
    </div>
  )
}
