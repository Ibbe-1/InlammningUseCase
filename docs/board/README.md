# Board – skärmdumpar av de fyra vyerna

🔗 **GitHub Project:** https://github.com/users/Ibbe-1/projects/3

Boardets kolumner, fält, etiketter och backlog dokumenteras i
[`board/README.md`](../../board/README.md). Den här mappen innehåller
**skärmdumparna** av de fyra vyerna.

> ⚠️ **Status: skärmdumparna nedan är tagna före fältomläggningen** och visar
> boardets tidigare fält (`Status` med `Sprint`, `MoSCoW`, `Priority` som
> kundprioritet) och de fyra vyer jag själv hade valt. De ska tas om när
> fälten och vyerna i uppgiftens lista är på plats.
>
> **Uppgiften specificerar vilka fyra vyer som krävs**, och det var det 🔶 som
> stod här tidigare – nu besvarat:
>
> | # | Vy enligt uppgiften | Mot vad som finns i dag |
> |---|---|---|
> | 1 | **Board**, kolumner per `Status` | ✅ Vy 1 stämmer. `Sprint` → `Ready` i statusalternativen |
> | 2 | **Tabell grupperad per epic**, visar `Priority`, `Size`, `Role`, `Iteration` | 🔧 Vy 2 visar alla fält men är ogrupperad, och vy 3 är grupperad per epic. De ska bli **en** vy, med `Role` och `Iteration` som nya kolumner |
> | 3 | **Roadmap** per `Iteration` eller datum | 🔧 Ersätter vy 4 (Sprint som board) |
> | 4 | **"Must"** – bara Must-stories, sorterade efter epic | 🔧 Finns inte än |

---

## Vy 1 · Board – grupperad på Status

Arbetsflödet. Det här är vyn som visar var varje kort står just nu.

![Board grupperad på Status](01-board-status.png)

| | |
|---|---|
| **Fil** | `01-board-status.png` |
| **Layout** | Board |
| **Group by** | `Status` |
| **Kolumner** | Backlog · Sprint · In progress · In review · Done |
| **Synliga fält på kortet** | `Priority`, `Epic`, `Size` |
| **Att visa i skärmdumpen** | WIP-gränsen 3 i **In progress**, och att varje kort heter `US-xx` |

## Vy 2 · Tabell – alla fält

Den vy som visar att fälten finns och är ifyllda på varje kort.

![Tabellvy med alla fält](02-tabell-alla-falt.png)

| | |
|---|---|
| **Fil** | `02-tabell-alla-falt.png` |
| **Layout** | Table |
| **Kolumner** | Title · `Status` · `Priority` · `Size` · `Epic` · `MoSCoW` · `Sprint` |
| **Sort** | `Priority` fallande, därefter `Sprint` |
| **Att visa i skärmdumpen** | Att alla 16 kort har värden i alla fält – inga tomma celler |

## Vy 3 · Per epic – grupperad på Epic

Spårbarheten mot [docs/04](../04-user-stories.md#epics): varje kort
hör till en epic, och varje epic löser ett numrerat problem ur
[docs/02](../02-kundfragor.md#problem-konkret).

![Vy grupperad på Epic](03-per-epic.png)

| | |
|---|---|
| **Fil** | `03-per-epic.png` |
| **Layout** | Table (eller Board) |
| **Group by** | `Epic` |
| **Att visa i skärmdumpen** | Alla sju grupperna E1–E7, och att E3 är störst – inkorg, kvittens och fördelning till tekniker är kärnan i kundens mejl |

## Vy 4 · Sprint – leveransplanen

Samma leveransplan som i
[docs/06](../06-teknisk-plan.md#leveransplan), men som board.

![Vy grupperad på Sprint](04-sprint.png)

| | |
|---|---|
| **Fil** | `04-sprint.png` |
| **Layout** | Board (eller Roadmap) |
| **Group by** | `Sprint` |
| **Att visa i skärmdumpen** | Att sprint 1 innehåller domänmodell, statusmaskin **och** behörighet (US-13) – inloggningen ligger först, inte sist |

---

## Så tar du skärmdumparna

Allt görs i GitHubs webbgränssnitt. Inga nya `gh`-behörigheter, ingen token.

1. Öppna https://github.com/users/Ibbe-1/projects/3
2. Skapa de fyra vyerna med **+ New view** längst upp bland flikarna. För
   varje vy: välj layout, sätt **Group by** enligt tabellerna ovan, och döp om
   fliken (klicka på flikens namn → *Rename view*) till `Board`, `Tabell`,
   `Per epic`, `Sprint`.
3. Kontrollera att fälten `Priority`, `MoSCoW`, `Epic`, `Size` och
   `Sprint` finns och är ifyllda. Saknas något fält: **+** längst till höger
   i tabellhuvudet → *New field*. Värdena står i
   [`board/backlog.csv`](../../board/backlog.csv).
4. Ta en skärmdump per vy. På Windows: **Win + Shift + S**, välj fönstret,
   klistra in i Paint och spara som PNG.
5. Spara dem i den här mappen med namnen `01-board-status.png`,
   `02-tabell-alla-falt.png`, `03-per-epic.png`, `04-sprint.png`.
6. Committa: `git add docs/board && git commit -m "board: skärmdumpar av de fyra vyerna"`

Ta bilderna i helskärm och i ljust tema – mörkt tema blir svårläst när det
skrivs ut.
