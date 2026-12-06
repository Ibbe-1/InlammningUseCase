# 06 – Prototyp, avgränsningar och nästa steg

## Klickbar prototyp

🔗 **https://claude.ai/code/artifact/ab6b0a9a-be39-4f1a-ae05-eb38905a2616**

Källkod: [`prototype/index.html`](../prototype/index.html) – en fristående
HTML-fil utan beroenden. Prototypen är ett skiss­gränssnitt, inte systemet.
All data i den är påhittad exempeldata.

### Vad prototypen visar

Prototypen är byggd kring **rollväxlaren** i vänsterkanten. Poängen med caset
är att samma serviceråd ser helt olika ut beroende på vem som tittar, och att
slingan bara sluts om alla fyra rollerna får sin del.

| Roll | Vyer | Visar |
|---|---|---|
| **Anna, analytiker** | Mina serviceråd, Nytt serviceråd, Träffsäkerhet | Skapa råd, se vilka som väntar på utfall, mäta signalernas träffsäkerhet |
| **Rikard, serviceplanerare** | Inkorg, Uppföljning | Prioriterad inkorg, kvittera, boka in, avvisa med orsak |
| **Tina, tekniker** | Inkorg | Rådets underlag och åtgärd, registrera utfall |
| **Markus, eftermarknadschef** | Uppföljning, Träffsäkerhet | Nyckeltal, svarstid per verkstad, försenade råd |

### Flödet att klicka igenom

1. Som **Rikard** – öppna det akuta rådet `SR-2612-0184` (D13 MH, M/S Valö).
   Se mätserien för `SPN 110`, 14 dygns stigande kylvätsketemperatur mot
   larmgränsen 96 °C. **Kvittera mottaget** → **Boka in besök**.
2. Byt till **Tina** – öppna samma råd, **Registrera utfall**. Försök spara
   utan att ange om felet bekräftades: det går inte. Fyll i och spara.
3. Byt till **Anna** – rådet har flyttat från "Väntar på utfall" till
   "Besvarade", och händelseloggen visar vem som gjorde vad och när.
4. Prova **Avvisa** på ett annat råd. Utan angiven orsak händer ingenting.
5. Som **Anna** – öppna **Träffsäkerhet**. `SPN 105` ligger på 41 % och
   `SPN 190` är markerad som statistiskt osäker med bara 6 utfall. Det är
   precis den sortens slutsats som är omöjlig att dra i dag.

### Affärsregler som är inbyggda, inte bara ritade

- **Åtgärdat kräver utfall.** Går inte att klicka förbi (US-08).
- **Avvisat kräver orsak.** Tom orsak avbryter (US-06).
- **Prioritet sätter deadline.** Akut 24 h, Hög 7 dygn, Planerad nästa service.
  Försenade råd räknas och markeras rött.
- **Serienummer valideras.** Prototypen känner bara `D13MH-8841072`; andra
  nummer avvisas med meddelande, precis som mot ett riktigt motorregister.
- **Rekommenderad åtgärd minst 20 tecken.** Ett tomt råd är inget råd.
- **Händelseloggen går bara att lägga till i** (US-14).

### Vad prototypen medvetet *inte* gör

Ingen backend, ingen inloggning, ingen databas. Ändringar försvinner vid
omladdning. Behörighetsmodellen är visad genom rollväxlaren, inte
implementerad – i systemet ligger den i applikationslagret, se
[05](05-losningsforslag-och-arkitektur.md).

## Avgränsningar för hela lösningen

| Utanför | Varför |
|---|---|
| Prediktionsmodellerna | Finns redan. Lösningen är ledet efter analysen. |
| Reservdelsbeställning och fakturering | Egna system, egen integration senare |
| Slutkundsportal | 🔶 Beror på kundens svar på fråga 9 |
| Offlineläge i verkstaden | Önskvärt, men inte MVP |

## Risker

| Risk | Konsekvens | Hantering |
|---|---|---|
| **Återförsäljarna använder inte systemet** | Hela slingan bryts, utfall saknas | Integrera mot deras DMS i stället för att kräva dubbel inmatning (🔶 fråga 7). Mät andel råd med utfall som adoptionsnyckeltal. |
| **För många falska larm** | Nätverket slutar lita på råden | Visa träffsäkerhet per signaltyp och stäng av signaler under tröskel |
| **Motorregistret saknar koppling motor → verkstad** | Råd hamnar i "Ej tilldelat" | Kö hos regionkontoret plus manuellt val, redan i MVP |
| **Dataskydd över landsgränser** | Juridiskt hinder | Dataminimering, behörighet per verkstad, 🔶 fråga 8 |
| **Språk** | Teknikern läser inte svenska | Svenska och engelska i MVP, NFR-4 |

## Nästa steg

1. **Fyll i kundens svar** i [03](03-kundfragor-och-svar.md) och rätta alla 🔶
   i övriga dokument.
2. **Gå igenom prototypen med kunden**, helst med en riktig serviceplanerare
   i rummet, inte bara med analytikerna.
3. **Bekräfta volymerna** (fråga 3) – de avgör om monoliten i
   [05](05-losningsforslag-och-arkitektur.md) håller.
4. **Starta sprint 1** enligt leveransplanen: domänmodell och statusmaskin,
   med regeln "inget utfall → inte Åtgärdat" täckt av enhetstest.
