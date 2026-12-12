# Manus för demovideon

Max fem minuter. Kravet är **huvudflödet för varje roll** och **minst en
missbruksberättelse som nekas**. Manuset nedan gör båda och slutar på 4:40, med
tjugo sekunders marginal.

## Innan du spelar in

1. Öppna den driftsatta appen och **logga ut**, så att videon börjar på
   inloggningsvyn.
2. Ha den här sidan bredvid, inte i bild.
3. Lösenordet `Demo!1234` är påhittat och finns bara i seeddatan – det är helt i
   sin ordning att det syns i bild.
4. Öppna en andra flik på teknikervyn i mobilbredd (smalt fönster räcker), så
   att steg 4 inte kräver att du ändrar fönsterstorlek medan du pratar.

Spela in i ett tag om du kan. Ett klipp mitt i flödet gör att tittaren inte vet
om statusen ändrades av systemet eller av dig.

---

## 0:00–0:25 · Vad problemet är

> *"Sam är analytiker på Volvo Penta. Han ser i motordata när en motor är på väg
> mot ett fel och skickar ett serviceråd till återförsäljaren. Sedan hör han
> ofta ingenting. Gjorde de det? Hittade de något? Var rådet rätt?*
>
> *Det här är lösningen: ett ställe där rådet når rätt verkstad, fördelas till
> en namngiven tekniker, och kommer tillbaka med ett utfall."*

Visa inloggningsvyn. Peka på testkontona.

> *"Fyra roller, fyra inloggningar. Rollen avgör vad man får göra, och ett
> radfilter i applikationslagret avgör vilka rader man får göra det på."*

---

## 0:25–1:15 · Analytikern skapar rådet

Logga in som **`sam@volvopenta.example`**.

1. **Mina serviceråd.** Peka på *Väntar på svar* och *Besvarade*.
   > *"Den översta gruppen är Sams problem, gjort räknebart."*
2. Peka på **Återsänt – kräver din åtgärd**.
   > *"Och ett returnerat råd är inte stängt. Vi kommer tillbaka till det."*
3. **Nytt serviceråd.** Skriv `VP-DEMO-GBG`.
   > *"Serienumret valideras medan jag skriver. Motortyp, segment, drifttimmar
   > och ansvarig verkstad hämtas med motorn – och går inte att skriva i."*
4. Skriv ett **för kort** underlag, försök publicera.
   > *"Beskrivningen måste vara minst tjugo tecken. Den regeln finns för att
   > verkstaden inte får se rådatan – beskrivningen är hela överföringen."*
5. Välj rådtyp **Kontroll** och prioritet **Hög**. Peka på förfallodatumet.
   > *"Förfallodatumet följer av prioriteten – 72 timmar för hög. Det är inget
   > inmatningsfält. Vill jag ha en annan tidsgräns byter jag prioritet."*
6. Fyll i en riktig beskrivning. **Publicera.**

---

## 1:15–2:00 · Verkstadschefen tar emot och fördelar

Logga ut, logga in som **`chef.goteborg@nordmarin.example`**.

1. **Inkorgen.** Peka på de tre talen.
   > *"Öppna, försenade – och utan tekniker. Det sista är ett eget tal, för att
   > ett råd som bara nått en verkstad och inte en person är hela problemet."*
2. Hitta rådet från steg ett. **Kvittera mottaget.**
3. **Boka in och fördela.** Peka på underlaget.
   > *"Här finns ingen mätserie. Kunden drog gränsen vid beskrivningen, så
   > rådatan finns inte i den här vyn – den är inte gråad ut, den finns inte."*
4. Välj **bara ett datum**, ingen tekniker. **Spara.**
   > *"Ett inbokat råd måste ha en tilldelad tekniker. Den regeln ligger i
   > statusmaskinen, inte i formuläret – samma anrop direkt mot API:t nekas
   > likadant."*
5. Välj **Tina Ek** och ett datum. **Spara.** Status blir `Inbokat`.

---

## 2:00–2:45 · Teknikern rapporterar utfallet

Byt till den smala fliken. Logga in som **`tina@nordmarin.example`**.

1. **Mina uppdrag.**
   > *"Tinas egna uppdrag, inte verkstadens inkorg. Vyn är ritad för mobil –
   > teknikern står vid motorn."*
2. **Registrera utfall.** Tryck **Spara** utan att välja något.
   > *"Tre uppgifter, alla obligatoriska: vilket utfall, vad som gjordes, och
   > hur lång tid det tog. Kundens krav, och inget fält för artikelnummer."*
3. Peka på de tre valen.
   > *"Fel bekräftat, Inget fel hittat, Kunde inte utföra. De ser likadana ut,
   > med flit – ett negativt utfall är ett svar, inte ett misslyckande."*
4. Välj **Fel bekräftat**, fyll i arbete och timmar. **Spara.**

---

## 2:45–3:20 · Tillbaka till analytikern: slingan sluts

Logga in som **`sam@volvopenta.example`** igen.

1. Rådet har flyttat från *Väntar på svar* till **Besvarade**.
2. Fäll ut det. Visa utfallet och **händelseloggen**.
   > *"Vem som gjorde vad och när. Det finns ingen knapp för att redigera eller
   > radera en händelse – och det är inte en utelämnad funktion, API:t har ingen
   > PUT eller DELETE på händelser."*
3. **Träffsäkerhet.**
   > *"Kundens två nyckeltal. Andelen råd som får ett utfall står först, mot
   > baslinjen ungefär vart tredje råd. En träffsäkerhet räknad på en tredjedel
   > av råden mäter ingenting – det är precis nuläget."*
   >
   > *"Kunde inte utföra redovisas, men räknas varken i täljaren eller nämnaren.
   > Och grupper med för få mätpunkter står inom parentes – få mätpunkter ska se
   > osäkra ut."*

---

## 3:20–3:50 · Returflödet och regionkontoret

1. Som Sam: öppna det **återsända** rådet, läs verkstadens kommentar, välj
   **Routa om** och peka ut en annan verkstad.
   > *"Samma ID, samma historik. Rådet stängs inte – det byter adress."*
2. Logga in som **`region.norden@volvopenta.example`**. **Uppföljning.**
   > *"Regionkontoret ser sina verkstäder, med returer som egen kolumn – så går
   > en motor med fel verkstadskoppling att hitta och rätta i grunddata."*

---

## 3:50–4:40 · Missbruksberättelsen som nekas

**Det här är den del som måste finnas med.** Gör den långsamt.

Visa en terminal. Två konton, samma roll, olika verkstäder.

```bash
# Verkstadschefen i Göteborg hämtar ett råd-ID ur sin egen inkorg
GBG=$(curl -s -X POST https://inlammningusecase.onrender.com/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"chef.goteborg@nordmarin.example","password":"Demo!1234"}' \
  | sed -E 's/.*"token":"([^"]+)".*/\1/')

RAD=$(curl -s https://inlammningusecase.onrender.com/api/advisories/inbox \
  -H "Authorization: Bearer $GBG" | sed -E 's/^\[\{"id":"([^"]+)".*/\1/')

# Samma råd, läst av verkstadschefen i Stockholm
STO=$(curl -s -X POST https://inlammningusecase.onrender.com/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"chef.stockholm@hamnverkstaden.example","password":"Demo!1234"}' \
  | sed -E 's/.*"token":"([^"]+)".*/\1/')

curl -i https://inlammningusecase.onrender.com/api/advisories/$RAD -H "Authorization: Bearer $STO"
```

> *"MB-2: en återförsäljare som läser en annan verkstads råd. Stockholmschefen
> har ett giltigt konto, rätt roll och ett råd-ID som finns.*
>
> ***403, och en tom svarskropp.*** *Inte motormodellen, inte kundnamnet, inte
> ens i ett felmeddelande. Och inte 404 – ett 404 hade krävt att vi först slår
> upp om rådet finns, vilket är exakt det uppslaget som inte ska göras.*
>
> *Kontrollen ligger i applikationslagret, inte i gränssnittet. Det är därför
> den gäller här, i ett anrop som aldrig gått genom appen."*

Om tiden räcker, lägg till en andra på samma skärm:

```bash
# MB-1: verkstadschefen skapar ett eget serviceråd
curl -i -X POST https://inlammningusecase.onrender.com/api/advisories \
  -H "Authorization: Bearer $GBG" -H 'Content-Type: application/json' \
  -d '{"engineSerial":"VP-DEMO-GBG","signalType":"Oljetryck",
       "advisoryType":"Kontroll","priority":"Hög",
       "observation":"Ett rad som chefen skapar sjalv, vilket inte ar chefens roll."}'
```

> *"Och MB-1: samma chef försöker skapa ett eget råd. Också 403 – rollkravet
> sitter på endpointen."*

---

## Avslutning, om det finns sekunder kvar

> *"Sju missbruksberättelser har varsitt integrationstest, och
> behörighetsgenomgången med curl är 50 kontroller som körs mot den driftsatta
> appen. 117 tester, grön CI, och driftsättningen sker från GitHub Actions efter
> att testerna är gröna – inte före."*

---

## Checklista innan du laddar upp

- [ ] Under fem minuter
- [ ] Alla fyra roller har visat sitt huvudflöde
- [ ] Minst en missbruksberättelse nekas, synligt, med statuskoden i bild
- [ ] Ljudet går att höra
- [ ] Inga riktiga personuppgifter, bara seeddata
- [ ] Länken går att öppna utan inloggning hos den som rättar
