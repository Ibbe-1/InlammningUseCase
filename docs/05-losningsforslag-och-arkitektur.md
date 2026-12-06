# 05 – Lösningsförslag och arkitektur

## Lösningen i en mening

Ett system där analytikerns iakttagelse blir ett **spårbart serviceråd** som
automatiskt når rätt återförsäljare, kvitteras, åtgärdas, och där utfallet
skickas tillbaka till analysen – så att slingan sluts.

## Målbild (to-be)

```
   Motor ──telemetri──▶ Analysverktyg (finns redan)
                               │
                               │  analytikern skapar råd
                               ▼
        ┌──────────────────────────────────────────────┐
        │              SERVICERÅD                      │
        │                                              │
        │   Råd ──routing──▶ Återförsäljarens inkorg   │
        │    ▲                        │                │
        │    │                   kvittens, bokning     │
        │    │                        ▼                │
        │  statistik            Tekniker åtgärdar      │
        │  träffsäkerhet             │                 │
        │    │                  registrerar utfall     │
        │    └────────────────────────┘                │
        └──────────────────────────────────────────────┘
                               │
                               ▼
                 Analytikern ser vad som hände sedan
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
│                    RegisterOutcome, GetDealerInbox      │
├─────────────────────────────────────────────────────────┤
│  Domain            Advisory, Engine, Dealer, Outcome    │
│                    Statusmaskin, affärsregler           │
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

Advisory (serviceråd)
  AdvisoryId (PK)  EngineSerial (FK)  DealerId (FK)
  CreatedByAnalyst  CreatedAt  SignalType
  Priority {Akut, Hög, Planerad}
  Observation  RecommendedAction  ResponseDeadline
  Status {Utkast, Nytt, Mottaget, Inbokat, Åtgärdat, Avvisat}

Outcome (utfall)
  OutcomeId (PK)  AdvisoryId (FK, 1:1)
  FaultConfirmed {Ja, Nej, Delvis}
  PartsReplaced[]  LabourHours  TechnicianNote  RegisteredBy  RegisteredAt

AdvisoryEvent (händelselogg, append-only)
  EventId (PK)  AdvisoryId (FK)  EventType  ActorId  Timestamp  Payload
```

### Statusmaskin

```
Utkast ──publicera──▶ Nytt ──kvittera──▶ Mottaget ──boka──▶ Inbokat
                       │                     │                 │
                       └──────avvisa─────────┴─────────────────┘
                                   │                 │
                                   ▼            registrera utfall
                               Avvisat               │
                            (orsak krävs)            ▼
                                                 Åtgärdat
```

**Regel:** `Åtgärdat` kan inte sättas utan ett `Outcome`. Det är hela
poängen med "vad som hände sedan" – den tvingas fram av statusmaskinen,
inte av en påminnelse.

## API, utvalda endpoints

| Metod | Rutt | Roll |
|---|---|---|
| `POST` | `/api/advisories` | Analytiker |
| `POST` | `/api/advisories/{id}/publish` | Analytiker |
| `GET` | `/api/advisories/inbox` | Återförsäljare |
| `POST` | `/api/advisories/{id}/acknowledge` | Återförsäljare |
| `POST` | `/api/advisories/{id}/schedule` | Återförsäljare |
| `POST` | `/api/advisories/{id}/outcome` | Återförsäljare, tekniker |
| `POST` | `/api/advisories/{id}/reject` | Återförsäljare |
| `GET` | `/api/analytics/accuracy` | Analytiker, regionkontor |
| `GET` | `/api/analytics/dealer-response` | Regionkontor |
| `GET` | `/api/advisories/{id}/events` | Alla med åtkomst till rådet |

## Integrationer

| System | Riktning | Innehåll |
|---|---|---|
| Motorregister / produktdata | in | serienummer → modell, kund, ansvarig återförsäljare |
| Telemetri / analysplattform | in | signaltyp, mätserie som underlag |
| Återförsäljarens DMS | ut/in | 🔶 öppen fråga 7 – API först, filexport som reserv |
| Entra ID / partnerkatalog | in | identitet och roller |

## Säkerhet och dataskydd

- **Behörighet i applikationslagret**, inte bara i gränssnittet. Varje
  förfrågan kontrolleras mot `DealerId` på rådet – en återförsäljare kan inte
  gissa ett ID och nå någon annans data.
- **Dataminimering:** återförsäljaren ser slutsatsen och det underlag som
  behövs för åtgärden, inte hela motorns historik (🔶 fråga 8).
- **Append-only händelselogg** ger spårbarhet utan att kunna redigeras.
- **Ingen kunddata i loggar.** Serienummer pseudonymiseras i telemetri.

## Teststrategi

| Nivå | Vad |
|---|---|
| Enhet | Statusmaskinen, deadline-beräkning, regeln "inget utfall → inte Åtgärdat" |
| Integration | API + riktig databas via Testcontainers, inklusive behörighetsnekande |
| Kontrakt | Schema mot motorregistret |
| Manuellt | Genomgång av flödet i prototypen med kunden |

## Alternativ vi övervägde

| Alternativ | Varför inte |
|---|---|
| Mejlutskick med en webblänk, inget system | Löser P1 men inte P5–P7. Utfallet fångas aldrig. |
| Bygga in i återförsäljarnas DMS | Många olika system i nätverket, ingen gemensam överblick |
| Mikrotjänster från dag ett | Drift- och komplexitetskostnad som volymen inte bär |
| Ren mobilapp | Planeraren jobbar vid dator; responsiv webb räcker och kostar mindre |

## Leveransplan

| Sprint | Innehåll |
|---|---|
| 1 | Domänmodell, statusmaskin, skapa + publicera råd (US-01, US-02) |
| 2 | Routing och återförsäljarinkorg med kvittens (US-04, US-05, US-06) |
| 3 | Utfall och återkoppling till analytiker (US-08, US-10), behörighet (US-13, US-14) |
| 4 | Notiser, träffsäkerhet, uppföljningsvyer (US-07, US-11, US-12) |
