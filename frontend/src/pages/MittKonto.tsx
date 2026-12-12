import { useAuth } from '../auth/auth'
import { Hämtat } from '../components/tillstand'
import { useHämta } from '../api/useHamta'
import { api } from '../api/klient'

/**
 * Vad den inloggade faktiskt har för behörighet, läst ur API:t och inte ur
 * klientens minne. Vyn finns för att behörighetsmatrisen ska gå att se under
 * en demo: rollen, verkstaden och teknikerkopplingen är de claims som
 * radfiltret arbetar på (US-13).
 */
export function MittKonto() {
  const { session } = useAuth()
  const tillstånd = useHämta(() => api.mittKonto(), [])

  return (
    <div className="sida">
      <h1>Mitt konto</h1>
      <p className="ingress">
        Rollen och kopplingarna nedan kommer ur token, inte ur den här vyn. Det är dem
        radfiltret i applikationslagret arbetar på – ett anrop direkt mot API:t nekas
        likadant som ett knapptryck här.
      </p>

      <Hämtat tillstånd={tillstånd}>
        {(konto) => (
          <dl className="kort fakta">
            {session?.namn && (
              <>
                <dt>Namn</dt>
                <dd>{session.namn}</dd>
              </>
            )}
            {session?.email && (
              <>
                <dt>E-postadress</dt>
                <dd>{session.email}</dd>
              </>
            )}
            <dt>Roll</dt>
            <dd>
              <span className="rollmarkor">{konto.role}</span>
            </dd>
            <dt>Återförsäljare</dt>
            <dd>{konto.dealerId ?? <span className="tomt-varde">ingen – rollen är inte knuten till en verkstad</span>}</dd>
            <dt>Tekniker</dt>
            <dd>{konto.technicianId ?? <span className="tomt-varde">ingen teknikerkoppling</span>}</dd>
            <dt>Region</dt>
            <dd>{konto.region ?? <span className="tomt-varde">hela nätverket</span>}</dd>
          </dl>
        )}
      </Hämtat>
    </div>
  )
}
