# 06 – Teknisk plan

Lösningsförslag, arkitektur, domänmodell, API, behörighetsmodell och de två
mätvärden kunden beställde – i ett dokument. Det är en sammanslagning av det
som tidigare låg i **06 (behörighet och dataåtkomst)** och **07
(lösningsförslag och arkitektur)**. De hörde ihop: behörigheten är en egenskap
hos domänmodellen och API-ytan, inte ett eget lager vid sidan av dem.

| Avsnitt | Svarar på |
|---|---|
| [Lösningen i en mening](#lösningen-i-en-mening) · [Målbild](#målbild-to-be) | Vad vi bygger |
| [Teknikval](#teknikval) · [Arkitektur](#arkitektur) | Hur det hänger ihop |
| [Domänmodell](#domänmodell) · [Statusmaskin](#statusmaskin) | Vilka regler som är tvingande |
| [Utfallet och de två måtten](#utfallet-och-de-två-måtten) | Kundens två nyckeltal, och hur de beräknas |
| [API](#api-utvalda-endpoints) · [Behörighet och dataåtkomst](#behörighet-och-dataåtkomst) | Vem som får göra vad, på vilken rad, och vilka fält som lämnar servern |
| [Teststrategi](#teststrategi) · [Leveransplan](#leveransplan) · [Arbetssätt och CI](#arbetssätt-och-ci) | Hur det verifieras, i vilken ordning det byggs och hur en ändring tar sig in i `main` |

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
| CI/CD | **GitHub Actions** – finns, se [Arbetssätt och CI](#arbetssätt-och-ci) | Bygg, test och länkkontroll på varje PR. En branch och en PR per story, så att varje story har en grön körning bakom sig. Deploy ligger utanför kursens krav |

### Vad som ändrades, och varför

Tidigare version av det här dokumentet föreslog **Blazor WebAssembly**,
**Microsoft Entra ID** och **Azure Service Bus**. Del B ska byggas med .NET 10
Web API och React, med inloggning och roller i applikationen. Ändringarna:

| Tidigare | Nu | Konsekvens |
|---|---|---|
| Blazor WebAssembly | **React** (Vite, TypeScript) | Frontend är ett eget projekt som pratar REST. Ingen delad C#-modell mellan klient och server, så API-kontraktet måste vara uttalat – det är en fördel, inte en förlust |
| Entra ID / OIDC | **Egna konton + JWT med roll-claims** | Rollerna i [06](06-teknisk-plan.md) blir claims i token i stället för gruppmedlemskap i en katalog. `DealerId` och `TechnicianId` ligger som claims, aldrig som parametrar i anropet |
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
[06](06-teknisk-plan.md#hur-det-är-implementerat-inte-bara-ritat).

## Behörighet och dataåtkomst

Två frågor besvaras här, och de är inte samma fråga:

1. **Vad får varje roll göra?** – behörighetsmatrisen nedan.
2. **Vilken data ser varje roll?** – radfiltren och fältmatrisen längre ner.

Skillnaden är viktig i det här caset. Återförsäljarna i nätverket är
**fristående företag**, i vissa fall konkurrenter om samma slutkunder. Två
användare kan ha exakt samma roll och ändå inte ha rätt att se samma rader.
Behörighet per *roll* räcker alltså inte – den måste kombineras med
behörighet per *rad*.

Matriserna är den normativa källan för US-13 och för missbruksberättelserna
MB-1 till MB-7 i [04](04-user-stories.md#missbruksberättelser).

---

## Roller

| Roll | Vem | Tillhör | Persona |
|---|---|---|---|
| `Analytiker` | Analytiker drifttid hos Volvo Penta | Volvo Penta | Sam |
| `Verkstadschef` | Verkstadschef hos en återförsäljare | **en** `Dealer` | Rikard |
| `Tekniker` | Tekniker på en verkstad | **en** `Dealer` | Tina |
| `Regionkontor` | Eftermarknad på Volvo Penta region | en eller flera regioner | Markus |
| `Admin` | Systemförvaltning | Volvo Penta | – |

En användare har **en** roll. Att en person i praktiken kan vara både
chef och tekniker löses med två konton eller med att chefen tilldelar
sig själv – inte med en sammanslagen superroll. 🔶 Att stämma av med kunden
om det finns små verkstäder där samma person gör allt. Svar 7 ger egen
inloggning för verkstadens personal, men säger inget om bemanningen.

`Admin` **förvaltar systemet men läser inte servicerådens innehåll**.
Administration och insyn är två olika saker, och ett administratörskonto som
kan läsa allt är den enklaste vägen runt hela matrisen nedan.

---

## Behörighetsmatris – vad varje roll får göra

| | Analytiker | Verkstadschef | Tekniker | Regionkontor | Admin |
|---|:--:|:--:|:--:|:--:|:--:|
| **Skapa utkast till råd** | ✅ | ⛔ | ⛔ | ⛔ | ⛔ |
| **Publicera råd** | ✅ | ⛔ | ⛔ | ⛔ | ⛔ |
| **Åsidosätta mottagande verkstad** | ✅ orsak krävs | ⛔ | ⛔ | ✅ | ⛔ |
| **Routa om ett `Återsänt` råd** | ✅ | ⛔ | ⛔ | ✅ | ⛔ |
| **Läsa serviceråd** | 🔸 egna råd | 🔸 egen verkstads råd | 🔸 **egna tilldelade + egen verkstads öppna** råd | 🔸 råd i egen region | ⛔ |
| **Kvittera mottaget** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Boka in och fördela till tekniker** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Ändra tilldelning** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Återsända råd till analytikern, med kommentar** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Registrera utfall** | ⛔ | ⛔ | ✅ 🔸 egna tilldelade | ⛔ | ⛔ |
| **Bifoga foto till utfall** (US-09, utanför v1) | ⛔ | ⛔ | ✅ 🔸 egna tilldelade | ⛔ | ⛔ |
| **Ändra eller radera registrerat utfall** | ⛔ | ⛔ | ⛔ | ⛔ | ⛔ |
| **Radera publicerat råd** | ⛔ | ⛔ | ⛔ | ⛔ | ⛔ |
| **Läsa utfall** | ✅ 🔸 egna råd | 🔸 egen verkstads råd | 🔸 egna tilldelade – ett öppet råd har inget utfall | 🔸 egen region | ⛔ |
| **Läsa händelselogg** | 🔸 egna råd | 🔸 egen verkstads råd | 🔸 egna tilldelade + egen verkstads öppna | 🔸 egen region | ⛔ |
| **Redigera händelselogg** | ⛔ | ⛔ | ⛔ | ⛔ | ⛔ |
| **Se träffsäkerhet per rådtyp och signaltyp** | ✅ | ⛔ | ⛔ | ✅ | ⛔ |
| **Se svarstid för egen verkstad** | ⛔ | ✅ | ⛔ | ✅ | ⛔ |
| **Se svarstid per verkstad i nätverket** | ⛔ | ⛔ | ⛔ | ✅ | ⛔ |
| **Exportera CSV** | ✅ egna råd | 🔸 egen verkstad | ⛔ | ✅ egen region | ⛔ |
| **Hantera användare och roller** | ⛔ | ⛔ | ⛔ | ⛔ | ✅ |
| **Hantera verkstadens teknikerlista** | ⛔ | ✅ 🔸 egen verkstad | ⛔ | ⛔ | ✅ |
| **Läsa säkerhetsloggen (nekade anrop)** | ⛔ | ⛔ | ⛔ | ⛔ | ✅ |

**✅** får · **⛔** får inte · **🔸** får, men bara inom sitt radfilter nedan

### Tre rader som är lätta att få fel

- **`Analytiker` får inte kvittera, boka in eller registrera utfall.** Om
  avsändaren kunde stänga sitt eget råd vore återkopplingen inte längre ett
  svar från verkstaden. Det är hela poängen med Sams fråga *"Gjorde de det?"*.
- **`Tekniker` får inte återsända ett råd.** Att ett råd ska tillbaka till avsändaren är
  chefens beslut, inte den enskilda teknikerns (MB-5).
- **`Admin` får inte läsa råd.** Förvaltning kräver inte innehållet.

---

## Radfilter – vilka rader varje roll ser

Rollen avgör *vilka slags* operationer som är tillåtna. Radfiltret avgör
*vilka rader* de får träffa. Filtret tillämpas i applikationslagret, på varje
begäran, även när ID:t är känt.

| Roll | Radfilter på `Advisory` |
|---|---|
| `Analytiker` | `CreatedByAnalyst == användaren`. Ett `Återsänt` råd ligger kvar hos sin egen upphovsman – det är hen som ska routa om det (US-16). 🔶 om analytiker ska se kollegors råd är en öppen fråga till kunden |
| `Verkstadschef` | `Advisory.DealerId == användarens DealerId` |
| `Tekniker` | `Advisory.DealerId == användarens DealerId` **och** (`Advisory.AssignedTechnicianId == användaren` **eller** rådet är öppet, dvs. status `Nytt`, `Mottaget` eller `Inbokat`) |
| `Regionkontor` | `Dealer.Region ∈ användarens regioner` |
| `Admin` | inga rader – `Admin` läser inte råd |

Konsekvenser som är avsiktliga:

- En **lista** returnerar aldrig rader utanför filtret, så ID:n går inte att
  samla in genom att lista först och läsa sen (MB-2).
- Ett **direkt ID-anrop** på en rad utanför filtret svarar `403` och en tom
  svarskropp. Inte motormodell, inte kundnamn, inte ens i ett felmeddelande.
- **Teknikern ser sina egna tilldelade råd och den egna verkstadens öppna
  råd.** Gränsen kunden drar är **per återförsäljare** – *"varje återförsäljare
  ser bara sina egna motorer och råd. Det räcker som gräns"* (svar 8) – och en
  tekniker arbetar i den verkstaden. Hen behöver kunna se vad som ligger och
  väntar på verkstaden för att kunna ta över ett jobb, täcka en sjukfrånvaro
  eller svara i telefon när kunden ringer om sin motor.
- **Men bara det som är öppet, och bara den egna verkstadens.** Ett `Åtgärdat`
  råd som en kollega utförde ligger utanför filtret – där finns ett utfall,
  alltså en annan persons arbete och bedömning, och det behöver teknikern inte
  för att göra sitt eget jobb. Ett `Återsänt` råd ligger hos analytikern, inte
  hos verkstaden. Andra verkstäders råd är aldrig synliga (MB-2).
- **`Mina uppdrag` är inte samma sak som radfiltret.** Vyn (UC-4, vy 5) listar
  bara de råd som är tilldelade teknikern själv – det är hens arbetslista.
  Radfiltret avgör vad hen får *öppna*, vyn vad hen *får i handen*.

### 403 eller 404?

Systemet svarar **`403 Forbidden`**, inte `404 Not Found`, på en rad som finns
men som användaren inte får se. Avvägningen: `404` döljer att resursen
existerar, men gör felsökning och loggning otydlig, och ett `403` läcker bara
att ett ID är upptaget – vilket inte är känslig information här, eftersom ID:n
inte är gissbara och listan ändå är filtrerad. Valet är medvetet och
dokumenterat så att det går att ändra på ett ställe.

---

## Fältmatris – vilken data varje roll ser på ett råd

Dataminimering på fältnivå. Att en roll får *öppna* ett råd betyder inte att
den får se allt på det.

| Fält | Analytiker | Verkstadschef | Tekniker | Regionkontor |
|---|:--:|:--:|:--:|:--:|
| Rådets ID, status, **rådtyp**, prioritet, förfallodatum | ✅ | ✅ | ✅ | ✅ |
| Motorserienummer | ✅ | ✅ | ✅ | ✅ |
| Motortyp, **segment** och drifttimmar | ✅ | ✅ | ✅ | ✅ |
| Beskrivning av vad datan visar, och rekommenderad åtgärd | ✅ | ✅ | ✅ | ✅ |
| Bifogad mätserie / motordata i någon form | ✅ | ⛔ | ⛔ | ⛔ |
| **Motorns fullständiga telemetrihistorik** | ✅ | ⛔ | ⛔ | ⛔ |
| **Slutkundens namn och kontaktuppgifter** | ✅ | ✅ | 🔸 namn, inte kontaktuppgifter | ✅ |
| Övriga motorer hos samma slutkund | ✅ | 🔸 bara de egen verkstad ansvarar för | ⛔ | 🔸 egen region |
| Signaltyp och modellens interna beteckning | ✅ | ✅ | ✅ | ✅ |
| Analytikerns namn | ✅ | ✅ | ✅ | ✅ |
| Tilldelad tekniker | ✅ | ✅ | ✅ | ✅ |
| Verkstadens övriga tekniker | ⛔ | ✅ | ⛔ | ⛔ |
| Utfall: utfallsvärde, vad som gjordes, hur lång tid | ✅ | ✅ | ✅ | ✅ |
| Foto från verkstaden (US-09, utanför v1) | ✅ | ✅ | ✅ | ✅ |
| Händelselogg med aktörsnamn | ✅ | ✅ | ✅ | ✅ |
| Returkommentar från chefen | ✅ | ✅ | ⛔ | ✅ |
| Nyckeltal för **egen** verkstad | ⛔ | ✅ | ⛔ | ✅ |
| Nyckeltal **per verkstad** i nätverket | ⛔ | ⛔ | ⛔ | ✅ |
| Träffsäkerhet per rådtyp och signaltyp | ✅ | ⛔ | ⛔ | ✅ |

**De två raderna om motordata är kundens gräns, inte vår.** Svar 8:
*"Återförsäljaren ser motorns uppgifter (punkt 4) och analytikerns
beskrivning, inte rådatan."*

Det betyder att gränsen ligger längre in än vi hade ritat den. Vi gav
verkstaden **den kurerade mätserien för det enskilda rådet** – argumentet var
att teknikern ska se vad analytikern ser – och höll bara den fullständiga
historiken tillbaka. Kunden säger beskrivning, inte rådata. En kurva ur
motordatan är rådata, så raden gick från ✅ till ⛔ och
[US-03](04-user-stories.md#us-03-s--utanför-v1--uc-1) är ute ur MVP.

Konsekvensen är att **`Beskrivning av vad datan visar` är det enda underlaget
verkstaden får**. Det gör fältets 20-teckenminimum (AK-02.5) till ett tyngre
krav än förut – det är nu hela överföringen av analytikerns kunskap.

🔶 Följdfråga 15: räknas en enskild, kurerad mätserie som *rådata* eller som en
del av *beskrivningen*? Vi har tolkat strikt. Blir svaret det motsatta flyttas
en rad i tabellen ovan, och funktionen kommer tillbaka.

**Gränsen per återförsäljare räcker, och det finns inga landsregler.** Svar 8
bekräftar radfiltret: *"Varje återförsäljare ser bara sina egna motorer och
råd. Det räcker som gräns, och det finns inga särskilda regler per land."*
Vi hade en 🔶 om att en verkstad i ett land kanske inte får se en kund i ett
annat. Den finns inte, och risken *"dataskydd över landsgränser"* är struken
ur [07](07-avgransningar-risker-och-nasta-steg.md).

---

## Hur det är implementerat, inte bara ritat

Behörigheten ligger i **applikationslagret** i
[06](06-teknisk-plan.md#arkitektur). Gränssnittet döljer det
användaren inte får göra, men det är inte skyddet – samma anrop direkt mot
Web API:t nekas likadant (AK-13.5).

| Nivå | Vad som kontrolleras | Var |
|---|---|---|
| **Roll** | Får den här rollen alls göra den här operationen? | `[Authorize(Roles = "...")]` på endpointen |
| **Rad** | Får den här användaren träffa just den här raden? | Radfiltret i varje use case-handler, mot `DealerId` / `AssignedTechnicianId` |
| **Fält** | Vilka fält får serialiseras till det här svaret? | En egen svarsmodell per roll – inte domänentiteten rakt ut |
| **Domän** | Är tillståndet alls giltigt? | `Technician` hör till en `Dealer`; en tilldelning över den gränsen är ett ogiltigt tillstånd, inte ett formulärfel |

Den fjärde nivån är den som gör MB-3 omöjlig även om de tre första skulle
glömmas i en ny endpoint.

### Loggning av nekanden

Varje nekad begäran skrivs till säkerhetsloggen med användare, roll, resurs,
operation och tidpunkt (NFR-8, AK-13.4). Säkerhetsloggen är skild från
händelseloggen på rådet: händelseloggen visar vad som *hände med rådet*,
säkerhetsloggen vad någon *försökte*. Bara `Admin` läser den senare.

### Gränsen mot inloggningen

Rollen kommer från användarens konto i systemet och följer med i den JWT som
Web API:t validerar (NFR-5). Rollen tas **aldrig** från ett fält i anropet
eller från något klienten kan sätta. `DealerId` och `TechnicianId` ligger som
claims på token, inte som parametrar – annars vore MB-2 och MB-3 en fråga om
att byta ett värde i en begäran.

---

## Täckning av missbruksberättelserna

| MB | Nekas av | Nivå |
|---|---|---|
| MB-1 Återförsäljare skapar råd | Rollkrav `Analytiker` på publicering | Roll |
| MB-2 Läser annan verkstads råd | Radfilter på `DealerId` | Rad |
| MB-3 Tilldelar tekniker över verkstadsgräns | `Technician → Dealer` i domänen | Domän |
| MB-4 Stänger råd utan utfall | Statusmaskinen: `Åtgärdat` kräver `Outcome` | Domän |
| MB-5 Tekniker återsänder eller skriver om utfall | Rollkrav på `return`, append-only logg, utfall 1:1 | Roll + Domän |
| MB-6 Verkstadschef jämför sig med nätverket | Rollkrav `Regionkontor` på nätverksnyckeltal, export följer vyns urval | Roll + Fält |
| MB-7 Analytiker ändrar utfall | Ingen skrivrätt på `Outcome`, ingen `PUT`/`DELETE` | Roll + API-yta |

---

## Vad kundens svar ändrade här

| Svar | Ändring i matriserna |
|---|---|
| **1** – *"chefen tilldelar en tekniker"* | Rollen `Återförsäljare` heter nu **`Verkstadschef`**. Kundens ord, inte vårt påhittade "serviceplanerare" |
| **2** – felroutade råd återsänds till analytikern | Raden *"Routa om råd i kön `Ej tilldelat`"* ersatt av **"Routa om ett `Återsänt` råd"**, och den tillhör nu `Analytiker` – inte bara regionkontoret. Raden *"Avvisa råd med orsak"* ersatt av **"Återsända råd till analytikern, med kommentar"**. Fältet *Avvisningsorsak* heter nu *Returkommentar* |
| **4** – obligatoriska fält | **`Rådtyp`** och **`Segment`** tillagda i fältmatrisen |
| **6** – utfallets fält | Raden *"fel bekräftat, artikelnummer, timmar, kommentar"* → **utfallsvärde, vad som gjordes, hur lång tid**. Artikelnummer ute ur v1 |
| **7** – egen inloggning, ingen DMS-integration | **Rollen `Tekniker` finns i vårt system** – bekräftat. Fem roller, inte fyra plus en integration |
| **8** – beskrivning, inte rådata | Mätserien gick från ✅ till **⛔** för verkstad och tekniker. Radfiltret per återförsäljare **bekräftat som tillräckligt**, och landsreglerna finns inte |
| **9** – slutkunden loggar inte in | **Ingen sjätte roll.** Fem roller står kvar |
| **10** – två nyckeltal | Träffsäkerhetsraden grupperas **per rådtyp**, inte bara per signaltyp |

Att returen hamnade hos **analytikern** och inte hos regionkontoret var det
som flyttade en rad uppåt i matrisen. Vi hade antagit en central kö; kunden
beskriver en direkt väg tillbaka till avsändaren. Det är en roll mindre
inblandad i varje felroutat råd.

**Och svar 8 var det som betydde mest för just det här dokumentet.** Vi hade
skrivit att fältmatrisen är vårt förslag och att fråga 8 var den viktigaste
obesvarade. Svaret kom, och det snävade in gränsen ett steg mer än vi hade
gjort: mätserien är rådata och syns inte för verkstaden. Matrisen är därmed
inte längre vårt förslag på den punkten, utan kundens beslut.

## Kvarvarande frågor som berör behörigheten

Alla tio kundfrågor är besvarade. Det här är följdfrågorna som påverkar
matriserna ovan.

| # | Fråga | Vad svaret ändrar |
|---|---|---|
| **11** | Kan ett återsänt råd stängas helt? | Om en terminal status behövs vid sidan av `Återsänt`, och vem som får sätta den. **Delvis löst av svar 6:** `Kunde inte utföra` stänger ett råd som inte går att genomföra |
| **15** | Räknas en kurerad mätserie som rådata eller som del av beskrivningen? | Flyttar en rad i **fältmatrisen**, och avgör om US-03 kommer tillbaka |
| **16** | Ska `Kunde inte utföra` räknas i träffsäkerhetens nämnare? | Inte en behörighetsfråga, men den avgör vad raden *Träffsäkerhet* i fältmatrisen faktiskt visar |

Svaren förs in i
[02](02-kundfragor.md#kundens-svar-och-vad-varje-svar-ändrade) och slår
igenom här.

## Integrationer och seeddata

| System | Riktning | Status i MVP |
|---|---|---|
| **Motorer och återförsäljare** | – | **Seedade tabeller i vår egen databas** (svar 2 och 3). Påhittad data är godkänd av kunden |
| Telemetri / mätserier | in | Stubbad bakom ett gränssnitt. Påhittade mätserier i seeddata. **Visas bara för analytikern** (svar 8) |
| E-post | ut | Notiser, påminnelser, eskalering |
| Externt motorregister / produktdata | in | **Senare.** Inte en förutsättning för MVP – kopplingen motor → verkstad finns redan hos oss |
| Återförsäljarens DMS | – | **Utanför v1.** Svar 7: egen inloggning, ingen integration med verkstadssystem i första versionen. Flyttad till avgränsningarna i [07](07-avgransningar-risker-och-nasta-steg.md) |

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
- **Teknikern ser sina egna tilldelade råd och den egna verkstadens öppna
  råd** – inte avslutade råd som en kollega utförde, och aldrig någon annan
  verkstads råd. Kundens gräns går per återförsäljare (svar 8), och
  arbetslistan *Mina uppdrag* innehåller ändå bara det som är tilldelat hen.
- **Dataminimering:** verkstaden ser slutsatsen och det underlag som behövs
  för åtgärden, inte motorns rådata. **Bekräftat i svar 8** – 🔶 borta.
  Fältmatrisen finns i [06](06-teknisk-plan.md).
- **Append-only händelselogg** ger spårbarhet utan att kunna redigeras.
- **Separat säkerhetslogg** för nekade anrop (NFR-8), läsbar bara för `Admin`.
- **Ingen kunddata i loggar.** Serienummer pseudonymiseras i telemetri.

## Teststrategi

| Nivå | Vad |
|---|---|
| Enhet | Statusmaskinen och de fyra tvingande reglerna: `Inbokat` utan tekniker ska kasta, `Åtgärdat` utan komplett utfall ska kasta, `Återsänt` utan kommentar ska kasta, och `Återsänt → Nytt` ska bevara händelseloggen. `DueDate` = 72 / 336 / 720 h per prioritet. Båda måtten, inklusive att `Kunde inte utföra` hålls utanför nämnaren och att tom nämnare inte blir 0 % |
| Integration | API via `WebApplicationFactory` mot en riktig databas: hela flödet UC-1 → UC-4, returflödet UC-5 → UC-1 A5, och **ett test per missbruksberättelse** enligt tabellen i [04](04-user-stories.md#missbruksberättelser--tester) |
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

## Arbetssätt och CI

**En branch och en PR per story.** Branchen heter `story/US-xx-<kort>`, PR:en
`US-xx – <titel>` och stänger sitt issue med `Stänger #n`. Kortet på boardet
flyttas `Ready → In progress → In review → Done`, och det sista steget sker av
mergen, inte för hand. Stegen i detalj står i
[README, Arbetssätt i Del B](../README.md#arbetssätt-i-del-b).

Varför en story per PR och inte en per sprint: spårbarheten i den här
leveransen går *kundens ord → problem → use case → story och AK → vy →
endpoint*. Om en PR innehåller tre stories bryts kedjan i sista ledet – det går
inte längre att visa vilken ändring som uppfyllde `AK-08.4`.

| Jobb i [`.github/workflows/ci.yml`](../.github/workflows/ci.yml) | Vad det skyddar |
|---|---|
| **Bygg och testa** – `dotnet build` och `dotnet test` på `InlammningUseCase.slnx` | Att statusmaskinens tvingande regler och behörighetstesterna faktiskt körs före merge. Testerna använder SQLite i minnet, så CI behöver ingen databasserver |
| **Länkar i dokumentationen** – [`check-doc-links.pl`](../.github/check-doc-links.pl) | Att länkar i dokument, skript och kodkommentarer pekar på filer som finns. Det gick fel en gång, när dokumenten numrerades om |

Behörighetstesterna är integrationstester (se [Teststrategi](#teststrategi)),
och det är de som gör CI värd något här: en regel om radfilter som inte körs
mot API-ytan vid varje merge är en regel som tystnar vid första refaktorering.

Deploy ligger utanför kursens krav och därmed utanför det här arbetsflödet –
`CI/CD`-raden i [Teknikval](#teknikval) nämner deploy per PR som nästa steg,
inte som något som finns i dag.
