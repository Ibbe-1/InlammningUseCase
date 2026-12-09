# 03 – Use cases

Aktörerna är personas ur [04](04-user-stories.md). Varje use case
slutar med vilka user stories det realiserar, så att diagrammet, backloggen
och koden pekar på samma sak.

> **Kundens svar är införda**, se
> [02](02-kundfragor.md#kundens-svar-och-vad-varje-svar-ändrade).
> Det som påverkar use casen mest:
>
> - prioritetsskalan är `Låg` / `Medel` / `Hög` med tidsgränserna **72 / 336 /
>   720 h**, och förfallodatumet **följer av prioriteten** – det går inte att
>   skriva över (svar 5),
> - utfallet har värdena **`Fel bekräftat` / `Inget fel hittat` / `Kunde inte
>   utföra`**, och *vad som gjordes* och *hur lång tid det tog* är
>   obligatoriska (svar 6),
> - verkstaden ser motorns uppgifter och analytikerns beskrivning, **inte
>   rådatan** – mätserien visas bara för analytikern (svar 8),
> - rådet har en **rådtyp** `Kontroll` / `Byte` / `Justering` och motorn ett
>   **segment** `Marint` / `Industri` (svar 4),
> - varje motor hör till **exakt en** återförsäljare, och ett felroutat råd
>   **återsänds till analytikern med en kommentar** (svar 2). Det ersatte den
>   terminala statusen `Avvisat` – UC-5 är omskrivet.

## Två termer som används genomgående

**Förfallodatum** är kundens ord (svar 4 och 5). Varje publicerat råd har ett,
och det följer av prioriteten: `Hög` 72 h, `Medel` 336 h, `Låg` 720 h efter
publiceringen. Det är inget inmatningsfält. Den tidigare termen *svarsdeadline*
var vår egen och används inte längre.

**Försenat** betyder att **förfallodatumet har passerat utan att ett utfall är
registrerat**. Ett utfall är alltså det enda som gör ett råd icke-försenat –
inte en kvittens, inte en inbokning. Det följer av att `Åtgärdat` inte går att
nå utan ett komplett utfall (UC-4), och det är den definition inkorgens
räknare, nyckeltalen och koden använder: `Advisory.IsOverdue`.

---

## Use case-diagram

![Use case-diagram för Serviceråd](03-use-case-diagram.svg)

Samma diagram i text, för den som läser filen utan att rendera SVG:n:

```
                        ┌──────────── Serviceråd ────────────┐
                        │                                    │
   Analytiker ──────────┤ UC-1  Skapa och publicera råd      │
    (Sam)        ┌──────┤       (A5: routa om återsänt råd)   │
                 │      │          ▲ «include»               │
                 │      │ UC-2  Kvittera mottaget råd        ├──────┐
   Notistjänst ──┘      │          ▲ «include»               │      │
    «system»            │ UC-3  Boka in och fördela          ├──────┤ Verkstadschef
                        │       till tekniker                │      │  (Rikard)
                        │                                    │      │
                        │ UC-4  Registrera utfall            ├──┐   │
                        │                                    │  │   │
                        │ UC-5  Återsänd till analytikern    ├──┼───┘
                        │       med kommentar  ──────┐       │  │
                        │                            │       │  │
   Analytiker ──────────┤ UC-6  Följ upp träffsäkerhet│       │  └─── Tekniker
   Eftermarknadschef ───┤                            │       │         (Tina)
    (Markus)            │ UC-7  Läs händelselogg     │       ├─── alla med
                        │                            ▼       │     åtkomst till rådet
                        └──────────── tillbaka till UC-1 ────┘
```

De två `«include»`-pilarna är statusmaskinens tvingande regler i
[06](06-teknisk-plan.md#statusmaskin): **UC-3 kan inte köras
utan att UC-2 är klar**, och **ett råd kan inte bli `Åtgärdat` utan att UC-4
har körts**.

Pilen från UC-5 tillbaka till UC-1 är kundens returflöde (svar 2). Det gör
UC-1 till det enda use case som kan köras två gånger på samma råd – en gång
när det skapas, och en gång per omroutning.

| UC | Primär aktör | Trigger | Sekundär aktör |
|---|---|---|---|
| UC-1 | Analytiker | Avvikelse i motordata | Notistjänst |
| UC-2 | Verkstadschef | Nytt råd i inkorgen | – |
| UC-3 | Verkstadschef | Kvitterat råd ska planeras | Notistjänst |
| UC-4 | Tekniker | Arbetet vid motorn är utfört | – |
| UC-5 | Verkstadschef | Rådet hamnade hos fel verkstad | Notistjänst |
| UC-6 | Analytiker, Eftermarknadschef | Löpande uppföljning | – |
| UC-7 | Alla med åtkomst till rådet | Fråga om vem som gjorde vad | – |

---

## UC-1 · Skapa och publicera ett serviceråd

| | |
|---|---|
| **Aktör** | Analytiker drifttid (Sam) |
| **Intressenter** | Verkstadschef som ska kunna agera direkt; slutkund som slipper stillestånd |
| **Mål** | Göra en iakttagelse i motordata till ett spårbart råd hos rätt återförsäljare |
| **Trigger** | Analytikern ser en avvikelse eller en trend i motordata |
| **Förvillkor** | Analytikern är inloggad med rollen `Analytiker`. Motorn finns registrerad i systemet och hör till exakt en återförsäljare (svar 2). |
| **Eftervillkor** | Rådet finns med status `Nytt`, är kopplat till motorserienummer och återförsäljare, har rådtyp, prioritet och förfallodatum, och händelseloggen har en `Publicerad`-händelse |
| **Realiserar** | US-01, US-02, US-03, US-04, US-16 (A5) |

### Huvudflöde

1. Analytikern väljer **Nytt serviceråd**.
2. Analytikern anger **motorserienummer**.
3. Systemet slår upp motorn och visar **motortyp**, **segment** (`Marint` /
   `Industri`), **drifttimmar**, slutkund och **ansvarig återförsäljare**.
   Fälten är läsbara men går inte att skriva i.
4. Analytikern väljer **rådtyp** (`Kontroll` / `Byte` / `Justering`) och anger
   **signaltyp** och **beskrivning av vad datan visar** (obligatorisk, minst
   20 tecken). *Rekommenderad åtgärd* är valfri – se
   [06](06-teknisk-plan.md#obligatoriska-fält-enligt-kunden).
5. Analytikern väljer **prioritet** (`Hög` / `Medel` / `Låg`). Systemet
   beräknar **förfallodatum** ur prioriteten: `Hög` 72 h, `Medel` 336 h,
   `Låg` 720 h. Datumet visas men går inte att ändra.
6. Analytikern bifogar den mätserie som är underlaget (valfritt, och visas
   bara för analytikern själv – svar 8).
7. Analytikern väljer **Publicera**.
8. Systemet sparar rådet med status `Nytt`, routar det till den ansvariga
   återförsäljaren, skriver en `Publicerad`-händelse i händelseloggen och
   begär en notis till återförsäljaren.
9. Rådet syns i återförsäljarens inkorg och under analytikerns *Mina
   serviceråd* som *Väntar på svar*.

### Alternativa flöden

| # | Situation | Flöde |
|---|---|---|
| A1 | Analytikern är inte klar | Väljer **Spara utkast** i steg 7. Rådet får status `Utkast`, routas inte och notifierar ingen. Fortsätter senare från steg 4. |
| A2 | Analytikern vet att en annan verkstad ska ta jobbet | Åsidosätter mottagaren manuellt i steg 3. Systemet kräver en orsak och loggar både den föreslagna och den valda mottagaren. |
| A3 | Svarstiden passar inte | Analytikern byter **prioritet**, inte datum. Förfallodatumet följer av prioriteten (svar 5) och finns inte som eget inmatningsfält. |
| A4 | Analytikern vill inte skriva en rekommenderad åtgärd | Lämnar fältet tomt. Rådet publiceras ändå – fältet är vår utökning och inte i kundens obligatoriska lista (svar 4). Beskrivningen i steg 4 är det som måste finnas. |
| **A5** | **Rådet har kommit tillbaka som `Återsänt`** | Analytikern öppnar rådet, läser chefens kommentar och väljer **Routa om**. En ny återförsäljare väljs, status går tillbaka till `Nytt` hos den nya verkstaden, och både returkommentaren och den tidigare mottagaren står kvar i händelseloggen. Rådet byter adress, inte historia. **(US-16, svar 2)** |

### Felflöden

| # | Fel | Systemets svar |
|---|---|---|
| F1 | Serienummer finns inte bland de registrerade motorerna | Felmeddelande vid fältet: *"Serienumret finns inte bland registrerade motorer."* Rådet sparas inte. Flödet återgår till steg 2. |
| F2 | Beskrivningen är tom eller kortare än 20 tecken | Publicering avbryts med *"Beskriv vad datan visar, så att teknikern kan agera utan att ringa tillbaka."* Inmatningen bevaras. |
| F3 | Rådtyp eller prioritet är inte valda | Publicering avbryts och de fälten markeras. Båda står i kundens obligatoriska lista (svar 4), och utan prioritet går inget förfallodatum att räkna ut. |
| F4 | Notisen kan inte skickas | Rådet är ändå publicerat och ligger i inkorgen. Den misslyckade notisen loggas och läggs i en omförsökskö – rådets status påverkas inte. |
| F5 | Användaren saknar rollen `Analytiker` | `403 Forbidden`, inget råd skapas, nekandet loggas (se [MB-1](04-user-stories.md#missbruksberättelser)). |

---

## UC-2 · Kvittera mottaget serviceråd

| | |
|---|---|
| **Aktör** | Verkstadschef hos återförsäljaren (Rikard) |
| **Intressenter** | Analytikern, som får svar på *"Gjorde de det?"* |
| **Mål** | Bekräfta att rådet är sett och omhändertaget av verkstaden |
| **Trigger** | Ett råd med status `Nytt` ligger i verkstadens inkorg |
| **Förvillkor** | Chefen är inloggad med rollen `Verkstadschef` och tillhör den återförsäljare rådet är routat till. Rådet har status `Nytt`. |
| **Eftervillkor** | Rådet har status `Mottaget`. Händelseloggen innehåller vem som kvitterade och när. Analytikerns vy visar kvittensen. |
| **Realiserar** | US-05, US-06, US-14 |

### Huvudflöde

1. Chefen öppnar **Inkorg**. Systemet visar bara råd för de motorer den
   egna verkstaden ansvarar för, sorterade `Hög` först och därefter närmast
   förfallodatum.
2. Chefen öppnar ett råd och läser iakttagelse, rekommenderad åtgärd,
   rådtyp, prioritet och förfallodatum. **Ingen mätserie visas** – verkstaden
   får motorns uppgifter och analytikerns beskrivning, inte rådatan (svar 8).
3. Chefen väljer **Kvittera mottaget**.
4. Systemet sätter status `Mottaget`, skriver händelsen med användare och
   tidpunkt, och gör kvittensen synlig för analytikern.
5. Rådet ligger kvar i inkorgen, nu märkt `Mottaget` och **"Ingen tekniker"**
   tills UC-3 är körd.

### Alternativa flöden

| # | Situation | Flöde |
|---|---|---|
| A1 | Rådet ska inte utföras av den här verkstaden | Chefen återsänder rådet till analytikern i stället, se **UC-5**. |
| A2 | Rådet är redan kvitterat av en kollega | Systemet visar vem som kvitterade och när, och **Kvittera**-knappen är borta. Ingen ny händelse skrivs. |
| A3 | Chefen vill planera direkt | Kvittens och inbokning sker i samma arbetspass: steg 4 följs direkt av **UC-3**. Två händelser skrivs, inte en. |

### Felflöden

| # | Fel | Systemets svar |
|---|---|---|
| F1 | Rådet tillhör en annan återförsäljare | `403 Forbidden` oavsett om ID:t gissats rätt. Rådet syns inte ens i listan. Nekandet loggas (se [MB-2](04-user-stories.md#missbruksberättelser)). |
| F2 | Rådet har hunnit bli `Återsänt` eller `Åtgärdat` | *"Rådet har redan status X och kan inte kvitteras."* Ingen statusändring. |
| F3 | Nätverket bryts mitt i kvittensen | Statusändringen är en enda transaktion – antingen är rådet `Mottaget` och loggat, eller orört. Chefen ser om kvittensen gick fram när vyn laddas igen. |

---

## UC-3 · Boka in besök och fördela till en namngiven tekniker

Det här är use caset som motsvarar kundens ord *"där de fördelas till en
tekniker"*, och det som nuläget saknar helt.

| | |
|---|---|
| **Aktör** | Verkstadschef (Rikard) |
| **Intressenter** | Teknikern, som behöver sitt uppdrag; analytikern, som vill se att en person är utpekad |
| **Mål** | Peka ut **vem** som ska göra jobbet och **när** |
| **Trigger** | Ett kvitterat råd ska planeras in |
| **Förvillkor** | Rådet har status `Mottaget` och tillhör chefens återförsäljare. Verkstaden har minst en aktiv tekniker. |
| **Eftervillkor** | Rådet har status `Inbokat`, ett besöksdatum **och** en tilldelad tekniker. Rådet syns under teknikerns *Mina uppdrag*. Tilldelningen syns för analytikern och i händelseloggen. |
| **Realiserar** | US-06, US-13, US-15 |

### Huvudflöde

1. Chefen väljer **Boka in och fördela** på ett `Mottaget` råd.
2. Systemet visar besöksdatum och en lista över **den egna verkstadens aktiva
   tekniker**.
3. Chefen väljer datum.
4. Chefen väljer tekniker.
5. Chefen sparar.
6. Systemet kontrollerar att **både** datum och tekniker är satta, sätter
   status `Inbokat`, skriver händelsen `Tilldelad: <tekniker>` och begär en
   notis till teknikern.
7. Rådet syns under teknikerns *Mina uppdrag* och är inte längre märkt
   *"Ingen tekniker"* i inkorgen.

### Alternativa flöden

| # | Situation | Flöde |
|---|---|---|
| A1 | Teknikern blir sjuk eller byter schema | Chefen öppnar rådet och väljer en annan tekniker. Systemet skriver en `Tilldelning ändrad`-händelse med både gammal och ny tekniker. Rådet stannar i `Inbokat`. |
| A2 | Besöket måste flyttas | Chefen ändrar datum. Statusen är oförändrad, det nya datumet loggas. Om datumet ligger efter förfallodatum varnar systemet, men blockerar inte. |
| A3 | Rådet visar sig behöva en annan verkstad efter kvittens | Chefen återsänder rådet enligt **UC-5**. En tilldelning som redan finns tas bort och loggas. |

### Felflöden

| # | Fel | Systemets svar |
|---|---|---|
| F1 | Datum valt, men ingen tekniker | **Sparningen avbryts**: *"Ett inbokat råd måste ha en tilldelad tekniker."* Statusen är kvar på `Mottaget`. Det här är en domänregel, inte en formulärkontroll – API:t avvisar den likadant. |
| F2 | Tekniker valt, men inget datum | Sparningen avbryts på samma sätt: *"Ange datum för besöket."* |
| F3 | Vald tekniker tillhör en annan verkstad | `403 Forbidden`. Teknikern går inte ens att välja i listan, och API-anropet avvisas om ID:t skickas direkt (se [MB-3](04-user-stories.md#missbruksberättelser)). |
| F4 | Vald tekniker är avregistrerad eller inaktiv | *"Teknikern är inte aktiv."* Ingen tilldelning. |
| F5 | Rådet är inte `Mottaget` | *"Kvittera rådet innan du bokar in det."* Statusmaskinen tillåter inget hopp från `Nytt` till `Inbokat`. |

---

## UC-4 · Registrera utfall efter utfört arbete

Det här är svaret på *"Hittade de något?"*, och det enda sättet ett råd kan
nå status `Åtgärdat`.

| | |
|---|---|
| **Aktör** | Tekniker (Tina) |
| **Intressenter** | Analytikern, som mäter träffsäkerhet; produktutveckling, som vill veta var fel uppstår på riktigt |
| **Mål** | Registrera vad som faktiskt hittades och vad som gjordes |
| **Trigger** | Teknikern är klar vid motorn |
| **Förvillkor** | Teknikern är inloggad med rollen `Tekniker` och är **den tilldelade teknikern** på rådet. Rådet har status `Inbokat`. |
| **Eftervillkor** | Ett `Utfall` finns kopplat 1:1 till rådet, med alla tre obligatoriska uppgifter ifyllda. Rådet har status `Åtgärdat`. Analytikerns vy flyttar rådet från *Väntar på svar* till *Besvarade*. |
| **Realiserar** | US-08, US-10 |

### Huvudflöde

1. Teknikern öppnar **Mina uppdrag** i mobilen och väljer rådet.
2. Teknikern läser beskrivningen av vad datan visar och rådtypen. Ingen
   mätserie visas (svar 8).
3. Teknikern väljer **Registrera utfall**.
4. Teknikern väljer **utfall**: `Fel bekräftat` / `Inget fel hittat` /
   `Kunde inte utföra` (obligatoriskt).
5. Teknikern skriver **vad som gjordes** (obligatoriskt).
6. Teknikern anger **hur lång tid det tog** (obligatoriskt).
7. Teknikern sparar.
8. Systemet skapar utfallet, sätter rådets status `Åtgärdat`, skriver
   händelsen med vem som registrerade och när, och gör utfallet synligt för
   analytikern.

Alla tre uppgifterna är kundens, ur svar 6. **Artikelnummer efterfrågas inte** –
*"behövs inte i första versionen"*.

### Alternativa flöden

| # | Situation | Flöde |
|---|---|---|
| A1 | Felet fanns inte | **`Inget fel hittat`** i steg 4, och vad som kontrollerades i steg 5. Rådet blir `Åtgärdat` – ett negativt utfall är ett lika användbart svar, och det är det som drar ner träffsäkerheten i UC-6. |
| A2 | Arbetet gick inte att utföra alls – motorn var otillgänglig, fartyget till sjöss, kunden avbokade | **`Kunde inte utföra`** i steg 4, med orsaken i steg 5. Rådet blir `Åtgärdat`, men raden räknas **varken** i täljaren eller nämnaren i träffsäkerheten – den innehåller ingen bedömning av signalen (AK-11.3). Det här värdet är kundens, och det var det som saknades i vår modell. |
| A3 | Arbetet kräver delar som måste beställas | Teknikern sparar inte utfallet än. Rådet ligger kvar som `Inbokat` och är synligt som öppet hos både tekniker och verkstadschef. Besöksdatum flyttas enligt UC-3 A2. |
| A4 | En annan tekniker utförde jobbet | Chefen ändrar tilldelningen enligt UC-3 A1 innan utfallet registreras. Utfallet registreras alltid av den som faktiskt gjorde jobbet. |

### Felflöden

| # | Fel | Systemets svar |
|---|---|---|
| F1 | Teknikern försöker spara utan att välja utfall | Sparningen avbryts: *"Välj utfall."* Domänregeln ligger i `Outcome`, inte i formuläret. |
| F2 | Utfall valt, men *vad som gjordes* eller *hur lång tid* saknas | Sparningen avbryts. Båda är obligatoriska enligt svar 6, och inget halvt utfall sparas. |
| F3 | Någon försöker sätta `Åtgärdat` utan utfall | API:t avvisar statusövergången. `Åtgärdat` kan bara nås genom att ett komplett utfall registreras (se [MB-4](04-user-stories.md#missbruksberättelser)). |
| F4 | Teknikern är inte den tilldelade | `403 Forbidden` på `POST /outcome`, och nekandet loggas. Rådet syns inte under *Mina uppdrag* – arbetslistan innehåller bara egna tilldelade uppdrag. Att **läsa** rådet går däremot, så länge det är ett öppet råd på den egna verkstaden ([radfiltret i 06](06-teknisk-plan.md#radfilter--vilka-rader-varje-roll-ser)): en tekniker ska kunna se vad som väntar på verkstaden, men bara den tilldelade rapporterar utfallet. |
| F5 | Utfall finns redan | *"Utfallet är redan registrerat."* Utfallet är 1:1 mot rådet. En rättelse läggs till som ett nytt händelseloggsinlägg, den ursprungliga posten skrivs inte över. |
| F6 | Mobilen tappar täckning vid sparningen | Inmatningen behålls i formuläret och teknikern kan försöka igen. Antingen är hela utfallet sparat eller inget. |

---


## UC-5 · Återsänd ett felroutat råd till analytikern

Kundens ord, svar 2: *"Hamnar ett råd fel skickar chefen tillbaka det till
analytikern med en kommentar."*

| | |
|---|---|
| **Aktör** | Verkstadschef (Rikard) |
| **Intressenter** | Analytikern, som är den enda som kan avgöra vart rådet ska i stället; slutkunden, vars motor annars står still medan rådet ligger på fel ställe |
| **Mål** | Få rådet tillbaka till avsändaren med information om varför, utan att tappa historiken |
| **Trigger** | Rådet gäller en motor verkstaden inte arbetar med |
| **Förvillkor** | Chefen är inloggad som `Verkstadschef` på rådets återförsäljare. Rådet har status `Nytt`, `Mottaget` eller `Inbokat`. |
| **Eftervillkor** | Rådet har status `Återsänt` med registrerad kommentar och ligger hos analytikern. Eventuell teknikertilldelning är borttagen och loggad. Rådet är **inte** stängt. |
| **Realiserar** | US-06, US-14, US-16 |

### Huvudflöde

1. Chefen öppnar rådet och väljer **Återsänd till analytikern**.
2. Systemet begär en **kommentar**.
3. Chefen skriver kommentaren, till exempel *"Den här motorn ligger under
   Dieselteknik Öst sedan ägarbytet i oktober"*.
4. Chefen bekräftar.
5. Systemet sätter status `Återsänt`, sparar kommentaren, tar bort en
   eventuell teknikertilldelning, skriver händelsen och notifierar
   analytikern.
6. Rådet försvinner ur verkstadens inkorg och dyker upp hos analytikern som
   **Återsänt – kräver åtgärd**.
7. Analytikern routar om rådet enligt **UC-1 A5**, och det går till den nya
   verkstaden som `Nytt` med hela sin historik.

### Alternativa flöden

| # | Situation | Flöde |
|---|---|---|
| A1 | Rådet var redan inbokat och fördelat | Tilldelningen tas bort, teknikern ser rådet försvinna från *Mina uppdrag*, och både borttagningen och returen loggas. |
| A2 | Analytikern håller inte med om returen | Analytikern kan routa om rådet till **samma** verkstad igen. Returkommentaren står kvar, så upprepade returer av samma råd syns i händelseloggen och i uppföljningen. Det är en diskussion mellan människor, inte något systemet avgör. |
| A3 | Rådet är felaktigt i sak, inte bara feladresserat | 🔶 **Känd lucka.** Statusmaskinen har i dag ingen väg att avsluta ett råd utan att en verkstad gjort något. Följdfråga 11 i [02](02-kundfragor.md#följdfrågor-som-svaren-gav-upphov-till). |

### Felflöden

| # | Fel | Systemets svar |
|---|---|---|
| F1 | Kommentaren är tom | Returen går inte igenom. Statusen är oförändrad. *"Skriv varför rådet kommer tillbaka, så att analytikern vet vart det ska i stället."* |
| F2 | Rådet är redan `Åtgärdat` | *"Ett åtgärdat råd kan inte återsändas."* Arbetet är redan utfört och utfallet registrerat. |
| F3 | Rådet är redan `Återsänt` | *"Rådet ligger redan hos analytikern."* Ingen andra retur, ingen dubbel händelse. |
| F4 | Teknikern försöker återsända sitt eget uppdrag | `403 Forbidden`. Att skicka tillbaka ett råd är chefens beslut, inte den enskilda teknikerns (se [MB-5](04-user-stories.md#missbruksberättelser)). |
| F5 | Chefen försöker återsända ett råd hos en annan verkstad | `403 Forbidden`, radfiltret träffar inte raden (MB-2). |

**Varför en retur och inte ett avslag.** Förra versionen av det här
dokumentet hade statusen `Avvisat`, som var terminal: rådet stängdes och
analytikern fick skapa ett nytt. Kunden beskriver i stället en retur. Den
skillnaden är större än den ser ut – ett återsänt råd behåller sitt ID, sin
mätserie och sin händelselogg, så det går att se att *samma* iakttagelse till
slut hamnade rätt. Med ett avslag hade analysen fått två orelaterade råd och
en förlorad koppling.

---

## UC-6 · Följ upp träffsäkerhet och svarstid

| | |
|---|---|
| **Aktör** | Analytiker (Sam) · Eftermarknadschef (Markus) |
| **Intressenter** | Återförsäljarnätverket, som inte ska få råd de inte kan lita på |
| **Mål** | Svara på *"Var rådet rätt?"* och se om nätverket svarar |
| **Trigger** | Löpande uppföljning, eller frågan om en signaltyp ska stängas av |
| **Förvillkor** | Användaren har rollen `Analytiker` eller `Regionkontor`. Det finns råd med registrerade utfall. |
| **Eftervillkor** | Inget ändras i data – use caset är läsande. Beslut om en signaltyp tas utanför systemet. |
| **Realiserar** | US-10, US-11, US-12 |

### Huvudflöde

Kunden anger **två** mått i svar 10, och de visas i den ordningen.

1. Användaren öppnar **Träffsäkerhet**.
2. Systemet visar först **andelen råd som får ett utfall**, mot baslinjen
   ca 33 % och målet *"nästan alla"*.
3. Systemet beräknar **träffsäkerhet** som *`Fel bekräftat` / (`Fel bekräftat`
   + `Inget fel hittat`)*, grupperat **per rådtyp** – `Kontroll`, `Byte`,
   `Justering`.
4. Systemet visar antalet `Kunde inte utföra` som ett **eget tal vid sidan
   av**. Det räknas varken i täljaren eller nämnaren, eftersom raden inte
   innehåller någon bedömning av signalen.
5. Systemet markerar grupper med färre än 🔶 10 utfall som **statistiskt
   osäkra**.
6. Användaren byter gruppering till signaltyp eller motormodell, eller
   filtrerar på period och region.
7. Eftermarknadschefen öppnar **Uppföljning** och ser kundens två nyckeltal
   per återförsäljare, plus våra: öppna, försenade och median svarstid.
8. Användaren exporterar urvalet till CSV.

Steg 2 före steg 3 är avsiktligt. En träffsäkerhet räknad på en tredjedel av
råden mäter ingenting, och det är precis nuläget.

### Alternativa flöden

| # | Situation | Flöde |
|---|---|---|
| A1 | En signaltyp ligger under tröskeln | Analytikern tar beslutet utanför systemet. Systemet mäter, det stänger inte av signaler automatiskt. |
| A2 | Analytikern vill se de enskilda råden bakom en siffra | Borrar ner till rådlistan. Samma behörighetsregler gäller där – siffran är aggregerad, raderna är inte fritt synliga. |
| A3 | Eftermarknadschefen vill jämföra regioner | Byter nedbrytning från återförsäljare till region. |
| A4 | Andelen `Kunde inte utföra` är hög för en verkstad | Det är inte en analysfråga utan en verkstadsfråga, och den syns i uppföljningen i steg 7 i stället för i träffsäkerheten. |

### Felflöden

| # | Fel | Systemets svar |
|---|---|---|
| F1 | Inga utfall finns ännu | Vyn visar *"Inga registrerade utfall i perioden"* i stället för 0 %. En tom nämnare är inte noll träffsäkerhet. |
| F2 | En återförsäljare försöker öppna nätverksjämförelsen | `403 Forbidden`. En verkstad ser sina egna nyckeltal, inte andra verkstäders (se [MB-6](04-user-stories.md#missbruksberättelser)). |
| F3 | Urvalet är för stort för att exportera | Exporten begränsas och användaren ombeds snäva in perioden, i stället för att begäran får tajma ut. |

---

## UC-7 · Läs händelseloggen på ett serviceråd

| | |
|---|---|
| **Aktör** | Alla roller med åtkomst till rådet |
| **Mål** | Se vem som gjorde vad och när |
| **Förvillkor** | Användaren har åtkomst till just det rådet enligt behörighetsmatrisen i [06](06-teknisk-plan.md) |
| **Eftervillkor** | Inget ändras. Loggen är append-only. |
| **Realiserar** | US-14 |

### Huvudflöde

1. Användaren öppnar ett råd och fäller ut **Händelselogg**.
2. Systemet visar händelserna i tidsordning: publicerad, kvitterad, inbokad,
   tilldelad, utfall registrerat, återsänd, omroutad.
3. Varje rad visar händelsetyp, vem som utförde den och tidpunkt.

### Felflöden

| # | Fel | Systemets svar |
|---|---|---|
| F1 | Någon försöker redigera eller radera en händelse | Det finns ingen sådan funktion i gränssnittet, och API:t har ingen `PUT` eller `DELETE` på händelser. Rättelser läggs till som nya händelser. |
| F2 | Användaren saknar åtkomst till rådet | `403 Forbidden`, nekandet loggas. |

---

## Spårbarhet: use case → user story → vy

| UC | User stories | Vy i [05-design](05-design/) |
|---|---|---|
| UC-1 | US-01, US-02, US-03, US-04, **US-16** (A5) | Vy 2 – Nytt serviceråd · Vy 1 – Återsända råd |
| UC-2 | US-05, US-06, US-14 | Vy 3 – Verkstadens inkorg |
| UC-3 | US-06, US-13, US-15 | Vy 4 – Boka in och fördela |
| UC-4 | US-08, US-09, US-10 | Vy 5 – Mina uppdrag och utfall (mobil) |
| UC-5 | US-06, US-14, **US-16** | Vy 3 och Vy 4 |
| UC-6 | US-10, US-11, US-12 | Vy 6 – Träffsäkerhet · Vy 7 – Uppföljning |
| UC-7 | US-14 | Vy 1 – Mina serviceråd, utfällbar logg |
