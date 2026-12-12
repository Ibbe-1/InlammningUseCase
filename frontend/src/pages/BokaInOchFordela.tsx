import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api, ApiFel } from '../api/klient'
import { useHämta } from '../api/useHamta'
import { Felruta, Laddar } from '../components/tillstand'
import { Förseningsetikett, Prioritetsetikett, Statusetikett } from '../components/etiketter'
import { tidTillFörfall, visaDatumTid } from '../components/format'
import { AtersandDialog } from '../components/AtersandDialog'
import { Händelselogg } from '../components/Handelselogg'

/**
 * Vy 4 i designen: den vy som motsvarar kundens ord *"där de fördelas till en
 * tekniker"*. Rådets innehåll ligger ovanför fördelningspanelen – chefen ska ha
 * läst vad som ska göras innan hen väljer vem som ska göra det.
 *
 * Här finns **ingen mätserie**. Svar 8: verkstaden ser motorns uppgifter och
 * analytikerns beskrivning, inte rådatan. Det som inte ska visas är inte gråat
 * ut, det finns inte i vyn.
 */
export function BokaInOchFordela() {
  const { id = '' } = useParams()
  const navigera = useNavigate()

  const råd = useHämta(() => api.råd(id), [id])
  const tekniker = useHämta(() => api.minaTekniker(), [])

  const [teknikerId, setTeknikerId] = useState('')
  const [datum, setDatum] = useState('')
  const [sparar, setSparar] = useState(false)
  const [fel, setFel] = useState<ApiFel | null>(null)
  const [återsänder, setÅtersänder] = useState(false)

  if (råd.laddar) return <Laddar text="Hämtar rådet…" />
  if (råd.fel) return <div className="sida"><Felruta fel={råd.fel} laddaOm={råd.laddaOm} /></div>
  if (!råd.data) return null

  const r = råd.data
  const valdTekniker = teknikerId || r.assignedTechnicianId || ''

  async function spara() {
    setFel(null)
    setSparar(true)

    try {
      // Tekniker och datum i **samma** anrop, aldrig i två. Statusmaskinen
      // kräver båda för Inbokat (AK-15.1, AK-15.2), och två anrop skulle
      // betyda ett mellanläge där rådet är halvt inbokat.
      await api.fördela(
        id,
        teknikerId === '' ? null : teknikerId,
        datum === '' ? null : new Date(datum).toISOString(),
      )
      råd.laddaOm()
    } catch (e: unknown) {
      setFel(e instanceof ApiFel ? e : new ApiFel(0, 'Kunde inte nå servern.'))
    } finally {
      setSparar(false)
    }
  }

  async function kvittera() {
    setFel(null)
    setSparar(true)

    try {
      await api.kvittera(id)
      råd.laddaOm()
    } catch (e: unknown) {
      setFel(e instanceof ApiFel ? e : new ApiFel(0, 'Kunde inte nå servern.'))
    } finally {
      setSparar(false)
    }
  }

  return (
    <div className="sida">
      <Link to="/inkorg" className="tillbaka">
        ← Inkorgen
      </Link>

      <div className="radtopp stor">
        <h1>{r.engineSerial}</h1>
        <Prioritetsetikett prioritet={r.priority} />
        <Statusetikett status={r.status} />
        <span className="etikett">{r.advisoryType}</span>
        {r.isOverdue && <Förseningsetikett />}
      </div>

      <div className="tvakolumner">
        <div className="kort">
          <h2>Rådet</h2>

          <dl className="fakta">
            <dt>Signaltyp</dt>
            <dd>{r.signalType}</dd>
            <dt>Motortyp</dt>
            <dd>{r.engine ? r.engine.model + ' · ' + r.engine.segment : '–'}</dd>
            <dt>Drifttimmar</dt>
            <dd>{r.engine ? r.engine.operatingHours.toLocaleString('sv-SE') + ' h' : '–'}</dd>
            <dt>Slutkund</dt>
            <dd>{r.engine?.customerId ?? '–'}</dd>
            <dt>Publicerat</dt>
            <dd>{visaDatumTid(r.publishedAt)}</dd>
            <dt>Förfaller</dt>
            <dd>
              {visaDatumTid(r.dueDate)} <span className="dampad">({tidTillFörfall(r.dueDate)})</span>
            </dd>
          </dl>

          <h3>Vad datan visar</h3>
          <p className="observation stor">{r.observation}</p>

          {r.recommendedAction && (
            <>
              <h3>Rekommenderad åtgärd</h3>
              <p className="observation">{r.recommendedAction}</p>
            </>
          )}

          <p className="dampad liten">
            Beskrivningen är hela underlaget. Mätserien ur motordatan visas inte för verkstaden
            (svar 8) – den finns kvar hos analytikern, som äger datan.
          </p>

          {r.returnComment && (
            <div className="notis">
              <strong>Tidigare återsänt:</strong> {r.returnComment}
            </div>
          )}
        </div>

        <div className="kort">
          <h2>Boka in och fördela</h2>

          {r.status === 'Nytt' && (
            <div className="notis">
              Rådet är inte kvitterat än. Kvittera först, så vet analytikern att det är
              omhändertaget.
              <button type="button" className="knapp primar" disabled={sparar} onClick={kvittera}>
                {sparar ? 'Sparar…' : 'Kvittera mottaget'}
              </button>
            </div>
          )}

          <label htmlFor="tekniker">Tekniker</label>
          <select
            id="tekniker"
            value={valdTekniker}
            onChange={(e) => setTeknikerId(e.target.value)}
            disabled={tekniker.laddar}
          >
            <option value="">Välj tekniker…</option>
            {(tekniker.data ?? []).map((t) => (
              <option key={t.id} value={t.id}>
                {t.name}
                {t.certifications.length > 0 ? ' · ' + t.certifications.join(', ') : ''}
              </option>
            ))}
          </select>
          <p className="dampad liten">
            Bara aktiva tekniker hos den egna verkstaden (AK-15.4). En tekniker hos någon annan
            går inte att välja, och ett direkt API-anrop med ett sådant ID nekas.
          </p>

          <label htmlFor="datum">Datum för besöket</label>
          <input
            id="datum"
            type="date"
            value={datum}
            onChange={(e) => setDatum(e.target.value)}
          />

          {fel && <Felruta fel={fel} />}

          <p className="dampad liten">
            Båda fälten krävs för <code>Inbokat</code>. Det ena utan det andra avvisas av
            statusmaskinen, inte av det här formuläret – knappen är med flit inte avstängd, så att
            regeln syns när den slår till.
          </p>

          <div className="dialogknappar">
            <button
              type="button"
              className="knapp tom"
              disabled={sparar}
              onClick={() => setÅtersänder(true)}
            >
              Återsänd
            </button>
            <button type="button" className="knapp primar" disabled={sparar} onClick={spara}>
              {sparar ? 'Sparar…' : 'Spara inbokning'}
            </button>
          </div>
        </div>
      </div>

      <Händelselogg id={id} />

      {återsänder && (
        <AtersandDialog
          rubrik={r.engineSerial + ' · ' + r.advisoryType}
          avbryt={() => setÅtersänder(false)}
          skicka={async (kommentar) => {
            await api.återsänd(id, kommentar)
            navigera('/inkorg')
          }}
        />
      )}
    </div>
  )
}
