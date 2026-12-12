import { useState } from 'react'
import { Link } from 'react-router-dom'
import { api, ApiFel } from '../api/klient'
import { useHämta } from '../api/useHamta'
import type { Serviceråd } from '../api/typer'
import { Felruta, Laddar, Tomt } from '../components/tillstand'
import {
  Förseningsetikett,
  Prioritetsetikett,
  Statusetikett,
  Utfallsetikett,
} from '../components/etiketter'
import { tidTillFörfall, visaDatum, visaDatumTid, visaTimmar } from '../components/format'
import { Händelselogg } from '../components/Handelselogg'

/**
 * Vy 1. Grupperingen **Väntar på svar / Besvarade** är vyns svar på kundens
 * *"Sedan hör vi ofta ingenting"* – den översta gruppen är problemet, gjort
 * räknebart (AK-10.2).
 *
 * Återsända råd ligger i en egen panel **ovanför** båda, eftersom ett returnerat
 * råd inte är stängt: det ligger och väntar på att analytikern routar om det
 * (AK-16.1).
 */
export function MinaServiceraad() {
  const råd = useHämta(() => api.minaRåd(), [])
  const [öppet, setÖppet] = useState<string | null>(null)

  const rader = råd.data ?? []
  const återsända = rader.filter((r) => r.status === 'Återsänt')
  const besvarade = rader.filter((r) => r.outcome !== null)
  const väntar = rader.filter((r) => r.outcome === null && r.status !== 'Återsänt')

  function växla(id: string) {
    setÖppet(öppet === id ? null : id)
  }

  return (
    <div className="sida">
      <div className="sidtopp">
        <div>
          <h1>Mina serviceråd</h1>
          <p className="ingress">
            Råd du har skapat. Den översta gruppen är frågan som startade hela uppdraget:
            gjorde de det, och hittade de något?
          </p>
        </div>
        <Link to="/nytt-raad" className="knapp primar">
          Nytt serviceråd
        </Link>
      </div>

      {råd.laddar && <Laddar text="Hämtar dina råd…" />}
      {råd.fel && <Felruta fel={råd.fel} laddaOm={råd.laddaOm} />}

      {!råd.laddar && !råd.fel && rader.length === 0 && (
        <Tomt>Du har inga serviceråd än.</Tomt>
      )}

      {återsända.length > 0 && (
        <section className="grupp kraver-atgard">
          <h2>
            Återsänt – kräver din åtgärd <span className="antal">{återsända.length}</span>
          </h2>
          <p className="dampad liten">
            Verkstaden har skickat tillbaka rådet med en kommentar. Rådet är inte stängt – det
            behåller sitt ID, sin mätserie och hela sin händelselogg, och kan routas om till en
            annan verkstad (US-16).
          </p>
          <ul className="radlista">
            {återsända.map((r) => (
              <Rad
                key={r.id}
                råd={r}
                öppen={öppet === r.id}
                växla={() => växla(r.id)}
                laddaOm={råd.laddaOm}
              />
            ))}
          </ul>
        </section>
      )}

      {väntar.length > 0 && (
        <section className="grupp">
          <h2>
            Väntar på svar <span className="antal">{väntar.length}</span>
          </h2>
          <ul className="radlista">
            {väntar.map((r) => (
              <Rad
                key={r.id}
                råd={r}
                öppen={öppet === r.id}
                växla={() => växla(r.id)}
                laddaOm={råd.laddaOm}
              />
            ))}
          </ul>
        </section>
      )}

      {besvarade.length > 0 && (
        <section className="grupp">
          <h2>
            Besvarade <span className="antal">{besvarade.length}</span>
          </h2>
          <ul className="radlista">
            {besvarade.map((r) => (
              <Rad
                key={r.id}
                råd={r}
                öppen={öppet === r.id}
                växla={() => växla(r.id)}
                laddaOm={råd.laddaOm}
              />
            ))}
          </ul>
        </section>
      )}
    </div>
  )
}

function Rad({
  råd,
  öppen,
  växla,
  laddaOm,
}: {
  råd: Serviceråd
  öppen: boolean
  växla: () => void
  laddaOm: () => void
}) {
  const [routarOm, setRoutarOm] = useState(false)

  return (
    <li className={råd.isOverdue ? 'kort rad forsenad' : 'kort rad'}>
      <div className="radtopp">
        <button type="button" className="radrubrik knappliknande" onClick={växla}>
          {öppen ? '▾' : '▸'} {råd.engineSerial}
        </button>
        <Prioritetsetikett prioritet={råd.priority} />
        <Statusetikett status={råd.status} />
        <span className="etikett">{råd.advisoryType}</span>
        {råd.isOverdue && <Förseningsetikett />}
        {råd.outcome && <Utfallsetikett utfall={råd.outcome.result} />}
        {råd.returnCount > 0 && (
          <span className="etikett" title="Antal gånger rådet har återsänts">
            {råd.returnCount} retur{råd.returnCount === 1 ? '' : 'er'}
          </span>
        )}
      </div>

      <p className="observation">{råd.observation}</p>

      <dl className="radfakta">
        <div>
          <dt>Motor</dt>
          <dd>{råd.engine ? råd.engine.model + ' · ' + råd.engine.segment : '–'}</dd>
        </div>
        <div>
          <dt>Publicerat</dt>
          <dd>{visaDatum(råd.publishedAt)}</dd>
        </div>
        <div>
          <dt>Förfaller</dt>
          <dd>
            {visaDatum(råd.dueDate)} <span className="dampad">({tidTillFörfall(råd.dueDate)})</span>
          </dd>
        </div>
        <div>
          <dt>Tekniker</dt>
          <dd>
            {råd.assignedTechnicianId ? (
              'Tilldelad'
            ) : (
              <span className="ingen-tekniker">Ingen tekniker</span>
            )}
          </dd>
        </div>
      </dl>

      {råd.returnComment && (
        <div className="notis">
          <strong>Verkstadens kommentar:</strong> {råd.returnComment}
        </div>
      )}

      {öppen && (
        <div className="radinnehall">
          {/* AK-10.1: utfallet med allt som hör till – vad som gjordes, hur lång
              tid det tog, vem som registrerade och när. */}
          {råd.outcome ? (
            <div className="utfallskort">
              <h3>Utfall</h3>
              <dl className="fakta">
                <dt>Resultat</dt>
                <dd>
                  <Utfallsetikett utfall={råd.outcome.result} />
                </dd>
                <dt>Vad som gjordes</dt>
                <dd>{råd.outcome.workPerformed}</dd>
                <dt>Tidsåtgång</dt>
                <dd>{visaTimmar(råd.outcome.hours)}</dd>
                <dt>Registrerat</dt>
                <dd>{visaDatumTid(råd.outcome.registeredAt)}</dd>
              </dl>
              <p className="dampad liten">
                Utfallet går inte att ändra härifrån. Analytikern kan inte redigera de utfall som
                mäter analysen (MB-7), och API:t har ingen <code>PUT</code> på utfall.
              </p>
            </div>
          ) : (
            <p className="dampad">Inget utfall registrerat än.</p>
          )}

          {råd.status === 'Återsänt' && (
            <button type="button" className="knapp primar" onClick={() => setRoutarOm(true)}>
              Routa om till annan verkstad
            </button>
          )}

          <Händelselogg id={råd.id} />
        </div>
      )}

      {routarOm && (
        <RoutaOmDialog
          råd={råd}
          avbryt={() => setRoutarOm(false)}
          klart={() => {
            setRoutarOm(false)
            laddaOm()
          }}
        />
      )}
    </li>
  )
}

/** US-16: samma råd byter adress, det skapas inte ett nytt (AK-16.3). */
function RoutaOmDialog({
  råd,
  avbryt,
  klart,
}: {
  råd: Serviceråd
  avbryt: () => void
  klart: () => void
}) {
  const verkstäder = useHämta(() => api.återförsäljare(), [])
  const [vald, setVald] = useState('')
  const [fel, setFel] = useState<string | null>(null)
  const [sparar, setSparar] = useState(false)

  async function bekräfta() {
    setFel(null)
    setSparar(true)

    try {
      await api.routaOm(råd.id, vald)
      klart()
    } catch (e: unknown) {
      setFel(e instanceof ApiFel ? e.message : 'Det gick inte att routa om rådet.')
      setSparar(false)
    }
  }

  return (
    <div className="overlagg" role="dialog" aria-modal="true" aria-labelledby="routa-rubrik">
      <div className="kort dialog">
        <h2 id="routa-rubrik">Routa om rådet</h2>
        <p className="dampad">{råd.engineSerial}</p>

        {råd.returnComment && (
          <div className="notis">
            <strong>Verkstadens kommentar:</strong> {råd.returnComment}
          </div>
        )}

        <label htmlFor="ny-verkstad">Ny verkstad</label>
        <select
          id="ny-verkstad"
          value={vald}
          onChange={(e) => setVald(e.target.value)}
          disabled={verkstäder.laddar}
        >
          <option value="">Välj verkstad…</option>
          {(verkstäder.data ?? [])
            .filter((v) => v.id !== råd.dealerId)
            .map((v) => (
              <option key={v.id} value={v.id}>
                {v.name} · {v.region}
              </option>
            ))}
        </select>

        <p className="dampad liten">
          Rådet får status <code>Nytt</code> hos den nya verkstaden och behåller sitt ID, sin
          mätserie och hela sin händelselogg. Loggen visar både returen och omroutningen
          (AK-16.3, AK-16.4).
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
            disabled={sparar || vald === ''}
          >
            {sparar ? 'Routar om…' : 'Routa om'}
          </button>
        </div>
      </div>
    </div>
  )
}
