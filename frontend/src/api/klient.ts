import type {
  Händelse,
  Inloggning,
  Konto,
  MotorUppslag,
  Nyckeltal,
  Serviceråd,
  Tekniker,
  Verkstadsrad,
  Återförsäljare,
} from './typer'

const NYCKEL = 'serviceraad.session'

/**
 * Ett fel från API:t, med statuskoden kvar. Vyerna behöver skilja på
 * "du får inte" (403) och "det gick inte att spara" (400) – samma röda ruta
 * för båda gör missbruksberättelserna osynliga i gränssnittet.
 */
export class ApiFel extends Error {
  readonly status: number

  constructor(status: number, meddelande: string) {
    super(meddelande)
    this.name = 'ApiFel'
    this.status = status
  }

  get ärBehörighetsfel() {
    return this.status === 401 || this.status === 403
  }
}

export function läsToken(): string | null {
  try {
    return localStorage.getItem(NYCKEL)
  } catch {
    // Privat läge eller blockerad lagring. Appen ska fungera, man får logga
    // in igen vid omladdning.
    return null
  }
}

export function sparaToken(token: string | null) {
  try {
    if (token === null) localStorage.removeItem(NYCKEL)
    else localStorage.setItem(NYCKEL, token)
  } catch {
    /* se läsToken */
  }
}

/** Sätts av AuthProvider: ett 401 mitt i en vy ska logga ut, inte visa en röd ruta. */
let vidUtloggning: () => void = () => {}

export function närTokenUpphör(callback: () => void) {
  vidUtloggning = callback
}

async function anrop<T>(sökväg: string, init?: RequestInit): Promise<T> {
  const token = läsToken()

  const svar = await fetch(sökväg, {
    ...init,
    headers: {
      ...(init?.body ? { 'Content-Type': 'application/json' } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
  })

  if (svar.status === 401) {
    sparaToken(null)
    vidUtloggning()
    throw new ApiFel(401, 'Sessionen har gått ut. Logga in igen.')
  }

  // 403 kommer med tom kropp, med flit: inte motormodell, inte kundnamn, inte
  // ens i ett felmeddelande (DomainExceptionMiddleware). Texten hör därför
  // hemma här, inte i svaret.
  if (svar.status === 403) {
    throw new ApiFel(403, 'Du har inte behörighet till det här.')
  }

  if (!svar.ok) {
    const text = await svar.text()
    let meddelande = text || `Något gick fel (${svar.status}).`

    try {
      const kropp = JSON.parse(text) as { error?: string }
      if (kropp.error) meddelande = kropp.error
    } catch {
      /* svaret var inte JSON – använd texten som den är */
    }

    throw new ApiFel(svar.status, meddelande)
  }

  if (svar.status === 204) return undefined as T

  return (await svar.json()) as T
}

const get = <T,>(sökväg: string) => anrop<T>(sökväg)
const post = <T,>(sökväg: string, kropp?: unknown) =>
  anrop<T>(sökväg, { method: 'POST', body: kropp === undefined ? undefined : JSON.stringify(kropp) })

export interface NyttRådFormulär {
  engineSerial: string
  signalType: string
  advisoryType: string
  priority: string
  observation: string
  recommendedAction?: string | null

  /** AK-04.3: åsidosatt mottagare kräver en orsak, och båda hamnar i loggen. */
  overrideDealerId?: string
  overrideReason?: string
}

export const api = {
  loggaIn: (email: string, password: string) =>
    post<Inloggning>('/api/auth/login', { email, password }),

  mittKonto: () => get<Konto>('/api/auth/me'),

  minaRåd: () => get<Serviceråd[]>('/api/advisories/mine'),
  inkorg: () => get<Serviceråd[]>('/api/advisories/inbox'),
  minaUppdrag: () => get<Serviceråd[]>('/api/technicians/me/jobs'),

  råd: (id: string) => get<Serviceråd>(`/api/advisories/${id}`),
  händelser: (id: string) => get<Händelse[]>(`/api/advisories/${id}/events`),

  motor: (serienummer: string) =>
    get<MotorUppslag>(`/api/engines/${encodeURIComponent(serienummer)}`),
  återförsäljare: () => get<Återförsäljare[]>('/api/dealers'),
  minaTekniker: () => get<Tekniker[]>('/api/technicians'),

  skapaRåd: (formulär: NyttRådFormulär) => post<Serviceråd>('/api/advisories', formulär),
  publicera: (id: string) => post<Serviceråd>(`/api/advisories/${id}/publish`),
  kvittera: (id: string) => post<Serviceråd>(`/api/advisories/${id}/acknowledge`),

  fördela: (id: string, technicianId: string | null, scheduledDate: string | null) =>
    post<Serviceråd>(`/api/advisories/${id}/assign`, { technicianId, scheduledDate }),

  återsänd: (id: string, comment: string) =>
    post<Serviceråd>(`/api/advisories/${id}/return`, { comment }),

  routaOm: (id: string, dealerId: string) =>
    post<Serviceråd>(`/api/advisories/${id}/reroute`, { dealerId }),

  registreraUtfall: (id: string, result: string, workPerformed: string, hours: number) =>
    post<Serviceråd>(`/api/advisories/${id}/outcome`, { result, workPerformed, hours }),

  nyckeltal: (perSignaltyp = false) =>
    get<Nyckeltal>(`/api/analytics/accuracy?bySignalType=${perSignaltyp}`),

  verkstadsjämförelse: () => get<Verkstadsrad[]>('/api/analytics/dealer-response'),
}
