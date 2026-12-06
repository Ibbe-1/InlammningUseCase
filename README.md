# Serviceråd – Volvo Penta-caset

**Inlämningsuppgift 1, Del A: Förstå kunden och bygg lösningen**
Ibrahim (ensamt arbete) · inlämning 6 december 2026

> ℹ️ Fiktivt case inspirerat av ett riktigt företag och byggt på offentlig
> information. Volvo Penta har inte beställt något, och personen som mejlar i
> caset är påhittad. All data i prototypen är påhittad exempeldata.

---

## Länkar

| | |
|---|---|
| 🖱️ **Klickbar prototyp** | https://claude.ai/code/artifact/ab6b0a9a-be39-4f1a-ae05-eb38905a2616 |
| 📋 **GitHub Project** | _[läggs in – se [board/README.md](board/README.md)]_ |
| 🤖 **AI-logg** | [docs/ai-logg.md](docs/ai-logg.md) |

## Caset i korthet

Volvo Pentas analytiker ser i motordata när en motor är på väg mot ett fel.
Servicen utförs av ett nätverk av återförsäljare och verkstäder. Insikten
uppstår alltså på ett ställe och åtgärden måste ske på ett annat – och i dag
får ingen veta **vad som hände sedan**.

Lösningen gör serviceråd till ett spårbart objekt som når rätt verkstad,
kvitteras, åtgärdas och **återkopplas med ett registrerat utfall** – så att
analysens träffsäkerhet går att mäta och förbättra.

## Dokumentation

| | Dokument | Innehåll |
|---|---|---|
| 01 | [Om kunden och verksamheten](docs/01-om-kunden-och-verksamheten.md) | Segment, återförsäljarnätverket, intressenter, affärsdrivkraft |
| 02 | [Problemet och nuläget](docs/02-problem-och-nulage.md) | Nulägesflöde, problem P1–P7, problemformulering, mål |
| 03 | [Kundfrågor och svar](docs/03-kundfragor-och-svar.md) | Tio numrerade frågor med motivering |
| 04 | [Krav och user stories](docs/04-krav-och-user-stories.md) | Personas, E1–E7, US-01–US-14, NFR, Definition of Done |
| 05 | [Lösningsförslag och arkitektur](docs/05-losningsforslag-och-arkitektur.md) | .NET-stack, lager, domänmodell, statusmaskin, API, tester |
| 06 | [Prototyp, avgränsningar, nästa steg](docs/06-prototyp-avgransningar-och-nasta-steg.md) | Vad prototypen visar, risker, nästa steg |

## Repots innehåll

```
docs/                 01–06 plus AI-loggen
board/                Boardets kolumner, backlog.csv, skript som skapar issues
prototype/index.html  Den klickbara prototypen, fristående HTML
InlammningUseCase/    .NET 10-projekt, skelett för Del B
```

## Öppna prototypen lokalt

```bash
start prototype/index.html      # Windows
```

Ingen byggsteg, inga beroenden.

## Status och kända luckor

Två saker är öppna och märkta i dokumenten:

1. **Kundens svar är inte ifyllda.** Frågorna i
   [docs/03](docs/03-kundfragor-och-svar.md) står kvar som `_Svar: [väntar]_`.
2. **Mejlet i uppgiftsmaterialet var kapat mitt i en mening.** Där jag fått
   dra en slutsats i stället för att läsa är det märkt **🔶** i dokumenten.
   Sök på 🔶 i `docs/` för att hitta alla antaganden som ska stämmas av.
