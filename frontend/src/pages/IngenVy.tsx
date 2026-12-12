import { Link } from 'react-router-dom'
import { useAuth } from '../auth/auth'
import { startsidaFörRoll } from '../auth/auth'

export function IngenVy() {
  const { session } = useAuth()
  const start = session ? startsidaFörRoll[session.konto.role] : '/'

  return (
    <div className="sida">
      <h1>Vyn finns inte</h1>
      <p className="ingress">Adressen leder ingenstans i den här versionen.</p>
      <Link className="knapp primar" to={start}>
        Till startsidan
      </Link>
    </div>
  )
}
