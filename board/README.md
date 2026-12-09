# Board – GitHub Project

🔗 **GitHub Project:** https://github.com/users/Ibbe-1/projects/3

📸 **Skärmdumpar av de fyra vyerna:** [`docs/board/`](../docs/board/)

## Kolumner och arbetsflöde

Kolumn- och fältnamnen är engelska – de ligger nära GitHubs egna och slipper
därmed vara en översättning av något som ändå visas på engelska i
gränssnittet. **Värdena är däremot kundens egna ord** där kunden har satt dem.

| Kolumn | Betyder | Får ligga här när |
|---|---|---|
| **Backlog** | Identifierat, inte planerat | Kortet har titel och user story |
| **Ready** | Klart att plockas upp | Kortet har acceptanskriterier och en storlek |
| **In progress** | Någon arbetar på det nu | Max 3 kort samtidigt (jag arbetar ensam) |
| **In review** | Kod klar, väntar genomgång | PR öppen, acceptanskriterier genomgångna |
| **Done** | Uppfyller Definition of Done | Se [docs/04](../docs/04-user-stories.md#definition-of-done) |

WIP-gräns 3 i **In progress**. Jag arbetar ensam, och fler parallella kort
betyder i praktiken att inget blir klart.

**Ett kort = en branch = en PR.** `In progress` betyder att branchen
`story/US-xx-…` finns, `In review` att PR:en är öppen och CI kör, och `Done`
sätts av mergen – inte för hand. Hela arbetssättet står i
[README, Arbetssätt i Del B](../README.md#arbetssätt-i-del-b).

## Fält på varje kort

| Fält | Typ | Värden | Källa |
|---|---|---|---|
| `Status` | Single select | Backlog / Ready / In progress / In review / Done | boardets arbetsflöde |
| `Priority` | Single select | **Must / Should / Could / Won't** | vår MVP-avgränsning i [docs/04](../docs/04-user-stories.md#user-stories) |
| `Kundprioritet` | Single select | **Låg / Medel / Hög** | kundens svar på fråga 5, se [docs/02](../docs/02-kundfragor.md#kundens-svar-och-vad-varje-svar-ändrade) |
| `Epic` | Single select | E1–E7 | [docs/04](../docs/04-user-stories.md#epics) |
| `Size` | Single select | XS / S / M / L / XL | egen uppskattning |
| `Typ` | Single select | Epic / Story / Missbruksberättelse / Task / Design / Docs / Bug | uppgiftens fältlista |
| `Role` | Single select | Analytiker / Verkstadschef / Tekniker / Eftermarknadschef / Systemägare | rollen i storyns *"Som …"*, se [docs/06](../docs/06-teknisk-plan.md#roller) |
| `Iteration` | Iteration | Del A – v49 · Del B – v50 | uppgiftens tidslinje |
| `Sprint` | Single select | Sprint 1–4 | leveransplanen i [docs/06](../docs/06-teknisk-plan.md#leveransplan) |

**Fältet heter `Typ` och inte `Type`.** `Type` är reserverat av GitHub – det
är namnet på det inbyggda issue-type-fältet, vars alternativ bara går att
redigera på organisationsnivå. `Ibbe-1` är ett personkonto, så
`Missbruksberättelse` går inte att lägga till där. Samma sju värden, svenskt
fältnamn.

**Varför både `Priority` och `Kundprioritet`?** De svarar på olika frågor.
`Priority` är MoSCoW – vår avgränsning av vad som är MVP. `Kundprioritet` är
kundens skala för hur bråttom ett enskilt *serviceråd* är. Ett krav kan vara
`Hög` för kunden och ändå `Should`, om det går att leverera i sprint 4 utan
att MVP:n faller.

**Kundprioritetens värden är inte översatta, och det är avsiktligt.** `Låg` /
`Medel` / `Hög` är kundens skala ur svar 5 – samma ord sitter på ett
serviceråd i systemet, i prototypen och i domänkoden (`Priority.Låg`,
`Priority.Medel`, `Priority.Hög`). Ett board som sa *Low / Medium / High*
hade varit det enda stället i leveransen som sa något annat.

**`Sprint` är vår egen, utöver uppgiftens fält.** Uppgiften kräver
`Iteration` på en vecka; leveransplanen i docs/06 är indelad i fyra sprintar.
Båda finns, och Roadmap-vyn ritas på `Iteration`.

## Issues

| | Antal | Nummer | `Typ` | Etikett |
|---|---|---|---|---|
| Epics | 7 | #18–#24 | `Epic` | – |
| User stories | 16 | – | `Story` | `story` |
| Missbruksberättelser | 7 | #25–#31 | `Missbruksberättelse` | `security` |

De 16 storiesarna ligger som **sub-issues** under sin epic, så att
epic-kortet visar framdriften (`2/3`, `66 %`) direkt på boardet. Varje
story-issue innehåller user storyn, acceptanskriterierna som checklista
(`- [ ]`), en länk till rätt use case och värden i alla fält.

Länkarna i issuesarna pekar på `docs/03-use-cases.md` och
`docs/04-user-stories.md` med rubrikens eget ankare, så att de landar på rätt
avsnitt och inte bara på rätt fil. En story som realiserar två use case har
**två** länkar – US-06 pekar på UC-2 *och* UC-5. Vilka use case varje story hör
till står i kolumnen `UseCase` i [`backlog.csv`](backlog.csv), och det är den
kolumnen skripten bygger länkarna ur.

> Länkarna pekade tidigare på `docs/04-krav-och-user-stories.md`, som inte
> finns kvar sedan dokumenten numrerades om. Alla 30 issues är rättade, och
> [länkkontrollen i CI](../.github/check-doc-links.pl) gör att samma fel inte
> kan komma tillbaka obemärkt i dokument, skript eller kodkommentarer.

Etiketter: `story`, `security`, `use-case`, `design`, `docs`, `bug`,
`frontend`, `backend`, `infra`.

Milstolpar: **Del A – Förstå kunden** (6 dec) och **Del B – Bygg och
leverera** (13 dec).

## De fyra vyerna

| Vy | Layout | Inställning |
|---|---|---|
| **Board** | Board | Column field `Status` |
| **Tabell per epic** | Table | Group by `Epic`, visar `Priority`, `Size`, `Role` och `Iteration` |
| **Roadmap** | Roadmap | Date fields `Iteration`, grupperad på `Sprint` |
| **Must** | Table | Filter `typ:story priority:must`, group by `Epic` – 12 kort |

Vad varje vy ska visa, och skärmdumparna, står i
[`docs/board/README.md`](../docs/board/README.md).

**Automatiseringarna är påslagna:** nytt objekt hamnar i `Backlog`, och en
mergad PR flyttar kortet till `Done`.

## Koppling till dokumentationen

US-11 är **höjd till Must** efter kundens svar 10 – de två nyckeltalen är
kundens egen definition av om lösningen var värd att bygga, och kan inte ligga
som tillval. US-03 är **`Won't`** eftersom svar 8 säger att verkstaden inte
ser rådata. Den är alltså inte nedprioriterad utan utanför leveransen, och
`Won't` är det enda MoSCoW-värdet som säger det.

US-15 och US-16 ligger sist i numreringen eftersom båda kraven kom efter att
backloggen skrivits – US-15 ur kundens mejl, US-16 ur kundens svar 2. Det syns
i backloggen att de kom senare, och varför.

Varje story-kort heter `US-xx` och motsvarar exakt en user story i
[docs/04](../docs/04-user-stories.md). Acceptanskriterierna på kortet
är `AK-xx.n` därifrån, ordagrant – det finns en enda källa till sanning, och
det är dokumentet. Varje user story pekar i sin tur på ett use case i
[docs/03](../docs/03-use-cases.md).

Epicsen heter `E1`–`E7` och missbruksberättelserna `MB-1`–`MB-7`, av samma
skäl. Issue-numren (`#18`, `#25` …) är GitHubs egen räkning och delas med
PR:erna – de har inget med ID:na i dokumenten att göra.

## Backlog

Hela story-backloggen ligger i [`backlog.csv`](backlog.csv) – **16 rader**,
sprint 1–4.

```
Id,Titel,Epic,Prioritet,MoSCoW,Storlek,Sprint,UseCase
```

CSV-rubrikerna är svenska och fältnamnen på boardet engelska:

| CSV | Fält på boardet | Omräkning |
|---|---|---|
| `Prioritet` | `Kundprioritet` | – |
| `MoSCoW` | `Priority` | – |
| `Storlek` | `Size` | 2 → `XS`, 3 → `S`, 5 → `M` |
| `Epic`, `Sprint` | heter likadant | – |
| `UseCase` | inget fält – blir **länkarna** i issuetexten | `;`-separerad lista, t.ex. `UC-2;UC-5` |

---

## Så sätter du upp boardet

Allt görs i GitHubs webbgränssnitt. Inga nya `gh`-behörigheter, ingen token.

1. Lägg till fälten enligt tabellen ovan: **+** längst till höger i
   tabellhuvudet → *New field* → namn, typ och alternativ.
2. `Status` är mallens eget fält. Döp om alternativet `Sprint` till **`Ready`**
   (⚙️ → `Status` → redigera alternativet) – korten följer med automatiskt.
3. Lägg in issuesarna. Snabbaste vägen för många på en gång: repots
   **Issues**-lista → kryssa i dem → knappen **Projects** → välj projektet.
4. Fyll fälten i tabellvyn. Värdena för de 16 storiesarna står i
   [`backlog.csv`](backlog.csv).
5. Skapa de fyra vyerna och ta skärmdumparna enligt
   [`docs/board/README.md`](../docs/board/README.md). **Glöm inte `Save`** –
   filter och gruppering är lokala tills vyn sparas.

### Skripten i den här mappen

Skripten finns kvar och gör delar av samma sak, men `gh project` kräver
`project`-scope som den vanliga inloggningen inte har.

```bash
bash board/create-issues.sh      # ett issue per rad, med etiketter
GH_TOKEN=github_pat_xxx bash board/create-project.sh
```

`create-project.sh` skapar projektet, fälten och korten ur
[`backlog.csv`](backlog.csv). Det kan inte döpa om standardfältet `Status` –
GitHubs API tillåter inte det – och det känner inte till fälten `Typ`, `Role`
och `Iteration`, som tillkom efter att skriptet skrevs. Webbgränssnittet är
vägen.
