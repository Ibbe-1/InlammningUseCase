# 02 – Problemet, nuläget och kundens svar

> ℹ️ Fiktivt case inspirerat av ett riktigt företag och byggt på offentlig
> information. Volvo Penta har inte beställt något, och "Sam" nedan är en
> påhittad person. Mejlet är kurslitteratur, inte ett riktigt kundmejl.

## Mejlet från kunden

> "Hej!
>
> Våra analytiker ser i motordata när något är på väg att gå fel och skickar
> ett serviceråd till återförsäljaren: 'kontrollera kylvätskan på motor X'.
> Sedan hör vi ofta ingenting. Gjorde de det? Hittade de något? Var rådet rätt?
>
> Utan svar kan vi inte bli bättre på att förutse fel. Vi vill ha ett ställe
> där råden skickas till rätt återförsäljare, där de fördelas till en tekniker
> och där vi får tillbaka vad som faktiskt hittades.
>
> /Sam, analytiker drifttid"

Sam ställer tre frågor, och de är hela uppgiften:

| Sams fråga | Vad som saknas |
|---|---|
| **"Gjorde de det?"** | Ingen kvittens, ingen spårbarhet |
| **"Hittade de något?"** | Inget registrerat utfall |
| **"Var rådet rätt?"** | Ingen återkoppling till analysen |

Och tre uttalade krav:

1. Råden ska **skickas till rätt återförsäljare**.
2. Råden ska **fördelas till en tekniker**.
3. Volvo Penta ska **få tillbaka vad som faktiskt hittades**.

## Nuläget (as-is)

Serviceråd skickas i dag. Det är inte där det går fel – det går fel efteråt.

```
  Motor ──telemetri──▶ Analytiker ser en avvikelse
                              │
                              │  mejl eller telefon
                              ▼
                       Återförsäljaren
                              │
                    ┌─────────┴─────────┐
                    ▼                   ▼
            fördelas till          fördelas inte
            en tekniker?           – rådet stannar
                    │
                    ▼
            ╔═══════════════════════════════╗
            ║  Svar på ungefär              ║
            ║  VART TREDJE råd.             ║
            ╚═══════════════════════════════╝
                              │
                              ▼
                  Analysen kan inte bli bättre
```

**Kanalen är bekräftad:** analytikern mejlar eller ringer återförsäljaren, och
det finns inget gemensamt system (kundens svar 1). Det som tidigare var ett
antagande är nu läst hos kunden.

**Och nuläget har en siffra:** Volvo Penta får svar på **ungefär vart tredje
råd**. Det är baslinjen allt ska mätas mot, och den gör målet nedan konkret i
stället för principiellt.

## Problem, konkret

| # | Problem | Källa |
|---|---|---|
| P1 | Inget gemensamt ställe för råden – kanalen är mejl och telefon | *"Vi vill ha ett ställe"* · svar 1 |
| P2 | Rådet hamnar inte säkert hos rätt återförsäljare, och felroutade råd har ingen väg tillbaka | *"skickas till rätt återförsäljare"* · svar 2 |
| P3 | Rådet fördelas inte till en namngiven tekniker, utan stannar hos verkstaden | *"där de fördelas till en tekniker"* |
| P4 | Ingen kvittens på att rådet tagits om hand | *"Gjorde de det?"* |
| P5 | Inget registrerat utfall av arbetet – **två tredjedelar av råden får inget svar alls** | *"Hittade de något?"* · svar 1 |
| P6 | Ingen återkoppling som analysen kan lära av | *"Var rådet rätt?"* · *"kan vi inte bli bättre"* |
| P7 | Ingen överblick över öppna eller försenade råd | 🔶 vår slutsats, inte Sams krav |

P7 är en utökning vi föreslår, inte något Sam bett om. Den är prioriterad
**Should** i [04](04-krav-och-user-stories.md), inte Must, just därför.

## Problemformulering

> Volvo Pentas analytiker upptäcker tidiga feltecken i motordata och mejlar
> eller ringer serviceråd till återförsäljarna, men saknar ett gemensamt
> ställe där rådet fördelas till en namngiven tekniker och där utfallet
> registreras – vilket gör att de får svar på bara ungefär vart tredje råd och
> därmed inte vet om rådet följdes, om felet fanns, eller om rådet var rätt,
> och inte kan bli bättre på att förutse fel.

## Mål med lösningen

Kunden anger **två** nyckeltal i svar 10. De står först, och allt därunder är
vår utökning.

| Mål | Sams fråga | Mäts som | Nuläge | Målvärde |
|---|---|---|---|---|
| **Vi vet vad som hittades** | *Hittade de något?* | **Andel råd som får ett utfall** | **ca 33 %** | **"nästan alla"** (svar 10) |
| **Analysen blir bättre över tid** | *Var rådet rätt?* | **Träffsäkerhet – andel `Fel bekräftat` – per typ av råd** | går inte att beräkna i dag | kundens att sätta per signal |
| Rådet når rätt verkstad och rätt tekniker | – | Andel råd med tilldelad tekniker inom svarstiden | finns inte i dag | 🔶 vår utökning |
| Vi vet att rådet togs om hand | *Gjorde de det?* | Andel kvitterade råd · median svarstid | finns inte i dag | 🔶 vår utökning |

De två första raderna är kundens egna, ord för ord ur svar 10. Den första är
den enda som har både en **baslinje** (ca 33 %, ur svar 1) och ett **målvärde**
(*"nästan alla"*), och därför den som går att visa effekt på från dag ett.

🔶 *"Nästan alla"* är inte en siffra. Vi räknar med 90 % som arbetshypotes och
visar det faktiska talet, inte en måluppfyllnad mot en siffra kunden inte satt.

## Avgränsning

Lösningen **skapar inte** prediktionsmodellerna. Sam och hans analytiker, och
deras verktyg, finns redan. Lösningen är ledet *efter* analysen: distribution,
fördelning, uppföljning och återkoppling.

---

# Kundens frågor och svar

Tio numrerade frågor lades i casetråden. **Kunden har svarat på alla tio.**

Varje fråga står här med **varför den ställdes**, **kundens svar** och **vad
svaret ändrade** i övriga dokument – det sista är det som faktiskt betyder
något, en fråga utan följd var inte värd att ställa.

> ✅ **Alla tio svar är införda.** Svaren kom i två omgångar, och den första
> var kapad mitt i svar 5 – se [AI-loggen](ai-logg.md). Varje svar har nu en
> *vad svaret ändrade*-tabell, och de 🔶 svaret träffade är rättade.
>
> Sju 🔶-antaganden är borta. Fem **nya** följdfrågor (11, 13–17) kom ur
> svaren och står längst ner.

## Vad mejlet redan besvarade

Sams mejl kom innan frågorna var ställda och täckte delar av dem.

| Fråga | Vad mejlet gav |
|---|---|
| **1** – hur skickas råd i dag? | Delvis: råd *skickas* till återförsäljaren redan i dag. Hur de skickas framgick inte – nu besvarat. |
| **4** – vad måste stå i rådet? | Delvis: rådet är i dag en enda rad. Att det är för tunt var underförstått – nu besvarat. |
| **6** – vad vill ni veta om utfallet? | Delvis: *"vad som faktiskt hittades"* och *"Var rådet rätt?"*. Omfattningen besvarad i svar 6. |
| **10** – vad ska mätas? | Delvis: *"bli bättre på att förutse fel"* ger målet. Måtten besvarade i svar 10. |

Mejlet gav också ett krav vi **inte** hade fångat: att rådet ska *fördelas till
en tekniker*. Det blev [US-15](04-krav-och-user-stories.md#us-15-m--uc-3) och
ändrade statusmaskinen i [07](07-losningsforslag-och-arkitektur.md).

---

## Kundens svar och vad varje svar ändrade

### 1. Hur skickas ett serviceråd ut i dag, steg för steg?

*Varför frågan ställdes: vi behöver veta vad vi ersätter, och vad vi bara ska
formalisera.*

> **Kundens svar:** *"I dag ser analytikern en avvikelse i motordatan och
> mejlar eller ringer återförsäljaren. Sedan hör vi oftast inget mer. Vi får
> svar på ungefär vart tredje råd. I systemet skapar analytikern rådet, det går
> till motorns återförsäljare, chefen tilldelar en tekniker och teknikern
> rapporterar utfallet."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| 🔶 "mejl och telefon utan gemensamt system" är **inte längre ett antagande** – det är bekräftat och 🔶-märkningen är borta | nulägesflödet ovan |
| **Baslinje: svar på ca 33 % av råden.** Infört i problemformuleringen, i P5 och som nuläge i målbilden | 02 |
| Rollen som fördelar heter **chefen** hos återförsäljaren, inte "serviceplanerare". Rollnamnet `Återförsäljare` bytt till **`Verkstadschef`** i hela dokumentationen | 03, 04, 05-design, 06, 07, prototypen |
| Kundens fyra steg – analytiker skapar → går till motorns återförsäljare → chefen tilldelar tekniker → teknikern rapporterar – är **exakt** UC-1, UC-2/UC-3 och UC-4. Flödet är bekräftat, inte bara föreslaget | 03 |

**Varför rollnamnet byttes:** samma lärdom som när US-15 saknades. Jag hade
hittat på "serviceplanerare"; kunden säger "chefen". Att använda kundens ord
kostar ingenting och gör att dokumentationen går att läsa mot verkligheten.

---

### 2. Vem avgör vilken återförsäljare som äger en motor?

*Varför frågan ställdes: avgör om routing kan automatiseras eller måste väljas
manuellt.*

> **Kundens svar:** *"Varje motor hör till exakt en återförsäljare i systemet.
> Motorerna och kopplingen kan seedas. Hamnar ett råd fel skickar chefen
> tillbaka det till analytikern med en kommentar."*

**Vad svaret ändrade:** det här är svaret som ändrade mest.

| Ändring | Var |
|---|---|
| Kopplingen motor → återförsäljare ligger i **vårt eget system**, inte i ett externt motorregister. Integrationen mot "motorregistret" är inte längre en förutsättning för MVP – `Engine` och `Dealer` är **seedade tabeller** | [07](07-losningsforslag-och-arkitektur.md#integrationer) |
| **`Ej tilldelat`-kön är borta.** Varje motor hör till exakt en återförsäljare, så fallet "motorn saknar ansvarig verkstad" finns inte. AK-04.2 omskriven, UC-1 A2 borttaget | 03, 04, 05-design, 06 |
| **Nytt flöde: chefen skickar tillbaka rådet till analytikern med en kommentar.** Status `Avvisat` – som var terminalt – ersatt av **`Återsänt`**, som går *tillbaka till analytikern* och kan routas om | [03](03-use-cases.md) UC-5, [07](07-losningsforslag-och-arkitektur.md#statusmaskin) |
| Regionkontorets kö för felroutade råd behövs inte – returen går till analytikern, som är den som vet | [06](06-behorighet-och-dataatkomst.md) |
| **US-16** tillagd: analytikern routar om ett återsänt råd | [04](04-krav-och-user-stories.md), board |

**Varför det är en viktig skillnad:** mitt `Avvisat` var en återvändsgränd –
rådet stängdes och analytikern fick börja om. Kundens variant håller rådet
**levande**: det går tillbaka med en kommentar och kan skickas till rätt
verkstad, med historiken kvar. Det är både enklare och bättre, och jag hade
inte kommit på det själv.

---

### 3. Hur många serviceråd per månad, och hur många uppkopplade motorer?

*Varför frågan ställdes: styr om det här är en inkorg för tio råd i veckan
eller tusen om dagen.*

> **Kundens svar:** *"Ungefär 200 råd per månad och några tusen uppkopplade
> motorer. Prestanda är inte huvudproblemet, och påhittad data räcker."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| 🔶 "okänt antal råd per månad" borta. **Modulär monolit är bekräftat rätt val** – 200 råd i månaden bär inte distribuerad komplexitet | [07](07-losningsforslag-och-arkitektur.md#arkitektur) |
| Ingen kö behövs. `BackgroundService` för påminnelser räcker med marginal | [07](07-losningsforslag-och-arkitektur.md#teknikval) |
| **NFR-1 omskriven.** Stod *"inkorgen laddar inom 2 s vid 10 000 öppna råd"* – ett krav jag hittat på och som är två tiopotenser fel. Nu: 2 s vid 500 öppna råd, med noteringen att kunden uttryckligen säger att prestanda inte är huvudproblemet | [04](04-krav-och-user-stories.md#icke-funktionella-krav) |
| Seedad påhittad data är **godkänt av kunden** för Del B | [07](07-losningsforslag-och-arkitektur.md), [08](08-avgransningar-risker-och-nasta-steg.md) |

**En obekväm kontroll:** mitt NFR-1 påstod en volym som är 50 gånger den
verkliga. Ingen hade bett om den. Det är precis den sortens siffra som ser
professionell ut och som styr arkitekturen i onödan.

---

### 4. Vad måste stå i ett serviceråd för att teknikern ska kunna agera direkt?

*Varför frågan ställdes: vi vill designa formuläret efter mottagaren, inte
efter avsändaren.*

> **Kundens svar:** *"Motorns serienummer, motortyp, segment (marint eller
> industri) och drifttimmar, plus rådets typ (Kontroll, Byte, Justering),
> prioritet, förfallodatum och en beskrivning av vad vi ser i motordatan."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| **Nytt fält `Segment {Marint, Industri}`** – obligatoriskt, hämtas med motorn | [07](07-losningsforslag-och-arkitektur.md#domänmodell), vy 2 |
| **Nytt fält `Rådtyp {Kontroll, Byte, Justering}`** – obligatoriskt. Det fanns inte alls i min modell | [07](07-losningsforslag-och-arkitektur.md#domänmodell), US-02, vy 2, prototypen |
| `Förfallodatum` är kundens ord för det jag kallade svarsdeadline – termen bytt | alla dokument |
| **`Rekommenderad åtgärd` är inte obligatoriskt.** Kundens lista innehåller det inte. Fältet är kvar men märkt som **vår utökning**, och 20-teckenregeln är flyttad till `Beskrivning`, som kunden *har* beställt | [04](04-krav-och-user-stories.md) AK-02 |

**Två saker värda att notera.** Kunden säger **två** segment, marint och
industri. [01](01-om-kunden-och-verksamheten.md) beskriver tre marknader
(marin fritid, marin kommersiell, industri) utifrån offentliga källor –
systemets fält följer kundens indelning, och skillnaden är redovisad i 01.

Och: jag hade gjort `rekommenderad åtgärd` obligatorisk med minst 20 tecken,
och byggt mitt starkaste designargument på den – att *"kontrollera kylvätskan
på motor X"* är för tunt att skicka till en tekniker. Kunden listar inte fältet
alls. Argumentet håller fortfarande, men det hör till **`Beskrivning`**, som
kunden faktiskt kräver. Regeln är flyttad dit i stället för att tas bort. Det
är skillnaden mellan att försvara en idé och att försvara ett fält.

---

### 5. Vilka prioritetsnivåer behövs, och vad betyder de i praktisk tid?

*Varför frågan ställdes: prioritet utan definierad tidsgräns blir en
tolkningsfråga per verkstad.*

> **Kundens svar:** *"Låg, Medel och Hög. Hög = inom 3 dagar, Medel = inom 14
> dagar, Låg = vid nästa service, max 30 dagar. Förfallodatumet följer av
> prioriteten."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| Prioritetsskalan `Akut` / `Hög` / `Planerad` → **`Låg` / `Medel` / `Hög`** | [04](04-krav-och-user-stories.md) AK-02.1, [07](07-losningsforslag-och-arkitektur.md), [05-design](05-design/), prototypen, board |
| **Tidsgränserna är nu kundens, inte våra:** `Hög` = 72 h, `Medel` = 336 h, `Låg` = 720 h (max 30 dygn) | AK-02.3, `PRIO` i prototypen |
| **Förfallodatumet är härlett, inte redigerbart.** *"Följer av prioriteten"* – vår möjlighet att skriva över det är borttagen, och UC-1 A3 med den | 03, 04, 05-design, 07, prototypen |
| Inkorgens standardsortering: `Hög` först, därefter närmast förfallodatum | AK-05.2, UC-2 |

**Vad vi hade gissat, och hur fel det var:**

| Nivå | Vårt antagande | Kundens svar |
|---|---|---|
| `Hög` | 24 h | **3 dygn** |
| `Medel` | 7 dygn | **14 dygn** |
| `Låg` | nästa service | nästa service, **max 30 dygn** |

Vi hade gissat **tre gånger för kort** på de två övre nivåerna. Det är inte en
detalj: tidsgränsen avgör vad som räknas som försenat, och därmed vad
uppföljningen i vy 7 visar rött. Med våra gränser hade halva nätverket sett ut
att missa sina deadlines.

Kundens `Låg` har dessutom ett **tak** som vårt antagande saknade. *"Vid nästa
service"* utan bortre gräns betyder i praktiken aldrig – det är precis den
sorts öppna ände som gör att ett råd aldrig blir besvarat.

---

### 6. Vad vill ni veta om vad som hände sedan?

*Varför frågan ställdes: det här är den återkoppling analysen ska lära av –
omfattningen avgör värdet.*

> **Kundens svar:** *"Utfall (Fel bekräftat, Inget fel hittat, Kunde inte
> utföra), vad som gjordes och hur lång tid det tog. Artikelnummer behövs inte
> i första versionen."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| Utfallets värden `Ja` / `Nej` / `Delvis` → **`Fel bekräftat` / `Inget fel hittat` / `Kunde inte utföra`** | [07](07-losningsforslag-och-arkitektur.md#domänmodell), US-08, vy 5, prototypen |
| **`Vad som gjordes` och `hur lång tid det tog` är obligatoriska** – inte valfria som i vår version | AK-08.4, vy 5 |
| **Artikelnummer ute ur MVP.** `PartsReplaced` borta ur domänmodellen | 07, US-08, vy 5, prototypen |
| Träffsäkerheten räknas på `Fel bekräftat` | US-11, vy 6 |

**`Delvis` är borta och `Kunde inte utföra` är nytt.** Det är en bättre
indelning än vår, och av en anledning vi inte hade tänkt på: `Delvis` blandade
ihop *en gradering av diagnosen* med *ett svar på om arbetet gick att utföra*.
Kundens tre värden skiljer på tre olika utfall – felet fanns, felet fanns inte,
och vi kom inte åt att titta. Det sista är inte ett diagnostiskt svar alls.

Det får en följd för måttet: 🔶 vi räknar **inte** `Kunde inte utföra` i
träffsäkerhetens nämnare, eftersom raden inte innehåller någon bedömning av
signalen. Den redovisas i stället som en egen siffra, så att den inte göms.
Det är vårt beslut, inte kundens – se följdfråga 16.

**Och en vändning till:** `Kunde inte utföra` ger oss delvis svaret på
följdfråga 11, som vi ställde efter svar 2. Ett råd som inte går att utföra kan
nu avslutas med ett ärligt utfall i stället för att bara skickas runt.

---

### 7. Arbetar återförsäljarna i eget verkstadssystem (DMS)?

*Varför frågan ställdes: dubbel inmatning är den vanligaste orsaken till att
sådana här system inte används.*

> **Kundens svar:** *"Egen inloggning. Ingen integration med verkstadssystem i
> första versionen."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| 🔶 DMS-integrationen är **inte** en MVP-fråga. Flyttad från integrationstabellen till avgränsningar | [07](07-losningsforslag-och-arkitektur.md#integrationer-och-seeddata), [08](08-avgransningar-risker-och-nasta-steg.md) |
| Rollen **`Tekniker` finns i vårt system** – bekräftat, inte antaget. Egen inloggning för verkstadens personal | [06](06-behorighet-och-dataatkomst.md) |
| NFR-5 bekräftad: konton och roller i applikationen | [04](04-krav-och-user-stories.md#icke-funktionella-krav) |
| **Adoptionsrisken måste hanteras på ett annat sätt** | [08](08-avgransningar-risker-och-nasta-steg.md#risker) |

Den sista raden är den obehagliga. Vår plan mot den största risken –
*"återförsäljarna använder inte systemet"* – var att **integrera mot deras
DMS** så att de slapp dubbel inmatning. Kunden säger nej till integration i
första versionen. Det betyder att risken står kvar, oförminskad, och att den
måste mötas med något annat: att det går så fort att rapportera att det inte
känns som dubbelarbete. Vy 5 har ett obligatoriskt fält av tre, och det är
numera inte en stilfråga.

---

### 8. Får återförsäljaren se motordata, eller bara slutsatsen?

*Varför frågan ställdes: avgör behörighetsmodell, dataminimering och
GDPR-hantering.*

> **Kundens svar:** *"Återförsäljaren ser motorns uppgifter (punkt 4) och
> analytikerns beskrivning, inte rådatan. Varje återförsäljare ser bara sina
> egna motorer och råd. Det räcker som gräns, och det finns inga särskilda
> regler per land."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| 🔶 på telemetrihistoriken borta – **bekräftat att verkstaden inte ser rådata** | [06](06-behorighet-och-dataatkomst.md#fältmatris--vilken-data-varje-roll-ser-på-ett-råd) |
| Gränsen är **per återförsäljare**, och det räcker. Inga landsregler att bygga | 06, [08](08-avgransningar-risker-och-nasta-steg.md) |
| **US-03 (bifoga mätserie) är ute ur MVP** – en graf är rådata, inte beskrivning. Mätserien visas bara för analytikern | 04, 05-design, prototypen |
| Risken *"dataskydd över landsgränser"* struken ur riskregistret | [08](08-avgransningar-risker-och-nasta-steg.md#risker) |

**Här förlorade jag en funktion jag tyckte om.** US-03 var att bifoga
mätserien som underlag, och vy 4 hade diagrammet som mittpunkt – argumentet var
att teknikern *ser vad analytikern ser*. Kunden säger att verkstaden ser
motorns uppgifter och **analytikerns beskrivning, inte rådatan**. En kurva ur
motordatan är rådata.

Så mätserien är borta ur verkstadens och teknikerns vyer, och finns kvar hos
analytikern, som äger datan. Det gör beskrivningsfältet till det enda
underlaget verkstaden får – vilket i sin tur gör 20-teckenregeln och
formuleringen i det fältet viktigare, inte mindre viktig.

🔶 Följdfråga 15: räknas en enskild, kurerad mätserie som *rådata* eller som en
del av *analytikerns beskrivning*? Jag har tolkat strikt. Blir svaret det
motsatta kommer funktionen tillbaka på ett ställe.

---

### 9. Ska slutkunden informeras via systemet?

*Varför frågan ställdes: avgör om vi bygger en tredje roll eller håller
lösningen intern mot nätverket.*

> **Kundens svar:** *"Nej. Slutkunden loggar inte in i första versionen, och
> återförsäljaren har kontakten."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| 🔶 på slutkundsportalen borta. **Ingen sjätte roll** – fem roller står kvar | [06](06-behorighet-och-dataatkomst.md#roller) |
| Avgränsningen *"slutkundsportal"* är bekräftad, inte villkorad | [08](08-avgransningar-risker-och-nasta-steg.md#avgränsningar-för-hela-lösningen) |

Det här är det svar som kostade minst att få och sparade mest arbete: en hel
roll med eget radfilter, egna vyer och egen inloggning som inte ska byggas.

---

### 10. Vad ska vi mäta efter sex månader?

*Varför frågan ställdes: vi vill bygga rapporterna mot er definition av
framgång, inte vår.*

> **Kundens svar:** *"Andelen råd som får ett utfall (i dag ungefär vart tredje,
> målet är nästan alla) och träffsäkerheten (andel bekräftade fel) per typ av
> råd."*

**Vad svaret ändrade:**

| Ändring | Var |
|---|---|
| **Två nyckeltal, inte fler.** Andel råd med utfall, och träffsäkerhet. Allt annat i vy 7 är vår utökning | US-11, US-12, [05-design](05-design/) vy 6–7 |
| **Målvärde: "nästan alla"** råd ska få ett utfall, från ca 33 % i dag | målbilden ovan |
| Träffsäkerheten ska brytas ner **per typ av råd** – kundens ord. Vi hade signaltyp och motormodell | US-11, vy 6 |
| Nyckeltalet *andel råd med utfall* står **först** i vy 6, före träffsäkerheten | 05-design |

**En tolkningsfråga jag inte kan avgöra själv:** *"per typ av råd"*. Det kan
betyda **rådtyp** (`Kontroll` / `Byte` / `Justering`, fältet ur svar 4) eller
**signaltyp** (`SPN 110` och liknande, vår gruppering). Rådtyp är den närmaste
läsningen av orden, eftersom *"rådets typ"* är kundens egen term ur svar 4.

Jag har byggt **båda**: rådtyp som förvald gruppering eftersom det är kundens
ord, och signaltyp kvar som alternativ eftersom det är den gruppering som
faktiskt kan stänga av en dålig signal. Följdfråga 17.

**Att kunden själv anger baslinjen** – *"i dag ungefär vart tredje"* – är värt
att notera. Samma siffra kom i svar 1. Det är måttet de redan tänker i, och det
är därför det ska stå först.

---

## Följdfrågor som svaren gav upphov till

| # | Fråga | Status |
|---|---|---|
| **11** | Kan ett återsänt råd stängas helt, eller alltid routas vidare? | **Delvis besvarad av svar 6.** `Kunde inte utföra` ger en ärlig väg att avsluta ett råd som inte går att genomföra. Kvarstår för råd som är felaktiga *i sak* och aldrig nått en tekniker |
| ~~12~~ | ~~Vad betyder prioritetsnivåerna i tid?~~ | **Besvarad** av svar 5: 3 / 14 / 30 dygn |
| **13** | Styr `Rådtyp` något i systemet, eller är det bara information? | **Delvis besvarad av svar 10:** den är en rapportdimension. Kvarstår om den ska styra validering, t.ex. om `Byte` kräver något särskilt i utfallet |
| **14** | Är `Segment` en egenskap hos motorn eller hos rådet? | Öppen. Vi har lagt det på motorn, eftersom det följer av motortypen |
| **15** | Räknas en enskild, kurerad mätserie som *rådata* eller som del av *analytikerns beskrivning*? | **Ny, ur svar 8.** Avgör om US-03 kommer tillbaka. Vi har tolkat strikt: mätserien visas inte för verkstaden |
| **16** | Ska `Kunde inte utföra` räknas i träffsäkerhetens nämnare? | **Ny, ur svar 6.** Vi räknar den inte, eftersom raden inte innehåller någon bedömning av signalen, men redovisar den separat |
| **17** | Betyder *"per typ av råd"* rådtyp eller signaltyp? | **Ny, ur svar 10.** Vi har byggt båda, med rådtyp förvalt |

Fem av sju frågor i den här tabellen är **nya**, och alla fem kom ur svaren på
de tio första. Det är så det ska se ut: svaren gav inte bara besked, de
flyttade frågorna närmare implementationen.

---

## Vad alla tio svaren tillsammans gjorde

| Vad vi hade antagit 🔶 | Vad kunden sa | Blev |
|---|---|---|
| Råd skickas på okänt sätt | Mejl och telefon, svar på vart tredje råd | Bekräftat + **baslinje** |
| Motorregister som extern integration | Varje motor hör till exakt en verkstad, seedas | **Egna tabeller**, en integration mindre |
| Okända volymer | Ca 200 råd/månad | **Monolit bekräftad**, NFR-1 omskriven |
| `Rekommenderad åtgärd` obligatorisk | Står inte i fältlistan | **Valfri**, regeln flyttad |
| `Hög` = 24 h | `Hög` = **3 dygn** | Tre gånger fel |
| Utfall `Ja/Nej/Delvis` | **`Fel bekräftat` / `Inget fel hittat` / `Kunde inte utföra`** | Bättre indelning än vår |
| Artikelnummer valfria | Behövs inte i v1 | **Fältet borta** |
| DMS-integration som riskhantering | Ingen integration i v1 | **Risken står kvar oförminskad** |
| Verkstaden ser kurerad mätdata | Beskrivning, **inte rådata** | **US-03 ute ur MVP** |
| Slutkundsportal möjlig | Nej, inte i v1 | **En roll mindre att bygga** |
| Uppföljning med fem nyckeltal | **Två** nyckeltal | Vy 7 är mest vår utökning |

**Elva rader, och i åtta av dem hade vi gissat fel eller för brett.** Inte
fel i betydelsen slarvigt – varje antagande var rimligt och märkt 🔶. Men
rimliga antaganden är inte svar, och den sammanlagda avvikelsen hade gett en
MVP som var större, långsammare på att mäta sitt eget värde och fel på
deadlines.

Det enda vi gissade rätt på var `Låg` = vid nästa service, och även där
missade vi takgränsen på 30 dygn.

---

## Vad vi medvetet inte frågade

- **Teknikval** (ramverk, databas, hosting). Det är vårt ansvar att föreslå,
  inte kundens att beställa. Tas i [07](07-losningsforslag-och-arkitektur.md).
- **Prediktionsmodellernas matematik.** Ligger utanför avgränsningen ovan –
  analysen finns redan.
- **Budget och tidplan.** Relevant, men inte en kundfråga som ändrar
  förståelsen av problemet.
