# Board – GitHub Project

🔗 **GitHub Project:** _[läggs in när projektet är skapat – se nedan]_

📸 Skärmbild av boardet: `board/board.png`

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

| Fält | Värden |
|---|---|
| `Prioritet` | Must / Should / Could (MoSCoW från docs/04) |
| `Epic` | E1–E7 |
| `Storlek` | 1, 2, 3, 5, 8 (storypoäng) |
| `Sprint` | 1–4 |

## Koppling till dokumentationen

Varje kort heter `US-xx` och motsvarar exakt en user story i
[docs/04](../docs/04-krav-och-user-stories.md). Acceptanskriterierna på kortet
är kryssrutorna därifrån, ordagrant – det finns en enda källa till sanning,
och det är dokumentet.

## Backlog

Hela backloggen ligger i [`backlog.csv`](backlog.csv) (14 kort, sprint 1–4).

Skapa issues och lägg till dem på boardet:

```bash
bash board/create-issues.sh
```

Skriptet kräver `gh` inloggad med `project`-scope:

```bash
gh auth refresh -s project
```

## Skapa projektet utan att ge gh nya behörigheter

`gh project` kräver `project`-scope, men du behöver inte lägga den på din
vanliga inloggning. `gh` läser miljövariabeln `GH_TOKEN` och använder den i
stället för nyckelringen, bara för den körningen.

1. Skapa en **fine-grained token** på
   `github.com/settings/personal-access-tokens/new`
   – *Resource owner:* ditt eget konto
   – *Expiration:* 7 dagar
   – *Permissions → Account permissions → Projects:* **Read and write**
   – inget annat behöver kryssas i
2. Kör:

   ```bash
   GH_TOKEN=github_pat_xxx bash board/create-project.sh
   ```

3. **Radera tokenen** på samma sida när skriptet är klart.

Skriptet skapar projektet, fälten `Epic`, `Prioritet`, `Sprint` och `Storlek`,
och lägger in alla kort ur [`backlog.csv`](backlog.csv) med fältvärden satta.

Det enda det inte kan göra är att döpa om standardfältet `Status` – GitHubs
API tillåter inte det. Döp om alternativen i webbgränssnittet till Backlog /
Sprint / Pågående / Granskning / Klart, eller lämna standardvärdena; kolumnerna
är dokumenterade här ovan oavsett.
