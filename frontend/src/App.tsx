import { Navigate, Route, Routes } from 'react-router-dom'
import type { ReactNode } from 'react'
import { AuthProvider, startsidaFörRoll, useAuth } from './auth/auth'
import { Skal } from './components/Skal'
import { Laddar } from './components/tillstand'
import { LoggaIn } from './pages/LoggaIn'
import { MittKonto } from './pages/MittKonto'
import { IngenVy } from './pages/IngenVy'
import { Inkorg } from './pages/Inkorg'
import { BokaInOchFordela } from './pages/BokaInOchFordela'
import { MinaUppdrag } from './pages/MinaUppdrag'
import { MinaServiceraad } from './pages/MinaServiceraad'
import { NyttServiceraad } from './pages/NyttServiceraad'
import { Traffsakerhet } from './pages/Traffsakerhet'
import { Uppfoljning } from './pages/Uppfoljning'
import type { Roll } from './api/typer'

/** Oinloggad användare ska till inloggningen, inte till en tom vy. */
function KräverInloggning({ children }: { children: ReactNode }) {
  const { session, laddar } = useAuth()

  if (laddar) return <Laddar text="Kontrollerar sessionen…" />
  if (!session) return <Navigate to="/logga-in" replace />

  return <>{children}</>
}

/**
 * Rollkrav i routern. Det här är bekvämlighet, inte säkerhet: den som går runt
 * den får 403 av API:t ändå (AK-13.5), och det är den kontrollen som räknas.
 * Skillnaden mot att gömma knappen är att användaren slipper klicka sig fram
 * till ett nekande.
 */
function KräverRoll({ roller, children }: { roller: Roll[]; children: ReactNode }) {
  const { session } = useAuth()

  if (session && !roller.includes(session.konto.role))
    return <Navigate to={startsidaFörRoll[session.konto.role]} replace />

  return <>{children}</>
}

function Start() {
  const { session, laddar } = useAuth()

  if (laddar) return <Laddar text="Kontrollerar sessionen…" />
  if (!session) return <Navigate to="/logga-in" replace />

  return <Navigate to={startsidaFörRoll[session.konto.role]} replace />
}

/**
 * Inloggningsvyn, men bara för den som inte redan är inloggad.
 *
 * Utan det här steget blir en lyckad inloggning osynlig: sessionen sätts,
 * men routern står kvar på /logga-in och renderar formuläret igen. Användaren
 * ser ingen skillnad och måste redigera adressfältet för att komma in.
 *
 * Omdirigeringen ligger här och inte i formuläret, eftersom den gäller två fall
 * och inte ett: dels precis efter inloggningen, dels när någon öppnar
 * /logga-in med en session som redan finns i localStorage.
 */
function BaraOinloggad() {
  const { session, laddar } = useAuth()

  if (laddar) return <Laddar text="Kontrollerar sessionen…" />
  if (session) return <Navigate to={startsidaFörRoll[session.konto.role]} replace />

  return <LoggaIn />
}

export default function App() {
  return (
    <AuthProvider>
      <Routes>
        <Route path="/logga-in" element={<BaraOinloggad />} />
        <Route
          element={
            <KräverInloggning>
              <Skal />
            </KräverInloggning>
          }
        >
          <Route path="/" element={<Start />} />
          <Route path="/konto" element={<MittKonto />} />

          <Route
            path="/inkorg"
            element={
              <KräverRoll roller={['Verkstadschef']}>
                <Inkorg />
              </KräverRoll>
            }
          />
          <Route
            path="/inkorg/:id"
            element={
              <KräverRoll roller={['Verkstadschef']}>
                <BokaInOchFordela />
              </KräverRoll>
            }
          />

          <Route
            path="/mina-uppdrag"
            element={
              <KräverRoll roller={['Tekniker']}>
                <MinaUppdrag />
              </KräverRoll>
            }
          />

          <Route
            path="/mina-raad"
            element={
              <KräverRoll roller={['Analytiker']}>
                <MinaServiceraad />
              </KräverRoll>
            }
          />
          <Route
            path="/nytt-raad"
            element={
              <KräverRoll roller={['Analytiker']}>
                <NyttServiceraad />
              </KräverRoll>
            }
          />
          <Route
            path="/traffsakerhet"
            element={
              <KräverRoll roller={['Analytiker', 'Regionkontor']}>
                <Traffsakerhet />
              </KräverRoll>
            }
          />

          <Route
            path="/uppfoljning"
            element={
              <KräverRoll roller={['Regionkontor']}>
                <Uppfoljning />
              </KräverRoll>
            }
          />

          <Route path="*" element={<IngenVy />} />
        </Route>
      </Routes>
    </AuthProvider>
  )
}
