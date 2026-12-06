# 03 – Kundfrågor och svar

Enligt instruktionen skulle frågorna läggas som kommentar i casetråden senast
**onsdag 2 december 23:59**, max 10, numrerade. Kunden svarar i samma tråd på
torsdag.

⚠️ **Status:** kundens svar är **inte ifyllda** nedan. Klistra in dem från
tråden under respektive fråga och ersätt `_Svar: [väntar]_`. Flera andra
dokument i det här repot har antaganden (🔶) som ska rättas när svaren finns –
sök på 🔶 i `docs/`.

---

## Vad mejlet redan besvarade

Sams mejl kom innan frågorna var ställda och täcker delar av dem. Det som står
i mejlet räknas som svar och behöver inte frågas igen.

| Fråga | Vad mejlet gav |
|---|---|
| **1** – hur skickas råd i dag? | Delvis: råd *skickas* till återförsäljaren redan i dag, t.ex. *"kontrollera kylvätskan på motor X"*. Hur de skickas framgår inte – frågan kvarstår. |
| **4** – vad måste stå i rådet? | Delvis: rådet är i dag en enda rad. Att det är för tunt är underförstått, men vi vet inte vad som fattas för teknikern. |
| **6** – vad vill ni veta om utfallet? | Delvis: *"vad som faktiskt hittades"* och *"Var rådet rätt?"*. Om artikelnummer och timmar också behövs är fortfarande öppet. |
| **10** – vad ska mätas? | Delvis: *"bli bättre på att förutse fel"* ger målet. Hur det ska mätas efter sex månader är fortfarande vår fråga. |

Mejlet gav också ett krav vi **inte** hade fångat: att rådet ska *fördelas till
en tekniker*. Det blev [US-15](04-krav-och-user-stories.md) och ändrade
statusmaskinen i [05](05-losningsforslag-och-arkitektur.md).

---

## Frågorna

**1. Hur skickas ett serviceråd ut i dag, steg för steg, från att analytikern
ser avvikelsen till att verkstaden vet om den?**
Vi behöver veta vad vi ersätter, och vad vi bara ska formalisera.
_Svar: [väntar]_

**2. Vem är det som avgör vilken återförsäljare som "äger" en motor – finns
det ett register som kopplar motorserienummer till ansvarig verkstad?**
Avgör om routing kan automatiseras eller måste väljas manuellt.
_Svar: [väntar]_

**3. Hur många serviceråd handlar det om per månad i dag, och hur många
uppkopplade motorer finns i flottan?**
Styr om det här är en inkorg för tio råd i veckan eller tusen om dagen.
_Svar: [väntar]_

**4. Vad måste stå i ett serviceråd för att en verkstadstekniker ska kunna
agera direkt utan att ringa tillbaka?**
Vi vill designa formuläret efter mottagaren, inte efter avsändaren.
_Svar: [väntar]_

**5. Vilka prioritetsnivåer behövs, och vad betyder de i praktisk tid –
"stoppa motorn nu", "inom en vecka", "vid nästa service"?**
Prioritet utan definierad tidsgräns blir tolkningsfråga per verkstad.
_Svar: [väntar]_

**6. Vad vill ni veta om vad som hände sedan? Räcker "åtgärdat ja/nej", eller
behöver ni felet bekräftat, utbytta artikelnummer, arbetade timmar och
teknikerns kommentar?**
Det här är den återkoppling analysen ska lära av – omfattningen avgör värdet.
_Svar: [väntar]_

**7. Arbetar återförsäljarna redan i ett eget verkstadssystem (DMS) eller i
Volvo Pentas egna verktyg – och ska vårt system integreras med det eller vara
en egen inloggning?**
Dubbel inmatning är den vanligaste orsaken till att sådana här system inte
används.
_Svar: [väntar]_

**8. Får återförsäljaren se motordata, eller bara slutsatsen? Och finns det
begränsningar i vad en verkstad i ett land får se om en kund i ett annat?**
Avgör behörighetsmodell, dataminimering och GDPR-hantering.
_Svar: [väntar]_

**9. Ska slutkunden – båtägaren eller redaren – informeras via systemet, eller
är det alltid återförsäljaren som har kontakten?**
Avgör om vi bygger en tredje roll eller håller lösningen intern mot nätverket.
_Svar: [väntar]_

**10. Vad ska vi mäta för att ni ska kunna säga att det här var värt att
bygga, efter sex månader?**
Vi vill bygga rapporterna mot er definition av framgång, inte vår.
_Svar: [väntar]_

---

## Vad vi medvetet inte frågade

- **Teknikval** (molnleverantör, databas, ramverk). Det är vårt ansvar att
  föreslå, inte kundens att beställa. Tas i [05](05-losningsforslag-och-arkitektur.md).
- **Prediktionsmodellernas matematik.** Ligger utanför avgränsningen i
  [02](02-problem-och-nulage.md) – analysen finns redan.
- **Budget och tidplan.** Relevant, men inte en kundfråga som ändrar
  förståelsen av problemet i Del A.
