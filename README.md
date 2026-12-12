# Serviceråd – Volvo Penta-caset

**Inlämningsuppgift 1, Del A och Del B**
Ibrahim (ensamt arbete) · Del B 13 december 2026

> ℹ️ Fiktivt case inspirerat av ett riktigt företag och byggt på offentlig
> information. Volvo Penta har inte beställt något, och personen som mejlar i
> caset är påhittad. All data i prototypen är påhittad exempeldata.

---

## Länkar

| | |
|---|---|
| 🚀 **Driftsatt app** | https://inlammningusecase.onrender.com |
| 🎬 **Demovideo** | *(fylls i)* |
| 📋 **GitHub Project** | https://github.com/users/Ibbe-1/projects/3 |
| 🖱️ **Klickbar prototyp** (Del A) | https://claude.ai/artifact/NAiGrhoijZrSuVuXxtVNfP |
| 🤖 **AI-logg** | [docs/ai-logg.md](docs/ai-logg.md) |

## Caset i korthet

Sam, analytiker drifttid på Volvo Penta, ser i motordata när en motor är på
väg mot ett fel och skickar ett serviceråd till återförsäljaren –
*"kontrollera kylvätskan på motor X"*. Sedan hör han ofta ingenting:

> **"Gjorde de det? Hittade de något? Var rådet rätt?"**
>
> *"Utan svar kan vi inte bli bättre på att förutse fel. Vi vill ha ett ställe
> där råden skickas till rätt återförsäljare, där de fördelas till en tekniker
> och där vi får tillbaka vad som faktiskt hittades."*

Lösningen gör serviceråd till ett spårbart objekt som når rätt verkstad,
**fördelas till en namngiven tekniker**, kvitteras, åtgärdas och återkopplas
med ett registrerat utfall – så att analysens träffsäkerhet går att mäta och
förbättra.

Reglerna som bär hela lösningen är inbyggda i statusmaskinen, inte
påminnelser i gränssnittet:

- **`Inbokat` kräver både datum och tilldelad tekniker.** En verkstad är inte
  en mottagare, en person är.
- **`Åtgärdat` kräver ett komplett utfall** – utfallsvärde, vad som gjordes och
  hur lång tid det tog. Det är svaret på *"Hittade de något?"*, och frivilligt
  blir inte gjort.
- **`Återsänt` kräver en kommentar.** Ett tyst returnerat råd är samma problem som
  nuläget. Och ett återsänt råd är **inte stängt** – det går tillbaka till
  analytikern och kan routas om, med sin historik kvar.

## Dokumentation

| | Dokument | Innehåll |
|---|---|---|
| 01 | [Företaget](docs/01-foretaget.md) | Segment, återförsäljarnätverket, problemet i en mening, intressenter, **personas**, affärsdrivkraft, **scope** |
| 02 | [Kundfrågor, problem och nuläge](docs/02-kundfragor.md) | Mejlet, nulägesflöde, problem P1–P7, problemformulering, mål med baslinje, **alla tio kundsvar** med vad varje svar ändrade, plus följdfrågorna 11–17 |
| 03 | [Use cases](docs/03-use-cases.md) | Use case-diagram och UC-1–UC-7 med aktör, förvillkor, huvudflöde, alternativa flöden och felflöden |
| 04 | [User stories och acceptanskriterier](docs/04-user-stories.md) | E1–E7, US-01–US-16, acceptanskriterier som Givet/När/Så, **missbruksberättelser MB-1–MB-7**, NFR, DoD |
| 05 | [Design](docs/05-design/) | Skiss över navigationen, wireframes för sju vyer, prototyplänken |
| 06 | [Teknisk plan](docs/06-teknisk-plan.md) | .NET 10 Web API + React, lager, domänmodell, statusmaskin, de två måtten, API-endpoints, **behörighetsmatris, radfilter och fältmatris**, teststrategi, leveransplan |
| 07 | [Avgränsningar, risker och nästa steg](docs/07-avgransningar-risker-och-nasta-steg.md) | Vad som ligger utanför, risker, nästa steg |
| 🔒 | [Säkerhetsgenomgång](docs/sakerhet/README.md) | 50 curl-kontroller mot den driftsatta appen, tre fynd och vad som lagades |
| 📈 | [De två måtten, uppmätta](docs/matvarden/README.md) | Kundens nyckeltal mätta på riktigt, före och efter att ett råd gick hela vägen |
| 💭 | [Reflektion](docs/reflektion/README.md) | Designbesluten, vad kundsvaren ändrade, avvägningarna och nästa version |
| 🎬 | [Manus för demovideon](docs/demovideo.md) | Fem minuter: huvudflödet för varje roll och två missbruksberättelser som nekas |

Spårbarheten går i en kedja: **kundens ord → problem (02) → use case (03) →
user story och AK (04) → vy (05) → behörighet och endpoint (06)**. Varje
dokument länkar till nästa led.

## Repots innehåll

```
docs/                            01–07 plus AI-loggen
docs/05-design/                  skiss och wireframes (SVG)
docs/board/                      skärmdumpar av projektets fyra vyer
docs/sakerhet/                   curl-genomgången av den driftsatta appen
docs/matvarden/                  de två måtten, uppmätta
docs/reflektion/                 designbesluten och nästa version
.github/                         ci.yml (bygg, test, länkkontroll, CD), PR-mall
board/                           kolumner, fält, etiketter, backlog.csv, skript
prototype/index.html             den klickbara prototypen, fristående HTML

frontend/                        React-klienten (Vite, TypeScript)

Dockerfile                       bygger klient + API till en avbildning
docker-compose.yml               kör samma avbildning lokalt
render.yaml                      driftsättningen som kod

InlammningUseCase/               Web API:t – endpoints, auth, DTO:er
InlammningUseCase.Domain/        entiteter, statusmaskin, affärsregler
InlammningUseCase.Application/   use cases, radfilter, nyckeltal
InlammningUseCase.Infrastructure/ EF Core, seeddata, lösenord, JWT
InlammningUseCase.Domain.Tests/  enhetstester (62)
InlammningUseCase.Api.Tests/     integrationstester (55)
```

Beroendena pekar inåt: `Domain` känner inte till databasen och inte till HTTP.

## Öppna prototypen lokalt

```bash
start prototype/index.html      # Windows
```

Inget byggsteg, inga beroenden.

## Del B

Byggs med **.NET 10 Web API** och **React**, med inloggning och roller i
applikationen (JWT med roll-claims). Stacken och vad som ändrades från Del A
står i
[docs/06](docs/06-teknisk-plan.md#vad-som-ändrades-och-varför),
leveransplanen i samma dokument.

### Arbetssätt i Del B

**En branch och en PR per story.** Ingen story byggs direkt på `main`, och
ingen PR samlar två stories – då går det inte att se vilken ändring som hörde
till vilket krav, och boardet kan inte flytta ett kort i taget.

| Steg | Vad |
|---|---|
| 1 | Plocka ett kort ur `Ready` på [boardet](https://github.com/users/Ibbe-1/projects/3) och flytta det till `In progress`. Max 3 samtidigt (WIP-gräns) |
| 2 | `git switch -c story/US-08-registrera-utfall` – branchnamnet börjar med story-ID:t, så att branch, kort, issue och PR har samma namn |
| 3 | Commit-meddelandena refererar acceptanskriteriet: `US-08: utfallet kräver tre uppgifter (AK-08.4)` |
| 4 | `gh pr create` – titeln är `US-08 – Registrera utfall`, och brödtexten `Closes #8`, så att issuet stängs av mergen. **Nyckelordet måste vara engelskt** – `Stänger #8` ser rätt ut och gör ingenting, se nedan |
| 5 | **CI måste vara grön** innan merge: bygg, 117 tester och länkkontrollen i [`.github/workflows/ci.yml`](.github/workflows/ci.yml). Kortet står i `In review` så länge |
| 6 | Squash-merge till `main`. Automatiseringen på boardet flyttar kortet till `Done`, och branchen raderas |

Varje PR går igenom [Definition of Done](docs/04-user-stories.md#definition-of-done)
via [PR-mallen](.github/pull_request_template.md). En ändrad affärsregel ska
uppdatera dokumentationen i **samma** PR – dokumenten är specifikationen, och
en regel som bara finns i koden är en regel ingen granskat.

Jag arbetar ensamt, så granskningen är min egen genomgång av PR-diffen mot
acceptanskriterierna. Det är därför CI gör den delen som inte går att
självgranska bort: att det bygger, att testerna passerar och att länkarna
pekar på filer som finns.

> ⚠️ **Två fel i det här arbetssättet, värda att skriva ned eftersom båda såg
> rätt ut.**
>
> **`Stänger #8` stänger ingenting.** GitHub känner bara igen engelska
> nyckelord – `Closes`, `Fixes`, `Resolves` och deras böjningar. Resten av Del B
> skrevs med den svenska varianten, och inte ett enda issue stängdes av sina
> mergar. De stängdes i efterhand för hand, var och en med en kommentar som
> pekar på den PR som levererade storyn.
>
> **Staplade PR:er ska mergas nedifrån och upp.** PR #35–#43 låg i en kedja där
> varje PR hade föregående branch som bas. Mergade i nummerordning gick bara den
> första in i `main` – resten mergades in i varandras brancher, som sedan
> raderades. Felet syntes först när Render inte hittade någon `Dockerfile`.
> Innehållet togs till `main` i #44.

### GitHub Actions

| Jobb | Kör | När |
|---|---|---|
| **Bygg och testa** | `dotnet restore / build / test` på hela `InlammningUseCase.slnx`, SQLite i minnet så att inget databassteg behövs. Faller också på **sårbara beroenden**, transitiva inräknade | push till `main` och varje PR |
| **Bygg klienten** | `npm ci` och `npm run build` i `frontend/` – `tsc -b` före Vite, så typfel faller i CI och inte i drift. Plus `npm audit` på hög nivå | push till `main` och varje PR |
| **Länkar i dokumentationen** | [`.github/check-doc-links.pl`](.github/check-doc-links.pl) – varje länk till en fil i repot, från både dokument och kodkommentarer, måste peka på en fil som finns | push till `main` och varje PR |
| **Driftsätt till Render** | Utlöser driftsättningen och väntar tills `/api/health` svarar `200` | bara push till `main`, och bara om de tre jobben ovan är gröna |

Länkjobbet finns av en konkret anledning: när dokumenten numrerades om
till 01–07 pekade länkarna i issues, skript och kodkommentarer kvar på de gamla
filnamnen, och ingen såg det förrän någon klickade. Nu faller bygget i stället.

### Kör och testa

```bash
dotnet run --project InlammningUseCase    # API:t på http://localhost:5199
dotnet test                               # 117 tester
```

Klienten i ett eget skal, med API:t igång:

```bash
cd frontend
npm install
npm run dev                               # http://localhost:5173
```

Vite proxar `/api` till `http://localhost:5199`, så klienten anropar samma
relativa adresser i utveckling som i drift. Logga in med ett av demokontona
nedan – de ligger också som knappar i inloggningsvyn, så att alla fyra rollerna
går att klicka igenom utan att leta i den här filen.

Databasen är **SQLite**, så att `dotnet run` och `dotnet test` fungerar utan
databasserver – provider-bytet till SQL Server eller PostgreSQL är en rad i
`InfrastructureServices.cs`. Schemat kommer ur **EF Core-migreringar**, inte ur
`EnsureCreated`: samma väg gäller lokalt, i CI och i drift, och en
modelländring blir en fil som går att granska i en PR.

```bash
dotnet tool restore                        # hämtar dotnet-ef ur manifestet
dotnet ef database update --project InlammningUseCase.Infrastructure \
  --startup-project InlammningUseCase.Infrastructure
```

Nya migreringar läggs till med `dotnet ef migrations add <Namn>` och samma två
flaggor, plus `--output-dir Persistence/Migrations`. API:t kör `Migrate()` vid
uppstart, så `dotnet run` räcker för att få ett schema och seeddata.

Tre tester i [`MigrationTests`](InlammningUseCase.Api.Tests/MigrationTests.cs)
håller det ärligt: att migreringarna är tillämpade, att inga ligger och väntar,
och att modellen inte glidit ifrån sin senaste migrering. Det sista är felet som
annars upptäcks först i drift.

### Testkonton

Alla konton har det **påhittade testlösenordet** `Demo!1234`. De finns bara i
seeddatan, och inloggningsvyn har en knapp per roll som fyller i formuläret –
man ska kunna klicka igenom alla rollerna utan att komma tillbaka hit.

| Konto | Roll | Startvy |
|---|---|---|
| `sam@volvopenta.example` | Analytiker | Mina serviceråd |
| `maja@volvopenta.example` | Analytiker | Mina serviceråd – finns för att visa att en analytiker inte ser kollegans råd |
| `chef.goteborg@nordmarin.example` | Verkstadschef, Göteborg | Inkorg |
| `chef.stockholm@hamnverkstaden.example` | Verkstadschef, Stockholm | Inkorg – den andra verkstaden i missbruksberättelserna |
| `tina@nordmarin.example` | Tekniker, Göteborg | Mina uppdrag |
| `tomas@nordmarin.example` | Tekniker, Göteborg | Mina uppdrag – finns för att visa radfiltret: Tina ser verkstadens öppna råd men inte Tomas avslutade |
| `region.norden@volvopenta.example` | Regionkontor, Norden | Uppföljning |
| `admin@volvopenta.example` | Admin | Mitt konto – förvaltningsroll, läser inga råd |

```bash
curl -X POST http://localhost:5199/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"sam@volvopenta.example","password":"Demo!1234"}'
```

### De två måtten, uppmätta

Kundens två nyckeltal ur svar 10, mätta på en körande installation med
[`docs/matvarden/mat.sh`](docs/matvarden/mat.sh). Talen räknas av API:t;
skriptet loggar bara in och läser `/api/analytics/accuracy`.

Mätt **2026-12-12 på den driftsatta appen**, inte lokalt.

**Mått 1 – andel råd som får ett utfall.** Baslinje ca **33 %** (svar 1).

| Urval | Publicerade | Med utfall | Andel |
|---|---|---|---|
| Regionkontor Norden | 7 | 3 | **43 %** |
| Analytiker Sam | 5 | 1 | **20 %** |
| Analytiker Maja | 3 | 2 | **67 %** |

För att visa att talet **räknas** och inte är inskrivet kördes hela slingan mot
drift: Sam skapade och publicerade ett råd på `VP-DEMO-GBG`, verkstadschefen i
Göteborg kvitterade och fördelade till Tomas, och Tomas registrerade utfallet
`Inget fel hittat`. Fem anrop, fem gånger `200`.

| Urval | Före | Efter |
|---|---|---|
| Analytiker Sam | 20 % (1 av 5) | **33 %** (2 av 6) |
| Regionkontor Norden | 43 % (3 av 7) | **50 %** (4 av 8) |
| Nordmarin Göteborg | 25 % (1 av 4) | **40 %** (2 av 5) |

Både täljare och nämnare ökade, eftersom rådet var nytt. Talet räknas alltså ur
databasen vid varje anrop – att det landade på exakt baslinjen 33 % är en
tillfällighet, inte ett inskrivet värde.

**Mått 2 – träffsäkerhet per typ av råd**, regionkontor Norden efter mätningen:

| Rådtyp | Fel bekräftat | Inget fel hittat | Kunde inte utföra | Träffsäkerhet |
|---|---|---|---|---|
| `Byte` | 1 | 0 | 0 | **100 %** |
| `Kontroll` | 0 | 2 | 0 | **0 %** |
| `Justering` | 0 | 0 | 1 | **–** |

`Justering` visar `–` och inte 0 %: den enda raden är `Kunde inte utföra`, som
ligger utanför nämnaren. Och **inget** av talen är statistiskt hållbart – med
en till tre mätpunkter per grupp markerar vyn dem som osäkra (AK-11.5). Få
mätpunkter ska se osäkra ut, inte precisa.

Hela mätningen, med avgränsningarna och vad den **inte** svarar på, står i
[docs/matvarden](docs/matvarden/README.md).

### Säkerhetsgenomgång

50 curl-kontroller mot den driftsatta appen,
[`docs/sakerhet/granskning.sh`](docs/sakerhet/granskning.sh). Körd mot
https://inlammningusecase.onrender.com 2026-12-12: **OK 50, FEL 0**.

Tre fynd, alla lagade – och inget av dem i behörighetsmodellen, som har
integrationstester från början:

1. **Inga säkerhetshuvuden alls.** Serviceråden har råd-ID i adressen, och utan
   `Referrer-Policy` följde de med som `Referer` till varje extern länk.
2. **`Server: Kestrel`** i varje svar – en upplysning vi inte behöver lämna.
3. **HSTS satt i koden men borta ur svaret.** Render avslutar TLS och skickar
   vidare över http, så `UseHsts()` hoppade tyst över sitt huvud. Skyddet fanns
   i koden men inte i svaret. Det var curl som visade det, inte kodläsningen.
   Efter `UseForwardedHeaders()` svarar den driftsatta appen med
   `strict-transport-security: max-age=2592000` – verifierat i drift, vilket är
   enda stället det går att verifiera.

Hela genomgången, inklusive vad som **höll** och ett falskt fynd i skriptet
självt, står i [docs/sakerhet](docs/sakerhet/README.md).

### Tak för inloggningsförsök

Fem misslyckade försök på samma e-postadress låser den i **15 minuter**. Svaret
är `429 Too Many Requests` med `Retry-After`, inte `401` – annars står
användaren och skriver rätt lösenord om och om igen utan att förstå varför det
inte går igenom.

Tre detaljer som är lätta att göra fel, och som därför har egna tester:

- **Räkningen sker på den inskickade adressen, inte på ett hittat konto.** Kunde
  bara riktiga konton låsas skulle låsningen i sig svara på frågan vilka konton
  som finns, och då hade vi bytt ut ett problem mot ett annat.
- **Rätt lösenord släpper inte igenom ett låst konto.** Annars vore taket bara
  en fördröjning.
- **Räknaren nollställs när låsningen slår till**, så att nästa låsning kräver
  lika många nya försök. Utan det blir kontot i praktiken permanent låst efter
  den första låsningen.

En miss som är äldre än 15 minuter räknas inte med. Den som skriver fel i dag
och fel igen om en timme är inte mitt i ett angrepp, och utan fönstret summeras
felstavningar över en hel dag ihop till en låsning som ingen förstår.

Reglerna ligger i
[`LoginAttempt`](InlammningUseCase.Domain/Users/LoginAttempt.cs) och tar emot
tiden som ett värde, inte som `DateTimeOffset.UtcNow`. Annars går en låsning på
15 minuter inte att testa utan att vänta i 15 minuter.

### Docker och docker compose

```bash
docker compose up --build     # bygger och startar, http://localhost:8080
docker compose down -v        # stoppar och kastar databasen
```

[`Dockerfile`](Dockerfile) bygger i tre steg: Node bygger klienten, .NET-SDK:n
publicerar API:t, och driftsavbildningen innehåller bara körtiden plus
resultatet av de två. **En avbildning, inte två** – klienten ligger i
`wwwroot` bakom samma Kestrel som API:t, och då finns inget glapp mellan
adresserna: klienten anropar `/api/...` relativt sig själv i både utveckling
och drift. Två containrar hade krävt CORS i drift, en bas-URL i klientbygget
och en proxy framför.

Containern kör **inte som root**, och appen **vägrar starta** utanför
utvecklingsmiljön om `Jwt__Key` saknas. En app som startar med en gissad
signeringsnyckel är värre än en som inte startar.

Poängen med compose-filen är att kunna köra *det som driftsätts*, inte en
variant av det. Går `docker compose up` igenom fungerar Render, och går det
inte gör inte Render det heller – det är billigare att få veta lokalt.

### Driftsättning (CD)

Driftsatt på **Render** som Docker-tjänst, konfigurerad i
[`render.yaml`](render.yaml). Driftsättningen sker **från GitHub Actions**,
inte av Render själv: `autoDeploy` är avstängt, och jobbet *Driftsätt till
Render* i [`ci.yml`](.github/workflows/ci.yml) körs bara efter att bygget,
testerna och länkkontrollen är gröna.

Det är hela skillnaden mellan *"det byggdes"* och *"det testades och byggdes"*.
Med Renders egen auto-deploy skulle varje push till `main` driftsättas oavsett
om testerna gick igenom, och då mäter en grön CI ingenting.

Jobbet gör två saker, och det andra är det som gör det värt något:

1. anropar Renders deploy-hook (`RENDER_DEPLOY_HOOK_URL`, en hemlighet i repots
   inställningar – aldrig i en fil),
2. **väntar tills `/api/health` svarar `200`**. Ett grönt arbetsflöde ska betyda
   att appen svarar, inte att vi lyckades be den börja svara.

| Hemlighet / variabel | Vad |
|---|---|
| `RENDER_DEPLOY_HOOK_URL` *(secret)* | Renders deploy-hook. Innehåller en nyckel i query-strängen, så den skrivs aldrig ut i loggen |
| `DRIFTSATT_URL` *(variable)* | Appens publika adress, används av hälsokontrollen efter driftsättningen |
| `Jwt__Key` *(i Render)* | Signeringsnyckeln, genererad av Render |

**Känd begränsning:** Renders gratisnivå har ingen beständig disk, så
SQLite-filen byggs om och seedas vid varje start. För en demo med påhittad data
är det acceptabelt – det som skrivs under en demonstration finns kvar tills
tjänsten startas om. Provider-bytet till PostgreSQL är en rad i
`InfrastructureServices.cs` plus en migrering, inte en omskrivning.

### Sprint 1 – klart

- **Domänmodell och statusmaskin.** Status är alltid en följd av en handling.
  Det finns ingen `PATCH /status` och ingen setter på `Status`.
- **De fyra tvingande reglerna**, med enhetstest var: `Inbokat` utan tekniker
  kastar, `Åtgärdat` utan komplett utfall kastar, `Återsänt` utan kommentar
  kastar, och `Återsänt → Nytt` bevarar händelseloggen.
- **Seeddata** – tre återförsäljare, fem tekniker, 1 203 motorer och råd i
  varje status, byggda genom den riktiga statusmaskinen så att även seeddatan
  har en korrekt händelselogg.
- **Konton och roller** – egen inloggning, PBKDF2-hashade lösenord, JWT med
  roll-claims plus `dealer_id` och `technician_id`. Rollkrav på varje endpoint
  och radfilter i applikationslagret.
- **Skapa och publicera råd** (US-01, US-02, US-04), plus kvittens,
  fördelning, utfall, retur och omroutning, eftersom
  missbruksberättelserna behöver en endpoint att nekas av.
- **Ett integrationstest per missbruksberättelse** MB-1–MB-7.

Kvar i sprint 1: **React-skelettet**. Resten av leveransplanen står i
[docs/06](docs/06-teknisk-plan.md#leveransplan).

## Status och kända luckor

**Alla tio kundsvar är införda** i
[docs/02](docs/02-kundfragor.md#kundens-svar-och-vad-varje-svar-ändrade),
var och ett med en *vad svaret ändrade*-tabell. De största följderna:

| Svar | Vad det ändrade |
|---|---|
| **1** | Baslinje: svar på ca **vart tredje råd** i dag. Rollen heter **verkstadschef** |
| **2** | `Avvisat` → **`Återsänt`** med retur till analytikern, **US-16** tillagd, `Ej tilldelat`-kön borta |
| **3** | ca 200 råd/månad – modulär monolit bekräftad, NFR-1 omskriven |
| **4** | Nya obligatoriska fält **segment** och **rådtyp**. `Rekommenderad åtgärd` är inte kundens krav |
| **5** | Tidsgränserna **72 / 336 / 720 h** – vi hade gissat tre gånger för kort. Förfallodatumet är härlett, inte redigerbart |
| **6** | Utfallet: `Fel bekräftat` / `Inget fel hittat` / **`Kunde inte utföra`**, tre obligatoriska uppgifter, **inga artikelnummer** i v1 |
| **7** | Egen inloggning, **ingen DMS-integration** i v1 – vilket tog bort vår motåtgärd mot den största risken |
| **8** | Verkstaden ser beskrivningen, **inte rådatan** → **US-03 ute ur MVP** |
| **9** | Ingen slutkundsinloggning – en roll mindre att bygga |
| **10** | **Två** nyckeltal: andel råd med utfall (mål *"nästan alla"*) och träffsäkerhet **per typ av råd**. US-11 höjd till Must |

Sju 🔶-antaganden är borta. Räknat över alla svaren hade vi gissat fel eller för
brett i åtta fall av elva – varje antagande var rimligt och märkt 🔶, men
rimliga antaganden är inte svar. Hela genomgången står i
[docs/07](docs/07-avgransningar-risker-och-nasta-steg.md#och-sedan-kom-svar-510).

**GitHub Projectet är uppsatt enligt uppgiftens krav:** nio fält (`Status`,
`Priority`, `Kundprioritet`, `Epic`, `Size`, `Typ`, `Role`, `Iteration`,
`Sprint`), 30 kort – 7 epics, 16 stories som sub-issues och 7
missbruksberättelser – nio etiketter, två milstolpar, påslagna
automatiseringar och fyra vyer: Board, Tabell per epic, Roadmap och Must.
Skärmdumparna av vyerna finns i [docs/board/](docs/board/).

Kvar som **🔶** är fem följdfrågor som svaren själva gav upphov till. Sök på 🔶
i `docs/` för att hitta dem. De som ändrar mest:

- **15** – räknas en kurerad mätserie som rådata eller som del av
  beskrivningen? Blir svaret nej kommer US-03 och diagrammet tillbaka,
- **16** – ska `Kunde inte utföra` räknas i träffsäkerhetens nämnare? Vi räknar
  den inte, men det är vårt beslut,
- **17** – betyder *"per typ av råd"* rådtyp eller signaltyp? Vi har byggt
  båda, med rådtyp förvalt,
- **11** – kan ett råd som är felaktigt i sak avslutas? Delvis löst av
  `Kunde inte utföra`,
- **13** – styr rådtypen något mer än rapporteringen?

**US-07 och US-12 är våra utökningar**, inte något kunden bett om, och ligger
därför på Should. **US-03 var också vår**, och den visade sig dessutom motsäga
svar 8 – den är struken ur MVP, inte nedprioriterad. Spårbarheten mot kundens
ord finns i
[docs/04](docs/04-user-stories.md#spårbarhet-mot-kundens-ord).
