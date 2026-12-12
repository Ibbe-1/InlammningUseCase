import { NavLink, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/auth'
import type { Roll } from '../api/typer'

interface NavPost {
  till: string
  text: string
  roller: Roll[]
}

/**
 * Navigationen per roll. Listan växer med en post per vy-PR, och den är
 * medvetet en lista och inte sju `if`-satser utspridda i skalet.
 *
 * Att en länk inte syns är **inte** skyddet. Rollkravet ligger på endpointen
 * och radfiltret i applikationslagret (AK-13.5) – det här är bara att slippa
 * visa en användare en vy hen ändå nekas av.
 */
const navigation: NavPost[] = [
  { till: '/mina-raad', text: 'Mina serviceråd', roller: ['Analytiker'] },
  { till: '/nytt-raad', text: 'Nytt serviceråd', roller: ['Analytiker'] },
  { till: '/traffsakerhet', text: 'Träffsäkerhet', roller: ['Analytiker', 'Regionkontor'] },
  { till: '/inkorg', text: 'Inkorg', roller: ['Verkstadschef'] },
  { till: '/uppfoljning', text: 'Uppföljning', roller: ['Regionkontor'] },
  { till: '/mina-uppdrag', text: 'Mina uppdrag', roller: ['Tekniker'] },
  { till: '/konto', text: 'Mitt konto', roller: ['Analytiker', 'Verkstadschef', 'Tekniker', 'Regionkontor', 'Admin'] },
]

export function Skal() {
  const { session, loggaUt } = useAuth()
  const roll = session?.konto.role

  const poster = navigation.filter((post) => roll !== undefined && post.roller.includes(roll))

  return (
    <div className="skal">
      <header className="toppfält">
        <div className="marke">
          <span className="marke-prick" aria-hidden="true" />
          <span>Serviceråd</span>
        </div>

        <nav aria-label="Huvudnavigation">
          {poster.map((post) => (
            <NavLink key={post.till} to={post.till}>
              {post.text}
            </NavLink>
          ))}
        </nav>

        <div className="konto">
          {roll && <span className="rollmarkor">{roll}</span>}
          <button type="button" className="knapp tom" onClick={loggaUt}>
            Logga ut
          </button>
        </div>
      </header>

      <main>
        <Outlet />
      </main>
    </div>
  )
}
