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
tvinga fram utfallet, och att prototypen skulle byggas runt rollväxlaren.

**Risk jag är medveten om:** AI-text låter säkrare än underlaget är. Därför
🔶-markeringarna – de pekar ut exakt var jag ännu inte vet, och var kundens
svar ska in.
