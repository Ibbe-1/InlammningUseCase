import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { api, läsToken, närTokenUpphör, sparaToken } from '../api/klient'
import type { Konto, Roll } from '../api/typer'

interface Session {
  konto: Konto
  namn: string
  email: string
}

interface AuthVärde {
  session: Session | null
  laddar: boolean
  loggaIn: (email: string, lösenord: string) => Promise<void>
  loggaUt: () => void
}

const AuthKontext = createContext<AuthVärde | null>(null)

/**
 * Sessionen i klienten. Rollen som styr navigationen läses ur
 * `GET /api/auth/me`, alltså ur tokens claims – inte ur något vyn kommit ihåg.
 * Skillnaden spelar roll: en roll som bara finns i klientens state går att
 * ändra i devtools, och då ska API:t neka ändå (AK-13.5). Det gör det, och
 * den här filen är inte det som skyddar datan.
 */
export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(null)
  const [laddar, setLaddar] = useState(läsToken() !== null)

  const loggaUt = useCallback(() => {
    sparaToken(null)
    setSession(null)
  }, [])

  // Ett 401 var som helst i appen betyder att token gått ut. Då ska vyn inte
  // visa en röd ruta – användaren ska tillbaka till inloggningen.
  useEffect(() => {
    närTokenUpphör(() => setSession(null))
  }, [])

  // Vid omladdning finns token kvar i localStorage men kan ha gått ut. Att
  // fråga API:t vem man är, i stället för att lita på det sparade, är
  // skillnaden mellan en session och en gissning.
  useEffect(() => {
    if (läsToken() === null) return

    let avbruten = false

    api
      .mittKonto()
      .then((konto) => {
        if (!avbruten) setSession({ konto, namn: '', email: '' })
      })
      .catch(() => {
        if (!avbruten) loggaUt()
      })
      .finally(() => {
        if (!avbruten) setLaddar(false)
      })

    return () => {
      avbruten = true
    }
  }, [loggaUt])

  const loggaIn = useCallback(async (email: string, lösenord: string) => {
    const svar = await api.loggaIn(email, lösenord)
    sparaToken(svar.token)

    const konto = await api.mittKonto()
    setSession({ konto, namn: svar.displayName, email: svar.email })
  }, [])

  const värde = useMemo<AuthVärde>(
    () => ({ session, laddar, loggaIn, loggaUt }),
    [session, laddar, loggaIn, loggaUt],
  )

  return <AuthKontext.Provider value={värde}>{children}</AuthKontext.Provider>
}

export function useAuth() {
  const värde = useContext(AuthKontext)
  if (värde === null) throw new Error('useAuth användes utanför AuthProvider')
  return värde
}

/**
 * Startvyn per roll. Varje vy-PR flyttar sin roll hit från /konto allt
 * eftersom vyn finns – ingen roll pekas mot en adress som inte är byggd.
 */
export const startsidaFörRoll: Record<Roll, string> = {
  Analytiker: '/mina-raad',
  Verkstadschef: '/inkorg',
  Tekniker: '/mina-uppdrag',
  Regionkontor: '/uppfoljning',
  Admin: '/konto',
}
