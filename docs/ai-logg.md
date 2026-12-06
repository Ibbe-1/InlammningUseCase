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

**Vad AI:n gjorde:** skrev [01](01-om-kunden-och-verksamheten.md) och
[02](02-problem-och-nulage.md). Delade upp casets titel i två problem –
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

**Vad AI:n gjorde:** skrev [03](03-kundfragor-och-svar.md) med tio frågor,
var och en med en rad om varför frågan ställs, plus ett avsnitt om vad som
medvetet *inte* frågades (teknikval, modellernas matematik, budget).

**Mitt omdöme:** frågorna handlar om verksamhet och inte om teknik, vilket är
rätt i Del A. **Kundens svar är inte ifyllda** – de ska in från tråden.

---

## 2026-12-06 · Krav och arkitektur

**Vad jag bad om:** user stories med acceptanskriterier, och ett
lösningsförslag med .NET-stack.

**Vad AI:n gjorde:** skrev [04](04-krav-och-user-stories.md) (fyra personas,
sju epics, US-01–US-14, MoSCoW, sju NFR, Definition of Done) och
[05](05-losningsforslag-och-arkitektur.md) (lagrad modulär monolit,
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
| `Technician`-entitet, `AssignedTechnicianId`, ny statusmaskin, `POST /assign` | docs/05 |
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
spårbarhetstabellen i [04](04-krav-och-user-stories.md) – varje krav ska gå
att härleda till en rad i mejlet, och det som inte kan det är märkt som vår
egen utökning.
