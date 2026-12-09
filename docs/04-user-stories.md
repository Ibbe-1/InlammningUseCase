# 04 – User stories och acceptanskriterier

Arbetsnamn på lösningen: **Serviceråd** (eng. *Service Advisory*).

Acceptanskriterierna är skrivna som **Givet / När / Så** – ett testbart
scenario per kriterium, så att varje rad går att skriva som ett enhetstest
eller ett klick i prototypen. Varje kriterium har ett eget ID (`AK-xx.n`) så
att det kan refereras från kortet på boardet och från en commit.

> **Kundens svar är införda**, se
> [02](02-kundfragor.md#kundens-svar-och-vad-varje-svar-ändrade).
> Alla tio är besvarade. Så här slog de igenom här:
>
> | Svar | Följd här |
> |---|---|
> | **1** – kanalen är mejl och telefon, svar på ca **vart tredje råd** | Baslinjen att mäta mot. Rollen som fördelar heter **verkstadschef**, kundens ord |
> | **2** – varje motor hör till exakt en återförsäljare; felroutade råd **återsänds med kommentar** | `Ej tilldelat`-kön borta, statusen `Avvisat` ersatt av `Återsänt`, **US-16** tillagd |
> | **3** – ca **200 råd/månad**, prestanda är inte problemet | NFR-1 omskriven från en volym vi hittat på |
> | **4** – obligatoriska fält, inklusive **segment** och **rådtyp** | US-02 omskriven. `Rekommenderad åtgärd` är inte kundens krav |
> | **5** – prioritet `Låg` / `Medel` / `Hög`, **72 / 336 / 720 h**, förfallodatum följer av prioriteten | Skalan och tiderna är kundens. Vår överskrivning av förfallodatum **borttagen** |
> | **6** – utfall `Fel bekräftat` / `Inget fel hittat` / `Kunde inte utföra`, plus vad som gjordes och hur lång tid | US-08 omskriven. `Delvis` borta, artikelnummer **ute ur v1** |
> | **7** – egen inloggning, **ingen DMS-integration i v1** | NFR-5 bekräftad. Rollen `Tekniker` finns i vårt system |
> | **8** – verkstaden ser motoruppgifter och beskrivningen, **inte rådatan** | **US-03 ute ur MVP** – en mätserie är rådata |
> | **9** – slutkunden loggar **inte** in i v1 | Ingen sjätte roll |
> | **10** – **två** nyckeltal: andel råd med utfall, och träffsäkerhet per typ av råd | US-11 och US-12 omskrivna |

---

## Personas

De fyra personas – Sam, Rikard, Tina och Markus – står i
[01](01-foretaget.md#personas) tillsammans med intressenterna. Rollerna de
motsvarar i systemet står i [06](06-teknisk-plan.md#roller).

## Epics

| ID | Epic | Löser | Ur kundens mejl |
|---|---|---|---|
| E1 | Skapa och publicera serviceråd | P1 | *"Vi vill ha ett ställe"* |
| E2 | Routing till rätt återförsäljare, och retur av felroutade råd | P2 | *"skickas till rätt återförsäljare"* · svar 2 |
| E3 | Inkorg, kvittens och fördelning till tekniker | P3, P4 | *"fördelas till en tekniker"* · *"Gjorde de det?"* |
| E4 | Registrera utfall | P5 | *"Hittade de något?"* · svar 6 |
| E5 | Återkoppling till analysen | P6 | *"Var rådet rätt?"* · svar 10 |
| E6 | Överblick och uppföljning | P7 | Delvis kundens: de **två** nyckeltalen i svar 10. Resten 🔶 vår utökning |
| E7 | Behörighet, säkerhet och spårbarhet | – | Förutsättning, inte tillval |

---

## User stories

Prioritet enligt MoSCoW. **M** = Must (MVP), **S** = Should, **C** = Could.
Use case-referensen pekar på flödet i [03](03-use-cases.md).

### E1 – Skapa och publicera serviceråd

#### US-01 (M) · UC-1

> Som **analytiker** vill jag skapa ett serviceråd kopplat till ett
> motorserienummer, så att rådet hör ihop med en specifik motor och inte en
> lös beskrivning.

| ID | Acceptanskriterium |
|---|---|
| **AK-01.1** | **Givet** att jag skapar ett nytt serviceråd<br>**När** jag anger ett serienummer som finns bland de registrerade motorerna<br>**Så** visas **motortyp**, **segment** (`Marint` / `Industri`), **drifttimmar**, slutkund och **ansvarig återförsäljare** automatiskt i formuläret |
| **AK-01.2** | **Givet** att jag skapar ett nytt serviceråd<br>**När** jag anger ett serienummer som inte finns<br>**Så** visas *"Serienumret finns inte bland registrerade motorer"* vid fältet och rådet sparas inte |
| **AK-01.3** | **Givet** att serienummerfältet är tomt<br>**När** jag försöker publicera rådet<br>**Så** avbryts publiceringen och serienummerfältet markeras som obligatoriskt |
| **AK-01.4** | **Givet** en registrerad motor<br>**När** jag slår upp den<br>**Så** har den **exakt en** ansvarig återförsäljare – fallet "ingen ansvarig verkstad" finns inte, eftersom `Engine.DealerId` är obligatorisk (svar 2) |
| **AK-01.5** | **Givet** att de automatiskt hämtade fälten visas<br>**När** jag försöker ändra motortyp, segment eller drifttimmar<br>**Så** går det inte – fälten är läsbara, inte redigerbara |

#### US-02 (M) · UC-1

> Som **analytiker** vill jag ange rådtyp, prioritet, förfallodatum och en
> beskrivning av vad datan visar, så att verkstaden kan agera utan att ringa
> tillbaka.

Fältlistan är kundens, ur svar 4. `Rekommenderad åtgärd` står **inte** i den
och är därför valfri – se
[06](06-teknisk-plan.md#obligatoriska-fält-enligt-kunden).

| ID | Acceptanskriterium |
|---|---|
| **AK-02.1** | **Givet** att jag fyller i ett serviceråd<br>**När** jag öppnar prioritetsfältet<br>**Så** kan jag välja mellan exakt `Låg`, `Medel` och `Hög` |
| **AK-02.2** | **Givet** att jag fyller i ett serviceråd<br>**När** jag öppnar rådtypsfältet<br>**Så** kan jag välja mellan exakt `Kontroll`, `Byte` och `Justering`, och fältet är obligatoriskt |
| **AK-02.3** | **Givet** att jag har valt en prioritet<br>**När** prioriteten sätts<br>**Så** beräknas förfallodatum som `Hög` = **72 h**, `Medel` = **336 h** (14 dygn), `Låg` = **720 h** (max 30 dygn) från publiceringen |
| **AK-02.4** | **Givet** att ett förfallodatum visas<br>**När** jag försöker ändra det<br>**Så** går det inte – datumet **följer av prioriteten** (svar 5) och är inte ett inmatningsfält. Vill jag ha en annan tidsgräns byter jag prioritet |
| **AK-02.5** | **Givet** att fältet *beskrivning av vad datan visar* innehåller färre än 20 tecken<br>**När** jag försöker publicera<br>**Så** avbryts publiceringen med *"Beskriv vad datan visar, så att teknikern kan agera utan att ringa tillbaka"* och inmatningen bevaras |
| **AK-02.6** | **Givet** att rådtyp eller prioritet inte är valda<br>**När** jag försöker publicera<br>**Så** avbryts publiceringen och de fälten markeras som obligatoriska |
| **AK-02.7** | **Givet** att fältet *rekommenderad åtgärd* är tomt<br>**När** jag publicerar<br>**Så** går publiceringen igenom – fältet är vår utökning, inte ett av kundens obligatoriska fält |
| **AK-02.8** | **Givet** att rådet inte är färdigt<br>**När** jag väljer **Spara utkast**<br>**Så** får rådet status `Utkast`, syns inte i någon verkstads inkorg och utlöser ingen notis |

#### US-03 (~~S~~ → **utanför v1**) · UC-1

> ~~Som **analytiker** vill jag bifoga mätdata eller en graf som underlag, så
> att teknikern ser vad jag ser.~~

> ⛔ **Ute ur MVP efter kundens svar 8:** *"Återförsäljaren ser motorns
> uppgifter (punkt 4) och analytikerns beskrivning, **inte rådatan**."* En
> mätserie ur motordatan är rådata. Mätserien finns kvar som underlag **för
> analytikern**, som äger datan, men visas inte för verkstaden eller teknikern.

Det här var vår utökning och den som jag tyckte bäst om – argumentet var att
teknikern *ser vad analytikern ser*. Kunden drar gränsen någon annanstans.
Konsekvensen är att **`Observation` är det enda underlaget verkstaden får**,
vilket gör 20-teckenregeln i AK-02.5 till ett tyngre krav än förut, inte ett
lättare.

| ID | Acceptanskriterium |
|---|---|
| **AK-03.1** | **Givet** att jag som analytiker öppnar mitt eget råd<br>**När** vyn laddas<br>**Så** visas mätserien som ett diagram – jag äger datan |
| **AK-03.2** | **Givet** att en verkstadschef eller tekniker öppnar samma råd<br>**När** vyn laddas<br>**Så** visas **ingen mätserie** – bara motorns uppgifter och min beskrivning (svar 8) |

🔶 Följdfråga 15: räknas en enskild, kurerad mätserie som *rådata* eller som en
del av *analytikerns beskrivning*? Vi har tolkat strikt. Blir svaret det
motsatta kommer funktionen tillbaka, och den ligger isolerad på ett ställe just
därför.

### E2 – Routing till rätt återförsäljare

#### US-04 (M) · UC-1

> Som **analytiker** vill jag att rådet automatiskt går till den återförsäljare
> som ansvarar för motorn, så att jag inte behöver leta upp rätt kontaktväg.

| ID | Acceptanskriterium |
|---|---|
| **AK-04.1** | **Givet** en registrerad motor<br>**När** jag publicerar ett råd på den<br>**Så** routas rådet till motorns enda ansvariga återförsäljare och syns i deras inkorg inom samma begäran |
| **AK-04.2** | **Givet** att routingen är deterministisk – varje motor hör till exakt en återförsäljare<br>**När** ett råd publiceras<br>**Så** finns ingen kö för oadresserade råd, eftersom fallet inte kan uppstå (svar 2) |
| **AK-04.3** | **Givet** att jag vill skicka rådet till en annan verkstad än motorns<br>**När** jag åsidosätter mottagaren<br>**Så** krävs en orsak, och både den föreslagna och den valda mottagaren skrivs till händelseloggen |
| **AK-04.4** | **Givet** att ett råd ändå hamnat hos fel verkstad<br>**När** chefen återsänder det<br>**Så** går det tillbaka till analytikern, inte till en central kö – se US-16 |

#### US-16 (M) · UC-1 A5, UC-5

> Som **analytiker** vill jag kunna routa om ett råd som kommit tillbaka från
> en verkstad, så att samma iakttagelse hamnar hos rätt verkstad utan att jag
> behöver skapa ett nytt råd och tappa historiken.

> Tillagd efter kundens svar 2: *"Hamnar ett råd fel skickar chefen tillbaka
> det till analytikern med en kommentar."* Returen fanns inte i vår modell –
> vi hade en terminal status `Avvisat` i stället.

| ID | Acceptanskriterium |
|---|---|
| **AK-16.1** | **Givet** att ett råd har status `Återsänt`<br>**När** jag öppnar *Mina serviceråd*<br>**Så** ligger det under **Återsänt – kräver åtgärd** med chefens kommentar synlig |
| **AK-16.2** | **Givet** ett återsänt råd<br>**När** jag väljer **Routa om** och anger en annan återförsäljare<br>**Så** får rådet status `Nytt` hos den nya verkstaden och syns i deras inkorg |
| **AK-16.3** | **Givet** att ett råd routas om<br>**När** omroutningen sparas<br>**Så** behåller rådet sitt `AdvisoryId`, sin mätserie och hela sin händelselogg – det är samma råd, inte ett nytt |
| **AK-16.4** | **Givet** att ett råd routas om<br>**När** händelseloggen läses<br>**Så** står både den tidigare mottagaren, returkommentaren och den nya mottagaren där |
| **AK-16.5** | **Givet** att jag är inloggad som verkstadschef<br>**När** jag försöker routa om ett återsänt råd<br>**Så** nekas det – omroutning är analytikerns eller regionkontorets beslut |
| **AK-16.6** | **Givet** ett råd som returnerats flera gånger<br>**När** det visas i uppföljningen<br>**Så** syns antalet returer, så att en motor med fel verkstadskoppling går att hitta och rätta i grunddata |

### E3 – Inkorg, kvittens och fördelning

#### US-05 (M) · UC-2

> Som **verkstadschef** vill jag se alla öppna serviceråd för mina motorer
> i en inkorg sorterad på prioritet och förfallodatum, så att jag ser vad som
> brinner.

| ID | Acceptanskriterium |
|---|---|
| **AK-05.1** | **Givet** att jag är inloggad som verkstadschef hos återförsäljare A<br>**När** jag öppnar inkorgen<br>**Så** visas bara råd för motorer som A ansvarar för |
| **AK-05.2** | **Givet** att inkorgen innehåller råd med olika prioritet och förfallodatum<br>**När** vyn laddas utan att jag ändrat sorteringen<br>**Så** visas `Hög` först, därefter närmast förfallodatum |
| **AK-05.3** | **Givet** att ett råds förfallodatum har passerat och inget utfall är registrerat<br>**När** rådet visas i inkorgen<br>**Så** märks det som **försenat** och räknas i räknaren för försenade råd |
| **AK-05.4** | **Givet** att ett råd är kvitterat men saknar tilldelad tekniker<br>**När** det visas i inkorgen<br>**Så** märks det **"Ingen tekniker"** |
| **AK-05.5** | **Givet** att jag filtrerar på status, prioritet eller kund<br>**När** filtret tillämpas<br>**Så** visas bara matchande råd, och filtret syns i vyn |

**Försenat betyder att förfallodatumet har passerat utan att ett utfall är
registrerat.** Det är definitionen på ett ställe, och den gäller i inkorgens
räknare (AK-05.3), i eskaleringen (AK-07.3), i uppföljningen (AK-12.1) och i
koden (`Advisory.IsOverdue`). En kvittens eller en inbokning gör alltså inte
ett råd icke-försenat – bara ett registrerat utfall gör det, vilket är hela
poängen med Sams fråga *"Hittade de något?"*.

**Förfallodatum** är kundens term ur svar 4 och 5 och ersätter vårt tidigare
*svarsdeadline*. Ordet *svarstid* används bara om nyckeltalet *median svarstid*
i US-12 – tiden från publicerat råd till kvittens – och är något annat.

#### US-06 (M) · UC-2, UC-5

> Som **verkstadschef** vill jag kvittera att jag tagit emot ett råd – eller
> återsända det med en kommentar om det hamnat hos oss av misstag – så att
> Volvo Penta vet att det är omhändertaget eller vart det ska i stället.

| ID | Acceptanskriterium |
|---|---|
| **AK-06.1** | **Givet** att ett råd har status `Nytt`<br>**När** jag väljer **Kvittera mottaget**<br>**Så** får rådet status `Mottaget` och analytikern ser kvittensen på sitt råd |
| **AK-06.2** | **Givet** att ett råd har status `Nytt`<br>**När** någon försöker sätta status `Inbokat` direkt<br>**Så** nekas övergången – statusflödet är `Utkast → Nytt → Mottaget → Inbokat → Åtgärdat`, med `Återsänt` som sidoutgång |
| **AK-06.3** | **Givet** att jag återsänder ett råd till analytikern<br>**När** kommentarsfältet är tomt<br>**Så** avbryts returen och statusen är oförändrad |
| **AK-06.4** | **Givet** att jag återsänder ett råd med en angiven kommentar<br>**När** jag bekräftar<br>**Så** får rådet status `Återsänt`, kommentaren sparas, rådet försvinner ur min inkorg och dyker upp hos analytikern |
| **AK-06.5** | **Givet** att ett råd jag återsänder har en tilldelad tekniker<br>**När** returen sparas<br>**Så** tas tilldelningen bort, teknikern ser rådet försvinna från *Mina uppdrag*, och både borttagningen och returen loggas |
| **AK-06.6** | **Givet** att ett råd har status `Åtgärdat`<br>**När** jag försöker återsända det<br>**Så** nekas det – arbetet är utfört och utfallet registrerat |
| **AK-06.7** | **Givet** att jag gör en statusändring av något slag<br>**När** ändringen sparas<br>**Så** skrivs en händelse med händelsetyp, användare och tidpunkt |

#### US-15 (M) · UC-3

> Som **verkstadschef** vill jag fördela rådet till en namngiven tekniker
> när jag bokar in besöket, så att det är bestämt vem som ska göra jobbet och
> inte bara vilken verkstad.

> Tillagd efter kundens mejl: *"där de fördelas till en tekniker"*. ID:t ligger
> sist eftersom kravet kom efter att backloggen skrivits – se
> [AI-loggen](ai-logg.md).

| ID | Acceptanskriterium |
|---|---|
| **AK-15.1** | **Givet** att ett råd är `Mottaget` och jag har valt ett besöksdatum men ingen tekniker<br>**När** jag sparar<br>**Så** nekas övergången till `Inbokat` med *"Ett inbokat råd måste ha en tilldelad tekniker"*, och statusen är kvar på `Mottaget` |
| **AK-15.2** | **Givet** att jag har valt en tekniker men inget datum<br>**När** jag sparar<br>**Så** nekas övergången till `Inbokat` med *"Ange datum för besöket"* |
| **AK-15.3** | **Givet** att jag har valt både datum och en aktiv tekniker på min egen verkstad<br>**När** jag sparar<br>**Så** får rådet status `Inbokat` och händelsen `Tilldelad: <tekniker>` skrivs |
| **AK-15.4** | **Givet** att jag öppnar teknikerlistan<br>**När** listan visas<br>**Så** innehåller den bara **aktiva tekniker hos min egen återförsäljare** |
| **AK-15.5** | **Givet** att ett råd är tilldelat tekniker Tina<br>**När** Tina öppnar *Mina uppdrag*<br>**Så** finns rådet där, och det finns inte i någon annan teknikers vy |
| **AK-15.6** | **Givet** att ett råd är tilldelat Tina<br>**När** jag byter tilldelningen till en annan tekniker<br>**Så** skrivs en händelse med både den gamla och den nya teknikern, och rådet stannar i `Inbokat` |
| **AK-15.7** | **Givet** att ett råd är tilldelat en tekniker<br>**När** analytikern öppnar rådet<br>**Så** visas teknikerns namn på rådet |

#### US-07 (S) · UC-1, UC-3

> Som **verkstadschef** vill jag få notis vid nytt råd med hög prioritet,
> så att det inte ligger oläst.

| ID | Acceptanskriterium |
|---|---|
| **AK-07.1** | **Givet** att ett råd med prioritet `Hög` publiceras till min verkstad<br>**När** publiceringen går igenom<br>**Så** skickas en e-postnotis till verkstadens kontaktadress |
| **AK-07.2** | **Givet** att ett råd är `Nytt` och halva tiden till förfallodatumet har gått<br>**När** påminnelsejobbet körs<br>**Så** skickas en påminnelse till verkstaden |
| **AK-07.3** | **Givet** att ett råds förfallodatum har passerats utan kvittens<br>**När** eskaleringsjobbet körs<br>**Så** eskaleras rådet till regionkontoret och eskaleringen loggas |
| **AK-07.4** | **Givet** att notistjänsten är nere<br>**När** ett råd publiceras<br>**Så** publiceras rådet ändå, och den misslyckade notisen loggas och försöks igen |

### E4 – Registrera utfall

#### US-08 (M) · UC-4

> Som **tekniker** vill jag registrera vad jag hittade och vad jag gjorde, så
> att det går att se om rådet var rätt.

| ID | Acceptanskriterium |
|---|---|
Utfallets fält är kundens, ur svar 6: *"Utfall (Fel bekräftat, Inget fel
hittat, Kunde inte utföra), vad som gjordes och hur lång tid det tog.
Artikelnummer behövs inte i första versionen."*

| ID | Acceptanskriterium |
|---|---|
| **AK-08.1** | **Givet** att jag registrerar ett utfall<br>**När** jag öppnar utfallsfältet<br>**Så** kan jag välja mellan exakt `Fel bekräftat`, `Inget fel hittat` och `Kunde inte utföra` |
| **AK-08.2** | **Givet** att jag försöker spara utan att välja utfall<br>**När** jag sparar<br>**Så** avbryts sparningen med *"Välj utfall"* |
| **AK-08.3** | **Givet** att ett råd är `Inbokat` och saknar utfall<br>**När** någon försöker sätta status `Åtgärdat`<br>**Så** nekas övergången – `Åtgärdat` kan bara nås genom att ett utfall registreras |
| **AK-08.4** | **Givet** att utfall är valt men **vad som gjordes** eller **hur lång tid det tog** är tomt<br>**När** jag sparar<br>**Så** avbryts sparningen – båda fälten är obligatoriska enligt svar 6 |
| **AK-08.5** | **Givet** att alla tre fälten är ifyllda<br>**När** jag sparar<br>**Så** skapas utfallet och rådet får status `Åtgärdat` |
| **AK-08.6** | **Givet** att jag letar efter ett fält för utbytta artikelnummer<br>**När** formuläret visas<br>**Så** finns inget – *"behövs inte i första versionen"* (svar 6) |
| **AK-08.7** | **Givet** att ett utfall redan är registrerat på rådet<br>**När** jag försöker registrera ett till<br>**Så** nekas det med *"Utfallet är redan registrerat"* – utfallet är 1:1 mot rådet |
| **AK-08.8** | **Givet** att ett utfall sparas<br>**När** händelseloggen visas<br>**Så** står utfallet, vem som registrerade det och när |

**Vad som ändrades, och varför det är bättre.** Vi hade `Ja` / `Nej` /
`Delvis`. Kundens tre värden skiljer på tre *olika* saker: felet fanns, felet
fanns inte, och teknikern kom inte åt att titta. Vårt `Delvis` blandade ihop en
gradering av diagnosen med ett svar på om arbetet gick att utföra alls. Det
tredje värdet är dessutom det som gör det möjligt att **avsluta** ett råd som
inte går att genomföra – något vi saknade helt (följdfråga 11).

**Och vi hade fel om vad som är obligatoriskt.** Vi gjorde ett fält tvingande
och tre valfria, med argumentet att fler tvång ger färre rapporter. Kunden
kräver **tre** uppgifter. Eftersom svar 7 samtidigt tog bort DMS-integrationen
som riskhantering är det nu desto viktigare att de tre fälten går snabbt att
fylla i – se vy 5 i [05-design](05-design/).

#### US-09 (C) · UC-4

> Som **tekniker** vill jag kunna bifoga foto från verkstaden, så att slitage
> och skada dokumenteras.

| ID | Acceptanskriterium |
|---|---|
| **AK-09.1** | **Givet** att jag registrerar ett utfall<br>**När** jag bifogar minst ett foto<br>**Så** sparas fotot med utfallet och visas på rådet |
| **AK-09.2** | **Givet** att jag står vid motorn med min mobil<br>**När** jag öppnar utfallsformuläret<br>**Så** kan jag ta ett foto direkt med kameran utan att lämna formuläret |
| **AK-09.3** | **Givet** att fotot är för stort eller har en filtyp som inte stöds<br>**När** jag sparar<br>**Så** sparas utfallet ändå och bara bilagan avvisas, med eget meddelande |

### E5 – Återkoppling till analysen

#### US-10 (M) · UC-4, UC-6

> Som **analytiker** vill jag se utfallet på mina egna råd, så att jag vet om
> signalen stämde.

| ID | Acceptanskriterium |
|---|---|
| **AK-10.1** | **Givet** att ett utfall har registrerats på mitt råd<br>**När** jag öppnar rådet<br>**Så** visas utfallet, vad som gjordes, hur lång tid det tog, vem som registrerade och när |
| **AK-10.2** | **Givet** att jag öppnar *Mina serviceråd*<br>**När** vyn laddas<br>**Så** är råden grupperade i *Väntar på svar* och *Besvarade* |
| **AK-10.3** | **Givet** att ett råd får ett registrerat utfall<br>**När** jag laddar *Mina serviceråd* igen<br>**Så** har rådet flyttat från *Väntar på svar* till *Besvarade* |

#### US-11 (**M**) · UC-6

> Som **analytiker** vill jag se **andelen råd som får ett utfall** och
> **träffsäkerheten per typ av råd**, så att jag kan se om nätverket svarar och
> om signalerna stämmer.

> Höjd från Should till **Must** efter svar 10. Det här är de **två** nyckeltal
> kunden själv anger som måttet på om lösningen var värd att bygga – då kan de
> inte ligga i sprint 4 som ett tillval.

| ID | Acceptanskriterium |
|---|---|
| **AK-11.1** | **Givet** att jag öppnar **Träffsäkerhet**<br>**När** vyn laddas<br>**Så** står **andel råd som får ett utfall** först, med nuläget mot baslinjen ca 33 % (svar 1 och 10) |
| **AK-11.2** | **Givet** att det finns registrerade utfall<br>**När** träffsäkerheten beräknas<br>**Så** är den *antal `Fel bekräftat` / (`Fel bekräftat` + `Inget fel hittat`)*, grupperad **per rådtyp** `Kontroll` / `Byte` / `Justering` |
| **AK-11.3** | **Givet** att ett utfall är `Kunde inte utföra`<br>**När** träffsäkerheten beräknas<br>**Så** räknas det **varken** i täljaren eller i nämnaren, utan redovisas som ett eget tal vid sidan av |
| **AK-11.4** | **Givet** att jag byter gruppering till signaltyp eller motormodell<br>**När** vyn uppdateras<br>**Så** räknas träffsäkerheten om med samma formel |
| **AK-11.5** | **Givet** att en grupp har färre än 🔶 10 registrerade utfall<br>**När** den visas<br>**Så** markeras den som statistiskt osäker |
| **AK-11.6** | **Givet** att inga utfall finns i den valda perioden<br>**När** vyn laddas<br>**Så** visas *"Inga registrerade utfall i perioden"* i stället för 0 % |

**Två saker vi hade fel om.** Måttet skulle grupperas *per typ av råd* –
kundens ord – och vi hade byggt per signaltyp och motormodell. Och vi hade
prioriterat hela storyn som Should, trots att det är kundens egen definition av
framgång.

🔶 Följdfråga 17: *"per typ av råd"* kan läsas som rådtyp eller signaltyp. Vi
har rådtyp som förvald gruppering, eftersom det är kundens term ur svar 4, och
behåller signaltyp som alternativ eftersom det är den gruppering som faktiskt
kan avgöra om en signal ska dras tillbaka. AK-11.4 täcker båda.

🔶 Följdfråga 16: att `Kunde inte utföra` hålls utanför nämnaren är **vårt**
beslut. Raden innehåller ingen bedömning av signalen, och att räkna den som ett
missat fel hade straffat analysen för något som hände i verkstaden.

### E6 – Överblick och uppföljning

#### US-12 (S) · UC-6

> Som **eftermarknadschef** vill jag se öppna råd, försenade råd och svarstid
> per återförsäljare, så att jag kan följa upp nätverket.

| ID | Acceptanskriterium |
|---|---|
| **AK-12.1** | **Givet** att jag öppnar **Uppföljning**<br>**När** vyn laddas<br>**Så** står kundens två nyckeltal först – **andel råd med utfall** och **träffsäkerhet** – och därefter våra: öppna råd, försenade råd, median svarstid |
| **AK-12.2** | **Givet** att jag byter nedbrytning mellan region och återförsäljare<br>**När** vyn uppdateras<br>**Så** räknas nyckeltalen om för den nivån |
| **AK-12.3** | **Givet** att jag har ett urval i vyn<br>**När** jag väljer **Exportera**<br>**Så** laddas samma urval ner som CSV |
| **AK-12.4** | **Givet** att jag är inloggad som verkstadschef<br>**När** jag försöker öppna nedbrytningen per verkstad<br>**Så** nekas det – jag ser bara min egen verkstads nyckeltal (svar 8: *"varje återförsäljare ser bara sina egna motorer och råd"*) |

Kunden anger **två** nyckeltal i svar 10. Resten av den här vyn – öppna,
försenade, svarstid, nedbrytning per verkstad – är **vår utökning**, och det är
därför storyn ligger kvar på Should medan US-11 höjdes till Must.

### E7 – Behörighet, säkerhet och spårbarhet

#### US-13 (M) · alla use cases

> Som **systemägare** vill jag att varje användare bara ser data de har rätt
> till, så att kunduppgifter inte läcker mellan återförsäljare.

Fullständig matris i [06](06-teknisk-plan.md).

| ID | Acceptanskriterium |
|---|---|
| **AK-13.1** | **Givet** rollerna `Analytiker`, `Verkstadschef`, `Tekniker`, `Regionkontor` och `Admin`<br>**När** en användare loggar in<br>**Så** styrs vyer och API-åtkomst av rollen enligt behörighetsmatrisen |
| **AK-13.2** | **Givet** att jag är inloggad hos återförsäljare A<br>**När** jag anropar `GET /api/advisories/{id}` med ett ID som tillhör återförsäljare B<br>**Så** svarar API:t `403 Forbidden` och lämnar inte ut någon data (verifieras med integrationstest) |
| **AK-13.3** | **Givet** att jag är inloggad som tekniker på verkstad A<br>**När** jag begär ett **öppet** råd på verkstad A som inte är tilldelat mig<br>**Så** får jag läsa det – gränsen går per återförsäljare (svar 8), och teknikern ska kunna se vad som väntar på den egna verkstaden |
| **AK-13.4** | **Givet** att en begäran nekas på grund av behörighet<br>**När** svaret skickas<br>**Så** loggas nekandet med användare, resurs och tidpunkt |
| **AK-13.5** | **Givet** att behörighetskontrollen finns i gränssnittet<br>**När** samma anrop görs direkt mot API:t utan gränssnittet<br>**Så** nekas det likadant – kontrollen ligger i applikationslagret, inte i vyn |
| **AK-13.6** | **Givet** att jag är inloggad som tekniker på verkstad A<br>**När** jag begär ett `Åtgärdat` råd som en kollega utförde, eller ett råd på verkstad B<br>**Så** svarar API:t `403 Forbidden` – radfiltret täcker egna tilldelade råd plus den egna verkstadens **öppna** råd, inget annat |
| **AK-13.7** | **Givet** att jag är inloggad som tekniker<br>**När** jag försöker registrera ett utfall på ett råd som inte är tilldelat mig<br>**Så** svarar API:t `403 Forbidden` – att läsa den egna verkstadens öppna råd är inte samma sak som att få rapportera på dem (MB-5) |

#### US-14 (M) · UC-7

> Som **systemägare** vill jag ha en oföränderlig händelselogg per serviceråd,
> så att det går att visa vem som gjorde vad och när.

| ID | Acceptanskriterium |
|---|---|
| **AK-14.1** | **Givet** att en statusändring, tilldelning eller ett utfall sparas<br>**När** händelseloggen läses<br>**Så** finns en rad per händelse med typ, aktör och tidpunkt |
| **AK-14.2** | **Givet** att jag är inloggad med vilken roll som helst<br>**När** jag letar efter en funktion för att redigera eller radera en händelse<br>**Så** finns ingen – och API:t har ingen `PUT` eller `DELETE` på händelser |
| **AK-14.3** | **Givet** att en registrerad uppgift var fel<br>**När** den rättas<br>**Så** läggs rättelsen till som en ny händelse och den ursprungliga står kvar |

---

## Missbruksberättelser

En user story beskriver vad systemet **ska** göra. En missbruksberättelse
beskriver vad någon **kommer att försöka** göra, och vad systemet ska neka.
De är skrivna ur angriparens eller den genvägssökandes perspektiv, inte ur
en behörig användares.

De flesta handlar inte om en utomstående angripare utan om en **inloggad
användare med legitim åtkomst som sträcker sig för långt** – det är det
realistiska hotet i ett system som delas mellan en tillverkare och ett
nätverk av fristående återförsäljare. Varje berättelse har ett motsvarande
felflöde i [03](03-use-cases.md) och en rad i matrisen i
[06](06-teknisk-plan.md).

### MB-1 · Återförsäljare skapar egna serviceråd

> Som **inloggad användare hos en återförsäljare** vill jag kunna skapa ett
> serviceråd själv, så att jag kan få ett jobb att se ut som beställt av
> Volvo Penta och fakturera slutkunden för det.

**Ska nekas:** `POST /api/advisories` kräver rollen `Analytiker`. Ett anrop
från rollen `Verkstadschef` svarar `403 Forbidden`, inget råd skapas, och
nekandet loggas. Rollkontrollen ligger i applikationslagret – att knappen
*Nytt serviceråd* inte ritas ut i återförsäljarens meny är inte skyddet.

**Varför det spelar roll:** hela värdet i träffsäkerhetsmåttet bygger på att
avsändaren av ett råd är Volvo Pentas analys. Råd med annan upphovsman
förorenar statistiken som ska styra vilka signaler som behålls.

**Felflöde:** UC-1 F5 · **Krav:** AK-13.1, AK-13.5

### MB-2 · Återförsäljare läser en annan verkstads råd

> Som **verkstadschef hos återförsäljare A** vill jag öppna ett
> serviceråd som tillhör återförsäljare B genom att gissa eller räkna upp
> ID:n i URL:en, så att jag ser vilka motorer och slutkunder B arbetar med.

**Ska nekas:** varje läsning av ett råd kontrolleras mot `DealerId` på rådet,
inte bara mot rollen. `GET /api/advisories/{id}` för en annan verkstads råd
svarar `403 Forbidden` och lämnar inte ut någon del av innehållet – inte ens
motormodell eller kundnamn i ett felmeddelande. Nekandet loggas.
Listendpointen filtrerar på den inloggades `DealerId`, så ID:n går inte att
samla in via listan.

**Varför det spelar roll:** återförsäljarna i nätverket är fristående företag
och i vissa fall konkurrenter om samma slutkunder. Ett läckage här är både ett
dataskyddsproblem och ett affärsproblem för Volvo Penta som nätverksägare.

**Felflöde:** UC-2 F1 · **Krav:** AK-05.1, AK-13.2, AK-13.4

### MB-3 · Tilldelning över verkstadsgräns

> Som **verkstadschef** vill jag tilldela rådet till en tekniker hos en
> annan verkstad, så att jag slipper bemanna jobbet själv men ändå får det
> ur min inkorg.

**Ska nekas:** teknikerlistan innehåller bara aktiva tekniker med samma
`DealerId` som rådet. Skickas ett `technicianId` utanför den mängden direkt
till `POST /api/advisories/{id}/assign` svarar API:t `403 Forbidden` och ingen
tilldelning sker. Regeln ligger i domänen – `Technician` hör till en `Dealer`,
och en tilldelning över den gränsen är ett ogiltigt tillstånd, inte ett
valideringsfel i ett formulär.

**Varför det spelar roll:** en tilldelning som pekar på någon som inte kan nå
motorn ser i statistiken ut som att rådet är omhändertaget. Det är precis den
sorts tomma kvittens som Sams problem handlar om.

**Felflöde:** UC-3 F3, F4 · **Krav:** AK-15.3, AK-15.4, AK-13.6

### MB-4 · Städa inkorgen genom att stänga råd utan utfall

> Som **verkstadschef** med en inkorg full av försenade råd vill jag
> markera dem som `Åtgärdat` utan att registrera något utfall, så att min
> verkstads svarstid ser bra ut i uppföljningen.

**Ska nekas:** `Åtgärdat` är inte en status någon kan sätta. Den nås bara som
följd av att ett **komplett `Utfall`** registreras – utfallsvärde, vad som
gjordes och hur lång tid det tog (AK-08.4). Utfallsvärdet kan vara **vilket som
helst av kundens tre**: `Fel bekräftat`, `Inget fel hittat` eller `Kunde inte
utföra`. Det är alltså inte ett bekräftat fel som krävs, utan ett *registrerat
svar* – ett `Inget fel hittat` stänger rådet precis lika giltigt och drar ner
träffsäkerheten, som det ska. Det finns ingen
endpoint som sätter status direkt, och statusmaskinen avvisar övergången
`Inbokat → Åtgärdat` utan kopplat utfall. Vill verkstaden få rådet ur sin
inkorg utan att utföra det är den tillåtna vägen `Återsänt` **med kommentar** –
och den vägen lägger rådet synligt hos analytikern i stället för att stänga
det.

**Varför det spelar roll:** det här är den enda genvägen som skulle göra hela
lösningen värdelös och samtidigt få nyckeltalen att se bättre ut. Ett system
som mäter svarstid skapar incitamentet. Därför är tvånget en domänregel och
inte en påminnelse i gränssnittet.

**Kundens svar skärpte den här berättelsen.** Med en terminal status `Avvisat`
fanns två sätt att tömma inkorgen tyst: fejka ett utfall, eller avvisa. Nu
finns bara ett utfall och en retur, och **returen är inte tyst** – den landar
hos en namngiven analytiker som måste göra något med den. Upprepade returer
syns dessutom i uppföljningen (AK-16.6). Det gör genvägen dyrare än att göra
jobbet.

**Felflöde:** UC-4 F2 · **Krav:** AK-08.1, AK-08.3, AK-08.4, AK-06.3, AK-16.6

### MB-5 · Tekniker skickar tillbaka eller skriver om sitt obekväma uppdrag

> Som **tekniker** vill jag kunna skicka tillbaka ett uppdrag jag inte hinner,
> eller ändra utfallet jag redan registrerat, så att det inte syns att jag
> missade något.

**Ska nekas:** `POST /api/advisories/{id}/return` kräver rollen
`Verkstadschef` – att skicka tillbaka ett råd är chefens beslut. Teknikern kan
registrera ett utfall, en gång, på råd som är tilldelade **hen själv**. Ett
registrerat utfall går inte att skriva över: en rättelse blir en ny händelse i
den append-only-loggen, med både det ursprungliga och det rättade värdet
synligt.

**Varför det spelar roll:** spårbarheten är bara värd något om den inte kan
redigeras i efterhand av den som har mest att vinna på att den ser annorlunda
ut. Det gäller lika mycket teknikern som alla andra.

**Felflöde:** UC-5 F4 · UC-4 F3, F4 · UC-7 F1 · **Krav:** AK-08.5, AK-13.7, AK-14.2, AK-14.3

### MB-6 · Återförsäljare jämför sig med nätverket

> Som **återförsäljare** vill jag öppna uppföljningsvyn och exportera
> nyckeltal per verkstad, så att jag ser hur mina konkurrenter i nätverket
> presterar och hur många motorer de har.

**Ska nekas:** `GET /api/analytics/dealer-response` kräver rollen
`Regionkontor`. En återförsäljare får bara sin egen verkstads nyckeltal, och
CSV-exporten begränsas till samma urval som vyn – den är inte en genväg runt
behörigheten. Aggregerade tal som skulle kunna räknas tillbaka till en enskild
verkstad bryts inte ner längre än till region.

**Varför det spelar roll:** nyckeltal är kunddata i förtätad form. Att skydda
raderna men lämna aggregaten öppna är ett vanligt och tyst läckage.

**Felflöde:** UC-6 F2 · **Krav:** AK-12.4, AK-13.5

### MB-7 · Analytiker putsar sin egen träffsäkerhet

> Som **analytiker** vill jag kunna ändra eller radera ett utfall som säger
> att mitt råd var fel, eller ta bort det publicerade rådet, så att
> träffsäkerheten för min signaltyp ser bättre ut.

**Ska nekas:** analytikern har **läsrätt** på utfall, inte skrivrätt – utfallet
tillhör den tekniker som utförde arbetet. Det finns ingen endpoint som
raderar ett publicerat råd eller ett registrerat utfall; ett råd som inte
längre gäller återsänds eller åtgärdas och blir kvar. Ett utfall
med `Inget fel hittat` räknas i nämnaren och drar därmed ner träffsäkerheten,
som det ska.

**Varför det spelar roll:** måttet som ska göra analysen bättre måste vara
oåtkomligt för den som mäts av det. Annars är det ett mått på ingenting, och
hela E5 är bortkastad.

**Felflöde:** UC-4 F4 · UC-7 F1 · **Krav:** AK-11.2, AK-11.3, AK-14.2, AK-14.3

### Missbruksberättelser → tester

Varje missbruksberättelse ska ha ett test som visar att nekandet fungerar, och
inte bara att den tillåtna vägen fungerar. Teststrategin i
[06](06-teknisk-plan.md#teststrategi) listar dem som
integrationstester, eftersom de gäller API-ytan och inte bara domänen.

| MB | Test |
|---|---|
| MB-1 | `POST /api/advisories` som `Verkstadschef` → 403 |
| MB-2 | `GET /api/advisories/{annans-id}` som `Verkstadschef` → 403, tom svarskropp |
| MB-3 | `POST /assign` med tekniker från annan `DealerId` → 403, status oförändrad |
| MB-4 | Försök sätta `Åtgärdat` utan `Outcome` → domänundantag |
| MB-5 | `POST /return` som `Tekniker` → 403 · andra `POST /outcome` på samma råd → 409 |
| MB-6 | `GET /api/analytics/dealer-response` som `Verkstadschef` → 403 |
| MB-7 | Ingen `PUT`/`DELETE` finns på `/outcome` eller `/events` → 404/405 |

---

## Spårbarhet mot kundens ord

Varje rad i mejlet och i svaren ska ha ett kort. Inget kort ska sakna rad.

| Kundens ord | Källa | Stories |
|---|---|---|
| *"ett ställe"* | mejlet | US-01, US-02, US-05 |
| *"skickas till rätt återförsäljare"* | mejlet | US-04 |
| *"fördelas till en tekniker"* | mejlet | **US-15** |
| *"Gjorde de det?"* | mejlet | US-06, US-14 |
| *"Hittade de något?"* | mejlet | US-08, US-09 |
| *"Var rådet rätt?"* · *"bli bättre på att förutse fel"* | mejlet | US-10, US-11 |
| *"chefen tilldelar en tekniker"* | svar 1 | US-15, US-13 (rollen `Verkstadschef`) |
| *"Hamnar ett råd fel skickar chefen tillbaka det till analytikern med en kommentar"* | svar 2 | **US-16**, US-06 |
| *"Motorerna och kopplingen kan seedas"* | svar 2 | US-04 |
| *"segment (marint eller industri)"* · *"rådets typ (Kontroll, Byte, Justering)"* | svar 4 | US-01, US-02 |
| *"Låg, Medel och Hög. Hög = inom 3 dagar…"* · *"Förfallodatumet följer av prioriteten"* | svar 5 | US-02, US-05 |
| *"Utfall (Fel bekräftat, Inget fel hittat, Kunde inte utföra), vad som gjordes och hur lång tid det tog"* | svar 6 | **US-08** |
| *"Egen inloggning. Ingen integration med verkstadssystem"* | svar 7 | US-13, NFR-5 |
| *"analytikerns beskrivning, inte rådatan"* · *"ser bara sina egna motorer och råd"* | svar 8 | US-13, **US-03 struken** |
| *"Slutkunden loggar inte in i första versionen"* | svar 9 | ingen roll tillkommer – en avgränsning, inte en story |
| *"Andelen råd som får ett utfall … och träffsäkerheten per typ av råd"* | svar 10 | **US-11** (höjd till Must), US-12 |
| 🔶 ingen motsvarighet hos kunden | – | US-07, US-12 – våra utökningar, därför Should |
| 🔶 motsäger kundens svar | svar 8 | **US-03** – ute ur MVP, inte nedprioriterad |

Två rader är värda att läsa tillsammans: `US-15` kom ur mejlet och `US-16` ur
svar 2. Båda handlar om att ett råd ska nå en **namngiven mottagare** – den
ena framåt till en tekniker, den andra bakåt till en analytiker. Ingen av dem
fanns i vår första version, och båda kom ur kundens egna formuleringar.

---

## Icke-funktionella krav

| ID | Krav | Nivå |
|---|---|---|
| NFR-1 | Inkorgen laddar inom 2 s vid 500 öppna råd. Kunden anger ca 200 råd per månad och säger uttryckligen att prestanda inte är huvudproblemet (svar 3) | Must |
| NFR-2 | Tillgänglighet 99,5 % under kontorstid i berörda regioner | Should |
| NFR-3 | Gränssnittet fungerar på mobil – teknikern står vid motorn | Must |
| NFR-4 | Flerspråkigt (svenska, engelska först) | Should |
| NFR-5 | **Egen inloggning** med användarkonto och roller i applikationen, token-baserad (JWT) mot Web API:t. Ingen integration med verkstadssystem i v1 (svar 7). Inga lösenord i klartext, inga roller som bara gäller i gränssnittet | Must |
| NFR-6 | Personuppgifter och kunddata minimeras och gallras enligt gallringsregler. Gränsen är **per återförsäljare**, och den räcker – inga särskilda regler per land (svar 8) | Must |
| NFR-7 | All åtkomst över TLS, data krypterad i vila | Must |
| NFR-8 | Varje nekad begäran loggas – säkerhet utan spår går inte att granska | Must |

NFR-5 ändrad: tidigare stod det *"inloggning via Entra ID"*. Del B ska byggas
med inloggning och roller i applikationen enligt kursens vecka 4, se
[06](06-teknisk-plan.md#teknikval).

---

## Definition of Done

Ett kort är klart när:

- koden är granskad och mergad,
- **varje `AK-xx.n` på kortet är uppfyllt och verifierat**, inte bara
  acceptanskriteriet i stort,
- enhetstester finns för affärslogiken, och **integrationstest för varje
  missbruksberättelse kortet berör**,
- den nya funktionen syns i prototypen eller gränssnittet,
- kortet är kopplat till en commit.
