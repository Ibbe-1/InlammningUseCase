# 05 – Design: skisser, wireframes och prototyp

> 🖱️ **Klickbar prototyp:** https://claude.ai/artifact/NAiGrhoijZrSuVuXxtVNfP
>
> Källkod: [`prototype/index.html`](../../prototype/index.html) – en fristående
> HTML-fil utan beroenden. Öppna lokalt med `start prototype/index.html`.
> All data i prototypen är påhittad exempeldata.

Wireframes för **sju vyer**, en per steg i Sams slinga. De är ritade som SVG
och ligger i [`wireframes/`](wireframes/) – samma filer som renderas nedan.

| Vy | Roll | Use case | Fil |
|---|---|---|---|
| **1** | Analytiker | UC-7 | [Mina serviceråd](wireframes/vy-1-analytiker-mina-serviceraad.svg) |
| **2** | Analytiker | UC-1 | [Nytt serviceråd](wireframes/vy-2-analytiker-nytt-serviceraad.svg) |
| **3** | Verkstadschef | UC-2 | [Inkorg](wireframes/vy-3-aterforsaljare-inkorg.svg) |
| **4** | Verkstadschef | UC-3, UC-5 | [Boka in och fördela](wireframes/vy-4-aterforsaljare-boka-in-och-fordela.svg) |
| **5** | Tekniker | UC-4 | [Mina uppdrag och utfall, mobil](wireframes/vy-5-tekniker-mina-uppdrag-mobil.svg) |
| **6** | Analytiker | UC-6 | [Utfall och träffsäkerhet](wireframes/vy-6-analytiker-traffsakerhet.svg) |
| **7** | Regionkontor | UC-6 | [Uppföljning](wireframes/vy-7-regionkontor-uppfoljning.svg) |

---

## Designprinciper

Fyra beslut styr alla sju vyerna.

**1. En vy per steg i slingan, inte en vy per roll.** Sams problem är att
kedjan bryts mellan analys och verkstad. Varje vy motsvarar ett led i kedjan,
och varje led har en synlig mottagare.

**2. Affärsreglerna syns i gränssnittet, men bor i domänen.** Vyerna visar
*"Ingen tekniker"*, kräver ett ifyllt utfall och vägrar återsända ett råd utan
kommentar.
Samma regler finns i statusmaskinen i
[06](../06-teknisk-plan.md#statusmaskin) – gränssnittet
upprepar dem, det äger dem inte. Ett API-anrop som går runt gränssnittet nekas
likadant.

**3. Dataminimering är en designfråga, inte bara en behörighetsfråga.**
Teknikern ser sina egna uppdrag, inte verkstadens inkorg. Verkstaden ser
motorns uppgifter och analytikerns beskrivning, inte rådatan (svar 8). Det som
inte ska
visas är inte gråat ut – det finns inte i vyn. Fältmatrisen i
[06](../06-teknisk-plan.md#fältmatris--vilken-data-varje-roll-ser-på-ett-råd).

**4. Mobil där arbetet sker.** Vy 5 är ritad för mobil först, eftersom
teknikern står vid motorn (NFR-3). Chefen och analytikern arbetar vid
dator, och deras vyer är ritade för det.

---

## Skiss: navigation och flöde

Innan vyerna ritades i detalj behövdes svaret på *vilka* vyer som ska finnas
och hur rådet rör sig mellan dem.

![Skiss över navigation och flöde mellan vyerna](skiss-flode-och-navigation.svg)

Den feta orange rutan är **vy 4**. Den är det nya steget – nuläget har en
inkorg och ett utfall som ingen fyller i, men ingen fördelning till en
namngiven person. Att den rutan finns är hela skillnaden mot nuläget.

---

## Vy 1 · Analytiker – Mina serviceråd

![Wireframe vy 1](wireframes/vy-1-analytiker-mina-serviceraad.svg)

| ① | Grupperingen **Väntar på svar / Besvarade** är vyns svar på *"Sedan hör vi ofta ingenting"*. Den översta gruppen är problemet, gjord räknebar. |
|---|---|
| ② | Kolumnen **TEKNIKER** med *"Ingen tekniker"* i orange. Analytikern ser direkt om rådet bara nått en verkstad eller också en person. |
| ③ | **Händelseloggen** fälls ut på raden. Append-only, utan redigeringsmöjlighet – det finns ingen knapp att leta efter (AK-14.2). |
| ④ | Raden `SR-2611-0162` har status **`Återsänt`** och är märkt *"Kräver din åtgärd"*. Ett returnerat råd är inte stängt – det ligger och väntar på att analytikern routar om det (US-16). |

Det expanderade rådet i skissen har utfallet `Inget fel hittat`. Det är
medvetet: ett
negativt utfall ska se lika normalt ut i gränssnittet som ett positivt,
annars uppfattas det som ett misslyckande att rapportera.

**Krav:** US-10, US-14 · **AK:** AK-10.1, AK-10.2, AK-10.3, AK-14.1

---

## Vy 2 · Analytiker – Nytt serviceråd

![Wireframe vy 2](wireframes/vy-2-analytiker-nytt-serviceraad.svg)

| ① | Serienummer valideras **medan man skriver**, mot de registrerade motorerna. Fel nummer ger ett fel vid fältet, inte vid publicering. |
|---|---|
| ② | **Segment** (`Marint` / `Industri`) och övriga motorfält hämtas med motorn och går inte att skriva i (AK-01.5). Ett autofyllt fält som går att ändra är ett fält som kommer att ändras. |
| ③ | **Rådtyp** `Kontroll` / `Byte` / `Justering` – obligatorisk, ur kundens svar 4. Fältet fanns inte alls i vår första version. |
| ④ | Prioritet `Låg` / `Medel` / `Hög` som tre knappar, inte en rullgardin. **Förfallodatumet följer av prioriteten** – `Hög` 3 dygn, `Medel` 14 dygn, `Låg` max 30 dygn (svar 5) – och är därför inget inmatningsfält. Vill man ha en annan tidsgräns byter man prioritet. |
| ⑤ | **Beskrivning av vad datan visar** – kundens formulering, obligatorisk, minst 20 tecken. Sams eget exempel, *"kontrollera kylvätskan på motor X"*, är för tunt för att skicka till en tekniker. Regeln är designens hållning i en mening. |
| ⑥ | **Rekommenderad åtgärd är valfri** och märkt som vår utökning. Den står inte i kundens obligatoriska lista, och fältet ska inte låtsas vara beställt. Mätserien längst ner bifogas också, men **visas bara för analytikern själv** (svar 8). |

Formuläret är ordnat **motor → rådet → underlag**, i den ordning mottagaren
läser det. Fälten som hämtas automatiskt går inte att skriva i – ett
autofyllt fält som går att ändra är ett fält som kommer att ändras.

**Krav:** US-01, US-02, US-03, US-04 · **AK:** AK-01.1 till AK-04.4

---

## Vy 3 · Verkstadschef – Inkorg

![Wireframe vy 3](wireframes/vy-3-aterforsaljare-inkorg.svg)

| ① | Inkorgen visar **bara råd för egna motorer**. Radfiltret, inte ett filterval användaren kan stänga av. |
|---|---|
| ② | Nyckeltalet **UTAN TEKNIKER** står jämsides med öppna och försenade. Att ett råd saknar en person är ett eget problem, inte en detalj på raden. |
| ③ | Standardsorteringen är `Hög` först, sedan närmast förfallodatum (AK-05.2), och den syns som ett valt chip – sorteringen är inte dold i en meny. |
| ④ | **Kvittera mottaget** och **Återsänd** direkt i listan. Kvittensen ska kosta ett klick, annars blir den inte gjord. |
| ⑤ | **Boka in och fördela** på kvitterade råd leder till vy 4. |

**Krav:** US-05, US-06, US-12 (verkstadens egna tal) · **AK:** AK-05.1 till AK-05.5

---

## Vy 4 · Verkstadschef – Boka in och fördela

Det här är vyn som motsvarar kundens ord *"där de fördelas till en tekniker"*.

![Wireframe vy 4](wireframes/vy-4-aterforsaljare-boka-in-och-fordela.svg)

| ① | **Ingen mätserie.** Svar 8: verkstaden ser motorns uppgifter och analytikerns beskrivning, inte rådatan. US-03 är ute ur MVP, och beskrivningen är därmed hela underlaget. |
|---|---|
| ② | Datum och tekniker i **samma panel och samma sparning**. Ett `POST /assign` med båda fälten, eftersom statusmaskinen kräver båda för `Inbokat`. |
| ③ | Teknikerlistan innehåller **bara den egna verkstadens aktiva tekniker**. En tekniker hos någon annan går inte att välja, och ett direkt API-anrop med ett sådant ID nekas (MB-3). |
| ④ | **Felmeddelandet vid tekniker saknas** är ritat i wireframen, inte bara beskrivet. Det är den regel som gjorde att US-15 behövdes. |
| ⑤ | **Återsänd** kräver en kommentar och skickar rådet tillbaka till analytikern, inte till en central kö (svar 2). Rådet stängs inte – det byter adress och behåller sin historik. |

Rådets innehåll ligger **ovanför** fördelningspanelen: chefen ska ha läst
vad som ska göras innan hen väljer vem som ska göra det.

**Krav:** US-06, US-13, US-15 · **AK:** AK-15.1 till AK-15.7, AK-06.3 till AK-06.6

---

## Vy 5 · Tekniker – Mina uppdrag och registrera utfall (mobil)

![Wireframe vy 5](wireframes/vy-5-tekniker-mina-uppdrag-mobil.svg)

| ① | **Mina uppdrag** – två råd, inte verkstadens sju. Rådtypen står på kortet, så teknikern vet om det är en `Kontroll`, ett `Byte` eller en `Justering` innan hen åker. |
|---|---|
| ② | Den streckade rutan är ritad för att visa vad som **inte** finns i vyn. *Mina uppdrag* är en arbetslista, inte verkstadens inkorg: här ligger bara de råd som är tilldelade Tina. Att hon dessutom **får läsa** den egna verkstadens öppna råd är en annan sak – se [radfiltret i 06](../06-teknisk-plan.md#radfilter--vilka-rader-varje-roll-ser). Kvittera, fördela och återsända är fortfarande chefens (US-13). |
| ③ | **Ingen mätserie, ingen rådata** (svar 8). Beskrivningen är hela underlaget teknikern får. |
| ④ | **Utfall** är obligatoriskt och ligger högst upp med stora träffytor. |
| ⑤ | Tre värden, kundens egna: `Fel bekräftat`, `Inget fel hittat`, **`Kunde inte utföra`**. Det sista är nytt – och det är det som gör att ett råd som inte går att genomföra kan avslutas ärligt i stället för att ligga kvar. |
| ⑥ | **Inget fält för artikelnummer.** *"Behövs inte i första versionen"* (svar 6). |

**Vi hade fel om vad som ska vara obligatoriskt.** Vår version hade ett
tvingande fält och tre valfria, med argumentet att fler tvång ger färre
rapporter. Kunden kräver **tre** uppgifter: utfall, vad som gjordes, och hur
lång tid det tog.

Och svar 7 gjorde det argumentet viktigare, inte svagare: eftersom det inte
blir någon DMS-integration i v1 är hastigheten i det här formuläret det enda
som står mellan oss och att verkstaden struntar i att rapportera. Därför tre
fält, inga fler, och stora träffytor på det som ska tryckas med en handske på.

**Krav:** US-08, US-13 · **AK:** AK-08.1 till AK-08.8 · **NFR-3**
US-09 (foto) ligger utanför v1.

---

## Vy 6 · Analytiker – Utfall och träffsäkerhet

Den här vyn är kundens svar 10, mer eller mindre ord för ord.

![Wireframe vy 6](wireframes/vy-6-analytiker-traffsakerhet.svg)

| ① | **Andel råd som får ett utfall** står först och är inramat i blått – det är kundens första nyckeltal, och det enda som har både en baslinje (ca 33 %) och ett mål (*"nästan alla"*). |
|---|---|
| ② | **Träffsäkerhet** – andel bekräftade fel – är kundens andra nyckeltal. |
| ③ | **`Kunde inte utföra`** redovisas som ett eget tal, utanför träffsäkerheten. Det göms inte, men det räknas inte som ett missat fel. |
| ④ | Grupperingen **per typ av råd** är förvald, eftersom *"per typ av råd"* är kundens ord. |
| ⑤ | `Justering` på 50 % är markerad röd – en rådtyp där hälften av utryckningarna inte hittar något. |
| ⑥ | **Per signaltyp** är vår utökning, kvar som alternativ eftersom det är den gruppering som kan avgöra om en enskild signal ska dras tillbaka. |
| ⑦ | `SPN 190` har 6 utfall och är **statistiskt osäker**, med procenten i parentes. Få mätpunkter ska se osäkra ut, inte precisa. |

Ordningen är avsiktlig: svarsfrekvensen före träffsäkerheten. En träffsäkerhet
räknad på en tredjedel av råden mäter ingenting, och det är precis nuläget.

Systemet mäter, men stänger inte av signaler automatiskt. Och analytikern kan
inte redigera utfallen som mäter honom (MB-7).

🔶 Följdfråga 17: *"per typ av råd"* kan betyda rådtyp eller signaltyp. Båda
finns i vyn, med rådtyp förvalt. 🔶 Följdfråga 16: att `Kunde inte utföra` hålls
utanför nämnaren är vårt beslut, inte kundens.

**Krav:** US-10, US-11 · **AK:** AK-11.1 till AK-11.6

---

## Vy 7 · Regionkontor – Uppföljning

![Wireframe vy 7](wireframes/vy-7-regionkontor-uppfoljning.svg)

| ① | Nyckeltal för regionen: öppna, försenade, median svarstid, andel med utfall. |
|---|---|
| ② | Nedbrytning **per återförsäljare**, med kolumnen *utan tekniker* som en egen signal. |
| ③ | CSV-exporten följer **vyns urval** – den är inte en genväg runt behörigheten (MB-6). |
| ④ | **Återsända råd**: råd som en verkstad skickat tillbaka. Normalt landar de hos avsändande analytiker, men regionkontoret kan också routa om dem (US-16). Den tidigare kön `Ej tilldelat` finns inte längre – varje motor har exakt en verkstad (svar 2). |
| ⑤ | Nordmotor i skissen har kvitterat men varken fördelat eller svarat – exakt det glapp Sams mejl handlar om, nu mätbart per verkstad. |

Den här vyn är **vår utökning** (US-12, Should), inte något Sam bett om. Vad
som faktiskt ska mätas efter sex månader är kundfråga 10, och svaret kan byta
ut nyckeltalen.

**Krav:** US-12, US-04 · **AK:** AK-12.1 till AK-12.4

---

## Vad prototypen gör, och inte gör

Prototypen är byggd kring **rollväxlaren** i vänsterkanten, så att hela
slingan kan demonstreras av en person. Det är ett demonstrationsverktyg – i
systemet avgör inloggningen vilken roll man har.

### Flödet att klicka igenom

Det här är Sams mejl, hela vägen:

1. Som **Rikard** – öppna det brådskande rådet `SR-2612-0184` (D13 MH,
   M/S Högholmen). Notera **"Ingen tekniker"** i orange i inkorgen. Under
   *Underlag* står **ingen mätserie** – Rikard ser motorns uppgifter och
   analytikerns beskrivning av den stigande kylvätsketemperaturen, inte rådatan
   (svar 8). **Kvittera mottaget**. → *"Gjorde de det?"*
2. Fortfarande som **Rikard** – klicka **Boka in och fördela**. Försök spara
   utan att välja tekniker: det går inte. Välj Tina Okoye och ett datum.
   → *"där de fördelas till en tekniker"*
3. Byt till **Tina** – rådet ligger nu under **Mina uppdrag**. Hon ser bara
   sina egna uppdrag, inte verkstadens hela inkorg (US-13).
   **Registrera utfall** → försök spara utan att välja utfall, eller utan att
   fylla i vad som gjordes och hur lång tid det tog:
   det går inte, alla tre är obligatoriska (svar 6). Fyll i och spara.
   → *"Hittade de något?"*
4. Byt till **Sam** – rådet har flyttat från *Väntar på svar* till
   *Besvarade*, och händelseloggen visar vem som gjorde vad och när. Öppna
   samma råd som i steg 1 och jämför: **här finns mätserien**, eftersom
   analytikern äger datan. Det är svar 8 ritat i två vyer.
   → *"Sedan hör vi ofta ingenting"*
5. Som **Sam** – öppna **Utfall och träffsäkerhet**. Andelen råd med utfall
   står först, mot baslinjen ca 33 %. `Justering` ligger på 50 % och
   `SPN 190` är markerad som statistiskt osäker med bara 6 utfall.
   → *"Var rådet rätt?"*

### Returflödet, som kundens svar 2 lade till

Klicka igenom det här också – det är den nyaste delen:

6. Som **Sam** – rådet `SR-2611-0155` (D16 MH, Färja Hjortviken) ligger under
   **Återsänt – kräver din åtgärd**, i en egen panel ovanför *Väntar på svar*.
   Öppna det och läs verkstadens kommentar: färjan bytte serviceavtal vid
   ägarbytet och ligger inte hos Marin Service Väst längre.
7. Välj **Routa om till annan verkstad** och peka ut Dieselteknik Öst. Rådet
   går tillbaka till `Nytt` hos den nya verkstaden – med **samma ID, samma
   mätserie och hela händelseloggen kvar**. Loggen visar nu både returen och
   omroutningen. → *"Hamnar ett råd fel skickar chefen tillbaka det till
   analytikern med en kommentar"* (svar 2, US-16)

Prova också **Återsänd till analytikern** på ett av Rikards egna råd. Utan
kommentar händer ingenting. Med en kommentar försvinner rådet ur hans inkorg,
en eventuell teknikertilldelning tas bort och loggas, och rådet dyker upp hos
Sam. Det **stängs inte** – det byter adress.

### Affärsregler som är inbyggda, inte bara ritade

- **Inbokat kräver både datum och tekniker.** Det ena utan det andra avvisas
  (US-15).
- **Åtgärdat kräver ett komplett utfall** – utfallsvärde, vad som gjordes och
  hur lång tid. Går inte att klicka förbi (US-08).
- **Återsänt kräver en kommentar.** Tom kommentar avbryter (US-06).
- **Teknikern ser bara sina egna uppdrag.** Byt till Tina och jämför med
  Rikards inkorg (US-13).
- **Prioritet sätter förfallodatum**, 3 / 14 / 30 dygn, och datumet går inte
  att skriva över. Försenade råd räknas och markeras rött.
- **Serienummer valideras.** Prototypen känner bara `D13MH-8841072`.
- **Beskrivning av vad datan visar minst 20 tecken.** Regeln ligger på
  **beskrivningen**, som kunden kräver (svar 4) – inte på *rekommenderad
  åtgärd*, som är vår utökning och valfri. Prototypen publicerar ett råd med
  tomt åtgärdsfält, men inte med en för tunn beskrivning.
- **Ingen mätserie utanför analytikerrollen.** Byt roll på samma råd: Sam ser
  diagrammet, Rikard och Tina ser texten (svar 8).
- **Händelseloggen går bara att lägga till i** (US-14).

### Vad prototypen medvetet *inte* gör

Ingen backend, ingen inloggning, ingen databas. Ändringar försvinner vid
omladdning. Behörighetsmodellen är **visad** genom rollväxlaren, inte
implementerad – i systemet ligger den i applikationslagret, se
[06](../06-teknisk-plan.md#behörighet-och-dataåtkomst) och
[06](../06-teknisk-plan.md#arkitektur).

### Från prototyp till Del B

Prototypen är en fristående HTML-fil. Del B byggs som **React mot ett .NET 10
Web API**. Vyerna och reglerna i den här mappen är specifikationen; prototypen
är beviset att flödet håller när man klickar igenom det.

## Vad kundens svar ändrade i designen

| Svar | Ändring i vyerna |
|---|---|
| **1** – *"chefen tilldelar en tekniker"* | Rollen heter **verkstadschef** i alla vyer, inte "serviceplanerare" |
| **2** – felroutade råd återsänds med kommentar | Knappen **Avvisa** → **Återsänd** i vy 3 och vy 4. Vy 1 har en `Återsänt`-rad märkt *"Kräver din åtgärd"*. Vy 7:s kö `Ej tilldelat` ersatt av **Återsända råd** |
| **4** – obligatoriska fält | Vy 2 har fått **Rådtyp** som eget fält och **Segment** i motorraden. 20-teckenregeln flyttad från *rekommenderad åtgärd* till **beskrivningen**, och det förra fältet är nu märkt *valfritt – vår utökning* |
| **5** – prioritet och tider | `Låg` / `Medel` / `Hög` i alla vyer, `Hög` först i inkorgen. **Förfallodatumet är inte längre redigerbart** – det följer av prioriteten, `Hög` 3 dygn / `Medel` 14 dygn / `Låg` max 30 dygn |
| **6** – utfallets fält | Vy 5 omritad: tre värden i stället för `Ja`/`Nej`/`Delvis`, **tre obligatoriska fält** i stället för ett, och **fältet för artikelnummer borta** |
| **7** – ingen DMS-integration | Inget nytt i vyerna, men det ändrar *varför* vy 5 ser ut som den gör: snabbheten i formuläret är nu enda skyddet mot att verkstaden struntar i att rapportera |
| **8** – beskrivning, inte rådata | **Mätseriediagrammet borta ur vy 4 och vy 5.** Det finns kvar i vy 2 och i analytikerns egen detaljvy. US-03 är ute ur MVP |
| **9** – ingen slutkundsinloggning | Ingen åttonde vy, och ingen roll till i rollväxlaren |
| **10** – två nyckeltal | Vy 6 omritad kring kundens två tal, med **per typ av råd** som förvald gruppering och `Kunde inte utföra` som eget tal |

**Två vyer ändrades av skäl jag inte hade räknat med.**

**Vy 4** tappade sitt mittparti. Diagrammet var vyns starkaste element och
argumentet var att teknikern *ser vad analytikern ser*. Kunden drar gränsen vid
beskrivningen: *"inte rådatan"*. Det som blev kvar är motorns uppgifter och
en text – vilket gör 20-teckenregeln i vy 2 till den viktigaste designregeln i
hela mappen, eftersom den texten nu är hela överföringen.

**Vy 2** hade redan tappat sin obligatoriska *rekommenderad åtgärd* till svar
4. Att samma fält överlevde som valfritt och att regeln flyttade till
beskrivningen visade sig vara rätt beslut först när svar 8 kom: beskrivningen
är allt verkstaden får.

Alla 🔶 om prioritetstider och om utfallets fält är **borta** – kunden har
svarat. Det som står kvar i den här mappen är följdfrågorna 15–17 i
[02](../02-kundfragor.md#följdfrågor-som-svaren-gav-upphov-till), och
den som skulle ändra mest är **15**: räknas en kurerad mätserie som rådata?
Blir svaret nej kommer diagrammet tillbaka i vy 4 och vy 5.
