# 06 – Behörighet och dataåtkomst

Två frågor besvaras här, och de är inte samma fråga:

1. **Vad får varje roll göra?** – behörighetsmatrisen nedan.
2. **Vilken data ser varje roll?** – radfiltren och fältmatrisen längre ner.

Skillnaden är viktig i det här caset. Återförsäljarna i nätverket är
**fristående företag**, i vissa fall konkurrenter om samma slutkunder. Två
användare kan ha exakt samma roll och ändå inte ha rätt att se samma rader.
Behörighet per *roll* räcker alltså inte – den måste kombineras med
behörighet per *rad*.

Matriserna är den normativa källan för US-13 och för missbruksberättelserna
MB-1 till MB-7 i [04](04-krav-och-user-stories.md#missbruksberättelser).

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
| **Läsa serviceråd** | 🔸 egna råd | 🔸 egen verkstads råd | 🔸 **egna tilldelade** råd | 🔸 råd i egen region | ⛔ |
| **Kvittera mottaget** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Boka in och fördela till tekniker** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Ändra tilldelning** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Återsända råd till analytikern, med kommentar** | ⛔ | ✅ | ⛔ | ⛔ | ⛔ |
| **Registrera utfall** | ⛔ | ⛔ | ✅ 🔸 egna tilldelade | ⛔ | ⛔ |
| **Bifoga foto till utfall** (US-09, utanför v1) | ⛔ | ⛔ | ✅ 🔸 egna tilldelade | ⛔ | ⛔ |
| **Ändra eller radera registrerat utfall** | ⛔ | ⛔ | ⛔ | ⛔ | ⛔ |
| **Radera publicerat råd** | ⛔ | ⛔ | ⛔ | ⛔ | ⛔ |
| **Läsa utfall** | ✅ 🔸 egna råd | 🔸 egen verkstads råd | 🔸 egna tilldelade | 🔸 egen region | ⛔ |
| **Läsa händelselogg** | 🔸 egna råd | 🔸 egen verkstads råd | 🔸 egna tilldelade | 🔸 egen region | ⛔ |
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
| `Tekniker` | `Advisory.DealerId == användarens DealerId` **och** `Advisory.AssignedTechnicianId == användaren` |
| `Regionkontor` | `Dealer.Region ∈ användarens regioner` |
| `Admin` | inga rader – `Admin` läser inte råd |

Konsekvenser som är avsiktliga:

- En **lista** returnerar aldrig rader utanför filtret, så ID:n går inte att
  samla in genom att lista först och läsa sen (MB-2).
- Ett **direkt ID-anrop** på en rad utanför filtret svarar `403` och en tom
  svarskropp. Inte motormodell, inte kundnamn, inte ens i ett felmeddelande.
- **Teknikern ser inte verkstadens hela inkorg.** Teknikerrollen är smalare än
  chefsrollen, också inom samma verkstad. Det är en medveten
  dataminimering, inte en glömd funktion.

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
[US-03](04-krav-och-user-stories.md#us-03-s--utanför-v1--uc-1) är ute ur MVP.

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
ur [08](08-avgransningar-risker-och-nasta-steg.md).

---

## Hur det är implementerat, inte bara ritat

Behörigheten ligger i **applikationslagret** i
[07](07-losningsforslag-och-arkitektur.md#arkitektur). Gränssnittet döljer det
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
[02](02-problem-och-nulage.md#kundens-svar-och-vad-varje-svar-ändrade) och slår
igenom här.
