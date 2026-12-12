import { useState } from 'react'
import { api } from '../api/klient'
import { useHämta } from '../api/useHamta'
import { Felruta, Laddar, Tomt } from '../components/tillstand'
import { visaProcent } from '../components/format'

/** Baslinjen ur svar 1: i dag får ungefär vart tredje råd ett svar. */
const BASLINJE = 0.33

/** 🔶 AK-11.5: under tio utfall är en grupp inte ett mått, den är en indikation. */
const OSÄKER_UNDER = 10

/**
 * Vy 6 – kundens svar 10, mer eller mindre ord för ord.
 *
 * Ordningen är avsiktlig: **andel råd med utfall** står först, träffsäkerheten
 * under. En träffsäkerhet räknad på en tredjedel av råden mäter ingenting, och
 * det är precis nuläget.
 */
export function Traffsakerhet() {
  const [perSignaltyp, setPerSignaltyp] = useState(false)
  const nyckeltal = useHämta(() => api.nyckeltal(perSignaltyp), [perSignaltyp])

  if (nyckeltal.laddar) return <Laddar text="Räknar nyckeltal…" />
  if (nyckeltal.fel)
    return (
      <div className="sida">
        <Felruta fel={nyckeltal.fel} laddaOm={nyckeltal.laddaOm} />
      </div>
    )
  if (!nyckeltal.data) return null

  const n = nyckeltal.data
  const mot = n.outcomeRate === null ? null : n.outcomeRate - BASLINJE

  const bekräftade = n.accuracy.reduce((s, r) => s + r.faultConfirmed, 0)
  const utanFel = n.accuracy.reduce((s, r) => s + r.noFaultFound, 0)
  const kundeInte = n.accuracy.reduce((s, r) => s + r.couldNotPerform, 0)
  const totalTräffsäkerhet = bekräftade + utanFel === 0 ? null : bekräftade / (bekräftade + utanFel)

  return (
    <div className="sida">
      <h1>Utfall och träffsäkerhet</h1>
      <p className="ingress">
        Kundens två nyckeltal ur svar 10. Andelen råd som får ett utfall står först – det är det
        enda talet som har både en baslinje och ett mål, och utan svar mäter träffsäkerheten
        ingenting.
      </p>

      <div className="nyckeltalsrad">
        <div className="kort nyckeltal framhavd">
          <span className="nyckeltalstext">Andel råd med utfall</span>
          <strong>{visaProcent(n.outcomeRate)}</strong>
          <span className="dampad liten">
            {n.withOutcomeCount} av {n.publishedCount} publicerade råd
          </span>
          {mot !== null && (
            <span className={mot >= 0 ? 'mot-baslinje battre' : 'mot-baslinje samre'}>
              {mot >= 0 ? '+' : ''}
              {Math.round(mot * 100)} procentenheter mot baslinjen ca 33 %
            </span>
          )}
        </div>

        <div className="kort nyckeltal">
          <span className="nyckeltalstext">Träffsäkerhet</span>
          <strong>{visaProcent(totalTräffsäkerhet)}</strong>
          <span className="dampad liten">
            {bekräftade} bekräftade av {bekräftade + utanFel} bedömda signaler
          </span>
        </div>

        <div className="kort nyckeltal">
          <span className="nyckeltalstext">Kunde inte utföra</span>
          <strong>{kundeInte}</strong>
          <span className="dampad liten">
            redovisas, men räknas varken i täljaren eller nämnaren
          </span>
        </div>
      </div>

      <div className="filterrad">
        <div className="chipgrupp" role="group" aria-label="Gruppering">
          <button
            type="button"
            className={perSignaltyp ? 'chip' : 'chip vald'}
            onClick={() => setPerSignaltyp(false)}
          >
            Per typ av råd
          </button>
          <button
            type="button"
            className={perSignaltyp ? 'chip vald' : 'chip'}
            onClick={() => setPerSignaltyp(true)}
          >
            Per signaltyp
          </button>
        </div>
        <span className="dampad liten">
          {perSignaltyp
            ? 'Vår utökning. Den gruppering som kan avgöra om en enskild signal ska dras tillbaka.'
            : 'Kundens egen term ur svar 4, och därför förvald.'}
        </span>
      </div>

      {n.accuracy.length === 0 ? (
        <Tomt>Inga registrerade utfall i perioden.</Tomt>
      ) : (
        <div className="tabellsvep">
          <table className="tabell">
            <thead>
              <tr>
                <th scope="col">{perSignaltyp ? 'Signaltyp' : 'Rådtyp'}</th>
                <th scope="col">Fel bekräftat</th>
                <th scope="col">Inget fel hittat</th>
                <th scope="col">Kunde inte utföra</th>
                <th scope="col">Träffsäkerhet</th>
              </tr>
            </thead>
            <tbody>
              {n.accuracy.map((rad) => {
                const bedömda = rad.faultConfirmed + rad.noFaultFound
                const osäker = bedömda < OSÄKER_UNDER
                const låg = rad.accuracy !== null && rad.accuracy < 0.6 && !osäker

                return (
                  <tr key={rad.group}>
                    <th scope="row">{rad.group}</th>
                    <td>{rad.faultConfirmed}</td>
                    <td>{rad.noFaultFound}</td>
                    <td>{rad.couldNotPerform}</td>
                    <td className={låg ? 'lag-traffsakerhet' : undefined}>
                      {osäker ? (
                        <span className="osaker" title={'Bara ' + bedömda + ' bedömda utfall'}>
                          ({visaProcent(rad.accuracy)})
                        </span>
                      ) : (
                        visaProcent(rad.accuracy)
                      )}
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}

      <div className="kort anteckning">
        <h2>Hur talen räknas</h2>
        <ul>
          <li>
            <strong>Andel råd med utfall</strong> = råd med registrerat utfall delat med
            publicerade råd. Utkast räknas inte – de har aldrig nått någon verkstad.
          </li>
          <li>
            <strong>Träffsäkerhet</strong> = <code>Fel bekräftat</code> delat med{' '}
            <code>Fel bekräftat + Inget fel hittat</code>.
          </li>
          <li>
            <code>Kunde inte utföra</code> ligger <strong>utanför</strong> nämnaren. Raden
            innehåller ingen bedömning av signalen, och att räkna den som ett missat fel hade
            straffat analysen för något som hände i verkstaden. 🔶 Det är vårt beslut, inte
            kundens (följdfråga 16).
          </li>
          <li>
            Grupper med färre än {OSÄKER_UNDER} bedömda utfall visas{' '}
            <span className="osaker">(inom parentes)</span> – få mätpunkter ska se osäkra ut, inte
            precisa.
          </li>
          <li>
            Tom nämnare ger <strong>–</strong>, inte 0 %. Ingen data är inte samma sak som ett
            dåligt resultat.
          </li>
        </ul>
        <p className="dampad liten">
          Systemet mäter, men stänger inte av signaler automatiskt. Och analytikern kan inte
          redigera de utfall som mäter analysen (MB-7).
        </p>
      </div>
    </div>
  )
}
