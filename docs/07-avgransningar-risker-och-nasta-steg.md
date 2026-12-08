# 07 – Avgränsningar, risker och nästa steg

Prototypen och vyerna ligger i [05-design](05-design/). Det här dokumentet är
vad som medvetet lämnas utanför, vad som kan gå fel, och vad som händer sedan.

## Avgränsningar för hela lösningen

| Utanför | Varför |
|---|---|
| Prediktionsmodellerna | Finns redan hos Sams team. Lösningen är ledet efter analysen. |
| Reservdelsbeställning och fakturering | Egna system, egen integration senare |
| Slutkundsportal | **Bekräftat utanför v1** (svar 9): *"Slutkunden loggar inte in i första versionen, och återförsäljaren har kontakten."* Ingen sjätte roll att bygga |
| Offlineläge i verkstaden | Önskvärt, men inte MVP. Teknikern vid motorn kan ha dålig täckning – risken står nedan |
| Garantiärenden | Egen process med egna regler, ska inte blandas med serviceråd |
| **Integration mot återförsäljarnas DMS** | **Bekräftat utanför v1** (svar 7): *"Egen inloggning. Ingen integration med verkstadssystem i första versionen."* |
| **Bifogad mätserie till verkstaden (US-03)** | Ute ur MVP efter svar 8 – en mätserie är rådata, och verkstaden får beskrivningen. 🔶 följdfråga 15 kan ta den tillbaka |
| **Artikelnummer i utfallet** | *"Behövs inte i första versionen"* (svar 6) |

## Risker

| Risk | Konsekvens | Hantering |
|---|---|---|
| **Återförsäljarna använder inte systemet** | Hela slingan bryts, utfall saknas, Sam är tillbaka på ruta ett med svar på vart tredje råd | ⚠️ **Vår planerade motåtgärd är borta.** Vi tänkte integrera mot deras DMS så att de slapp dubbel inmatning; svar 7 säger egen inloggning och ingen integration i v1. Kvar: att göra rapporteringen så snabb att den inte känns som dubbelarbete – tre fält i vy 5, inga fler – och att mäta **andel råd med utfall** som adoptionsnyckeltal. Det är kundens eget första nyckeltal (svar 10), så det följs ändå |
| **Rådet fördelas men teknikern rapporterar inte** | Fördelningen finns men svaret saknas | Utfallet är enda vägen till `Åtgärdat`, och öppna uppdrag ligger kvar synligt hos både tekniker och verkstadschef |
| **Verkstaden stänger råd för att städa inkorgen** | Nyckeltalen ser bra ut och data är värdelös | `Åtgärdat` kan inte sättas, bara nås via ett registrerat utfall. `Återsänt` kräver en kommentar och landar synligt hos en namngiven analytiker. Se MB-4 i [04](04-user-stories.md#missbruksberättelser) |
| **För många falska larm** | Nätverket slutar lita på råden | Visa träffsäkerhet per signaltyp och dra tillbaka signaler under tröskel |
| **Motorn är kopplad till fel verkstad i grunddata** | Rådet hamnar hos en verkstad som inte arbetar med motorn, och tiden går medan det bollas tillbaka | Returflödet med kommentar (UC-5) plus omroutning (US-16). **Antalet returer per motor räknas** (AK-16.6), så systematiskt felaktig grunddata går att hitta och rätta i stället för att hanteras manuellt varje gång |
| **Ett råd som är felaktigt i sak kan inte avslutas** | Det kan bara skickas runt mellan verkstad och analytiker | 🔶 **Delvis löst av svar 6.** Utfallet `Kunde inte utföra` ger en ärlig väg att avsluta ett råd som inte går att genomföra. Kvar för råd som är felaktiga i sak och aldrig nått en tekniker – följdfråga 11 |
| **Dålig täckning i verkstaden eller ombord** | Teknikern kan inte spara utfallet på plats | Utfallet sparas som en enda transaktion – inget halvt utfall får finnas. Offlineläge är utanför MVP, så risken kvarstår och ska mätas |
| **Språk** | Teknikern läser inte svenska | Svenska och engelska i MVP, NFR-4 |
| **Behörigheten hamnar bara i gränssnittet** | En React-klient som döljer knappar skyddar ingen data | Rollkrav och radfilter i applikationslagret, ett integrationstest per missbruksberättelse, och inloggning i sprint 1 i stället för sprint 3 |

De två sista raderna är tillagda i den här versionen. Den sista är den risk
som växte när frontend blev ett eget React-projekt: med ett API som är öppet
för en SPA är gränssnittet inte längre någon form av skydd alls.

## Nästa steg

1. **Ställ följdfrågorna 11 och 13–17** i
   [02](02-kundfragor.md#följdfrågor-som-svaren-gav-upphov-till).
   Alla tio kundfrågor är besvarade; de här fem kom ur svaren. Den som ändrar
   mest är **15**: räknas en kurerad mätserie som rådata? Blir svaret nej
   kommer US-03 tillbaka i vy 4 och vy 5. Därefter **16** (räknas `Kunde inte
   utföra` i träffsäkerhetens nämnare?) och **17** (betyder *"per typ av råd"*
   rådtyp eller signaltyp?) – båda är beslut vi tagit själva och markerat 🔶.
2. **Visa prototypen för Sam**, och sedan för en riktig verkstadschef och en
   tekniker. Fördelningssteget (vy 4) och returflödet (UC-5) är de nyaste och
   minst validerade.
3. **Starta Del B, sprint 1:** .NET 10 Web API med domänmodell och
   statusmaskin, **seeddata** för motorer och återförsäljare, inloggning och
   roller, och React-skelettet. De fyra tvingande reglerna ska vara täckta av
   enhetstest redan här – `Inbokat` utan tekniker, `Åtgärdat` utan utfall,
   `Återsänt` utan kommentar ska kasta, och `Återsänt → Nytt` ska bevara
   händelseloggen.
4. **Skriv ett integrationstest per missbruksberättelse** enligt tabellen i
   [04](04-user-stories.md#missbruksberättelser--tester), parallellt
   med att endpointen byggs och inte efteråt.

**Alla tio kundfrågor är besvarade.** Volymfrågan behöver inte följas upp: ca 200 råd per månad,
några tusen motorer, och prestanda är uttryckligen inte huvudproblemet
(svar 3).

## Vad som ändrades i den här versionen

Dokumentationen är omstrukturerad efter återkopplingen på Del A.

| Ändring | Var |
|---|---|
| Use case-diagram och sju use cases med för-/eftervillkor, huvudflöde, alternativa flöden och felflöden | **ny** [03](03-use-cases.md) |
| Acceptanskriterierna omskrivna till **Givet / När / Så** med egna ID (`AK-xx.n`) | [04](04-user-stories.md) |
| Sju **missbruksberättelser** MB-1 till MB-7, med vad som ska nekas och ett test var | [04](04-user-stories.md#missbruksberättelser) |
| Skiss över navigation plus wireframes för sju vyer | **ny** [05-design](05-design/) |
| **Behörighetsmatris** per roll, radfilter och fältmatris för vilken data varje roll ser | **ny** [06](06-teknisk-plan.md) |
| Kundfrågorna flyttade in i problemdokumentet, med plats för svar och *vad svaret ändrade* | [02](02-kundfragor.md) |
| Prioritetsskalan `Akut` / `Hög` / `Planerad` → **`Låg` / `Medel` / `Hög`** | 02, 03, 04, 05-design, 06, prototypen, board |
| Stacken: **React + .NET 10 Web API**, inloggning och roller i applikationen. Blazor, Entra ID och Service Bus borta | [06](06-teknisk-plan.md#vad-som-ändrades-och-varför) |
| Dokumenten omnumrerade: lösningsförslaget blev 07 och det här dokumentet 08 (nu 06 respektive 07, se nedan) | `docs/` |

### Och sedan kom kundens svar

Svar 1–4 kom efter att omstruktureringen var klar och ändrade kraven igen:

| Ändring | Var |
|---|---|
| **Baslinje: svar på ca vart tredje råd** i nuläget. Problemformuleringen och målbilden har nu en siffra att mäta mot | [02](02-kundfragor.md) |
| Rollen `Återförsäljare` → **`Verkstadschef`**, kundens eget ord (*"chefen tilldelar en tekniker"*) | 03, 04, 05-design, 06, prototypen |
| Statusen `Avvisat` → **`Återsänt`**, som går tillbaka till analytikern med en kommentar i stället för att stänga rådet. **US-16** tillagd för omroutningen | 02, 03 (UC-5 omskrivet), 04, 06, prototypen, board |
| `Ej tilldelat`-kön **borttagen** – varje motor hör till exakt en återförsäljare | 03, 04, 06, 05-design |
| **`Segment`** (Marint / Industri) och **`Rådtyp`** (Kontroll / Byte / Justering) tillagda som obligatoriska fält | 04, 05-design, 06, prototypen |
| `Rekommenderad åtgärd` är **inte** kundens krav – fältet är kvar som vår utökning, och 20-teckenregeln flyttad till `Beskrivning` | 04, 06, 05-design |
| **`Engine` och `Dealer` är seedade egna tabeller**, inte ett externt motorregister | 06 |
| NFR-1 omskriven: 500 öppna råd i stället för en påhittad volym på 10 000 | 04 |
| Fyra **följdfrågor (11–14)** som svaren gav upphov till | [02](02-kundfragor.md#följdfrågor-som-svaren-gav-upphov-till) |

Två av raderna är ändringar av saker vi själva hittat på: volymen i NFR-1 och
det obligatoriska fältet `Rekommenderad åtgärd`. Båda såg rimliga ut och ingen
hade bett om dem.

### Och sedan kom svar 5–10

| Ändring | Var |
|---|---|
| **Tidsgränserna:** `Hög` 72 h, `Medel` 336 h, `Låg` 720 h. Vi hade gissat 24 h och 7 dygn – **tre gånger för kort** | 04 AK-02.3, 06, 05-design, prototypen |
| **Förfallodatumet är härlett, inte redigerbart** – *"följer av prioriteten"*. Vår överskrivning borttagen med UC-1 A3 | 03, 04, 05-design, 06, prototypen |
| **Utfallet:** `Fel bekräftat` / `Inget fel hittat` / **`Kunde inte utföra`** ersätter `Ja` / `Nej` / `Delvis` | 03 UC-4, 04 US-08, 06, vy 5, prototypen |
| **Tre obligatoriska uppgifter i utfallet**, inte en. Vi hade gjort två av dem valfria | 04 AK-08.4, vy 5 |
| **Artikelnummer ute ur v1** – fältet borta ur domänmodellen och formuläret | 04, 06, vy 5, prototypen |
| **Ingen DMS-integration i v1.** Flyttad till avgränsningar, och **adoptionsriskens motåtgärd är därmed borta** | 06, 07 riskregistret |
| **US-03 ute ur MVP:** verkstaden ser beskrivningen, inte rådatan. Mätseriediagrammet borta ur vy 4 och vy 5 | 04, 06, vy 4, vy 5, prototypen |
| **Ingen slutkundsroll** – bekräftat utanför v1 | 06, 07 |
| **US-11 höjd från Should till Must**, och vy 6 omritad kring kundens två nyckeltal med *per typ av råd* som förvald gruppering | 04, vy 6, prototypen |
| Risken *"dataskydd över landsgränser"* **struken** – inga landsregler finns | 07 |
| Fem nya **följdfrågor (11, 13–17)** | [02](02-kundfragor.md#följdfrågor-som-svaren-gav-upphov-till) |

**Räknat över alla tio svaren hade vi gissat fel eller för brett i åtta fall
av elva.** Inte slarvigt – varje antagande var rimligt och märkt 🔶. Men den
sammanlagda avvikelsen hade gett en MVP som var större än nödvändigt, hade
fel deadlines, och mätte sitt eget värde med fel mått.

Det tydligaste exemplet är inte ett fel utan en **borttagen motåtgärd**: vår
plan mot den största risken i hela projektet var en DMS-integration som kunden
inte vill ha i v1. Den risken står nu kvar oförminskad, och det är därför vy 5
har tre fält och inte fem.

### Och sedan lades dokumenten om efter uppgiftens egen mall

Uppgiften namnger sju delar i `docs/`, och vår numrering var vår egen. Den är
nu uppgiftens:

| Före | Efter | Vad som hände |
|---|---|---|
| `01-om-kunden-och-verksamheten` | **`01-foretaget`** | Fick **personas** (flyttade från 04), **problemet i en mening** och **scope** (flyttat från 02) – uppgiften kräver alla tre här |
| `02-problem-och-nulage` | **`02-kundfragor`** | Omdöpt. Scope flyttat till 01; frågorna, svaren och *vad varje svar ändrade* är dokumentets kärna |
| `03-use-cases` | `03-use-cases` | Oförändrat |
| `04-krav-och-user-stories` | **`04-user-stories`** | Omdöpt. Personas flyttade till 01 |
| `05-design/` | `05-design/` | Oförändrat |
| `06-behorighet-och-dataatkomst` + `07-losningsforslag-och-arkitektur` | **`06-teknisk-plan`** | **Sammanslagna.** Uppgiften vill ha domänmodell, arkitekturskiss, API-endpoints, behörighetsmatris **och de två mätvärdena** i ett dokument |
| `08-avgransningar-risker-och-nasta-steg` | **`07-avgransningar-risker-och-nasta-steg`** | Det här dokumentet. Inte en av uppgiftens sju delar, men behållet |

**Sammanslagningen är den enda ändringen som är mer än ett filnamn.** Att
behörigheten låg i ett eget dokument lät som ordning och var i själva verket
en uppdelning som inte finns i systemet: radfiltret är en egenskap hos
domänmodellen, och fältmatrisen hör till API-ytans svar. De två dokumenten
korsrefererade varandra på nio ställen, vilket var tecknet.

Samtliga **175 länkar och ankare i repot är maskinkontrollerade** efter
omläggningen – inklusive de synliga etiketterna, som `[07]` och `[08]`, där
siffran står i länktexten och inte bara i målet.
