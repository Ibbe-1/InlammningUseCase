# 02 – Problemet och nuläget

> ℹ️ Fiktivt case inspirerat av ett riktigt företag och byggt på offentlig
> information. Volvo Penta har inte beställt något, och "Sam" nedan är en
> påhittad person. Mejlet är kurslitteratur, inte ett riktigt kundmejl.

## Mejlet från kunden

> "Hej!
>
> Våra analytiker ser i motordata när något är på väg att gå fel och skickar
> ett serviceråd till återförsäljaren: 'kontrollera kylvätskan på motor X'.
> Sedan hör vi ofta ingenting. Gjorde de det? Hittade de något? Var rådet rätt?
>
> Utan svar kan vi inte bli bättre på att förutse fel. Vi vill ha ett ställe
> där råden skickas till rätt återförsäljare, där de fördelas till en tekniker
> och där vi får tillbaka vad som faktiskt hittades.
>
> /Sam, analytiker drifttid"

Sam ställer tre frågor, och de är hela uppgiften:

| Sams fråga | Vad som saknas |
|---|---|
| **"Gjorde de det?"** | Ingen kvittens, ingen spårbarhet |
| **"Hittade de något?"** | Inget registrerat utfall |
| **"Var rådet rätt?"** | Ingen återkoppling till analysen |

Och tre uttalade krav:

1. Råden ska **skickas till rätt återförsäljare**.
2. Råden ska **fördelas till en tekniker**.
3. Volvo Penta ska **få tillbaka vad som faktiskt hittades**.

## Nuläget (as-is)

Serviceråd skickas i dag. Det är inte där det går fel – det går fel efteråt.

```
  Motor ──telemetri──▶ Analytiker ser en avvikelse
                              │
                              ▼
              "kontrollera kylvätskan på motor X"
                              │
                              ▼
                       Återförsäljaren
                              │
                    ┌─────────┴─────────┐
                    ▼                   ▼
            fördelas till          fördelas inte
            en tekniker?           – rådet stannar
                    │
                    ▼
            ╔═══════════════════════════════╗
            ║  "Sedan hör vi ofta           ║
            ║   ingenting."                 ║
            ╚═══════════════════════════════╝
                              │
                              ▼
                  Analysen kan inte bli bättre
```

🔶 Antagande: utflödet sker i dag via mejl och telefon utan ett gemensamt
system. Mejlet säger att råd *skickas*, men inte hur – kvar som fråga 1 i
[03](03-kundfragor-och-svar.md).

## Problem, konkret

| # | Problem | Källa |
|---|---|---|
| P1 | Inget gemensamt ställe för råden – kanalen är ad hoc | *"Vi vill ha ett ställe"* |
| P2 | Rådet hamnar inte säkert hos rätt återförsäljare | *"skickas till rätt återförsäljare"* |
| P3 | Rådet fördelas inte till en namngiven tekniker, utan stannar hos verkstaden | *"där de fördelas till en tekniker"* |
| P4 | Ingen kvittens på att rådet tagits om hand | *"Gjorde de det?"* |
| P5 | Inget registrerat utfall av arbetet | *"Hittade de något?"* |
| P6 | Ingen återkoppling som analysen kan lära av | *"Var rådet rätt?"* · *"kan vi inte bli bättre"* |
| P7 | Ingen överblick över öppna eller försenade råd | 🔶 vår slutsats, inte Sams krav |

P7 är en utökning vi föreslår, inte något Sam bett om. Den är prioriterad
**Should** i [04](04-krav-och-user-stories.md), inte Must, just därför.

## Problemformulering

> Volvo Pentas analytiker upptäcker tidiga feltecken i motordata och skickar
> serviceråd till återförsäljarna, men saknar ett gemensamt ställe där rådet
> fördelas till en namngiven tekniker och där utfallet registreras – vilket
> gör att de inte vet om rådet följdes, om felet fanns, eller om rådet var
> rätt, och därmed inte kan bli bättre på att förutse fel.

## Mål med lösningen

| Mål | Sams fråga | Mäts som |
|---|---|---|
| Rådet når rätt verkstad och rätt tekniker | – | Andel råd med tilldelad tekniker inom svarstiden |
| Vi vet att rådet togs om hand | *Gjorde de det?* | Andel kvitterade råd · median svarstid |
| Vi vet vad som hittades | *Hittade de något?* | Andel råd med registrerat utfall |
| Analysen blir bättre över tid | *Var rådet rätt?* | Träffsäkerhet per signaltyp |

## Avgränsning

Lösningen **skapar inte** prediktionsmodellerna. Sam och hans analytiker, och
deras verktyg, finns redan. Lösningen är ledet *efter* analysen: distribution,
fördelning, uppföljning och återkoppling.
