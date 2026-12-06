# 04 – Krav, user stories och acceptanskriterier

Arbetsnamn på lösningen: **Serviceråd** (eng. *Service Advisory*).

## Personas

| Persona | Roll | Sitter | Behov i en mening |
|---|---|---|---|
| **Sam** | Analytiker drifttid, Volvo Penta | Göteborg | Vill veta om rådet följdes, om felet fanns, och om rådet var rätt – annars kan analysen inte bli bättre |
| **Rikard** | Serviceplanerare, återförsäljare | Verkstad, regionalt | Vill veta vad som ska göras och på vilken motor, och kunna fördela jobbet till en tekniker |
| **Tina** | Tekniker | Vid motorn | Vill ha sitt uppdrag och underlaget i handen, och snabbt kunna rapportera vad hon hittade |
| **Markus** | Eftermarknadschef, Volvo Penta region | Göteborg | Vill se att nätverket svarar, och kunna visa effekten på drifttid |

Sam är kunden som mejlade. De tre övriga är härledda ur hans beskrivning av
flödet – han nämner återförsäljaren och teknikern uttryckligen.

## Epics

| ID | Epic | Löser | Ur kundens mejl |
|---|---|---|---|
| E1 | Skapa och publicera serviceråd | P1 | *"Vi vill ha ett ställe"* |
| E2 | Routing till rätt återförsäljare | P2 | *"skickas till rätt återförsäljare"* |
| E3 | Inkorg, kvittens och fördelning till tekniker | P3, P4 | *"fördelas till en tekniker"* · *"Gjorde de det?"* |
| E4 | Registrera utfall | P5 | *"Hittade de något?"* |
| E5 | Återkoppling till analysen | P6 | *"Var rådet rätt?"* |
| E6 | Överblick och uppföljning | P7 | 🔶 vår utökning, inte Sams krav |
| E7 | Behörighet, säkerhet och spårbarhet | – | Förutsättning, inte tillval |

## User stories

Prioritet enligt MoSCoW. **M** = Must (MVP), **S** = Should, **C** = Could.

### E1 – Skapa och publicera serviceråd

**US-01 (M)** – Som analytiker vill jag skapa ett serviceråd kopplat till ett
motorserienummer, så att rådet hör ihop med en specifik motor och inte en
lös beskrivning.
- [ ] Serienummer är obligatoriskt och valideras mot motorregistret
- [ ] Ogiltigt serienummer ger felmeddelande, rådet sparas inte
- [ ] Motorns modell, kund och driftstimmar hämtas och visas automatiskt

**US-02 (M)** – Som analytiker vill jag ange prioritet, iakttagelse,
rekommenderad åtgärd och svarsdeadline, så att verkstaden kan agera utan att
ringa tillbaka.
- [ ] Prioritet väljs bland Akut / Hög / Planerad
- [ ] Varje prioritet har en förifylld deadline (🔶 Akut 24 h, Hög 7 dygn, Planerad = nästa service)
- [ ] Rekommenderad åtgärd är obligatorisk fritext med minst 20 tecken
- [ ] Rådet kan sparas som utkast innan det publiceras

**US-03 (S)** – Som analytiker vill jag bifoga mätdata eller en graf som
underlag, så att teknikern ser vad jag ser.
- [ ] Minst en mätserie kan bifogas per råd
- [ ] Underlaget visas för mottagaren utan separat inloggning

### E2 – Routing

**US-04 (M)** – Som analytiker vill jag att rådet automatiskt går till den
återförsäljare som ansvarar för motorn, så att jag inte behöver leta upp rätt
kontaktväg.
- [ ] Ansvarig återförsäljare härleds ur motorregistret
- [ ] Saknas koppling markeras rådet "Ej tilldelat" och hamnar i en kö hos regionkontoret
- [ ] Analytikern kan manuellt åsidosätta mottagaren, med loggad orsak

### E3 – Inkorg, kvittens och fördelning

**US-05 (M)** – Som serviceplanerare vill jag se alla öppna serviceråd för
mina motorer i en inkorg sorterad på prioritet och deadline, så att jag ser
vad som brinner.
- [ ] Inkorgen visar bara råd för egna motorer
- [ ] Standardsortering: Akut först, därefter närmast deadline
- [ ] Filter på status, prioritet och kund

**US-06 (M)** – Som serviceplanerare vill jag kvittera att jag tagit emot ett
råd, så att Volvo Penta vet att det är omhändertaget.
- [ ] Statusflöde: Nytt → Mottaget → Inbokat → Åtgärdat, eller → Avvisat
- [ ] Avvisat kräver orsak
- [ ] Varje statusändring loggas med användare och tidpunkt

**US-15 (M)** – Som serviceplanerare vill jag fördela rådet till en namngiven
tekniker när jag bokar in besöket, så att det är bestämt vem som ska göra
jobbet och inte bara vilken verkstad.

> Tillagd efter kundens mejl: *"där de fördelas till en tekniker"*. ID:t ligger
> sist eftersom kravet kom efter att backloggen skrivits – se
> [AI-loggen](ai-logg.md).

- [ ] `Inbokat` kräver **både** datum och tilldelad tekniker – går inte att sätta med bara ett av dem
- [ ] Teknikern väljs bland verkstadens egna tekniker
- [ ] Teknikern ser sina tilldelade råd i en egen vy, "Mina uppdrag"
- [ ] Tilldelningen syns för analytikern och i händelseloggen
- [ ] Tilldelningen kan ändras, med loggad ändring

**US-07 (S)** – Som serviceplanerare vill jag få notis vid nytt akut råd, så
att det inte ligger oläst.
- [ ] Notis via e-post vid Akut
- [ ] Påminnelse när halva svarstiden gått
- [ ] Eskalering till regionkontoret när deadline passerats

### E4 – Utfall

**US-08 (M)** – Som tekniker vill jag registrera vad jag hittade och vad jag
gjorde, så att det går att se om rådet var rätt.
- [ ] Obligatoriskt: fel bekräftat Ja / Nej / Delvis
- [ ] Valfritt: utbytta artikelnummer, arbetade timmar, fritextkommentar
- [ ] Rådet kan inte sättas Åtgärdat utan registrerat utfall

**US-09 (C)** – Som tekniker vill jag kunna bifoga foto från verkstaden, så
att slitage och skada dokumenteras.
- [ ] Minst ett foto per utfall
- [ ] Fungerar från mobil

### E5 – Återkoppling till analysen

**US-10 (M)** – Som analytiker vill jag se utfallet på mina egna råd, så att
jag vet om signalen stämde.
- [ ] Utfall syns på rådet med datum och vem som registrerade det
- [ ] Vy "mina råd" med utfallsstatus

**US-11 (S)** – Som analytiker vill jag se träffsäkerhet per signaltyp och
motormodell, så att jag kan förbättra eller stänga av en dålig signal.
- [ ] Träffsäkerhet = bekräftade fel / råd med registrerat utfall
- [ ] Grupperbart på signaltyp och modell
- [ ] Signaltyper med färre än 🔶 10 utfall markeras som statistiskt osäkra

### E6 – Överblick

**US-12 (S)** – Som eftermarknadschef vill jag se öppna råd, försenade råd och
svarstid per återförsäljare, så att jag kan följa upp nätverket.
- [ ] Nyckeltal: öppna, försenade, median svarstid
- [ ] Nedbrytning per region och återförsäljare
- [ ] Exportbart (CSV)

### E7 – Säkerhet och spårbarhet

**US-13 (M)** – Som systemägare vill jag att varje användare bara ser data de
har rätt till, så att kunduppgifter inte läcker mellan återförsäljare.
- [ ] Roller: Analytiker, Återförsäljare, Tekniker, Regionkontor, Admin
- [ ] En återförsäljare kan inte nå ett råd för en annan återförsäljares motor (verifieras med test)
- [ ] Nekad åtkomst loggas

**US-14 (M)** – Som systemägare vill jag ha en oföränderlig händelselogg per
serviceråd, så att det går att visa vem som gjorde vad och när.
- [ ] Alla statusändringar, tilldelningar och utfall loggas
- [ ] Loggen kan inte redigeras i gränssnittet

## Spårbarhet mot kundens mejl

Varje rad i mejlet ska ha ett kort. Inget kort ska sakna rad.

| Kundens ord | Stories |
|---|---|
| *"ett ställe"* | US-01, US-02, US-05 |
| *"skickas till rätt återförsäljare"* | US-04 |
| *"fördelas till en tekniker"* | **US-15** |
| *"Gjorde de det?"* | US-06, US-14 |
| *"Hittade de något?"* | US-08, US-09 |
| *"Var rådet rätt?"* · *"bli bättre på att förutse fel"* | US-10, US-11 |
| 🔶 ingen motsvarighet i mejlet | US-07, US-12 – våra utökningar, därför Should |

## Icke-funktionella krav

| ID | Krav | Nivå |
|---|---|---|
| NFR-1 | Inkorgen laddar inom 2 s vid 10 000 öppna råd | Must |
| NFR-2 | Tillgänglighet 99,5 % under kontorstid i berörda regioner | Should |
| NFR-3 | Gränssnittet fungerar på mobil – teknikern står vid motorn | Must |
| NFR-4 | Flerspråkigt (svenska, engelska först) | Should |
| NFR-5 | Inloggning via företagets identitetslösning (Entra ID), inga egna lösenord | Must |
| NFR-6 | Personuppgifter och kunddata minimeras och gallras enligt gallringsregler | Must |
| NFR-7 | All åtkomst över TLS, data krypterad i vila | Must |

## Definition of Done

Ett kort är klart när: koden är granskad och mergad, acceptanskriterierna är
uppfyllda, enhetstester finns för affärslogiken, den nya funktionen syns i
prototypen eller gränssnittet, och kortet är kopplat till en commit.
