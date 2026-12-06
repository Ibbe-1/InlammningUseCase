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
