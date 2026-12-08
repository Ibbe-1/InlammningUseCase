# Serviceråd – Volvo Penta-caset

**Inlämningsuppgift 1, Del A: Förstå kunden och bygg lösningen**
Ibrahim (ensamt arbete) · komplettering 8 december 2026

> ℹ️ Fiktivt case inspirerat av ett riktigt företag och byggt på offentlig
> information. Volvo Penta har inte beställt något, och personen som mejlar i
> caset är påhittad. All data i prototypen är påhittad exempeldata.

---

## Länkar

| | |
|---|---|
| 🖱️ **Klickbar prototyp** | https://claude.ai/artifact/NAiGrhoijZrSuVuXxtVNfP |
| 📋 **GitHub Project** | https://github.com/users/Ibbe-1/projects/3 |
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

Spårbarheten går i en kedja: **kundens ord → problem (02) → use case (03) →
user story och AK (04) → vy (05) → behörighet och endpoint (06)**. Varje
dokument länkar till nästa led.

## Repots innehåll

```
docs/                            01–07 plus AI-loggen
docs/05-design/                  skiss och wireframes (SVG)
docs/board/                      skärmdumpar av projektets fyra vyer
board/                           kolumner, fält, etiketter, backlog.csv, skript
prototype/index.html             den klickbara prototypen, fristående HTML

InlammningUseCase/               Web API:t – endpoints, auth, DTO:er
InlammningUseCase.Domain/        entiteter, statusmaskin, affärsregler
InlammningUseCase.Application/   use cases, radfilter, nyckeltal
InlammningUseCase.Infrastructure/ EF Core, seeddata, lösenord, JWT
InlammningUseCase.Domain.Tests/  enhetstester (50)
InlammningUseCase.Api.Tests/     integrationstester (18)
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

### Kör och testa

```bash
dotnet run --project InlammningUseCase    # API:t, skapar och seedar databasen
dotnet test                               # 68 tester
```

Databasen är **SQLite** i sprint 1, så att `dotnet run` och `dotnet test`
fungerar utan databasserver – provider-bytet till SQL Server eller PostgreSQL
är en rad i `InfrastructureServices.cs`. Schemat skapas med `EnsureCreated` och
migrations läggs till i sprint 2, när modellen slutat röra sig.

Demokonton, alla med lösenordet `Demo!1234`:

| Konto | Roll |
|---|---|
| `sam@volvopenta.example` | Analytiker |
| `chef.goteborg@nordmarin.example` | Verkstadschef, Göteborg |
| `tina@nordmarin.example` | Tekniker, Göteborg |
| `region.norden@volvopenta.example` | Regionkontor, Norden |

```bash
curl -X POST http://localhost:5199/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"sam@volvopenta.example","password":"Demo!1234"}'
```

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
