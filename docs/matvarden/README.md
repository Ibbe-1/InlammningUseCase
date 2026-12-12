# De två måtten, uppmätta

Kundens två nyckeltal ur svar 10, mätta på en körande installation med
[`mat.sh`](mat.sh). Talen räknas av API:t – skriptet loggar bara in och läser
`/api/analytics/accuracy`.

```bash
bash docs/matvarden/mat.sh https://inlammningusecase.onrender.com
bash docs/matvarden/mat.sh http://localhost:8080     # samma avbildning
```

## Måtten och var de kommer ifrån

| | Mått | Definition | Baslinje |
|---|---|---|---|
| **1** | Andel råd som får ett utfall | råd med registrerat utfall ÷ **publicerade** råd | ca **33 %** (svar 1: *"vi får svar på ungefär vart tredje råd"*) |
| **2** | Träffsäkerhet per typ av råd | `Fel bekräftat` ÷ (`Fel bekräftat` + `Inget fel hittat`) | ingen – kunden har aldrig kunnat mäta den |

Två avgränsningar som styr talen:

- **Utkast räknas inte.** Ett utkast har aldrig nått någon verkstad, och utan
  den regeln skulle svarsfrekvensen sjunka av att analytikern förbereder ett
  råd. (Ett eget test bevakar det.)
- **`Kunde inte utföra` ligger utanför träffsäkerhetens nämnare.** Raden
  innehåller ingen bedömning av signalen. 🔶 Vårt beslut, inte kundens
  (följdfråga 16).

Mått 2 har ingen baslinje, och det är själva poängen: kunden har inte kunnat
mäta träffsäkerhet alls, eftersom utfallen inte kommit tillbaka. Det är därför
mått 1 står först i varje vy – **en träffsäkerhet räknad på en tredjedel av
råden mäter ingenting**, och det är precis nuläget.

## Mätningen

Mätt **2026-12-12 kl. 20:08 UTC mot https://inlammningusecase.onrender.com** –
den driftsatta appen, inte en lokal körning. Samma skript körs lokalt mot samma
avbildning och ger samma tal, vilket är hela poängen med att driftsätta den
avbildning som testas.

Underlaget är seeddatan, som är konstruerad för att likna nuläget: få utfall,
och inte bara positiva.

### Utgångsläge

| Urval | Publicerade | Med utfall | **Mått 1** |
|---|---|---|---|
| Regionkontor Norden | 7 | 3 | **43 %** |
| Analytiker Sam | 5 | 1 | **20 %** |
| Analytiker Maja | 3 | 2 | **67 %** |

Sam ligger **under** baslinjen och Maja över. Det är avsiktligt i seeddatan:
ett tal som ligger prydligt på 33 % för alla hade sett ut som en siffra man
skrivit in, inte som en man räknat fram.

### Efter att ett råd gick hela vägen

För att visa att talet rör sig på riktigt, och inte är ett värde som räknats ut
en gång, kördes **hela slingan mot drift** – inte mot en testdatabas:

| Steg | Anrop | Som | Svar |
|---|---|---|---|
| 1 | `POST /api/advisories` | Sam | `200` |
| 2 | `POST /api/advisories/{id}/publish` | Sam | `200` |
| 3 | `POST /api/advisories/{id}/acknowledge` | Chefen i Göteborg | `200` |
| 4 | `POST /api/advisories/{id}/assign` | Chefen i Göteborg | `200` |
| 5 | `POST /api/advisories/{id}/outcome` | Tomas | `200` |

Rådet gällde `VP-DEMO-GBG`, signaltyp *Oljetryck*, rådtyp `Kontroll`, prioritet
`Medel`, och utfallet blev `Inget fel hittat` på 1,5 timmar.

| Urval | Mått 1 före | Mått 1 efter |
|---|---|---|
| Analytiker Sam | 20 % (1 av 5) | **33 %** (2 av 6) |
| Regionkontor Norden | 43 % (3 av 7) | **50 %** (4 av 8) |
| Nordmarin Service Göteborg | 25 % (1 av 4) | **40 %** (2 av 5) |

Här ökade **både** täljare och nämnare, eftersom rådet var nytt – till skillnad
från en mätning där ett redan publicerat råd får sitt utfall och nämnaren står
still. Båda varianterna visar samma sak: talet räknas ur databasen vid varje
anrop och inte ur ett cachat värde.

Att Sam landade på exakt baslinjen 33 % är en tillfällighet. Det är värt att
säga rakt ut, eftersom ett tal som råkar stämma med baslinjen är precis det tal
en granskare bör misstänka är inskrivet.

Teknikern **Tomas** valdes med flit i stället för Tina: Tinas inbokade uppdrag i
seeddatan ska finnas kvar för demonstrationen, och en mätning som förbrukar det
som ska visas är en mätning som ställer till det för nästa steg.

### Mått 2, per typ av råd

Regionkontor Norden efter mätningen:

| Rådtyp | Fel bekräftat | Inget fel hittat | Kunde inte utföra | **Träffsäkerhet** |
|---|---|---|---|---|
| `Byte` | 1 | 0 | 0 | **100 %** |
| `Kontroll` | 0 | 2 | 0 | **0 %** |
| `Justering` | 0 | 0 | 1 | **–** |

Tre saker att läsa ur tabellen, och alla tre är med flit:

- **`Justering` visar `–`, inte 0 %.** Den enda raden är `Kunde inte utföra`,
  som ligger utanför nämnaren. Tom nämnare ger ingen procent – ingen data är
  inte samma sak som ett dåligt resultat.
- **`Kunde inte utföra` syns ändå**, som ett eget tal. Det göms inte, det
  räknas bara inte som ett missat fel.
- **Inget av talen är statistiskt hållbart.** Med en till tre mätpunkter per
  grupp markerar vyn dem som osäkra och sätter procenten inom parentes (AK-11.5,
  gränsen går vid tio bedömda utfall). Få mätpunkter ska se osäkra ut, inte
  precisa – och det gäller den här tabellen också.

## Vad mätningen inte svarar på

Talen är ett **nuläge**, inte en trend. Kunden vill veta om det blir bättre, och
ett tal utan tidsaxel svarar inte på det. Att mäta över tid står i
[reflektionen](../reflektion/README.md#nästa-version) som nästa steg.

Och baslinjen 33 % är kundens egen uppskattning ur svar 1, inte ett mätvärde ur
deras nuvarande system. Den är det bästa vi har, men den är inte mätt.

## En anteckning om mätningens verktyg

Första försöket att registrera ett utfall med curl gav `400` på
`"result":"FelBekräftat"`. Det var inte API:t som hade fel – Git Bash på Windows
skickar inte `ä` som UTF-8 i en `--data-raw`-sträng, så enumvärdet matchade
inte. Samma anrop med `IngetFelHittat` gick igenom direkt, och klienten skickar
rätt kodning.

Värt att skriva ned, eftersom ett `400` från ett curl-anrop lätt läses som ett
fel i appen när det är ett fel i skalet.
