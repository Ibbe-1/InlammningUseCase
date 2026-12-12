import { useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { api, ApiFel } from '../api/klient'
import { useHämta } from '../api/useHamta'
import type { Prioritet, Serviceråd, Status } from '../api/typer'
import { Felruta, Laddar, Tomt } from '../components/tillstand'
import { Förseningsetikett, Prioritetsetikett, Statusetikett } from '../components/etiketter'
import { tidTillFörfall, visaDatum } from '../components/format'
import { AtersandDialog } from '../components/AtersandDialog'

const statusar: Status[] = ['Nytt', 'Mottaget', 'Inbokat']
const prioriteter: Prioritet[] = ['Hög', 'Medel', 'Låg']

export function Inkorg() {
  const råd = useHämta(() => api.inkorg(), [])
  const tekniker = useHämta(() => api.minaTekniker(), [])

  const [statusfilter, setStatusfilter] = useState<Status | null>(null)
  const [prioritetsfilter, setPrioritetsfilter] = useState<Prioritet | null>(null)
  const [sök, setSök] = useState('')
  const [arbetar, setArbetar] = useState<string | null>(null)
  const [åtgärdsfel, setÅtgärdsfel] = useState<ApiFel | null>(null)
  const [återsänder, setÅtersänder] = useState<Serviceråd | null>(null)

  const namnPerTekniker = useMemo(
    () => new Map((tekniker.data ?? []).map((t) => [t.id, t.name])),
    [tekniker.data],
  )

  const rader = råd.data ?? []

  // Filtren ligger ovanpå API:ts sortering, inte i stället för den. API:t
  // levererar Hög först och därefter närmast förfallodatum (AK-05.2), och den
  // ordningen ska inte gå förlorad för att någon filtrerar.
  const filtrerade = rader.filter((r) => {
    if (statusfilter && r.status !== statusfilter) return false
    if (prioritetsfilter && r.priority !== prioritetsfilter) return false

    if (sök.trim().length > 0) {
      const nål = sök.trim().toLowerCase()
      const höstack = [r.engineSerial, r.engine?.customerId, r.engine?.model, r.signalType]
        .filter((v): v is string => typeof v === 'string')
        .join(' ')
        .toLowerCase()

      if (!höstack.includes(nål)) return false
    }

    return true
  })

  // Försenat = förfallodatumet har passerat utan registrerat utfall. Definitionen
  // ligger i Advisory.IsOverdue, och därför kommer flaggan därifrån i stället
  // för att räknas om här med risk att de två glider isär.
  const försenade = rader.filter((r) => r.isOverdue).length

  // AK-05.4: att ett råd saknar en person är ett eget problem, inte en detalj på
  // raden – därför ett eget tal jämsides med öppna och försenade.
  const utanTekniker = rader.filter((r) => r.assignedTechnicianId === null).length

  async function utför(id: string, handling: () => Promise<unknown>) {
    setArbetar(id)
    setÅtgärdsfel(null)

    try {
      await handling()
      råd.laddaOm()
    } catch (e: unknown) {
      setÅtgärdsfel(e instanceof ApiFel ? e : new ApiFel(0, 'Kunde inte nå servern.'))
    } finally {
      setArbetar(null)
    }
  }

  return (
    <div className="sida">
      <h1>Inkorg</h1>
      <p className="ingress">
        Öppna serviceråd för motorer er verkstad ansvarar för. Hög prioritet först, därefter
        närmast förfallodatum. Urvalet är ett radfilter i applikationslagret, inte ett filterval
        som går att stänga av.
      </p>

      <div className="nyckeltalsrad">
        <div className="kort nyckeltal">
          <span className="nyckeltalstext">Öppna råd</span>
          <strong>{rader.length}</strong>
        </div>
        <div className={försenade > 0 ? 'kort nyckeltal varning' : 'kort nyckeltal'}>
          <span className="nyckeltalstext">Försenade</span>
          <strong>{försenade}</strong>
          <span className="dampad liten">förfallodatum passerat utan utfall</span>
        </div>
        <div className={utanTekniker > 0 ? 'kort nyckeltal varning' : 'kort nyckeltal'}>
          <span className="nyckeltalstext">Utan tekniker</span>
          <strong>{utanTekniker}</strong>
          <span className="dampad liten">en verkstad är inte en mottagare, en person är</span>
        </div>
      </div>

      <div className="filterrad">
        <span className="chip vald" title="Standardsorteringen, satt av API:t">
          Hög först, sedan närmast förfallodatum
        </span>

        <div className="chipgrupp" role="group" aria-label="Filtrera på status">
          {statusar.map((s) => (
            <button
              key={s}
              type="button"
              className={statusfilter === s ? 'chip vald' : 'chip'}
              onClick={() => setStatusfilter(statusfilter === s ? null : s)}
            >
              {s}
            </button>
          ))}
        </div>

        <div className="chipgrupp" role="group" aria-label="Filtrera på prioritet">
          {prioriteter.map((p) => (
            <button
              key={p}
              type="button"
              className={prioritetsfilter === p ? 'chip vald' : 'chip'}
              onClick={() => setPrioritetsfilter(prioritetsfilter === p ? null : p)}
            >
              {p}
            </button>
          ))}
        </div>

        <input
          type="search"
          className="sokfalt"
          placeholder="Sök serienummer, kund, motortyp…"
          value={sök}
          onChange={(e) => setSök(e.target.value)}
          aria-label="Sök i inkorgen"
        />
      </div>

      {åtgärdsfel && <Felruta fel={åtgärdsfel} />}

      {råd.laddar && <Laddar text="Hämtar inkorgen…" />}
      {råd.fel && <Felruta fel={råd.fel} laddaOm={råd.laddaOm} />}

      {!råd.laddar && !råd.fel && filtrerade.length === 0 && (
        <Tomt>{rader.length === 0 ? 'Inga öppna råd just nu.' : 'Inga råd matchar filtret.'}</Tomt>
      )}

      {filtrerade.length > 0 && (
        <ul className="radlista">
          {filtrerade.map((r) => (
            <li key={r.id} className={r.isOverdue ? 'kort rad forsenad' : 'kort rad'}>
              <div className="radtopp">
                <Link to={'/inkorg/' + r.id} className="radrubrik">
                  {r.engineSerial}
                </Link>
                <Prioritetsetikett prioritet={r.priority} />
                <Statusetikett status={r.status} />
                <span className="etikett">{r.advisoryType}</span>
                {r.isOverdue && <Förseningsetikett />}
              </div>

              <p className="observation">{r.observation}</p>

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
                  <dt>Förfaller</dt>
                  <dd>
                    {visaDatum(r.dueDate)}{' '}
                    <span className="dampad">({tidTillFörfall(r.dueDate)})</span>
                  </dd>
                </div>
                <div>
                  <dt>Tekniker</dt>
                  <dd>
                    {r.assignedTechnicianId ? (
                      namnPerTekniker.get(r.assignedTechnicianId) ?? 'Tilldelad'
                    ) : (
                      <span className="ingen-tekniker">Ingen tekniker</span>
                    )}
                  </dd>
                </div>
              </dl>

              <div className="radknappar">
                {r.status === 'Nytt' && (
                  <button
                    type="button"
                    className="knapp primar"
                    disabled={arbetar === r.id}
                    onClick={() => utför(r.id, () => api.kvittera(r.id))}
                  >
                    {arbetar === r.id ? 'Sparar…' : 'Kvittera mottaget'}
                  </button>
                )}

                <Link to={'/inkorg/' + r.id} className="knapp">
                  Boka in och fördela
                </Link>

                <button
                  type="button"
                  className="knapp tom"
                  disabled={arbetar === r.id}
                  onClick={() => setÅtersänder(r)}
                >
                  Återsänd
                </button>
              </div>
            </li>
          ))}
        </ul>
      )}

      {återsänder && (
        <AtersandDialog
          rubrik={återsänder.engineSerial + ' · ' + återsänder.advisoryType}
          avbryt={() => setÅtersänder(null)}
          skicka={async (kommentar) => {
            await api.återsänd(återsänder.id, kommentar)
            setÅtersänder(null)
            råd.laddaOm()
          }}
        />
      )}
    </div>
  )
}
