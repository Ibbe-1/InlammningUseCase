# 02 – Problemet och nuläget

## Mejlet från kunden

> "Hej!
> Våra analytiker ser i motordata när […]"

⚠️ **Not om källmaterialet:** mejlet som delades ut i uppgiftstexten är kapat
mitt i meningen. Det här dokumentet bygger därför på det som går att läsa ut
säkert: casets titel – **"Serviceråd till återförsäljare, och vad som hände
sedan"** – plus Volvo Pentas egen offentliga beskrivning av uppkopplade
motorer och sitt återförsäljarnät. Antagandena nedan är märkta med 🔶 och
ska stämmas av mot kundens svar i tråden.

## Vad caset handlar om

Titeln har två halvor, och båda är ett problem:

1. **"Serviceråd till återförsäljare"** – insikten finns hos analytikern,
   men åtgärden måste utföras av en återförsäljare. Rådet måste ta sig dit.
2. **"och vad som hände sedan"** – i dag vet ingen vad som hände efteråt.
   Den halvan är den som gör det här till ett system och inte ett mejlutskick.

## Nuläget (as-is)

```
  Motor ──telemetri──▶ Analytiker ser en avvikelse
                              │
                              ▼
                    "Hur når jag rätt verkstad?"
                              │
              ┌───────────────┼───────────────┐
              ▼               ▼               ▼
            Mejl           Telefon         Excel-lista
              │               │               │
              └───────────────┼───────────────┘
                              ▼
                     Återförsäljare (ibland)
                              │
                              ▼
                     ???  ingen återkoppling
```

🔶 Antagande: utflödet sker i dag manuellt via mejl, telefon och
kalkylblad, utan ett gemensamt system.

## Problem, konkret

| # | Problem | Konsekvens |
|---|---|---|
| P1 | Rådet skickas manuellt och ostrukturerat | Tar tid, skalar inte när antalet uppkopplade motorer växer |
| P2 | Det är oklart **vilken** verkstad som äger motorn | Rådet landar hos fel part, eller hos ingen |
| P3 | Rådet saknar prioritet och tydlig åtgärd | Verkstaden vet inte om det är "i veckan" eller "nästa service" |
| P4 | Ingen bekräftelse på att rådet är mottaget | Analytikern vet inte om tystnad betyder "fixat" eller "aldrig läst" |
| P5 | **Ingen registrering av utfall** | Ingen vet om felet fanns, vad som gjordes, eller om stilleståndet undveks |
| P6 | Ingen återkoppling till analysen | Analytikern kan inte mäta om signalerna är träffsäkra, och kan inte förbättra dem |
| P7 | Ingen överblick | Går inte att svara på "hur många öppna råd ligger ute?" eller "vilka regioner svarar inte?" |

P5 och P6 är kärnan. Utan dem är varje serviceråd ett skott i mörkret, och
hela idén om prediktivt underhåll förblir en pilot som aldrig kan bevisas.

## Problemformulering

> Volvo Pentas analytiker upptäcker tidiga feltecken i motordata, men saknar
> ett strukturerat sätt att få ut rådet till rätt återförsäljare, följa att
> det tas om hand, och fånga upp vad som faktiskt hände – vilket gör att
> stillestånd inträffar i onödan och att analysens träffsäkerhet aldrig kan
> mätas eller förbättras.

## Mål med lösningen

| Mål | Mäts som |
|---|---|
| Rådet når rätt verkstad snabbt | Tid från skapat råd till bekräftad mottagning |
| Rådet leder till åtgärd | Andel råd med registrerat utfall |
| Analysen blir bättre över tid | Träffsäkerhet (andel bekräftade fel) per signaltyp |
| Färre oplanerade stillestånd | Andel fel åtgärdade före haveri |

## Avgränsning

Lösningen **skapar inte** prediktionsmodellerna. Analytikerna och deras
verktyg finns redan. Lösningen är ledet *efter* analysen: distribution,
uppföljning och återkoppling.
