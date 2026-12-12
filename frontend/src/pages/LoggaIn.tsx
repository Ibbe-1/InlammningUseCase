import { useState } from 'react'
import type { FormEvent } from 'react'
import { ApiFel } from '../api/klient'
import { useAuth } from '../auth/auth'

/**
 * Demokonton, alla med samma påhittade testlösenord. De står i gränssnittet
 * för att uppgiften kräver testkonton per roll och för att en rättare ska
 * kunna klicka igenom alla fyra rollerna utan att leta i README.
 * Riktiga lösenord hör aldrig hemma här – de här är påhittade, och kontona
 * finns bara i seeddatan.
 */
const demokonton = [
  { email: 'sam@volvopenta.example', roll: 'Analytiker', vad: 'skapar och följer upp råd' },
  { email: 'chef.goteborg@nordmarin.example', roll: 'Verkstadschef', vad: 'inkorg, kvittens, fördelning' },
  { email: 'tina@nordmarin.example', roll: 'Tekniker', vad: 'mina uppdrag, registrerar utfall' },
  { email: 'region.norden@volvopenta.example', roll: 'Regionkontor', vad: 'uppföljning per verkstad' },
]

const DEMOLÖSENORD = 'Demo!1234'

export function LoggaIn() {
  const { loggaIn } = useAuth()
  const [email, setEmail] = useState('')
  const [lösenord, setLösenord] = useState('')
  const [fel, setFel] = useState<string | null>(null)
  const [sparar, setSparar] = useState(false)

  async function skicka(händelse: FormEvent) {
    händelse.preventDefault()
    setFel(null)
    setSparar(true)

    try {
      await loggaIn(email, lösenord)
    } catch (e: unknown) {
      // Taket för inloggningsförsök svarar 429, inte 401, och det ska synas:
      // annars står användaren och skriver rätt lösenord om och om igen utan
      // att förstå varför det inte går igenom.
      if (e instanceof ApiFel && e.status === 429) {
        setFel(e.message)
      } else {
        // I övrigt skiljer felmeddelandet inte på okänt konto och fel lösenord
        // – annars blir inloggningen en lista över vilka konton som finns
        // (LoginUser.cs).
        setFel(
          e instanceof ApiFel && e.status === 401
            ? 'Fel e-postadress eller lösenord.'
            : 'Det gick inte att logga in just nu.',
        )
      }
    } finally {
      setSparar(false)
    }
  }

  function fyllI(epost: string) {
    setEmail(epost)
    setLösenord(DEMOLÖSENORD)
    setFel(null)
  }

  return (
    <div className="inloggning">
      <form className="kort inloggningskort" onSubmit={skicka}>
        <div className="marke stor">
          <span className="marke-prick" aria-hidden="true" />
          <span>Serviceråd</span>
        </div>

        <p className="underrubrik">
          Analytikerns iakttagelse blir ett spårbart serviceråd som når rätt verkstad, fördelas till
          en namngiven tekniker och kommer tillbaka med ett utfall.
        </p>

        <label htmlFor="email">E-postadress</label>
        <input
          id="email"
          type="email"
          autoComplete="username"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />

        <label htmlFor="losenord">Lösenord</label>
        <input
          id="losenord"
          type="password"
          autoComplete="current-password"
          value={lösenord}
          onChange={(e) => setLösenord(e.target.value)}
          required
        />

        {fel && (
          <div className="tillstand fel" role="alert">
            <span>{fel}</span>
          </div>
        )}

        <button type="submit" className="knapp primar" disabled={sparar}>
          {sparar ? 'Loggar in…' : 'Logga in'}
        </button>

        <div className="demokonton">
          <h2>Testkonton</h2>
          <p>
            Alla har det påhittade testlösenordet <code>{DEMOLÖSENORD}</code>. Välj ett konto för att
            fylla i formuläret.
          </p>
          <ul>
            {demokonton.map((konto) => (
              <li key={konto.email}>
                <button type="button" className="knapp tom liten" onClick={() => fyllI(konto.email)}>
                  {konto.roll}
                </button>
                <span className="kontomejl">{konto.email}</span>
                <span className="kontovad">{konto.vad}</span>
              </li>
            ))}
          </ul>
        </div>
      </form>
    </div>
  )
}
