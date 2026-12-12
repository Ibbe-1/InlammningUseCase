import { Navigate, Route, Routes } from 'react-router-dom'
import type { ReactNode } from 'react'
import { AuthProvider, startsidaFörRoll, useAuth } from './auth/auth'
import { Skal } from './components/Skal'
import { Laddar } from './components/tillstand'
import { LoggaIn } from './pages/LoggaIn'
import { MittKonto } from './pages/MittKonto'
import { IngenVy } from './pages/IngenVy'

/** Oinloggad användare ska till inloggningen, inte till en tom vy. */
function KräverInloggning({ children }: { children: ReactNode }) {
  const { session, laddar } = useAuth()

  if (laddar) return <Laddar text="Kontrollerar sessionen…" />
  if (!session) return <Navigate to="/logga-in" replace />

  return <>{children}</>
}

function Start() {
  const { session, laddar } = useAuth()

  if (laddar) return <Laddar text="Kontrollerar sessionen…" />
  if (!session) return <Navigate to="/logga-in" replace />

  return <Navigate to={startsidaFörRoll[session.konto.role]} replace />
}

export default function App() {
  return (
    <AuthProvider>
      <Routes>
        <Route path="/logga-in" element={<LoggaIn />} />
        <Route
          element={
            <KräverInloggning>
              <Skal />
            </KräverInloggning>
          }
        >
          <Route path="/" element={<Start />} />
          <Route path="/konto" element={<MittKonto />} />
          <Route path="*" element={<IngenVy />} />
        </Route>
      </Routes>
    </AuthProvider>
  )
}
