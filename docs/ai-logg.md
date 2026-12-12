# AI-logg

Logg över hur AI använts i arbetet med Inlämningsuppgift 1, Del A.
Kronologisk, nyast sist. Fyll på löpande under Del B.

**Verktyg:** Claude Code (modell Claude Opus 5), körd i terminalen mot det här
repot. Inga andra AI-verktyg har använts.

---

## 2026-12-06 · Uppsättning av repot

**Vad jag bad om:** jag klistrade in casetexten och uppgiftsinstruktionen för
Del A och bad om hjälp att bygga leveransen i den här mappen. Jag arbetar ensam.

**Vad AI:n gjorde:** initierade git-repot, la upp `docs/`, `board/` och
`prototype/`, och skrev en `.gitignore` för .NET.

**Mitt omdöme:** rent hantverk utan egna bedömningar. Inget att invända mot.

---

## 2026-12-06 · Problemanalys och dokument 01–02

**Vad jag bad om:** förstå kunden och problemet utifrån casetexten och de tre
angivna källorna.

**Vad AI:n gjorde:** skrev [01](01-foretaget.md) och
[02](02-kundfragor.md). Delade upp casets titel i två problem –
distributionen av rådet, och avsaknaden av uppföljning – och formulerade
P1–P7 samt problemformuleringen.

**Viktigt att notera:** **mejlet från kunden var kapat mitt i en mening** i
materialet jag klistrade in ("Våra analytiker ser i motordata när nndag 30 nov
23:59"). AI:n flaggade det i stället för att hitta på resten, och markerade i
stället sina antaganden med 🔶 genom alla dokument.

**Mitt omdöme:** uppdelningen i "rådet ut" och "vad som hände sedan" är
casets kärna och den håller. Jag behöver läsa om originalmejlet i tråden och
rätta alla 🔶 innan jag lämnar in Del B. Faktauppgifterna om Volvo Penta
(segment, återförsäljarnätverk, uppkopplade motorer) har jag stämt av mot de
tre källorna i uppgiftstexten.

---

## 2026-12-06 · Kundfrågor

**Vad jag bad om:** tio numrerade kundfrågor enligt instruktionen.

**Vad AI:n gjorde:** skrev [03, sedan inarbetat i 02](02-kundfragor.md#kundens-frågor-och-svar) med tio frågor,
var och en med en rad om varför frågan ställs, plus ett avsnitt om vad som
medvetet *inte* frågades (teknikval, modellernas matematik, budget).

**Mitt omdöme:** frågorna handlar om verksamhet och inte om teknik, vilket är
rätt i Del A. **Kundens svar är inte ifyllda** – de ska in från tråden.

---

## 2026-12-06 · Krav och arkitektur

**Vad jag bad om:** user stories med acceptanskriterier, och ett
lösningsförslag med .NET-stack.

**Vad AI:n gjorde:** skrev [04](04-user-stories.md) (fyra personas,
sju epics, US-01–US-14, MoSCoW, sju NFR, Definition of Done) och
[05, sedan 07, nu 06](06-teknisk-plan.md) (lagrad modulär monolit,
domänmodell, statusmaskin, API-endpoints, teststrategi, fyra förkastade
alternativ).

**Mitt omdöme:** valet av **modulär monolit framför mikrotjänster** är
medvetet och motiverat med att volymerna är okända – det är en sådan sak
jag ska kunna försvara muntligt, och motiveringen står i dokumentet.
Statusmaskinens regel att `Åtgärdat` inte kan sättas utan ett `Outcome` är
den som gör "vad som hände sedan" till en systemegenskap i stället för en
påminnelse. Den tog jag med vidare till prototypen.

**Att kontrollera:** 🔶 att återförsäljarna finns i koncernens partnerkatalog
(Entra ID) är ett antagande, inte ett verifierat faktum.

---

## 2026-12-06 · Prototyp

**Vad jag bad om:** en klickbar prototyp av flödet.

**Vad AI:n gjorde:** byggde [`prototype/index.html`](../prototype/index.html),
en fristående HTML-fil med fyra rollvyer och sex skärmar, och publicerade den
på en delbar länk. Mätseriediagrammen ritas i SVG från datan, så etiketterna
stämmer med kurvorna.

**Mitt omdöme:** jag valde att affärsreglerna skulle vara **inbyggda och
klickbara**, inte bara ritade – det går faktiskt inte att avsluta ett råd utan
utfall, och inte att avvisa utan orsak. Det är det som gör prototypen
användbar att demonstrera för kunden i stället för att bara titta på.
Exempeldatan är påhittad men domänspråket är riktigt: J1939-koder
(`SPN 110 FMI 15` för kylvätsketemperatur, `SPN 100` för oljetryck) och
riktiga Volvo Penta-motorbeteckningar (D13 MH, TAD1643GE, D4-300 DPI).

**Att vara tydlig om:** prototypen har ingen backend och ingen inloggning.
Ändringar försvinner vid omladdning. Det står också i prototypen själv.

---

## 2026-12-06 · Kundmejlet kom fram – och ändrade kraven

**Vad som hände:** jag fick äntligen fram kundens mejl i sin helhet. Det tog
tre försök, texten låg kapad i kursmaterialet. Så här lyder det:

> *"Våra analytiker ser i motordata när något är på väg att gå fel och skickar
> ett serviceråd till återförsäljaren: 'kontrollera kylvätskan på motor X'.
> Sedan hör vi ofta ingenting. Gjorde de det? Hittade de något? Var rådet
> rätt? Utan svar kan vi inte bli bättre på att förutse fel. Vi vill ha ett
> ställe där råden skickas till rätt återförsäljare, där de fördelas till en
> tekniker och där vi får tillbaka vad som faktiskt hittades."*
> /Sam, analytiker drifttid

**Vad som stämde:** uppdelningen i "rådet ut" och "vad som hände sedan" höll.
Sams tre frågor – *Gjorde de det? Hittade de något? Var rådet rätt?* – var
redan P4, P5 och P6. Kylvätskeexemplet var av en ren slump redan prototypens
ledande råd (`SPN 110`, stigande kylvätsketemperatur).

**Vad jag hade missat:** att rådet ska **fördelas till en tekniker**. Mitt
flöde stannade vid verkstaden som mottagare – planeraren bokade ett datum men
ingen person pekades ut. Det är ett eget krav i mejlet och det var inte med.

**Vad som ändrades:**

| Ändring | Var |
|---|---|
| Mejlet infört ordagrant, problem P1–P7 omskrivna med citat som källa | docs/02 |
| **US-15** tillagd: fördela till namngiven tekniker. `Inbokat` kräver nu både datum och tekniker | docs/04 |
| Spårbarhetstabell: varje rad i mejlet → vilka stories som täcker den | docs/04 |
| `Technician`-entitet, `AssignedTechnicianId`, ny statusmaskin, `POST /assign` | docs/06 |
| Ny vy "Mina uppdrag" för teknikern, och ett fördelningssteg i flödet | prototype |
| Min påhittade analytiker "Anna Lindqvist" ersatt av **Sam** | alla dokument + prototyp |
| US-15 tillagd i backloggen (E3, Must, sprint 2) | board/backlog.csv |

**Mitt omdöme:** det här är den nyttigaste kontrollen i hela uppgiften. Jag
hade en lösning som lät komplett och som ändå missade ett av tre uttalade
krav, därför att jag byggt på casets titel i stället för kundens ord. Att
US-15 har ett nummer som ligger efter US-14 är medvetet – det syns i
backloggen att kravet kom senare, och varför.

**Vad jag också gjorde:** markerade att US-07 (notiser) och US-12
(uppföljningsvyer) är **våra utökningar** och inte något Sam bett om. De är
Should, inte Must. Tidigare låg de som jämbördiga krav, vilket var att
tillskriva kunden önskemål han inte uttryckt.

---

## 2026-12-07 · Komplettering efter återkoppling på Del A

**Vad som hände:** Del A blev inte godkänd. Återkopplingen var att
problemformulering, nuläge, epics, domänmodell och statusmaskin höll, men att
flera obligatoriska delar saknades helt: use cases, acceptanskriterier i
Givet/När/Så-form, missbruksberättelser, wireframes och en behörighetsmatris.
Dessutom var min stack fel för Del B – den ska byggas med .NET 10 Web API och
React, inte Blazor, Entra ID och Service Bus.

**Vad jag bad om:** att komplettera enligt de sex punkterna i återkopplingen,
och att börja med det som var entydigt i stället för att vänta på kundens
svar.

**Vad AI:n gjorde:**

| Tillägg | Var |
|---|---|
| Use case-diagram (SVG) och UC-1–UC-7 med aktör, intressenter, för- och eftervillkor, huvudflöde, alternativa flöden och felflöden | ny [03](03-use-cases.md) |
| Alla acceptanskriterier omskrivna till **Givet / När / Så** med egna ID (`AK-xx.n`) | [04](04-user-stories.md) |
| Sju **missbruksberättelser** MB-1–MB-7 med vad som ska nekas, på vilken nivå, och ett test var | [04](04-user-stories.md#missbruksberättelser) |
| Navigationsskiss och wireframes för sju vyer, som SVG i repot | ny [05-design](05-design/) |
| **Behörighetsmatris** per roll, plus radfilter och fältmatris för vilken data varje roll ser | ny [06](06-teknisk-plan.md) |
| Kundfrågorna flyttade in i problemdokumentet, med plats för svar och *vad svaret ändrade* | [02](02-kundfragor.md) |
| Stacken bytt till React + .NET 10 Web API, inloggning och roller i applikationen | [06](06-teknisk-plan.md) |

**Vad jag själv bestämde, och som AI:n inte hade kommit på:**

Att dela upp behörigheten i **tre nivåer – roll, rad och fält** – och inte
bara i en rolltabell. Det var den insikten som gjorde dokument 06 värt att
skriva. Rollen avgör vilka *operationer* som är tillåtna, radfiltret vilka
*rader* man får träffa, och fältmatrisen vilka *fält* som får lämna servern.
Två serviceplanerare hos olika återförsäljare har exakt samma roll och ska
ändå inte se samma data – återförsäljarna är fristående företag och i vissa
fall konkurrenter. En matris med bara roller hade sett komplett ut och ändå
missat hela problemet.

Jag la också till en **fjärde nivå, domänen**, efter att ha skrivit MB-3:
`Technician` hör till en `Dealer`, så en tilldelning över verkstadsgränsen är
ett *ogiltigt tillstånd*, inte ett valideringsfel. Det betyder att en ny
endpoint som glömmer rollkontrollen ändå inte kan skapa den tilldelningen.

**Missbruksberättelserna är den del jag lärde mig mest av.** AI:ns första
utkast handlade om utomstående angripare – någon som bryter sig in. Det är
inte hotet här. Det realistiska hotet är en **inloggad användare med legitim
åtkomst som sträcker sig för långt**, och framför allt MB-4: planeraren som
stänger försenade råd som `Åtgärdat` utan utfall för att verkstadens svarstid
ska se bra ut. Den berättelsen är obehaglig eftersom *systemet självt skapar
incitamentet* – i samma sekund vi börjar mäta svarstid lönar det sig att
fejka den. Det är därför tvånget måste ligga i statusmaskinen och inte i
gränssnittet, och därför det inte finns någon endpoint som sätter status
direkt. MB-7 är samma sak riktad mot kunden själv: Sam får inte kunna redigera
de utfall som mäter hans egna signaler.

**Vad jag inte lät AI:n göra:** hitta på kundens svar. Återkopplingen säger
att svaren ligger i casetråden, och ett enda av dem var citerat –
prioritetsskalan `Låg` / `Medel` / `Hög`. Det svaret är infört överallt:
dokumenten, wireframes, prototypens kod och boardets fält. Övriga nio frågor
står kvar med tom svarsrad och tom *vad svaret ändrade*-rad, och de 🔶 de
berör är kvar som 🔶.

**Ett antagande som blev synligare, inte mindre:** att prioritetsskalan är
bekräftad betyder inte att **tidsgränserna** är det. `Hög` = 24 h,
`Medel` = 7 dygn, `Låg` = nästa service är fortfarande min egen koppling, och
den styr både deadline-beräkningen och vad som räknas som försenat. Jag höll
den som 🔶 i stället för att låta ett halvt svar se ut som ett helt.

**Om stackbytet:** att ta bort Entra ID tog faktiskt bort ett antagande. Jag
hade skrivit att återförsäljarna "finns redan i koncernens partnerkatalog
(🔶 verifiera)" och byggt teknikerlistan på det. Med konton och roller i
applikationen äger varje `Dealer` sin egen teknikerlista, och antagandet
behövs inte. Jag flyttade också inloggning och behörighet från sprint 3 till
sprint 1 – att bygga sju vyer först och lägga på behörigheten efteråt är det
säkraste sättet att få en behörighetsmodell som bara finns i gränssnittet.

**Mitt omdöme:** återkopplingen hade rätt i att dokumentationen var
ojämn. Det jag hade skrivit var det jag tyckte var intressant – domänmodellen
och statusmaskinen – och det som saknades var det som kräver att man går
igenom flödet systematiskt: varje felflöde, varje roll, varje vy. Att skriva
felflödena i 03 avslöjade dessutom tre regler jag inte hade formulerat:
`Avvisat` kräver orsak, utfallet är 1:1 och går inte att skriva över, och
`403` väljs framför `404` med en motivering som står i dokumentet.

---

## 2026-12-07 · Kundens svar kom – kapade igen

**Vad som hände:** kundens svar på de tio frågorna kom, med beskedet att de
kom efter deadline men går att använda i Del B. **Och meddelandet var kapat
mitt i svar 5** – *"Låg, Medel och H…"* – varpå svar 6–10 inte kom med alls.
Exakt samma sak hände med originalmejlet i Del A.

**Vad jag bad om:** att föra in svar 1–4 och det som faktiskt stod i svar 5,
och lämna 6–10 tomma.

**Vad AI:n gjorde:** förde in svaren i
[02](02-kundfragor.md#kundens-svar-och-vad-varje-svar-ändrade) med en
*vad svaret ändrade*-tabell per fråga, och propagerade ändringarna genom 03,
04, 05-design, 06, 07, prototypen och boardet.

**Det svar som ändrade mest var nummer 2**, och det var inte det jag väntade
mig. *"Hamnar ett råd fel skickar chefen tillbaka det till analytikern med en
kommentar."* Jag hade en status `Avvisat` som var **terminal** – rådet
stängdes, och analytikern fick skapa ett nytt. Kundens variant håller rådet
levande: det går tillbaka med en kommentar, routas om, och behåller sitt ID,
sin mätserie och hela händelseloggen. Jag bytte ut `Avvisat` mot `Återsänt`,
skrev om UC-5 helt, la till **US-16** för omroutningen, och byggde flödet i
prototypen så att det går att klicka igenom.

Det är en bättre modell än min, och skillnaden är inte kosmetisk: med mitt
avslag hade analysen fått två orelaterade råd på samma iakttagelse och tappat
kopplingen. Jag hade modellerat *avslut* där kunden ville ha *adressändring*.

**Tre saker svaren avslöjade att jag hittat på:**

| Vad jag skrivit | Vad kunden sa |
|---|---|
| NFR-1: *"inkorgen laddar inom 2 s vid **10 000** öppna råd"* | ca **200 råd per månad**, och *"prestanda är inte huvudproblemet"*. Min siffra var 50 gånger för stor och hade kunnat styra arkitekturen i onödan |
| `Rekommenderad åtgärd` **obligatorisk**, minst 20 tecken | Fältet står inte i kundens lista över vad ett råd måste innehålla. Däremot *"en beskrivning av vad vi ser i motordatan"* |
| Rollen hette `Återförsäljare` / "serviceplanerare" | *"chefen tilldelar en tekniker"* |

Den mellersta är den obekväma. 20-teckenregeln var mitt **starkaste
designargument** i hela uppgiften – att *"kontrollera kylvätskan på motor X"*
är för tunt att skicka till en tekniker. Och den satt på ett fält kunden inte
ens hade beställt. Jag flyttade regeln till `Beskrivning`, som kunden *har*
beställt, och gjorde `Rekommenderad åtgärd` valfri och märkt som vår utökning.
Argumentet höll; fältet gjorde det inte. Det är skillnaden mellan att försvara
en idé och att försvara en implementation av den.

**Nya fält:** `Segment` (Marint / Industri) på motorn och `Rådtyp`
(Kontroll / Byte / Justering) på rådet, båda obligatoriska. Rådtypen fanns
inte alls i min modell. Jag noterar att kunden säger **två** segment medan
[01](01-foretaget.md) beskriver tre marknader utifrån
offentliga källor – systemets fält följer kundens indelning, och skillnaden är
redovisad i stället för utjämnad.

**Vad svar 1 gav som jag inte hade frågat efter:** en **baslinje**. *"Vi får
svar på ungefär vart tredje råd."* Det gjorde målbilden mätbar – andel råd med
registrerat utfall går från ca 33 % till något, och det *något* är kundfråga
10 som fortfarande är obesvarad. En siffra från kunden är värd mer än fem
välformulerade mål.

**Vad jag inte lät AI:n göra:** fylla i svar 6–10, eller gissa resten av svar
5. Tidsgränserna bakom `Låg` / `Medel` / `Hög` är fortfarande mitt antagande
och är kvar som 🔶 – och det är precis den delen av svaret som föll bort i
kapningen. Att skalan är bekräftad betyder inte att innebörden är det.

**Vad svaren också gjorde:** de skapade fyra nya frågor (11–14), och den
viktigaste av dem är en **lucka i min egen modell**: ett återsänt råd kan nu
aldrig avslutas, bara skickas runt mellan verkstad och analytiker. Kunden
beskrev returen men inte slutet. Jag lät luckan stå kvar som dokumenterad
risk med en fråga i stället för att hitta på en terminal status som ingen bett
om – det var felet jag gjorde förra gången.

**Mitt omdöme:** det nyttigaste med att ställa tio frågor är inte de tio
svaren, utan att svaren avslöjar vad man själv har smugit in. Tre av mina egna
påhitt föll den här gången, och alla tre såg professionella ut.

---

## 2026-12-07 · Resten av svaren kom – och sex av dem ändrade något

**Vad som hände:** svar 5–10 kom fram i sin helhet efter två kapade försök.
Första gången bröts texten mitt i svar 5 (*"Låg, Medel och H…"*) och signaturen
kom direkt efter, så jag trodde ett tag att frågorna 6–10 helt enkelt var
obesvarade. Det var en inklistrad länk i kursmaterialet som svalde resten.

**Vad jag bad om:** föra in svar 5–10 och propagera följderna.

**Det här är den omgång där flest av mina egna antaganden föll.** Sammanställt:

| Vad jag hade | Vad kunden sa |
|---|---|
| `Hög` = 24 h, `Medel` = 7 dygn | **3 dygn** och **14 dygn** – tre gånger längre |
| Förfallodatum som analytikern kan skriva över | *"Förfallodatumet följer av prioriteten"* – härlett, inte redigerbart |
| Utfall `Ja` / `Nej` / `Delvis` | **`Fel bekräftat` / `Inget fel hittat` / `Kunde inte utföra`** |
| Ett obligatoriskt fält i utfallet, tre valfria | **Tre obligatoriska** |
| Artikelnummer som valfritt fält | Behövs inte i v1 – fältet borta |
| DMS-integration som riskhantering | Ingen integration i v1 |
| Verkstaden ser den kurerade mätserien | Beskrivningen, **inte rådatan** |
| Träffsäkerhet per signaltyp | **Per typ av råd** |
| US-11 som Should | Kundens egen definition av framgång → **Must** |

**Det jag lärde mig mest av var utfallets tre värden.** Mitt `Delvis` såg
nyanserat ut och var i själva verket slarvigt: det blandade ihop *hur säker
diagnosen är* med *om arbetet gick att utföra*. Kundens tredje värde,
`Kunde inte utföra`, är ett svar på en helt annan fråga – teknikern kom inte
åt motorn – och det värdet löste dessutom en lucka jag själv hade flaggat
tidigare samma dag: att ett råd som inte går att genomföra aldrig kunde
avslutas. Kunden löste min följdfråga 11 utan att veta om den.

Det tvingade också fram ett beslut jag fick ta själv: `Kunde inte utföra` ska
**inte** räknas i träffsäkerhetens nämnare, eftersom raden inte innehåller
någon bedömning av signalen. Att räkna den som ett missat fel hade straffat
analysen för något som hände i verkstaden. Men det är mitt beslut, inte
kundens, så det är markerat 🔶 som följdfråga 16 och redovisas som ett eget
tal i vyn i stället för att gömmas i ett bråk.

**Och det som kostade mest var svar 8.** *"Återförsäljaren ser motorns
uppgifter och analytikerns beskrivning, inte rådatan."* Jag hade byggt vy 4
runt mätseriediagrammet och argumenterat för att teknikern ska *se vad
analytikern ser*. En kurva ur motordatan är rådata. Så US-03 är ute ur MVP,
diagrammet är borta ur verkstadens och teknikerns vyer, och beskrivningsfältet
är nu det **enda** underlag verkstaden får.

Det gjorde paradoxalt nog mitt tidigare beslut rätt: när svar 4 visade att
`Rekommenderad åtgärd` inte var kundens krav flyttade jag 20-teckenregeln till
`Beskrivning`. Hade jag i stället strukit regeln med fältet skulle verkstaden
nu stå helt utan krav på underlagets kvalitet.

**En borttagen motåtgärd är värre än ett felaktigt antagande.** Svar 7 säger
ingen DMS-integration i v1. Min plan mot projektets största risk –
*"återförsäljarna använder inte systemet"* – var just den integrationen, så
att de slapp dubbel inmatning. Den risken står nu kvar oförminskad, och det
enda som är kvar att möta den med är att formuläret går snabbt att fylla i.
Det är därför vy 5 har exakt kundens tre fält och inget mer. Jag skrev om
riskraden i [07](07-avgransningar-risker-och-nasta-steg.md#risker) så att det
står vad som faktiskt återstår i stället för en motåtgärd som inte finns.

**Vad jag inte lät AI:n göra:** tolka *"per typ av råd"* åt mig som om det var
entydigt. Det kan betyda rådtyp (`Kontroll` / `Byte` / `Justering`, kundens
term ur svar 4) eller signaltyp (vår gruppering). Jag byggde **båda**, med
rådtyp förvalt eftersom det är kundens ord, och lät tvetydigheten stå som
följdfråga 17 i stället för att välja tyst.

**Det billigaste svaret var nummer 9.** *"Nej, slutkunden loggar inte in."*
En hel roll med eget radfilter, egna vyer och egen inloggning som inte ska
byggas – för priset av en fråga.

**Mitt omdöme:** åtta av elva antaganden föll den här gången, och ingen av dem
var orimlig. Varje enskilt 🔶 hade jag kunnat försvara. Det är poängen med att
märka dem: tillsammans hade de gett en MVP som var större än nödvändig, hade
fel deadlines och mätte sitt eget värde med fel mått. Det som räddade arbetet
var inte att gissa bättre, utan att varje gissning gick att hitta och byta ut
på ett ställe.

**Det som är kvar** är fem följdfrågor (11, 13–17) som svaren själva gav
upphov till. Fyra av dem gäller beslut jag har tagit åt kunden och markerat
som mina.

---

## Hur jag använt AI, sammanfattat

**Till vad:** struktur, formuleringar och snabb kodgenerering av prototypen.
Det går mycket fortare att få ner ett utkast och sedan ifrågasätta det, än att
börja från ett tomt dokument.

**Vad jag inte lät AI:n göra:** hitta på kundens svar, hitta på resten av det
kapade mejlet, eller påstå faktauppgifter om Volvo Penta utan att de finns i
de angivna källorna. Antaganden är märkta 🔶 i stället för att smygas in som
fakta.

**Vad jag själv står för:** vilka tio frågor som är värda att ställa, att
problemet är uppföljningen snarare än distributionen, att statusmaskinen ska
tvinga fram både teknikern och utfallet, och att prototypen skulle byggas runt
rollväxlaren.

**Den viktigaste lärdomen:** jag byggde först på casets rubrik, eftersom
kundens mejl var kapat. Analysen blev bra och ändå missade den ett av tre
uttalade krav – att rådet ska fördelas till en tekniker. När mejlet väl kom
fram fick jag lägga till US-15 och ändra statusmaskinen. Rubriken räcker inte;
kundens egna ord gör det.

**Risk jag är medveten om:** AI-text låter säkrare än underlaget är. En
välformulerad lösning som saknar ett krav är svårare att upptäcka än en
slarvig som saknar samma krav. Därför 🔶-markeringarna och
spårbarhetstabellen i [04](04-user-stories.md) – varje krav ska gå
att härleda till en rad i mejlet, och det som inte kan det är märkt som vår
egen utökning.

---

## 2026-12-08 · Del B, sprint 1: domän, statusmaskin, seeddata, konton och roller

**Vad jag bad om:** committa det staged Del A-arbetet, och starta Del B enligt
leveransplanen i [06](06-teknisk-plan.md#leveransplan).
`InlammningUseCase/` var ett tomt console-skelett och skulle bli ett Web
API-projekt. Sprint 1: domänmodell, statusmaskin, seeddata, konton och roller,
skapa och publicera råd. De fyra tvingande reglerna skulle vara täckta av
enhetstest, plus ett integrationstest per missbruksberättelse MB-1–MB-7.

**Vad AI:n gjorde:** la Del A i nio commits efter dokumentens logiska delar,
och byggde sedan lösningen i fyra projekt plus två testprojekt enligt
lagerindelningen i 07 – `Domain`, `Application`, `Infrastructure` och Web
API:t. Statusmaskinen ligger i `Advisory`, med de fyra reglerna som kastande
regler och ingen publik setter på `Status`. 50 enhetstester och 18
integrationstester, alla gröna.

**Tre avvikelser från dokumentationen, alla medvetna:**

| Avvikelse | Varför |
|---|---|
| **SQLite** i stället för SQL Server/PostgreSQL | `dotnet run` och `dotnet test` ska fungera utan databasserver. Integrationstesterna körs mot en riktig relationsdatabas i minnet, inte mot en in-memory-provider som inte beter sig som en databas. Provider-bytet är en rad |
| **`EnsureCreated`** i stället för migrations | Modellen rör sig fortfarande. Migrations läggs till i sprint 2 – 07 säger "migrations i kod", så det här är en skuld, inte ett beslut |
| **Endpoints från sprint 2 och 3 byggdes redan nu** – kvittens, fördelning, utfall, retur, omroutning, nyckeltal | MB-1–MB-7 skulle ha ett integrationstest var, och ett nekande går inte att testa utan en endpoint att nekas av. Endpointarna är tunna lager över statusmaskinen; vyerna och flödet i gränssnittet ligger kvar i sina sprintar |

**En bugg värd att nämna:** första körningen av integrationstesterna föll på
`DbUpdateConcurrencyException`. EF Core behandlar en `Guid`-nyckel som
databasgenererad, och eftersom domänen sätter nycklarna själv tolkades varje
**ny** händelse i händelseloggen som en befintlig rad – EF skickade `UPDATE`
där det skulle stått `INSERT`. Åtgärden är `ValueGeneratedNever()` på alla
Guid-nycklar. Felet syntes bara genom API:t, inte i enhetstesterna, vilket är
precis argumentet i 07 för att behörighets- och flödestester måste gå genom
API-ytan.

**Mitt omdöme:** koden går att läsa mot dokumenten – use case-namnen,
`AK-xx.n` i testnamnen och ett test per MB. Det jag ska kontrollera själv är
att `Åtgärdat` verkligen inte går att nå på någon annan väg än ett utfall, och
att radfiltret för `Regionkontor` stämmer med 06 – där har jag en region per
konto, medan 06 skriver "användarens regioner" i plural.

---

## 2026-12-08 · Dokumenten lagda om efter uppgiftens mall

**Vad jag bad om:** att lägga om `docs/` efter de sju delarna uppgiften
namnger, och att göra det i ett svep eftersom ändringen rör korsreferenser
genom hela repot.

**Det kapades en tredje gång.** Jag klistrade in läget, uppgiftstexten och
Nemos återkoppling, och materialet bröts mitt i en mening igen – den här
gången mitt i ordet *"Roadmap (pe"*, varpå resten av punkt 1 och hela början
av punkt 2 föll bort. AI:n gjorde inte som jag halvt hade räknat med och
gissade resten, utan citerade sömmen ordagrant och bad om just det spannet
om. Det är samma fel som med originalmejlet och med kundsvaren, och det är nu
tredje gången det är inklistrad text i kursmaterialet som sväljer resten.
Lärdomen är inte AI:ns utan min: **klistra in i en fil, inte i ett
terminalfönster.**

**Vad AI:n gjorde:**

| Ändring | Var |
|---|---|
| `01` fick personas (flyttade från 04), problemet i en mening och scope (flyttat från 02) | [01](01-foretaget.md) |
| `02` omdöpt till `02-kundfragor` | [02](02-kundfragor.md) |
| `04` omdöpt till `04-user-stories`, personas ut | [04](04-user-stories.md) |
| **`06` och `07` sammanslagna** till `06-teknisk-plan`, med innehållsförteckning | [06](06-teknisk-plan.md) |
| `08` blev `07` | [07](07-avgransningar-risker-och-nasta-steg.md) |
| Alla korsreferenser i `docs/`, `README.md`, `board/README.md` och `docs/board/README.md`, inklusive synliga etiketter som `[07]` och `[08]` | hela repot |
| Omläggningen redovisad som en egen tabell | [07](07-avgransningar-risker-och-nasta-steg.md#och-sedan-lades-dokumenten-om-efter-uppgiftens-egen-mall) |

**Vad jag själv bestämde:** att de historiska *Var*-kolumnerna i 02 och 07
skulle skrivas om till den nya numreringen i stället för att stå kvar som de
var. De beskriver var en ändring landade *då*, så argumentet för att låta dem
stå var inte dumt. Men en läsare som följer en sådan rad i dag ska hamna i
rätt dokument, inte i det dokument som hade numret i förrgår. Där `06, 07`
stod i samma cell kollapsade de till `06`, eftersom dokumenten nu är ett.

**Däremot lät jag AI:ns renumrering av själva loggen vara begränsad till
länkmålen.** Posterna ovan säger fortfarande *"skrev 05, sedan 07, nu 06"* –
loggen är kronologisk och ska visa att numret har rört sig, inte låta som att
dokumentet alltid hette det det heter i dag.

**Att sammanslagningen var rätt syntes på korsreferenserna.** 06 och 07 pekade
på varandra på nio ställen. Behörigheten var aldrig ett eget lager – radfiltret
hör till domänmodellen och fältmatrisen till API-svaret – och uppgiften vill
mycket riktigt ha domänmodell, arkitektur, endpoints, behörighetsmatris och de
två mätvärdena i **ett** dokument. Min uppdelning hade sett ut som ordning och
var en gräns som inte finns i systemet.

**Mitt omdöme:** mekaniskt arbete, men inte riskfritt – 175 länkar och ankare
går sönder tyst, de ger inget felmeddelande, de bara leder fel. AI:n skrev ett
kontrollskript som slugifierar varje rubrik och verifierar varje länkmål och
varje ankare, och det tog tre försök att få rätt: först kollapsade det
blankstegsgrupper till ett bindestreck (GitHub ger ett per blanksteg), sedan
strök en teckenklass med flerbytetecken sönder å, ä och ö eftersom `sed`
arbetar byte för byte. **Att de två första körningarna gav "trasiga" länkar som
i själva verket var hela är den nyttigaste påminnelsen i den här omgången:**
ett verktyg som rapporterar fel har inte automatiskt rätt. Jag lät det inte
"laga" de påstådda felen förrän jag hade kontrollerat rubrikerna för hand.
Slutläget är 175 av 175 gröna.

---

## 2026-12-08 · GitHub Projectet lagt om efter uppgiftens fält- och vylista

**Vad jag bad om:** att få uppgiftens krav på projektet nedbrutet i konkreta
steg, och att få varje steg kontrollerat mot en skärmdump innan jag gick
vidare. Projektet går bara att ändra i webbgränssnittet, så AI:n kunde inte
göra något av det åt mig – bara läsa bilderna och säga vad som var fel.

**Vad som var fel, och som jag inte hade sett själv:**

| Vad jag gjorde | Vad som skulle göras |
|---|---|
| Döpte om **fältet** `Sprint` till `Ready` | Det var **alternativet `Sprint` inuti `Status`** som skulle heta `Ready`. Leveransplanens fält heter fortfarande `Sprint` |
| Döpte om vyn till `Must` | Namnet räcker inte – vyn visade fortfarande alla 30 korten tills filtret och grupperingen satt, **och sparades** |
| `Tabell per epic` med `Show hierarchy` på | Varje epic-grupp visade `1` rad, med de 16 storiesarna hopvikta under pilen. En granskare hade sett sju epics och ingen story |
| Döpte om Sprint-vyn till `Roadmap` | Layouten var kvar som `Table`. En vy som heter Roadmap men är en tabell är ingen roadmap |

**Den nyttigaste rättelsen var `Save`-knappen.** Filter och gruppering i
GitHub Projects är lokala i webbläsaren tills de sparas. Jag hade tagit en
skärmdump av en vy som såg rätt ut hos mig och som hade varit ogrupperad och
ofiltrerad för alla andra.

**Fyra beslut jag tog själv:**

- **Fältet heter `Typ`, inte `Type`.** `Type` är reserverat av GitHub, och
  det inbyggda issue-type-fältets alternativ går bara att redigera på
  organisationsnivå. `Ibbe-1` är ett personkonto, så `Missbruksberättelse`
  gick inte att lägga till. Samma sju värden, svenskt fältnamn, och
  avvikelsen står i [`board/README.md`](../board/README.md) – annars ser det
  ut som att jag struntat i kravet.
- **US-03 är `Won't`, inte `Could`.** Uppgiftens `Priority`-skala har ett
  fjärde värde som min MoSCoW-skala saknade, och det värdet var precis det
  som fattades: svar 8 säger att verkstaden inte ser rådata, så US-03 är
  utanför leveransen och inte nedprioriterad. `backlog.csv` är rättad.
- **Missbruksberättelserna står i `Done`.** Alla sju har ett grönt
  integrationstest. `Backlog` hade sagt att arbetet inte var påbörjat.
- **`Del A – v49` är tom.** Del A levererades som dokument, inte som issues.
  Att i efterhand skapa issues för arbete som redan är gjort, bara för att
  iterationen ska ha innehåll, är precis det uppgiften säger att de tittar
  efter: *"Ett board som fylls i efteråt syns."*

**Vad uppgiftstexten avgjorde åt mig:** vilka fyra vyer som krävs. Jag hade
gissat Board / Tabell / Per epic / Sprint och skrivit ett 🔶 om det i
[`docs/board/README.md`](board/README.md). Uppgiften säger Board, tabell
grupperad per epic, **Roadmap** och **"Must"** – två av mina fyra var alltså
fel vy, och alla fyra skärmdumparna fick tas om ändå eftersom fälten på korten
hade ändrats.

**Mitt omdöme:** det här var den del av uppgiften där det var svårast att se
själv om något var rätt. Ett board ser färdigt ut så fort det har kort i sig.
Skillnaden mellan en vy som heter Roadmap och en som är en roadmap, eller
mellan ett fält som heter `Ready` och ett statusalternativ som gör det, syns
inte om man tittar på sin egen skärm och vet vad man menade. Att låta någon
annan läsa skärmdumpen var vad som fångade det – fyra gånger i rad.

---

## 2026-12-09 · Sex rättelser efter granskningen "Godkänd med justeringar"

**Återkopplingen:** godkänd med justeringar, med sex namngivna fel att rätta
under veckan. Fyra av dem var gamla ord och länkar som levt vidare efter
omskrivningar, en var ett radfilter jag ritat snävare än kunden, och en var
arbetssättet för Del B.

**Vad jag bad AI:n om:** läsa de sex punkterna mot repot, rätta dem, och säga
till där en punkt följde med sig något mer än det som stod i den.

| Punkt | Vad som var fel | Vad som gjordes |
|---|---|---|
| 1 | `svarsdeadline` levde kvar i 03, 04, en wireframe, prototypen och tre kodkommentarer, trots att [02](02-kundfragor.md) påstod att termen var bytt i "alla dokument". `Försenat` var aldrig definierat. MB-4 krävde `Fel bekräftat` | Termen bytt överallt till **förfallodatum**. Definitionen skriven på ett ställe i 03 och 04: *förfallodatumet har passerat utan att ett utfall är registrerat*. MB-4 säger nu **komplett utfall med något av de tre värdena** |
| 2 | Klickflödet i 05 lät Rikard "se mätserien", vilket går emot svar 8. 20-teckenregeln stod på *rekommenderad åtgärd* | Båda rättade. Prototypkoden var redan rätt – det var **texten som beskrev den** som var fel, vilket är värre, för den är det en granskare läser |
| 3 | Alla 30 issues länkade till `docs/04-krav-och-user-stories.md`, borta sedan omnumreringen. Flera pekade på ett use case när storyn realiserar två. #32 var en dubblett av #18 | 30 issues rättade med ankarlänk till rätt avsnitt i 03 och 04, kolumnen `UseCase` tillagd i `backlog.csv`, #32 stängd som dubblett |
| 4 | Radfiltret gav teknikern **bara** sina tilldelade råd | Nu egna tilldelade **plus den egna verkstadens öppna** råd, i 06, i `AdvisoryAccess` och i fyra nya tester |
| 5 | Källorna i 01 stod som tre rader utan länkar | Sex källor med URL, läsdatum och **vad varje källa belägger** – plus vad de inte belägger |
| 6 | Inget arbetssätt dokumenterat, ingen CI | `.github/workflows/ci.yml`, PR-mall, och arbetssättet skrivet i README, 06 och `board/README.md` |

**Punkt 4 var den enda som ändrade en designtanke.** Jag hade skrivit
"teknikern ser inte verkstadens hela inkorg" som en medveten dataminimering,
och det *lät* principfast. Men kunden sätter gränsen **per återförsäljare** i
svar 8 – *"det räcker som gräns"* – och en tekniker som inte kan se vad som
ligger och väntar på den egna verkstaden kan inte ta över ett jobb eller svara
när kunden ringer. Min gräns var strängare än kundens utan att vara bättre.
Rättelsen skiljer nu på tre saker som jag hade klumpat ihop: vad man får
**läsa** (radfiltret), vad man får **i handen** (*Mina uppdrag*) och vad man
får **rapportera på** (bara den tilldelade, MB-5).

**Två följder jag tog själv, utöver punkterna:**

- **`IsOverdue` räknar nu på utfallet, inte på statusen.** Definitionen skulle
  skrivas som *"förfallodatumet har passerat utan utfall"*, och koden sa
  *"status är Nytt, Mottaget eller Inbokat"*. Det var nästan samma sak, men
  inte riktigt: ett `Återsänt` råd saknar utfall och räknades inte som
  försenat. Nu säger dokument och kod exakt samma sak, och fyra nya
  enhetstester visar det – inklusive att ett `Inget fel hittat` också tar ett
  råd ur försenat.
- **Länkkontrollen i CI.** Punkt 3 var ett fel ingen ser förrän någon klickar.
  Att rätta 30 issues för hand utan att hindra att det händer igen är att
  göra samma arbete igen nästa gång dokumenten rör sig.

**Vad som är mitt eget i den här rundan:** besluten ovan, och formuleringen av
varje rättelse. **Vad AI:n gjorde:** hittade alla förekomster, skrev om texten
och koden, och körde testerna. **Vad jag kontrollerade själv:** att de sex
punkterna är åtgärdade var för sig, att källorna i 01 faktiskt säger det jag
påstår att de säger, och att 75 tester är gröna.

---

## 2026-12-12 · Del B byggd klart: klient, drift, säkerhet och mätvärden

**Vad jag bad om:** jag klistrade in hela uppgiftstexten för Del B och bad om
att få den byggd mot VG-kriterierna. Jag valde Render som driftsplattform, VG
som ambition, och en PR per story som arbetssätt.

**Vad AI:n gjorde,** i nio PR:er ovanpå varandra:

| PR | Innehåll |
|---|---|
| #35 | EF Core-migreringar i stället för `EnsureCreated` |
| #36 | React-skelett: inloggning, session, rollstyrd navigation, laddnings- och feltillstånd |
| #37 | Verkstadens inkorg, fördelning till tekniker och retur (US-05, US-06, US-15) |
| #38 | Teknikerns uppdrag och utfallsformuläret (US-08) |
| #39 | Analytikerns tre vyer (US-01, US-02, US-04, US-10, US-11, US-16) |
| #40 | Regionkontorets uppföljning (US-12) |
| #41 | Dockerfile, docker compose och driftsättning från GitHub Actions |
| #42 | Tak för inloggningsförsök (US-13, veckans fönster) |
| #43 | Säkerhetsgenomgång, uppmätta nyckeltal och reflektion |

Från 75 till 117 tester.

**Tre saker som gick emot planen, och vad jag gjorde:**

**1. Migreringen föll första gången.** Den gamla `EnsureCreated`-databasen från
8 december låg kvar lokalt, och `Migrate()` försökte skapa tabeller som redan
fanns. Felet är inte intressant i sig – men det är exakt vad som hade hänt i en
miljö där databasen inte går att kasta, och det hör hemma i README som en känd
övergång och inte som en överraskning.

**2. Tre av åtta story-PR:er innehåller flera stories.** Mitt eget arbetssätt i
README säger en story per PR. Vyerna länkar till varandra: delade jag inkorgen
och fördelningen i två PR:er hade den ena haft en död länk tills nästa merge.
Jag valde spårbarhet via *länkade issues* i stället för via en PR per story –
varje story har fortfarande en mergad PR att peka på, och det är det kriteriet
frågar efter. Avsteget står i reflektionens avvägningstabell och inte bara här.

**3. Jag kunde inte merga PR:erna själv.** Behörighetsläget i terminalen tillät
inte `gh pr merge`, så stapeln låg öppen medan arbetet fortsatte. Det gjorde att
varje PR byggde på föregående branch i stället för på `main`, vilket är ett
vanligt arbetssätt men gör diffarna svårare att läsa en och en.

**Det fynd som var värt mest:** `UseHsts()` såg rätt ut i `Program.cs` och
gjorde ingenting. Render avslutar TLS och skickar vidare över http internt, så
middlewaren hoppade tyst över sitt huvud – skyddet fanns i koden men inte i
svaret. Det var curl-genomgången som visade det, inte kodläsningen, och det är
den lärdom jag tar med mig: **att en rad finns betyder inte att den gör något.**

**Vad AI:n hittade som jag inte bett om:** `Microsoft.Bcl.Cryptography` 10.0.2
drogs in transitivt och har GHSA-jhxf-6qff-p2jg med hög allvarlighetsgrad.
Pinnad, och CI faller nu på sårbara beroenden i stället för att skriva dem i en
byggglogg ingen läser.

**Vad som är mitt eget:** valet av plattform och ambitionsnivå, beslutet att
gruppera tre PR:er, och avvägningarna i reflektionen. **Vad AI:n gjorde:** skrev
koden, testerna, dokumenten och arbetsflödena, och körde varje kontroll den
påstår sig ha kört. **Vad jag kontrollerade själv:** att appen fungerar i
containern innan den driftsattes, att säkerhetsgenomgången går att köra om och
ger samma resultat, och att mätvärdena i README stämmer med vad API:t svarar.
