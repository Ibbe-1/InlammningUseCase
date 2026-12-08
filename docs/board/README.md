# Board – skärmdumpar av de fyra vyerna

🔗 **GitHub Project:** https://github.com/users/Ibbe-1/projects/3

Boardets fält, etiketter, issues och backlog dokumenteras i
[`board/README.md`](../../board/README.md). Den här mappen innehåller
**skärmdumparna** av de fyra vyerna.

> ✅ **Status: alla fyra vyerna är uppsatta enligt uppgiftens lista och
> skärmdumpade.** Projektet har nio fält (`Status`, `Priority`,
> `Kundprioritet`, `Epic`, `Size`, `Typ`, `Role`, `Iteration`, `Sprint`),
> 30 kort – 7 epics, 16 stories och 7 missbruksberättelser – samt de nio
> etiketterna och två milstolpar.

---

## Vy 1 · Board – kolumner per Status

Arbetsflödet. Den här vyn visar var varje kort står just nu.

![Board grupperad på Status](01-board-status.png)

| | |
|---|---|
| **Fil** | `01-board-status.png` |
| **Layout** | Board |
| **Column field** | `Status` |
| **Kolumner** | Backlog 14 · Ready 4 · In progress 2 · In review 0 · Done 10 |
| **Att se i bilden** | Att epic-korten visar **sub-issue-progress** (`2/3`, `66 %`) – det är kopplingen mellan epic och story, inte en siffra vi skrivit in. Och att alla sju missbruksberättelser står i `Done`: de har ett grönt integrationstest var |

## Vy 2 · Tabell per epic

Vyn som visar att fälten finns och är ifyllda, grupperade så att varje epic
syns med sina stories under sig.

![Tabell grupperad per epic](02-tabell-per-epic.png)

| | |
|---|---|
| **Fil** | `02-tabell-per-epic.png` |
| **Layout** | Table |
| **Group by** | `Epic` |
| **Synliga fält** | Title · `Status` · `Epic` · `Kundprioritet` · `Priority` · `Iteration` · `Size` · `Role` |
| **Att se i bilden** | Att `Show hierarchy` är **av**, så att varje story är en egen rad med sina egna fältvärden i stället för att ligga hopvikt under sitt epic. Och att E3 är störst – inkorg, kvittens och fördelning till tekniker är kärnan i kundens mejl |

## Vy 3 · Roadmap per Iteration

Leveransen på en tidslinje.

![Roadmap på Iteration](03-roadmap-iteration.png)

| | |
|---|---|
| **Fil** | `03-roadmap-iteration.png` |
| **Layout** | Roadmap |
| **Date fields** | `Iteration` |
| **Group by** | `Sprint` |
| **Att se i bilden** | Att sprint 1 innehåller domänmodell, statusmaskin **och** behörighet (US-13) – inloggningen ligger först, inte sist. Grupprubriken `No Sprint` är korrekt: epics och missbruksberättelser har inget `Sprint`-värde, bara de 16 storiesarna har det |

## Vy 4 · Must

Bara det som måste byggas för att lösa kundens huvudproblem.

![Must-vyn](04-must.png)

| | |
|---|---|
| **Fil** | `04-must.png` |
| **Layout** | Table |
| **Filter** | `typ:story priority:must` |
| **Group by** | `Epic` |
| **Att se i bilden** | **12 kort** fördelade på E1 (2) · E2 (2) · E3 (3) · E4 (1) · E5 (2) · E7 (2). E6 saknas, och det är rätt: uppföljningsvyerna är `Should` och vår egen utökning, inte något kunden bett om. Filtret är `typ:story`, så epics och missbruksberättelser räknas inte med trots att de också är `Must` |

---

## Så tar du om skärmdumparna

Allt görs i GitHubs webbgränssnitt. Inga nya `gh`-behörigheter, ingen token.

1. Öppna https://github.com/users/Ibbe-1/projects/3
2. Välj fliken, ställ in layout, `Group by`, filter och synliga fält enligt
   tabellerna ovan.
3. **Klicka `Save`.** Filter och gruppering är lokala i webbläsaren tills vyn
   sparas – det är den sparade versionen andra ser.
4. **Win + Shift + S**, välj fönstret, klistra in i Paint, spara som PNG.
5. Spara i den här mappen med namnen `01-board-status.png`,
   `02-tabell-per-epic.png`, `03-roadmap-iteration.png`, `04-must.png`.
6. Committa: `git add docs/board && git commit -m "board: skärmdumpar av de fyra vyerna"`
