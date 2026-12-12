<!--
  En PR per story. Titeln skrivs som:  US-xx – kort beskrivning
-->

## Story

<!--
  Nyckelordet måste vara engelskt. GitHub känner igen Closes, Fixes och
  Resolves – inte "Stänger", som ser rätt ut och inte gör någonting.
  Del B skrevs med den svenska varianten, och inget issue stängdes av sin merge.
-->
Closes #

Use case:
Acceptanskriterier som PR:en uppfyller:

- [ ] AK-xx.1
- [ ] AK-xx.2

## Definition of Done

Enligt [docs/04](https://github.com/Ibbe-1/InlammningUseCase/blob/main/docs/04-user-stories.md#definition-of-done):

- [ ] varje `AK-xx.n` på kortet är uppfyllt och verifierat, inte bara
      acceptanskriteriet i stort
- [ ] enhetstester för affärslogiken
- [ ] integrationstest för varje missbruksberättelse som berörs
- [ ] funktionen syns i gränssnittet eller prototypen
- [ ] dokumentationen stämmer med koden – om en regel ändrats är docs/03,
      docs/04 eller docs/06 uppdaterad i samma PR
- [ ] CI är grön (bygg, tester och länkkontroll)

## Vad en granskare ska titta på

<!-- Det som är värt en invändning: en domänregel, ett radfilter, ett val. -->
