# Board – GitHub Project

🔗 **GitHub Project:** https://github.com/users/Ibbe-1/projects/3

📸 **Skärmdumpar av de fyra vyerna:** [`docs/board/`](../docs/board/)

## Kolumner och arbetsflöde

| Kolumn | Betyder | Får ligga här när |
|---|---|---|
| **Backlog** | Identifierat, inte planerat | Kortet har titel och user story |
| **Sprint** | Valt till pågående sprint | Kortet har acceptanskriterier och en storlek |
| **Pågående** | Någon arbetar på det nu | Max 2 kort samtidigt (jag arbetar ensam) |
| **Granskning** | Kod klar, väntar genomgång | PR öppen, acceptanskriterier genomgångna |
| **Klart** | Uppfyller Definition of Done | Se [docs/04](../docs/04-krav-och-user-stories.md#definition-of-done) |

WIP-gräns 2 i **Pågående**. Jag arbetar ensam, och fler parallella kort
betyder i praktiken att inget blir klart.

## Fält på varje kort

| Fält | Typ | Värden | Källa |
|---|---|---|---|
| `Status` | Single select | Backlog / Sprint / Pågående / Granskning / Klart | boardets arbetsflöde |
| `Prioritet` | Single select | **Låg / Medel / Hög** | kundens svar på fråga 5, se [docs/02](../docs/02-problem-och-nulage.md#kundens-svar-och-vad-varje-svar-ändrade) |
| `MoSCoW` | Single select | Must / Should / Could | vår egen MVP-avgränsning i [docs/04](../docs/04-krav-och-user-stories.md#user-stories) |
| `Epic` | Single select | E1–E7 | [docs/04](../docs/04-krav-och-user-stories.md#epics) |
| `Storlek` | Number | 1, 2, 3, 5, 8 (storypoäng) | egen uppskattning |
| `Sprint` | Single select | Sprint 1–4 | [docs/07](../docs/07-losningsforslag-och-arkitektur.md#leveransplan) |

**Varför två prioritetsfält?** `Prioritet` är kundens skala – den som också
sitter på ett serviceråd i systemet, `Låg` / `Medel` / `Hög`. `MoSCoW` är vår
avgränsning av vad som är MVP. De är inte samma fråga: ett krav kan vara
`Hög` för kunden och ändå `Should`, om det går att leverera i sprint 4 utan
att MVP:n faller. Mappningen är `Must → Hög`, `Should → Medel`,
`Could → Låg`, och varje avvikelse från den ska vara motiverad på kortet.

## Etiketter på issues

Etiketterna speglar fälten, så att ett issue går att filtrera på GitHub även
utanför projektvyn.

| Etikett | Färg | Sätts på |
|---|---|---|
| `E1` … `E7` | blå `1F6FEB` | varje kort, en per epic |
| `prio: Hög` | röd `D73A4A` | kort med `Prioritet = Hög` |
| `prio: Medel` | gul `FBCA04` | kort med `Prioritet = Medel` |
| `prio: Låg` | grön `0E8A16` | kort med `Prioritet = Låg` |
| `Must` / `Should` / `Could` | ljusblå `A2EEEF` | MoSCoW-nivån |

## Koppling till dokumentationen

US-11 är **höjd till Must** efter kundens svar 10 – de två nyckeltalen är
kundens egen definition av om lösningen var värd att bygga, och kan inte ligga
som tillval. US-03 är **nedgraderad till Could** eftersom svar 8 säger att
verkstaden inte ser rådata.

US-15 och US-16 ligger sist i numreringen eftersom båda kraven kom efter att
backloggen skrivits – US-15 ur kundens mejl, US-16 ur kundens svar 2. Det syns
i backloggen att de kom senare, och varför.

Varje kort heter `US-xx` och motsvarar exakt en user story i
[docs/04](../docs/04-krav-och-user-stories.md). Acceptanskriterierna på kortet
är `AK-xx.n` därifrån, ordagrant – det finns en enda källa till sanning, och
det är dokumentet. Varje user story pekar i sin tur på ett use case i
[docs/03](../docs/03-use-cases.md).

## Backlog

Hela backloggen ligger i [`backlog.csv`](backlog.csv) – **16 kort**, sprint
1–4.

```
Id,Titel,Epic,Prioritet,MoSCoW,Storlek,Sprint
```

---

## Så sätter du upp boardet

### Alternativ 1 (rekommenderat): GitHubs webbgränssnitt

Inga nya behörigheter på din `gh`-inloggning, ingen token att skapa och
radera.

1. Öppna projektet och lägg till fälten enligt tabellen ovan: **+** längst
   till höger i tabellhuvudet → *New field* → namn, typ och alternativ.
2. Döp om alternativen på standardfältet `Status` till Backlog / Sprint /
   Pågående / Granskning / Klart.
3. Lägg in korten. Snabbaste vägen för 16 rader är att klistra in dem direkt
   i tabellvyn från [`backlog.csv`](backlog.csv).
4. Skapa de fyra vyerna och ta skärmdumparna enligt
   [`docs/board/README.md`](../docs/board/README.md).

### Alternativ 2: skripten i den här mappen

Skripten finns kvar och gör samma sak, men `gh project` kräver
`project`-scope som din vanliga inloggning inte har.

```bash
bash board/create-issues.sh      # ett issue per rad, med etiketter
GH_TOKEN=github_pat_xxx bash board/create-project.sh
```

`create-project.sh` skapar projektet, fälten `Epic`, `Prioritet`, `MoSCoW`,
`Sprint` och `Storlek`, och lägger in alla kort ur
[`backlog.csv`](backlog.csv) med fältvärden satta. Det enda det inte kan göra
är att döpa om standardfältet `Status` – GitHubs API tillåter inte det, så
det steget görs i webbgränssnittet oavsett.

Behöver du ändå en token: skapa en **fine-grained token** med *Account
permissions → Projects: Read and write*, kortast möjliga giltighetstid, och
radera den direkt efteråt. `gh` läser `GH_TOKEN` i stället för nyckelringen
bara för den körningen.
