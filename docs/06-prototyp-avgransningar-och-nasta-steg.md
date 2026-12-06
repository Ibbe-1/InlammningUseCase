# 06 – Prototyp, avgränsningar och nästa steg

## Klickbar prototyp

🔗 **https://claude.ai/code/artifact/ab6b0a9a-be39-4f1a-ae05-eb38905a2616**

Källkod: [`prototype/index.html`](../prototype/index.html) – en fristående
HTML-fil utan beroenden. Prototypen är ett skiss­gränssnitt, inte systemet.
All data i den är påhittad exempeldata.

### Vad prototypen visar

Prototypen är byggd kring **rollväxlaren** i vänsterkanten. Sam beskriver en
kedja med tre mottagare – återförsäljaren, teknikern, och analytikern som ska
få svar tillbaka. Slingan sluts bara om alla leden faktiskt finns, så
prototypen visar samma råd ur allas vyer.

| Roll | Vyer | Visar |
|---|---|---|
| **Sam**, analytiker drifttid | Mina serviceråd, Nytt serviceråd, Träffsäkerhet | Skapa råd, se vilka som väntar på svar, mäta signalernas träffsäkerhet |
| **Rikard**, serviceplanerare | Inkorg, Uppföljning | Prioriterad inkorg, kvittera, boka in **och fördela till tekniker**, avvisa med orsak |
| **Tina**, tekniker | Mina uppdrag | Bara sina egna tilldelade råd, med underlag och åtgärd, samt registrera utfall |
| **Markus**, eftermarknadschef | Uppföljning, Träffsäkerhet | Nyckeltal, svarstid per verkstad, försenade råd |

### Flödet att klicka igenom

Det här är Sams mejl, hela vägen:

1. Som **Rikard** – öppna det akuta rådet `SR-2612-0184` (D13 MH, M/S Högholmen).
   Notera att det står **"Ingen tekniker"** i orange i inkorgen – det är
   precis det som saknas i nuläget. Se mätserien för `SPN 110`, 14 dygns
   stigande kylvätsketemperatur mot larmgränsen 96 °C. **Kvittera mottaget**.
   → besvarar *"Gjorde de det?"*
2. Fortfarande som **Rikard** – klicka **Boka in och fördela**. Försök spara
   utan att välja tekniker: det går inte. Välj Tina Okoye och ett datum.
   → besvarar *"där de fördelas till en tekniker"*
3. Byt till **Tina** – rådet ligger nu under **Mina uppdrag**. Hon ser bara
   sina egna uppdrag, inte verkstadens hela inkorg (US-13).
   **Registrera utfall** → försök spara utan att ange om felet bekräftades:
   det går inte. Fyll i och spara.
   → besvarar *"Hittade de något?"*
4. Byt till **Sam** – rådet har flyttat från "Väntar på svar" till
   "Besvarade", och händelseloggen visar vem som gjorde vad och när.
   → besvarar *"Sedan hör vi ofta ingenting"*
5. Som **Sam** – öppna **Träffsäkerhet**. `SPN 105` ligger på 41 % och
   `SPN 190` är markerad som statistiskt osäker med bara 6 utfall.
   → besvarar *"Var rådet rätt?"* och *"bli bättre på att förutse fel"*

Prova också **Avvisa** på ett annat råd. Utan angiven orsak händer ingenting.

### Affärsregler som är inbyggda, inte bara ritade

- **Inbokat kräver både datum och tekniker.** Det ena utan det andra avvisas
  (US-15). Det var kravet vi saknade innan Sams mejl kom.
- **Åtgärdat kräver utfall.** Går inte att klicka förbi (US-08).
- **Avvisat kräver orsak.** Tom orsak avbryter (US-06).
- **Teknikern ser bara sina egna uppdrag.** Byt till Tina och jämför med
  Rikards inkorg (US-13).
- **Prioritet sätter deadline.** Akut 24 h, Hög 7 dygn, Planerad nästa
  service. Försenade råd räknas och markeras rött.
- **Serienummer valideras.** Prototypen känner bara `D13MH-8841072`; andra
  nummer avvisas med meddelande, precis som mot ett riktigt motorregister.
- **Rekommenderad åtgärd minst 20 tecken.** *"Kontrollera kylvätskan på
  motor X"* – Sams eget exempel – är för tunt för att skicka vidare.
- **Händelseloggen går bara att lägga till i** (US-14).

### Vad prototypen medvetet *inte* gör

Ingen backend, ingen inloggning, ingen databas. Ändringar försvinner vid
omladdning. Behörighetsmodellen är visad genom rollväxlaren, inte
implementerad – i systemet ligger den i applikationslagret, se
[05](05-losningsforslag-och-arkitektur.md).

## Avgränsningar för hela lösningen

| Utanför | Varför |
|---|---|
| Prediktionsmodellerna | Finns redan hos Sams team. Lösningen är ledet efter analysen. |
| Reservdelsbeställning och fakturering | Egna system, egen integration senare |
| Slutkundsportal | 🔶 Beror på kundens svar på fråga 9 |
| Offlineläge i verkstaden | Önskvärt, men inte MVP |

## Risker

| Risk | Konsekvens | Hantering |
|---|---|---|
| **Återförsäljarna använder inte systemet** | Hela slingan bryts, utfall saknas, Sam är tillbaka på ruta ett | Integrera mot deras DMS i stället för att kräva dubbel inmatning (🔶 fråga 7). Mät andel råd med utfall som adoptionsnyckeltal. |
| **Rådet fördelas men teknikern rapporterar inte** | Fördelningen finns men svaret saknas | Utfallet är enda vägen till Åtgärdat, och öppna uppdrag ligger kvar synligt hos både tekniker och planerare |
| **För många falska larm** | Nätverket slutar lita på råden | Visa träffsäkerhet per signaltyp och stäng av signaler under tröskel |
| **Motorregistret saknar koppling motor → verkstad** | Råd hamnar i "Ej tilldelat" | Kö hos regionkontoret plus manuellt val, redan i MVP |
| **Dataskydd över landsgränser** | Juridiskt hinder | Dataminimering, behörighet per verkstad, 🔶 fråga 8 |
| **Språk** | Teknikern läser inte svenska | Svenska och engelska i MVP, NFR-4 |

## Nästa steg

1. **Fyll i kundens svar** i [03](03-kundfragor-och-svar.md) och rätta
   kvarvarande 🔶 i övriga dokument.
2. **Visa prototypen för Sam**, och sedan för en riktig serviceplanerare och
   en tekniker. Fördelningssteget är det nyaste och det minst validerade.
3. **Bekräfta volymerna** (fråga 3) – de avgör om monoliten i
   [05](05-losningsforslag-och-arkitektur.md) håller.
4. **Starta sprint 1** enligt leveransplanen: domänmodell och statusmaskin,
   med båda tvingande reglerna täckta av enhetstest – `Inbokat` utan tekniker
   och `Åtgärdat` utan utfall ska båda kasta.
