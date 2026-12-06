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

Sam, analytiker drifttid på Volvo Penta, ser i motordata när en motor är på
väg mot ett fel och skickar ett serviceråd till återförsäljaren –
*"kontrollera kylvätskan på motor X"*. Sedan hör han ofta ingenting:

> **"Gjorde de det? Hittade de något? Var rådet rätt?"**
>
> *"Utan svar kan vi inte bli bättre på att förutse fel. Vi vill ha ett ställe
> där råden skickas till rätt återförsäljare, där de fördelas till en tekniker
> och där vi får tillbaka vad som faktiskt hittades."*

Lösningen gör serviceråd till ett spårbart objekt som når rätt verkstad,
**fördelas till en namngiven tekniker**, kvitteras, åtgärdas och återkopplas
med ett registrerat utfall – så att analysens träffsäkerhet går att mäta och
förbättra.

Två regler bär hela lösningen, och båda är inbyggda i statusmaskinen i stället
för att vara påminnelser i gränssnittet:

- **`Inbokat` kräver både datum och tilldelad tekniker.** En verkstad är inte
  en mottagare, en person är.
- **`Åtgärdat` kräver ett registrerat utfall.** Det är svaret på *"Hittade de
  något?"*, och frivilligt blir inte gjort.

## Dokumentation

| | Dokument | Innehåll |
|---|---|---|
| 01 | [Om kunden och verksamheten](docs/01-om-kunden-och-verksamheten.md) | Segment, återförsäljarnätverket, intressenter, affärsdrivkraft |
| 02 | [Problemet och nuläget](docs/02-problem-och-nulage.md) | Mejlet, nulägesflöde, problem P1–P7, problemformulering, mål |
| 03 | [Kundfrågor och svar](docs/03-kundfragor-och-svar.md) | Tio numrerade frågor, och vad mejlet redan besvarade |
| 04 | [Krav och user stories](docs/04-krav-och-user-stories.md) | Personas, E1–E7, US-01–US-15, spårbarhet mot mejlet, NFR, DoD |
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

Inget byggsteg, inga beroenden.

## Status och kända luckor

**Kundens svar på de tio frågorna är inte ifyllda.** Frågorna i
[docs/03](docs/03-kundfragor-och-svar.md) står kvar som `_Svar: [väntar]_`.
Sams ursprungsmejl besvarade delar av fråga 1, 4, 6 och 10 – det är redovisat
i samma dokument.

Där jag dragit en slutsats i stället för att läsa den hos kunden är det märkt
**🔶**. Sök på 🔶 i `docs/` för att hitta alla antaganden som ska stämmas av.
De största är:

- hur serviceråd skickas i dag (fråga 1),
- om återförsäljarna finns i koncernens partnerkatalog (docs/05),
- vad som ska mätas efter sex månader (fråga 10).

**US-12 och US-07 är våra utökningar**, inte något Sam bett om. Därför ligger
de på Should och inte Must – spårbarheten mot mejlet finns i
[docs/04](docs/04-krav-och-user-stories.md#spårbarhet-mot-kundens-mejl).
