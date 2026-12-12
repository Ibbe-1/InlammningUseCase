# Reflektion

Del B, december 2026. Ensamt arbete.

## De designbeslut som bar lösningen

### 1. Status är en följd av en handling, aldrig ett värde någon sätter

Det finns ingen `PATCH /status` och ingen publik setter på `Advisory.Status`.
Vägen till `Inbokat` går genom `Assign`, vägen till `Åtgärdat` genom
`RegisterOutcome`, och det finns ingen annan väg.

Alternativet hade varit ett statusfält som gränssnittet uppdaterar, med
valideringen i formuläret. Det hade varit snabbare att bygga och hade fungerat
lika bra i en demonstration. Skillnaden syns först när någon anropar API:t utan
gränssnittet – och **MB-4 är precis det anropet**. Att regeln ligger i
statusmaskinen är det som gör att integrationstestet kan bevisa den.

Konsekvensen är att kundens tre viktigaste krav inte går att klicka förbi:
`Inbokat` kräver en namngiven tekniker, `Åtgärdat` kräver ett komplett utfall,
`Återsänt` kräver en kommentar. Frivilligt blir inte gjort, och det var hela
kundens problem.

### 2. Rollen avgör vad man får göra, radfiltret vilka rader man får göra det på

Två separata frågor, och att hålla isär dem var det beslut som gav mest.
Rollkravet ligger på endpointen (`RequireRole`), radfiltret i
applikationslagret (`AdvisoryAccess`). Ingen av dem ligger i gränssnittet.

Det prövades av verkligheten när jag skulle svara på: *får en tekniker läsa ett
råd på den egna verkstaden som inte är tilldelat hen?* Svaret blev ja – kundens
gräns går per återförsäljare (svar 8) – men **att få läsa är inte att få
rapportera**. Hade de två frågorna varit en enda hade jag fått välja mellan att
låsa teknikern för hårt eller släppa in hen för långt. Nu är AK-13.3 och
AK-13.7 två regler, och båda har varsitt test.

### 3. En avbildning, inte två

Klienten ligger i `wwwroot` bakom samma Kestrel som API:t. Det betyder att
klienten anropar `/api/...` relativt sig själv i både utveckling och drift, och
att det inte finns någon bas-URL som kan vara fel i en miljö.

Två containrar hade krävt CORS i drift, en miljöberoende adress i klientbygget
och en proxy framför – tre rörliga delar för att lösa ett problem vi slipper
ha. Priset är att klient och API driftsätts tillsammans och inte går att skala
var för sig. Med ca 200 råd per månad (svar 3) är det inget pris alls.

### 4. Tiden som ett beroende

`IClock` finns överallt där ett förfallodatum, en försening eller en låsning
beräknas. Det såg ut som ceremoni när det skrevs. Det är anledningen till att
en låsning på 15 minuter går att testa utan att vänta i 15 minuter, och till
att `IsOverdue` går att testa alls.

### 5. Dokumenten är specifikationen

Varje PR som ändrar en affärsregel uppdaterar dokumentationen i samma PR. CI
kontrollerar att varje länk till en fil i repot pekar på en fil som finns –
ett jobb som finns för att länkarna en gång pekade på gamla filnamn och ingen
såg det förrän någon klickade.

Det låter som pedanteri. Det är det som gör att kedjan *kundens ord → problem →
use case → story och AK → vy → endpoint* fortfarande går att följa efter åtta
PR:er, och att varje commit-meddelande kan referera ett acceptanskriterium.

## Vad kundsvaren ändrade

Räknat över alla svaren hade jag gissat fel eller för brett i **åtta fall av
elva**. Varje antagande var rimligt och märkt 🔶, men rimliga antaganden är inte
svar. De tre som ändrade mest:

**Svar 8 tog bort funktionen jag tyckte bäst om.** *"Återförsäljaren ser
motorns uppgifter och analytikerns beskrivning, inte rådatan."* US-03 – att
bifoga mätserien så att teknikern ser vad analytikern ser – är ute ur MVP.
Argumentet var bra. Kunden drar gränsen någon annanstans.

Följden är större än att en story ströks: **beskrivningen är nu hela
överföringen** till verkstaden. Det gör 20-teckenregeln i AK-02.5 till den
viktigaste designregeln i hela lösningen, och den regeln hade jag innan lagt på
fel fält – på *rekommenderad åtgärd*, som visade sig vara min utökning och inte
kundens krav.

**Svar 2 vände på en terminal status.** Jag hade `Avvisat` som slutpunkt. Kunden
beskrev något annat: *"Hamnar ett råd fel skickar chefen tillbaka det till
analytikern med en kommentar."* Ett återsänt råd är **inte stängt** – det byter
adress, behåller sitt ID, sin historik och sin mätserie, och kan routas om.
US-16 tillkom, och kön `Ej tilldelat` försvann eftersom varje motor har exakt
en verkstad.

**Svar 10 flyttade en story från Should till Must.** De två nyckeltalen är
kundens egen definition av om lösningen var värd att bygga. En sådan story kan
inte ligga i sprint 4 som ett tillval, och jag hade lagt den där.

Dessutom: **svar 5 visade att jag gissat tre gånger för kort** på tidsgränserna
(72 / 336 / 720 timmar mot mina 24 / 72 / 168), och **svar 6 att jag haft fel om
vad som ska vara obligatoriskt** – jag hade ett tvingande fält och tre valfria,
med argumentet att fler tvång ger färre rapporter. Kunden kräver tre.

## Avvägningarna

| Val | Vad det kostade | Varför ändå |
|---|---|---|
| **SQLite** i stället för PostgreSQL | Ingen beständig disk på Renders gratisnivå – databasen seedas om vid omstart | `dotnet run` och `dotnet test` fungerar utan databasserver, och integrationstesterna körs mot en **riktig relationsdatabas** i minnet i stället för mot en in-memory-provider som inte beter sig som en databas. Provider-bytet är en rad plus en migrering |
| **403 med tom svarskropp**, inte 404 | En angripare får veta att ID:t finns | Ett `404` på en resurs man inte får se kräver att man först slår upp om den finns – alltså exakt det uppslag som inte ska göras. Tom kropp lämnar inget innehåll, och ID:t i sig är inte hemligt |
| **`Kunde inte utföra` utanför träffsäkerhetens nämnare** | Talet blir vänligare mot analysen än det kunde vara | Raden innehåller ingen bedömning av signalen. Att räkna den som ett missat fel hade straffat analysen för något som hände i verkstaden. 🔶 Vårt beslut, inte kundens – och vyn skriver ut det |
| **Flera stories per PR** i tre av åtta PR:er | Svagare spårbarhet än en PR per story | Vyerna länkar till varandra. Delade jag inkorgen och fördelningen i två PR:er hade den ena haft en död länk tills nästa merge. Varje story har fortfarande en mergad PR att peka på |
| **Tak för inloggningsförsök per e-postadress**, inte per IP | En angripare med många adresser bromsas inte | Per IP hade varit lätt att gå runt med en proxypool, och hade dessutom låst ut en hel verkstad bakom samma utgående adress. Per adress skyddar kontot, som är det som ska skyddas |
| **Ingen notisfunktion (US-07)** | Verkstaden måste titta i inkorgen själv | Det är vår utökning, inte kundens krav, och den konkurrerade med de två nyckeltalen som kunden faktiskt bad om |

## Vad jag skulle göra annorlunda

**Fråga tidigare.** Åtta av elva antaganden var fel, och alla elva gick att
fråga om på en kvart. Jag byggde en hel prototyp på gissningar som jag sedan
fick rita om. 🔶-märkningen var rätt instinkt men fel slutsats: ett märkt
antagande är fortfarande ett antagande.

**Skriva säkerhetsgenomgången först.** Behörighetsmodellen hade
integrationstester från början och höll i alla 28 kontroller. Fynden låg där
det inte fanns tester: svarshuvudena, serverhuvudet, HSTS som var satt i koden
men inte i svaret. Hade curl-sveget funnits från dag ett hade de tre funnits
från dag ett.

**Räkna med att en rad i `Program.cs` inte gör något.** `UseHsts()` såg rätt ut
och gjorde ingenting bakom Renders proxy. Det var curl som visade det, inte
kodläsningen – och det är det jag tar med mig mest från hela uppgiften.

## Nästa version

I ordning efter vad kunden får ut av det:

1. **Notiser vid nytt råd med hög prioritet (US-07).** Taket för hur högt
   svarsfrekvensen kan nå sätts i dag av att någon måste titta i inkorgen.
2. **PostgreSQL med beständig lagring.** Databasen ska inte seedas om vid en
   omstart. Provider-bytet är litet, migreringarna finns redan.
3. **Refresh tokens som roteras.** Token lever i åtta timmar i dag, vilket är
   för länge för en stulen token och för kort för en arbetsdag. Det är den andra
   halvan av veckans fönster, och den som återstår.
4. **Svara på följdfrågorna 11, 13, 15, 16 och 17.** Den som ändrar mest är
   **15**: räknas en kurerad mätserie som rådata eller som del av
   beskrivningen? Blir svaret det senare kommer US-03 och diagrammet tillbaka –
   och funktionen ligger isolerad på ett ställe just därför.
5. **Mäta de två nyckeltalen över tid**, inte bara som ett nuläge. Kunden vill
   veta om det blir bättre, och ett tal utan en tidsaxel svarar inte på det.
6. **DMS-integration**, när kunden vill det. Svar 7 tog bort den ur v1 och
   därmed vår motåtgärd mot den största risken: att verkstaden inte orkar
   rapportera. Just nu står hastigheten i utfallsformuläret ensam för det
   skyddet.
