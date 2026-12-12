# Säkerhetsgenomgång

En egen genomgång av den driftsatta appen med curl-metoden från vecka 3:
50 kontroller i [`granskning.sh`](granskning.sh), körda mot den avbildning som
driftsätts. Skriptet gör inga ändringar och kräver ingen åtkomst utöver
demokontona.

```bash
bash docs/sakerhet/granskning.sh https://inlammningusecase.onrender.com
bash docs/sakerhet/granskning.sh http://localhost:8080     # samma avbildning
```

Varje kontroll skriver ut förväntat och faktiskt värde. Ett skript som bara
säger *OK* är ett skript man slutar läsa.

## Vad genomgången letar efter

Hotet i det här systemet är inte i första hand en utomstående angripare. Det är
**en inloggad användare med legitim åtkomst som sträcker sig för långt** – en
tillverkare och ett nätverk av fristående återförsäljare delar samma system,
och varje verkstad ska bara se sina egna motorer (svar 8). Genomgången är
därför byggd kring missbruksberättelserna MB-1–MB-7 i
[04](../04-user-stories.md#missbruksberättelser), inte kring en generisk
checklista.

| # | Område | Antal | Frågan som ställs |
|---|---|---|---|
| 1 | Utan inloggning | 9 | Lämnar någon endpoint ut data utan token? |
| 2 | Inloggningen | 4 | Skiljer svaret på okänt konto och fel lösenord? |
| 3 | Rollgränserna | 6 | Kan en roll göra något som hör till en annan? |
| 4 | Radfiltret | 6 | Kan samma roll läsa någon annans rader? |
| 5 | Token | 3 | Går behörigheten att skriva om i webbläsaren? |
| 6 | Kroppen och query | 3 | Går rollen att skicka med i anropet? |
| 7 | Metoder och rutter | 5 | Finns det vägar som inte ska finnas? |
| 8 | Filer | 7 | Går konfiguration, binärer eller databasen att hämta? |
| 9 | CORS | 1 | Får en främmande sida läsa svaren? |
| 10 | Svarshuvuden | 5 | Finns de huvuden webbläsaren behöver? |
| 11 | Tak för försök | 1 | Går lösenord att gissa hur många gånger som helst? |

## Vad som hittades

Tre fynd. Inget av dem i behörighetsmodellen – den delen är byggd med
integrationstester från början, och genomgången bekräftade det snarare än
hittade hål. Fynden låg där det inte fanns några tester, vilket säger något om
var man ska leta.

### 1. Inga säkerhetshuvuden alls · **lagat**

`X-Content-Type-Options`, `X-Frame-Options`, `Content-Security-Policy` och
`Referrer-Policy` saknades helt.

**Varför det hade betydelse.** Referrer-huvudet är det som bet: serviceråden har
råd-ID i adressen, och utan `Referrer-Policy` följer det med som `Referer` till
varje extern länk någon klickar på. Utan `X-Frame-Options` eller
`frame-ancestors` går appen att lägga i en osynlig ram på en annan sida, och
utan `nosniff` kan en felmärkt fil tolkas som skript.

**Åtgärd.** [`SecurityHeaders.cs`](../../InlammningUseCase/Common/SecurityHeaders.cs)
sätter alla fyra. Innehållspolicyn är stram för att den **kan** vara det: appen
laddar ingenting utifrån, klienten bygger till en egen skriptfil och en egen
stilmall, och det finns inga inline-stilar i koden. Därför behövs varken
`unsafe-inline` eller `unsafe-eval` – och ett test kontrollerar att de inte
smyger in igen.

**Varför de saknades.** Ingenting går sönder utan dem. Ett huvud som inte finns
syns inte i gränssnittet, faller inte i något test och märks inte i en
demonstration. Det är hela förklaringen, och den gäller nästa gång också.

### 2. `Server: Kestrel` i varje svar · **lagat**

Huvudet säger vilken serverprogramvara som ska letas upp i en
sårbarhetsdatabas, och gör ingen nytta för någon som ska använda API:t.
Avstängt med `AddServerHeader = false`.

Det är inte ett hål, det är en upplysning vi inte behöver lämna. Det enda
argumentet för att inte laga det vore att åtgärden kostade något.

### 3. HSTS-huvudet satt i koden men borta ur svaret · **lagat**

Det här är det fynd som var värt mest, eftersom det såg rätt ut i koden.

`UseHsts()` sätter bara sitt huvud på begäranden som middlewaren anser vara
HTTPS. Render avslutar TLS och skickar vidare över **http** internt, så appen
såg varje begäran som okrypterad och hoppade tyst över huvudet. Skyddet fanns
i koden men inte i svaret.

**Åtgärd.** `UseForwardedHeaders()` med `X-Forwarded-Proto`, före allt annat i
pipelinen. `KnownProxies` töms, eftersom plattformens proxy-adress inte är känd
i förväg – det är försvarbart här eftersom plattformen är enda vägen in, och
det står utskrivet i koden som ett beslut och inte som en slump.

**Lärdomen:** att en rad finns i `Program.cs` betyder inte att den gör något.
Det var curl som visade det, inte kodläsningen.

## Vad som höll

Värt att skriva ut, eftersom det är lätt att bara rapportera fynd:

- **Radfiltret höll över verkstadsgräns.** Stockholmschefen får `403` med **tom
  svarskropp** på Göteborgs råd – ingen motormodell, inget kundnamn, inte ens i
  ett felmeddelande. Samma sak på händelseloggen och på kvittensen.
- **Rollerna höll.** Verkstadschefen kan inte skapa råd, teknikern kan inte
  läsa inkorgen, regionkontoret kan inte registrera utfall.
- **Behörigheten går inte att skicka med.** En `role` eller ett `dealerId` i
  kroppen eller i query ändrar ingenting – värdena läses ur tokens claims, och
  genomgången bekräftar att de inte läses någon annanstans ifrån.
- **Token håller.** Manipulerad signatur och `alg=none` ger båda `401`.
- **Inga `PUT` eller `DELETE`** på utfall eller händelser (MB-7).
- **Ingen `Access-Control-Allow-Origin`** för en främmande origin. CORS finns
  bara i utvecklingsmiljön, och i drift är det samma origin.
- **Konfiguration, binärer och databasfilen lämnas inte ut.**

## En miss i själva granskningen

Den första versionen av skriptet rapporterade sju falska fynd i avsnitt 8: den
förväntade sig `text/html` på `/appsettings.json` och fick ett tomt svar.

Appen hade rätt. `MapFallbackToFile` hoppar över sökvägar som ser ut som filer,
så `/appsettings.json` ger `404` **utan** att nå klientens reservväg – alltså
ett bättre svar än det jag förväntade mig. Kontrollen är omskriven och godtar
nu båda korrekta utfallen, och tittar dessutom på innehållet: det som vore ett
riktigt fynd är en svarskropp som liknar den riktiga filen.

Det är värt att nämna av samma skäl som fynden: **ett granskningsskript är kod
och kan ha fel**, och ett skript som larmar fel är ett skript man slutar lita
på.

## Vad som inte är täckt

- **Ingen lasttest och inget DoS-skydd.** Taket för inloggningsförsök gäller
  inloggningen, inte API:t i stort. Kunden anger ca 200 råd per månad (svar 3),
  så det är inte dagens problem – men det är inte prövat.
- **Ingen granskning av beroendekedjan utöver `dotnet list --vulnerable` och
  `npm audit`**, som båda körs i CI och faller på fynd. Det var så den
  transitiva `Microsoft.Bcl.Cryptography` 10.0.2 med GHSA-jhxf-6qff-p2jg
  hittades.
- **Ingen penetrationstestning av plattformen.** TLS, certifikat och nätverk är
  Renders ansvar, inte appens.
- **Data Protection-nycklarna ligger i containern** och försvinner vid omstart.
  Appen använder dem inte för något som behöver överleva en omstart – token är
  signerad med `Jwt__Key`, som är satt i plattformens konfiguration – men
  varningen står i loggen och är värd att känna till.

## Resultat

Körd mot **https://inlammningusecase.onrender.com** 2026-12-12:

```
OK: 50    FEL: 0
```

Identiskt med körningen mot den lokalt byggda avbildningen, vilket är hela
poängen med att driftsätta den avbildning som testas.

### Och det fynd som bara gick att verifiera i drift

HSTS-fyndet (nummer 3 ovan) går per definition inte att bekräfta lokalt: felet
uppstod för att Render avslutar TLS och skickar vidare över http, och den
situationen finns inte i en container på den egna maskinen.

Efter `UseForwardedHeaders()` svarar den driftsatta appen:

```
strict-transport-security: max-age=2592000
content-security-policy: default-src 'self'; script-src 'self'; style-src 'self'; …
referrer-policy: no-referrer
x-content-type-options: nosniff
x-frame-options: DENY
```

`Server`-huvudet kommer nu från Renders edge (`cloudflare`) och inte från
Kestrel – vårt eget huvud är borta, vilket var avsikten.
