// Typerna speglar DTO:erna i InlammningUseCase/Contracts/Contracts.cs.
// Enumvärdena serialiseras med namn (JsonStringEnumConverter i Program.cs),
// så strängarna här är samma strängar som domänen använder – inte en egen
// uppsättning som behöver översättas.

export type Roll = 'Analytiker' | 'Verkstadschef' | 'Tekniker' | 'Regionkontor' | 'Admin'

export type Status = 'Utkast' | 'Nytt' | 'Mottaget' | 'Inbokat' | 'Åtgärdat' | 'Återsänt'

export type Prioritet = 'Låg' | 'Medel' | 'Hög'

export type Rådtyp = 'Kontroll' | 'Byte' | 'Justering'

export type Utfallsvärde = 'FelBekräftat' | 'IngetFelHittat' | 'KundeInteUtföra'

export type Segment = 'Marint' | 'Industri'

export interface Inloggning {
  token: string
  expiresAt: string
  email: string
  displayName: string
  role: Roll
  dealerId: string | null
  technicianId: string | null
}

export interface Konto {
  id: string
  role: Roll
  dealerId: string | null
  technicianId: string | null
  region: string | null
}

export interface Motor {
  serialNumber: string
  model: string
  segment: Segment
  operatingHours: number
  customerId: string
  dealerId: string
}

export interface Utfall {
  result: Utfallsvärde
  workPerformed: string
  hours: number
  registeredBy: string
  registeredAt: string
}

export interface Händelse {
  eventType: string
  actorId: string
  timestamp: string
  payload: string
}

export interface Serviceråd {
  id: string
  engineSerial: string
  dealerId: string
  status: Status
  priority: Prioritet
  advisoryType: Rådtyp
  signalType: string
  observation: string
  recommendedAction: string | null
  createdAt: string
  publishedAt: string | null
  dueDate: string | null
  isOverdue: boolean
  assignedTechnicianId: string | null
  scheduledDate: string | null
  returnComment: string | null
  returnCount: number
  outcome: Utfall | null
  engine: Motor | null
}

export interface MotorUppslag {
  engine: Motor
  dealerName: string | null
  dealerRegion: string | null
}

export interface Återförsäljare {
  id: string
  name: string
  region: string
  country: string
}

export interface Tekniker {
  id: string
  name: string
  certifications: string[]
}

export interface Träffsäkerhetsrad {
  group: string
  faultConfirmed: number
  noFaultFound: number
  couldNotPerform: number
  accuracy: number | null
}

/** Kundens två nyckeltal (svar 10). Andel med utfall står först, överallt. */
export interface Nyckeltal {
  publishedCount: number
  withOutcomeCount: number
  outcomeRate: number | null
  accuracy: Träffsäkerhetsrad[]
}

export interface Verkstadsrad {
  dealerId: string
  dealerName: string
  region: string
  publishedCount: number
  withOutcomeCount: number
  outcomeRate: number | null
  overdueCount: number
  returnCount: number
}
