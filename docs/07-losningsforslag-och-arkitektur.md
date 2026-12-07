# 07 – Lösningsförslag och arkitektur

## Lösningen i en mening

Ett ställe där analytikerns iakttagelse blir ett **spårbart serviceråd** som
automatiskt når rätt återförsäljare, **fördelas till en namngiven tekniker**,
åtgärdas, och där utfallet skickas tillbaka till analysen – så att slingan
sluts.

## Målbild (to-be)

Kundens egna ord för flödet, ur svar 1: *"I systemet skapar analytikern rådet,
det går till motorns återförsäljare, chefen tilldelar en tekniker och
teknikern rapporterar utfallet."*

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
   │    │  återsänt              ▼                         │
   │    │  (fel verkstad)  Chefen fördelar                 │
   │    │  med kommentar   till en tekniker                │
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

Pilen tillbaka till analytikern finns i två varianter, och det är lätt att
blanda ihop dem: **utfallet** (det normala slutet) och **returen** av ett
felroutat råd (svar 2). Den första sluter slingan, den andra reparerar
adresseringen.

## Teknikval

| Lager | Val | Varför |
|---|---|---|
| Backend | **.NET 10, ASP.NET Core Web API** | Kursens stack för Del B; koncernen anställer .NET-utvecklare i Göteborg till just drifttids- och serviceplattformar |
| Frontend | **React** (Vite, TypeScript) | Kursens stack för Del B. Separat SPA mot Web API:t, vilket gör API-ytan till den enda vägen in – samma väg som en framtida DMS-integration använder |
| Datalager | **EF Core 10** + SQL Server/PostgreSQL | Relationsdata med tydliga samband, migrations i kod. `Engine` och `Dealer` **seedas** (svar 2 och 3) |
| Inloggning | **Konton och roller i applikationen, JWT mot API:t** | Som vecka 4: användare autentiseras, får en token med roll-claims, och `[Authorize(Roles = "...")]` skyddar varje endpoint |
| Notiser | E-post via SMTP/transaktionstjänst, skickat från ett bakgrundsjobb | Räcker för MVP. SMS och push senare |
| Jobb | Bakgrundstjänst i API-processen (`BackgroundService`) för påminnelser och eskalering | 200 råd i månaden behöver ingen köinfrastruktur |
| Loggning | Serilog, strukturerad logg · separat säkerhetslogg för nekanden | Spårbarhet och felsökning (NFR-8) |
| Tester | xUnit, FluentAssertions, `WebApplicationFactory` för API-tester | Affärslogik och behörighet |
| CI/CD | GitHub Actions | Bygg, test och deploy per PR |

### Vad som ändrades, och varför

Tidigare version av det här dokumentet föreslog **Blazor WebAssembly**,
**Microsoft Entra ID** och **Azure Service Bus**. Del B ska byggas med .NET 10
Web API och React, med inloggning och roller i applikationen. Ändringarna:

| Tidigare | Nu | Konsekvens |
|---|---|---|
| Blazor WebAssembly | **React** (Vite, TypeScript) | Frontend är ett eget projekt som pratar REST. Ingen delad C#-modell mellan klient och server, så API-kontraktet måste vara uttalat – det är en fördel, inte en förlust |
| Entra ID / OIDC | **Egna konton + JWT med roll-claims** | Rollerna i [06](06-behorighet-och-dataatkomst.md) blir claims i token i stället för gruppmedlemskap i en katalog. `DealerId` och `TechnicianId` ligger som claims, aldrig som parametrar i anropet |
| Azure Service Bus | **`BackgroundService` i API-processen** | En komponent mindre att drifta. Påminnelser och eskalering (US-07) blir ett schemalagt jobb mot databasen |
| Entra ID som teknikerkälla | **Teknikerlistan i egen databas**, förvaltad av verkstaden | `Dealer` äger sina `Technician`-rader |
| Externt motorregister som förutsättning | **`Engine` och `Dealer` är egna, seedade tabeller** | Svar 2: *"Varje motor hör till exakt en återförsäljare i systemet. Motorerna och kopplingen kan seedas."* Integrationen är inte längre en förutsättning för MVP |

De två sista raderna tog bort antaganden snarare än att lägga till några. Att
återförsäljarna skulle finnas i koncernens partnerkatalog var 🔶, och att
kopplingen motor → verkstad skulle hämtas ur ett externt register var också
🔶. Båda är borta.

## Arkitektur

**Lagerindelad monolit, modulärt uppdelad** – inte mikrotjänster. Kunden anger
**ca 200 råd per månad och några tusen uppkopplade motorer**, och säger
uttryckligen att prestanda inte är huvudproblemet (svar 3). Det är två
tiopotenser från att motivera distribuerad komplexitet. Modulgränserna gör det
möjligt att bryta ut delar senare om volymen växer.

```
┌─────────────────────────────────────────────────────────┐
│  Klient            React SPA (Vite, TypeScript)         │
│                    fetch mot REST, JWT i Authorization  │
└─────────────────────────────────────────────────────────┘
                            │  HTTPS / JSON
┌─────────────────────────────────────────────────────────┐
│  API               ASP.NET Core Web API                 │
│                    [Authorize(Roles = ...)], DTO:er     │
├─────────────────────────────────────────────────────────┤
│  Application       Use cases, validering, radfilter     │
│                    CreateAdvisory, AcknowledgeAdvisory, │
│                    AssignTechnician, RegisterOutcome,   │
│                    ReturnAdvisory, RerouteAdvisory,     │
│                    GetDealerInbox, GetTechnicianJobs    │
├─────────────────────────────────────────────────────────┤
│  Domain            Advisory, Engine, Dealer, Technician  │
│                    Outcome, statusmaskin, affärsregler  │
├─────────────────────────────────────────────────────────┤
│  Infrastructure    EF Core + seeddata, e-post,          │
│                    telemetri, bakgrundsjobb             │
└─────────────────────────────────────────────────────────┘
```

Beroenden pekar **inåt**: Domain känner inte till databasen, och inte till
HTTP.

Use case-namnen i `Application` är samma use cases som i
[03](03-use-cases.md) – UC-1 är `CreateAdvisory`, UC-3 är `AssignTechnician`,
UC-4 är `RegisterOutcome`, UC-5 är `ReturnAdvisory`. Dokumentationen och koden
ska gå att läsa mot varandra.

## Domänmodell

```
Engine (motor)                                    seedad
  SerialNumber (PK)  Model  Segment  CustomerId
  DealerId (FK, obligatorisk)  OperatingHours
  Segment {Marint, Industri}                      ← svar 4

Dealer (återförsäljare)                           seedad
  DealerId (PK)  Name  Region  Country  ContactEmail

Technician (tekniker)
  TechnicianId (PK)  DealerId (FK)  Name  Certifications[]  Active

Advisory (serviceråd)
  AdvisoryId (PK)  EngineSerial (FK)  DealerId (FK)
  CreatedByAnalyst  CreatedAt  SignalType
  AdvisoryType {Kontroll, Byte, Justering}        ← svar 4, obligatorisk
  Priority {Låg, Medel, Hög}                      ← svar 5
    Hög = 72 h · Medel = 336 h · Låg = 720 h (max 30 dygn)
  DueDate (härlett ur Priority, ej redigerbart)    ← svar 5
  Observation                                     ← obligatorisk, min 20 tecken
  RecommendedAction (nullable)                    ← vår utökning, se nedan
  AssignedTechnicianId (FK, nullable)             ← US-15
  ScheduledDate (nullable)
  ReturnComment (nullable)                        ← svar 2
  Status {Utkast, Nytt, Mottaget, Inbokat, Åtgärdat, Återsänt}

Outcome (utfall)
  OutcomeId (PK)  AdvisoryId (FK, 1:1)
  Result {Fel bekräftat, Inget fel hittat,       ← svar 6
          Kunde inte utföra}
  WorkPerformed (obligatorisk)                    ← "vad som gjordes"
  TimeSpent (obligatorisk)                        ← "hur lång tid det tog"
  RegisteredBy  RegisteredAt
  (PartsReplaced utgår – behövs inte i v1, svar 6)

AdvisoryEvent (händelselogg, append-only)
  EventId (PK)  AdvisoryId (FK)  EventType  ActorId  Timestamp  Payload
```

`Engine.DealerId` är **obligatorisk**, inte nullbar. Svar 2: varje motor hör
till exakt en återförsäljare. Det tog bort hela fallet "motorn saknar ansvarig
verkstad" och därmed kön `Ej tilldelat` som fanns i förra versionen.

`Technician` hör till en `Dealer`. En tekniker kan bara tilldelas råd för
motorer som den egna verkstaden ansvarar för – samma regel som behörigheten i
US-13, uttryckt i domänen i stället för i gränssnittet. Det är den regeln som
gör MB-3 omöjlig även i en ny endpoint som glömmer rollkontrollen.

### Obligatoriska fält, enligt kunden

Svar 4 är den normativa listan över vad ett råd måste innehålla för att
teknikern ska kunna agera utan att ringa tillbaka:

| Fält | Varifrån |
|---|---|
| `EngineSerial` | anges av analytikern |
| `Engine.Model` (motortyp) | hämtas med motorn |
| `Engine.Segment` | hämtas med motorn |
| `Engine.OperatingHours` | hämtas med motorn |
| `AdvisoryType` | väljs: Kontroll / Byte / Justering |
| `Priority` | väljs: Låg / Medel / Hög |
| `DueDate` | förifylls av prioriteten, går att skriva över |
| `Observation` | skrivs av analytikern – *"en beskrivning av vad vi ser i motordatan"* |

`RecommendedAction` står **inte** i kundens lista. Fältet är kvar, men som
nullbart och märkt som vår utökning. Minimilängden på 20 tecken – argumentet
att *"kontrollera kylvätskan på motor X"* är för tunt att skicka till en
tekniker – ligger nu på `Observation`, som kunden faktiskt kräver. Regeln var
värd att behålla; fältet den satt på var inte värt att försvara.

Regeln blev dessutom viktigare av svar 8: verkstaden ser motorns uppgifter och
**analytikerns beskrivning, inte rådatan**. `Observation` är därmed det *enda*
underlaget verkstaden får.

### Förfallodatum härleds, det sätts inte

Svar 5: *"Hög = inom 3 dagar, Medel = inom 14 dagar, Låg = vid nästa service,
max 30 dagar. Förfallodatumet följer av prioriteten."*

| Prioritet | Svarstid | Timmar |
|---|---|---|
| `Hög` | inom 3 dygn | 72 |
| `Medel` | inom 14 dygn | 336 |
| `Låg` | vid nästa service, **max 30 dygn** | 720 |

`DueDate` är en **ren funktion av `Priority` och `CreatedAt`**, inte ett
inmatningsfält. Vår tidigare version lät analytikern skriva över datumet och
loggade avvikelsen; *"följer av prioriteten"* lämnar inget utrymme för det, så
överskrivningen är borttagen tillsammans med UC-1 A3. Ett fält mindre att
validera, och en regel mindre som kan tolkas olika per verkstad.

Våra gissningar var `Hög` = 24 h och `Medel` = 7 dygn – **tre gånger för
korta**. Eftersom samma tal avgör vad som räknas som försenat hade
uppföljningen visat ett nätverk som missar sina deadlines när det i själva
verket håller dem.

🔶 Följdfråga 13: styr `AdvisoryType` något mer i systemet än rapportering? Av
svar 10 vet vi att den är en **rapportdimension**. Om en `Byte` ska kräva något
särskilt i utfallet blir typen också en affärsregel.

### Utfallet och de två måtten

Svar 6 ger utfallets tre värden, svar 10 de två mått som ska beräknas ur dem.

```
Andel råd med utfall  =  råd med Outcome / publicerade råd
                         baslinje ca 33 %, mål "nästan alla"

Träffsäkerhet         =  Result == Fel bekräftat
                         ─────────────────────────────────────
                         Fel bekräftat + Inget fel hittat
                         grupperas per AdvisoryType (svar 10)
```

**`Kunde inte utföra` ligger utanför nämnaren.** Raden innehåller ingen
bedömning av signalen – teknikern kom inte åt att titta – och att räkna den som
ett missat fel hade straffat analysen för något som hände i verkstaden. Den
redovisas i stället som ett eget tal vid sidan av, så att den inte göms.
🔶 Det är vårt beslut, inte kundens: följdfråga 16.

Det *första* måttet står före det andra i alla vyer. En träffsäkerhet räknad
på en tredjedel av råden mäter ingenting, och det är precis nuläget.

🔶 Följdfråga 17: *"per typ av råd"* kan betyda `AdvisoryType` eller
`SignalType`. Vi grupperar förvalt på `AdvisoryType`, eftersom det är kundens
egen term ur svar 4, och behåller `SignalType` som alternativ eftersom det är
den gruppering som faktiskt kan avgöra om en signal ska dras tillbaka.

### Statusmaskin

```
Utkast ──publicera──▶ Nytt ──kvittera──▶ Mottaget
   ▲                   │                    │
   │                   │                    │ boka in
   │                   │                    │ datum + tekniker
   │                   │                    ▼
   │                   │                 Inbokat
   │                   │                    │
   │                   │                    │ registrera utfall
   │                   │                    ▼
   │                   │                Åtgärdat  ← slut
   │                   │
   │      ┌────────────┴──────────┬────────────────┐
   │      │  återsänd av chefen   │                │
   │      │  (kommentar krävs)    ▼                ▼
   │      └──────────────────▶ Återsänt ◀──────────┘
   │                              │
   └────── analytikern routar ────┘
           om till annan verkstad
```

Fyra regler är inbyggda i statusmaskinen, inte påminnelser i gränssnittet:

| Regel | Varför | Krav |
|---|---|---|
| **`Inbokat` kräver både datum och tilldelad tekniker** | Sam bad om att råden *fördelas till en tekniker*. En verkstad är inte en mottagare, en person är. | US-15, AK-15.1, AK-15.2 |
| **`Åtgärdat` kräver ett `Outcome`** | Det är hela svaret på *"Hittade de något?"*. Utan tvånget blir utfallet frivilligt, och frivilligt blir inte gjort. Det är också vad som stänger MB-4. | US-08, AK-08.3 |
| **`Återsänt` kräver en kommentar** | Svar 2: chefen skickar tillbaka rådet *med en kommentar*. Utan den vet analytikern inte vart det ska i stället. | US-06, AK-06.3 |
| **`Återsänt` är inte terminalt** | Rådet går tillbaka till analytikern och kan routas om, med historiken kvar. Ett felroutat råd ska repareras, inte kastas. | US-16, AK-16.1 |

Det finns **ingen endpoint som sätter status direkt.** Status är alltid en
följd av en handling – publicera, kvittera, tilldela, registrera utfall,
återsända, routa om. Det är avsiktligt: en `PATCH /status` hade öppnat varje
genväg som missbruksberättelserna beskriver.

**Vad som ändrades mot förra versionen:** statusen `Avvisat` är borta och
ersatt av `Återsänt`. `Avvisat` var terminalt – rådet stängdes och analytikern
fick börja om från ett nytt råd. Kundens variant håller rådet levande: det går
tillbaka med en kommentar, routas om och behåller sin historik. Det är både
enklare och bättre.

🔶 Följdfråga 11: kan ett återsänt råd någonsin **stängas** helt, eller ska det
alltid vidare till en annan verkstad? Som modellen står nu kan ett råd som är
felaktigt i sak bara skickas runt, aldrig avslutas. Det är en känd lucka, inte
en förbisedd.

## API, utvalda endpoints

| Metod | Rutt | Roll | Use case |
|---|---|---|---|
| `POST` | `/api/advisories` | `Analytiker` | UC-1 |
| `POST` | `/api/advisories/{id}/publish` | `Analytiker` | UC-1 |
| `POST` | `/api/advisories/{id}/reroute` | `Analytiker`, `Regionkontor` | UC-1 A5, US-16 |
| `GET` | `/api/advisories/inbox` | `Verkstadschef` | UC-2 |
| `GET` | `/api/advisories/{id}` | alla med åtkomst till raden | UC-2, UC-7 |
| `POST` | `/api/advisories/{id}/acknowledge` | `Verkstadschef` | UC-2 |
| `POST` | `/api/advisories/{id}/assign` | `Verkstadschef` | UC-3 |
| `POST` | `/api/advisories/{id}/return` | `Verkstadschef` | UC-5 |
| `GET` | `/api/technicians/me/jobs` | `Tekniker` | UC-4 |
| `POST` | `/api/advisories/{id}/outcome` | `Tekniker` | UC-4 |
| `GET` | `/api/advisories/{id}/events` | alla med åtkomst till raden | UC-7 |
| `GET` | `/api/analytics/accuracy` | `Analytiker`, `Regionkontor` | UC-6 |
| `GET` | `/api/analytics/dealer-response` | `Regionkontor` | UC-6 |

`POST /assign` tar `technicianId` och `scheduledDate` i **samma** anrop,
eftersom statusmaskinen kräver båda för att gå till `Inbokat`. Två separata
anrop skulle göra det möjligt att hamna i ett halvtillstånd.

`POST /return` kräver `comment` i kroppen. Tom kommentar ger `400`, och
statusen är oförändrad.

`POST /reroute` tar `dealerId` och sätter status tillbaka till `Nytt` hos den
nya verkstaden. Returkommentaren och den tidigare mottagaren står kvar i
händelseloggen – rådet byter adress, det byter inte historia.

Det finns medvetet **ingen** `PUT` eller `DELETE` på `/outcome` eller
`/events`. Rättelser är nya händelser (MB-5, MB-7).

Varje endpoint har två kontroller: `[Authorize(Roles = ...)]` på rollen och
ett **radfilter** i handlern mot `DealerId` eller `AssignedTechnicianId` ur
tokenens claims. Båda beskrivs i
[06](06-behorighet-och-dataatkomst.md#hur-det-är-implementerat-inte-bara-ritat).

## Integrationer och seeddata

| System | Riktning | Status i MVP |
|---|---|---|
| **Motorer och återförsäljare** | – | **Seedade tabeller i vår egen databas** (svar 2 och 3). Påhittad data är godkänd av kunden |
| Telemetri / mätserier | in | Stubbad bakom ett gränssnitt. Påhittade mätserier i seeddata. **Visas bara för analytikern** (svar 8) |
| E-post | ut | Notiser, påminnelser, eskalering |
| Externt motorregister / produktdata | in | **Senare.** Inte en förutsättning för MVP – kopplingen motor → verkstad finns redan hos oss |
| Återförsäljarens DMS | – | **Utanför v1.** Svar 7: egen inloggning, ingen integration med verkstadssystem i första versionen. Flyttad till avgränsningarna i [08](08-avgransningar-risker-och-nasta-steg.md) |

Seeddata för Del B behöver, i den här ordningen: några `Dealer`-rader i olika
regioner, ett par `Technician` per verkstad, några tusen `Engine` fördelade på
återförsäljarna med `Segment` satt, och en uppsättning `Advisory` i alla
statusar – inklusive minst ett `Återsänt` och ett `Åtgärdat` med
`FaultConfirmed = Nej`, så att träffsäkerhetsvyn har något att visa som inte
är 100 %.

## Säkerhet och dataskydd

- **Behörighet i applikationslagret**, inte bara i gränssnittet. Varje
  förfrågan kontrolleras mot `DealerId` på rådet – en verkstad kan inte
  gissa ett ID och nå någon annans data (MB-2).
- **Roll och `DealerId` kommer från token**, aldrig från anropets kropp eller
  query. Annars vore behörigheten en fråga om att byta ett värde.
- **Teknikern ser bara sina egna tilldelade råd.** Teknikerrollen är smalare
  än chefsrollen, också inom samma verkstad.
- **Dataminimering:** verkstaden ser slutsatsen och det underlag som behövs
  för åtgärden, inte motorns rådata. **Bekräftat i svar 8** – 🔶 borta.
  Fältmatrisen finns i [06](06-behorighet-och-dataatkomst.md).
- **Append-only händelselogg** ger spårbarhet utan att kunna redigeras.
- **Separat säkerhetslogg** för nekade anrop (NFR-8), läsbar bara för `Admin`.
- **Ingen kunddata i loggar.** Serienummer pseudonymiseras i telemetri.

## Teststrategi

| Nivå | Vad |
|---|---|
| Enhet | Statusmaskinen och de fyra tvingande reglerna: `Inbokat` utan tekniker ska kasta, `Åtgärdat` utan komplett utfall ska kasta, `Återsänt` utan kommentar ska kasta, och `Återsänt → Nytt` ska bevara händelseloggen. `DueDate` = 72 / 336 / 720 h per prioritet. Båda måtten, inklusive att `Kunde inte utföra` hålls utanför nämnaren och att tom nämnare inte blir 0 % |
| Integration | API via `WebApplicationFactory` mot en riktig databas: hela flödet UC-1 → UC-4, returflödet UC-5 → UC-1 A5, och **ett test per missbruksberättelse** enligt tabellen i [04](04-krav-och-user-stories.md#missbruksberättelser--tester) |
| Frontend | Komponenttester på formulärens valideringar, så att gränssnittet säger samma sak som domänen |
| Manuellt | Genomgång av flödet i prototypen med Sam och en riktig verkstadschef |

Behörighetstesterna är **integrationstester, inte enhetstester**. En
enhetstestad regel som inte är kopplad till endpointen skyddar ingenting.

## Alternativ vi övervägde

| Alternativ | Varför inte |
|---|---|
| Mejlutskick med en webblänk, inget system | Är i princip nuläget, som ger svar på vart tredje råd. Löser P1 men varken fördelningen eller utfallet |
| Bygga in i återförsäljarnas DMS | Många olika system i nätverket, ingen gemensam överblick, och Sam bad om *ett* ställe |
| Mikrotjänster från dag ett | 200 råd i månaden bär inte drift- och komplexitetskostnaden |
| Ren mobilapp | Chefen jobbar vid dator; responsiv webb räcker för teknikern vid motorn och kostar mindre |
| Server-renderad MVC i stället för React + API | Hade fungerat, men API:t behövs ändå för DMS-integrationen. Ett API med två konsumenter är ärligare än ett gränssnitt med ett påklistrat API |
| Behålla `Avvisat` som terminal status | Kunden beskriver en retur, inte ett avslut. Ett stängt råd tvingar analytikern att skapa ett nytt och tappa historiken |

## Leveransplan

| Sprint | Innehåll |
|---|---|
| 1 | Domänmodell, statusmaskin, seeddata, konton och roller, skapa + publicera råd (US-01, US-02, US-13 grunden) |
| 2 | Routing, verkstadsinkorg, kvittens, **fördelning till tekniker** och returflödet (US-04, US-05, US-06, US-15, US-16) |
| 3 | Utfall och återkoppling till analytiker (US-08, US-10), **kundens två nyckeltal** (US-11), behörighet fullt ut och händelselogg (US-13, US-14) |
| 4 | Notiser och uppföljningsvyer (US-07, US-12). US-03 och US-09 ligger sist, som Could – US-03 dessutom i konflikt med svar 8 |

Inloggning och roller ligger i sprint 1, inte sprint 3. Att bygga sju vyer och
sedan lägga på behörigheten är det säkraste sättet att få en behörighetsmodell
som bara finns i gränssnittet.
