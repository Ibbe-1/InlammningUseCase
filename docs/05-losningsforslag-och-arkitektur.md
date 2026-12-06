# 05 – Lösningsförslag och arkitektur

## Lösningen i en mening

Ett ställe där analytikerns iakttagelse blir ett **spårbart serviceråd** som
automatiskt når rätt återförsäljare, **fördelas till en namngiven tekniker**,
åtgärdas, och där utfallet skickas tillbaka till analysen – så att slingan
sluts.

## Målbild (to-be)

```
   Motor ──telemetri──▶ Analysverktyg (finns redan)
                               │
                               │  Sam skapar råd
                               ▼
   ┌───────────────────────────────────────────────────────┐
   │                     SERVICERÅD                        │
   │                                                       │
   │   Råd ──routing──▶ Verkstadens inkorg                 │
   │    ▲                        │                         │
   │    │                  kvittens                        │
   │    │                        ▼                         │
   │    │              Fördelas till tekniker              │
   │    │                        │                         │
   │  träffsäkerhet              ▼                         │
   │    │                 Tina åtgärdar                    │
   │    │                        │                         │
   │    │               registrerar utfall                 │
   │    └────────────────────────┘                         │
   └───────────────────────────────────────────────────────┘
                               │
                               ▼
         Sam får svar: gjordes det, hittades något, var det rätt
```

## Teknikval

Volvokoncernen anställer .NET-utvecklare i Göteborg till plattformar för
drifttid och service. Stacken nedan är vald för att ligga nära det.

| Lager | Val | Varför |
|---|---|---|
| Backend | **.NET 10, ASP.NET Core Web API** | Koncernens stack, lång supporthorisont |
| Datalager | **EF Core 10** + Azure SQL / PostgreSQL | Relationsdata med tydliga samband; migrations i kod |
| Frontend | **Blazor WebAssembly** | Ett språk genom hela stacken, kortare väg för ett .NET-team |
| Auth | **Microsoft Entra ID**, OAuth 2.0 / OIDC, rollbaserad | Återförsäljare finns redan i partnerkatalogen (🔶 verifiera) |
| Meddelanden | **Azure Service Bus** | Avkopplar telemetri-inflöde och notiser från webb-API:t |
| Notiser | Azure Communication Services (e-post) | Räcker för MVP; SMS/push senare |
| Hosting | Azure App Service + Container Apps | Driftsmodell koncernen redan har |
| Loggning | Serilog → Application Insights | Spårbarhet och felsökning |
| Tester | xUnit, FluentAssertions, Testcontainers | Affärslogik + integration mot riktig databas |
| CI/CD | GitHub Actions | Bygg, test och deploy per PR |

## Arkitektur

**Lagerindelad monolit, modulärt uppdelad** – inte mikrotjänster. Volymerna i
caset (🔶 okänt antal råd per månad, fråga 3) motiverar inte distribuerad
komplexitet. Modulgränserna gör det möjligt att bryta ut delar senare.

```
┌─────────────────────────────────────────────────────────┐
│  Presentation      Blazor WASM  │  REST API (minimal)   │
├─────────────────────────────────────────────────────────┤
│  Application       Use cases, validering, behörighet    │
│                    CreateAdvisory, AcknowledgeAdvisory, │
│                    AssignTechnician, RegisterOutcome,   │
│                    GetDealerInbox, GetTechnicianJobs    │
├─────────────────────────────────────────────────────────┤
│  Domain            Advisory, Engine, Dealer, Technician │
│                    Outcome, statusmaskin, affärsregler  │
├─────────────────────────────────────────────────────────┤
│  Infrastructure    EF Core, Service Bus, e-post,        │
│                    motorregister, telemetri             │
└─────────────────────────────────────────────────────────┘
```

Beroenden pekar **inåt**: Domain känner inte till databasen.

## Domänmodell

```
Engine (motor)
  SerialNumber (PK)  Model  CustomerId  DealerId  OperatingHours

Dealer (återförsäljare)
  DealerId (PK)  Name  Region  Country  ContactEmail

Technician (tekniker)
  TechnicianId (PK)  DealerId (FK)  Name  Certifications[]  Active

Advisory (serviceråd)
  AdvisoryId (PK)  EngineSerial (FK)  DealerId (FK)
  CreatedByAnalyst  CreatedAt  SignalType
  Priority {Akut, Hög, Planerad}
  Observation  RecommendedAction  ResponseDeadline
  AssignedTechnicianId (FK, nullable)   ← US-15
  ScheduledDate (nullable)
  Status {Utkast, Nytt, Mottaget, Inbokat, Åtgärdat, Avvisat}

Outcome (utfall)
  OutcomeId (PK)  AdvisoryId (FK, 1:1)
  FaultConfirmed {Ja, Nej, Delvis}
  PartsReplaced[]  LabourHours  TechnicianNote  RegisteredBy  RegisteredAt

AdvisoryEvent (händelselogg, append-only)
  EventId (PK)  AdvisoryId (FK)  EventType  ActorId  Timestamp  Payload
```

`Technician` hör till en `Dealer`. En tekniker kan bara tilldelas råd för
motorer som den egna verkstaden ansvarar för – samma regel som behörigheten i
US-13, uttryckt i domänen i stället för i gränssnittet.

### Statusmaskin

```
Utkast ──publicera──▶ Nytt ──kvittera──▶ Mottaget
                       │                    │
                       │                    │ boka in
                       │                    │ datum + tekniker
                       │                    ▼
                       │                 Inbokat
                       │                    │
                       │                    │ registrera utfall
                       │                    ▼
                       │                Åtgärdat
                       │                    │
                       └──────avvisa────────┘
                                 │
                                 ▼
                             Avvisat
                          (orsak krävs)
```

Två regler är inbyggda i statusmaskinen, inte påminnelser i gränssnittet:

| Regel | Varför | Krav |
|---|---|---|
| **`Inbokat` kräver både datum och tilldelad tekniker** | Sam bad om att råden *fördelas till en tekniker*. En verkstad är inte en mottagare, en person är. | US-15 |
| **`Åtgärdat` kräver ett `Outcome`** | Det är hela svaret på *"Hittade de något?"*. Utan tvånget blir utfallet frivilligt, och frivilligt blir inte gjort. | US-08 |

## API, utvalda endpoints

| Metod | Rutt | Roll |
|---|---|---|
| `POST` | `/api/advisories` | Analytiker |
| `POST` | `/api/advisories/{id}/publish` | Analytiker |
| `GET` | `/api/advisories/inbox` | Återförsäljare |
| `POST` | `/api/advisories/{id}/acknowledge` | Återförsäljare |
| `POST` | `/api/advisories/{id}/assign` | Återförsäljare |
| `GET` | `/api/technicians/me/jobs` | Tekniker |
| `POST` | `/api/advisories/{id}/outcome` | Tekniker |
| `POST` | `/api/advisories/{id}/reject` | Återförsäljare |
| `GET` | `/api/analytics/accuracy` | Analytiker, regionkontor |
| `GET` | `/api/analytics/dealer-response` | Regionkontor |
| `GET` | `/api/advisories/{id}/events` | Alla med åtkomst till rådet |

`POST /assign` tar `technicianId` och `scheduledDate` i samma anrop, eftersom
statusmaskinen kräver båda för att gå till `Inbokat`. Två separata anrop skulle
göra det möjligt att hamna i ett halvtillstånd.

## Integrationer

| System | Riktning | Innehåll |
|---|---|---|
| Motorregister / produktdata | in | serienummer → modell, kund, ansvarig återförsäljare |
| Telemetri / analysplattform | in | signaltyp, mätserie som underlag |
| Återförsäljarens DMS | ut/in | 🔶 öppen fråga 7 – API först, filexport som reserv |
| Entra ID / partnerkatalog | in | identitet och roller, inklusive teknikerlistan per verkstad |

## Säkerhet och dataskydd

- **Behörighet i applikationslagret**, inte bara i gränssnittet. Varje
  förfrågan kontrolleras mot `DealerId` på rådet – en återförsäljare kan inte
  gissa ett ID och nå någon annans data.
- **Teknikern ser bara sina egna tilldelade råd.** Teknikerrollen är smalare
  än planerarrollen.
- **Dataminimering:** återförsäljaren ser slutsatsen och det underlag som
  behövs för åtgärden, inte hela motorns historik (🔶 fråga 8).
- **Append-only händelselogg** ger spårbarhet utan att kunna redigeras.
- **Ingen kunddata i loggar.** Serienummer pseudonymiseras i telemetri.

## Teststrategi

| Nivå | Vad |
|---|---|
| Enhet | Statusmaskinen, deadline-beräkning, och de två tvingande reglerna: `Inbokat` utan tekniker ska kastas, `Åtgärdat` utan utfall ska kastas |
| Integration | API + riktig databas via Testcontainers, inklusive behörighetsnekande och tilldelning över verkstadsgräns |
| Kontrakt | Schema mot motorregistret |
| Manuellt | Genomgång av flödet i prototypen med Sam och en riktig serviceplanerare |

## Alternativ vi övervägde

| Alternativ | Varför inte |
|---|---|
| Mejlutskick med en webblänk, inget system | Är i princip nuläget. Löser P1 men varken fördelningen eller utfallet. |
| Bygga in i återförsäljarnas DMS | Många olika system i nätverket, ingen gemensam överblick, och Sam bad om *ett* ställe |
| Mikrotjänster från dag ett | Drift- och komplexitetskostnad som volymen inte bär |
| Ren mobilapp | Planeraren jobbar vid dator; responsiv webb räcker för teknikern vid motorn och kostar mindre |

## Leveransplan

| Sprint | Innehåll |
|---|---|
| 1 | Domänmodell, statusmaskin, skapa + publicera råd (US-01, US-02) |
| 2 | Routing, verkstadsinkorg, kvittens och **fördelning till tekniker** (US-04, US-05, US-06, US-15) |
| 3 | Utfall och återkoppling till analytiker (US-08, US-10), behörighet (US-13, US-14) |
| 4 | Notiser, träffsäkerhet, uppföljningsvyer (US-07, US-11, US-12) |
