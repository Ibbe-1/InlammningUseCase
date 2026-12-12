import { api } from '../api/klient'
import { useHämta } from '../api/useHamta'
import { Felruta, Laddar, Tomt } from '../components/tillstand'
import { visaProcent } from '../components/format'
import type { Verkstadsrad } from '../api/typer'

/**
 * Vy 7. Kundens två nyckeltal står först (AK-12.1) – resten av vyn är **vår
 * utökning**, och det är därför storyn ligger kvar på Should medan US-11 höjdes
 * till Must. Vad som faktiskt ska mätas efter sex månader är kundfråga 10, och
 * svaret kan byta ut talen här.
 */
export function Uppfoljning() {
  const nyckeltal = useHämta(() => api.nyckeltal(), [])
  const verkstäder = useHämta(() => api.verkstadsjämförelse(), [])

  const rader = verkstäder.data ?? []
  const n = nyckeltal.data

  const bekräftade = (n?.accuracy ?? []).reduce((s, r) => s + r.faultConfirmed, 0)
  const utanFel = (n?.accuracy ?? []).reduce((s, r) => s + r.noFaultFound, 0)
  const träffsäkerhet = bekräftade + utanFel === 0 ? null : bekräftade / (bekräftade + utanFel)

  const försenade = rader.reduce((s, r) => s + r.overdueCount, 0)
  const returer = rader.reduce((s, r) => s + r.returnCount, 0)

  return (
    <div className="sida">
      <div className="sidtopp">
        <div>
          <h1>Uppföljning</h1>
          <p className="ingress">
            Regionens serviceråd per återförsäljare. Kundens två nyckeltal står först; öppna,
            försenade och returer är vår utökning.
          </p>
        </div>
        {rader.length > 0 && <ExportKnapp rader={rader} />}
      </div>

      {(nyckeltal.laddar || verkstäder.laddar) && <Laddar text="Räknar nyckeltal…" />}
      {nyckeltal.fel && <Felruta fel={nyckeltal.fel} laddaOm={nyckeltal.laddaOm} />}
      {verkstäder.fel && <Felruta fel={verkstäder.fel} laddaOm={verkstäder.laddaOm} />}

      {n && (
        <div className="nyckeltalsrad">
          <div className="kort nyckeltal framhavd">
            <span className="nyckeltalstext">Andel råd med utfall</span>
            <strong>{visaProcent(n.outcomeRate)}</strong>
            <span className="dampad liten">
              {n.withOutcomeCount} av {n.publishedCount} publicerade råd
            </span>
          </div>
          <div className="kort nyckeltal">
            <span className="nyckeltalstext">Träffsäkerhet</span>
            <strong>{visaProcent(träffsäkerhet)}</strong>
            <span className="dampad liten">{bekräftade + utanFel} bedömda signaler</span>
          </div>
          <div className={försenade > 0 ? 'kort nyckeltal varning' : 'kort nyckeltal'}>
            <span className="nyckeltalstext">Försenade</span>
            <strong>{försenade}</strong>
            <span className="dampad liten">förfallodatum passerat utan utfall</span>
          </div>
          <div className="kort nyckeltal">
            <span className="nyckeltalstext">Returer</span>
            <strong>{returer}</strong>
            <span className="dampad liten">
              en motor med fel verkstadskoppling går att hitta här (AK-16.6)
            </span>
          </div>
        </div>
      )}

      {!verkstäder.laddar && !verkstäder.fel && rader.length === 0 && (
        <Tomt>Inga publicerade råd i regionen.</Tomt>
      )}

      {rader.length > 0 && (
        <div className="tabellsvep">
          <table className="tabell">
            <thead>
              <tr>
                <th scope="col">Återförsäljare</th>
                <th scope="col">Region</th>
                <th scope="col">Publicerade</th>
                <th scope="col">Med utfall</th>
                <th scope="col">Andel</th>
                <th scope="col">Försenade</th>
                <th scope="col">Returer</th>
              </tr>
            </thead>
            <tbody>
              {rader.map((r) => (
                <tr key={r.dealerId}>
                  <th scope="row">{r.dealerName}</th>
                  <td className="vanster">{r.region}</td>
                  <td>{r.publishedCount}</td>
                  <td>{r.withOutcomeCount}</td>
                  <td
                    className={
                      r.outcomeRate !== null && r.outcomeRate < 0.5 ? 'lag-traffsakerhet' : undefined
                    }
                  >
                    {visaProcent(r.outcomeRate)}
                  </td>
                  <td className={r.overdueCount > 0 ? 'lag-traffsakerhet' : undefined}>
                    {r.overdueCount}
                  </td>
                  <td>{r.returnCount}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <div className="kort anteckning">
        <h2>Vad urvalet omfattar</h2>
        <ul>
          <li>
            Raderna är <strong>regionens</strong> återförsäljare. Ett regionkontor utan satt region
            ser hela nätverket; ett med region ser sin egen.
          </li>
          <li>
            Nedbrytningen per verkstad är regionkontorets vy, inte verkstadens. En verkstadschef
            som anropar samma endpoint får <code>403</code> – kunden drar gränsen vid att varje
            återförsäljare bara ser sina egna motorer och råd (svar 8, MB-6).
          </li>
          <li>
            <strong>Exporten följer vyns urval.</strong> Den är inte en genväg runt behörigheten
            (AK-12.3) – filen byggs av de rader som redan lämnats ut, inte av en egen fråga mot
            databasen.
          </li>
        </ul>
      </div>
    </div>
  )
}

/**
 * AK-12.3: CSV av exakt de rader som visas. Filen byggs i webbläsaren av data
 * som redan passerat radfiltret, så exporten kan inte innehålla mer än vyn.
 */
function ExportKnapp({ rader }: { rader: Verkstadsrad[] }) {
  function exportera() {
    const rubriker = [
      'Återförsäljare',
      'Region',
      'Publicerade',
      'Med utfall',
      'Andel med utfall',
      'Försenade',
      'Returer',
    ]

    const celler = rader.map((r) => [
      r.dealerName,
      r.region,
      String(r.publishedCount),
      String(r.withOutcomeCount),
      r.outcomeRate === null ? '' : (r.outcomeRate * 100).toFixed(1).replace('.', ','),
      String(r.overdueCount),
      String(r.returnCount),
    ])

    // Semikolon och BOM: svensk Excel läser komma som decimaltecken och
    // UTF-8 utan BOM som Latin-1, och då blir Göteborg oläsligt.
    const csv =
      '﻿' + [rubriker, ...celler].map((rad) => rad.map(citera).join(';')).join('\r\n')

    const url = URL.createObjectURL(new Blob([csv], { type: 'text/csv;charset=utf-8' }))
    const länk = document.createElement('a')
    länk.href = url
    länk.download = 'uppfoljning.csv'
    länk.click()
    URL.revokeObjectURL(url)
  }

  return (
    <button type="button" className="knapp" onClick={exportera}>
      Exportera CSV
    </button>
  )
}

const citera = (värde: string) =>
  /[";\r\n]/.test(värde) ? '"' + värde.replace(/"/g, '""') + '"' : värde
