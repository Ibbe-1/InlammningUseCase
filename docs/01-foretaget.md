# 01 – Företaget

> Fiktivt case inspirerat av ett riktigt företag, byggt på offentlig information.
> Volvo Penta har inte beställt något, och personen som mejlar är påhittad.

## Problemet i en mening

> Volvo Pentas analytiker ser tidiga feltecken i motordata och skickar
> serviceråd till återförsäljarna, men får svar på bara **ungefär vart tredje
> råd** – och vet därför inte om rådet följdes, om felet fanns, eller om rådet
> var rätt.

Den fullständiga problemformuleringen, nuläget och problemen P1–P7 står i
[02](02-kundfragor.md#problemformulering).

## Kunden

**Volvo Penta**, del av Volvokoncernen, huvudkontor i Göteborg.

Volvo Penta utvecklar och säljer motorer och kompletta drivsystem till tre marknader:

| Segment | Vad det är | Vad stillestånd kostar kunden |
|---|---|---|
| Marin fritid | Motorer och drivsystem för fritidsbåtar | Förlorad säsong, missad semester, dragning till verkstad |
| Marin kommersiell | Färjor, lotsbåtar, arbetsfartyg | Inställda turer, viten, ersättningstrafik |
| Industri | Entreprenadmaskiner, generatoraggregat, kraftgenerering | Stoppad produktion, uteblivet reservkraftsuppdrag |

## Hur service levereras i dag

Volvo Penta **utför inte servicen själv**. Den görs av ett nätverk av
**återförsäljare och verkstäder** runt om i världen. Det betyder att:

- Volvo Penta äger **tekniken och motordata**.
- Återförsäljaren äger **kundrelationen och det fysiska arbetet**.
- Insikten uppstår alltså på ett ställe, men handlingen måste ske på ett annat.

Det är precis i den skarven det här caset ligger.

## Uppkopplade motorer

Volvo Penta beskriver själva att uppkopplade motorer gör det möjligt att
upptäcka problem tidigt, **innan de blir stillestånd**, och att data från
motorerna blir konkret information som hjälper kunden att hålla maskinerna
igång.

Motorerna skickar löpande driftdata: temperaturer, tryck, varvtal, last,
bränsleförbrukning, felkoder (DTC:er), drifttimmar och position.
Volvo Pentas analytiker läser den datan och ser mönster som pekar framåt –
en stigande trend, en avvikelse mot systermotorer, en felkod som återkommer.

## Intressenter

| Roll | Vad de bryr sig om |
|---|---|
| **Sam, analytiker drifttid** | Att rådet följs, att felet bekräftas, och att få veta om rådet var rätt – annars kan analysen inte bli bättre |
| **Återförsäljare / verkstad** | Tydligt besked om vad som ska göras, på vilken motor, hur bråttom det är, och att det går att planera in |
| **Teknikern på verkstaden** | Att få ett tydligt uppdrag med underlaget, och att kunna rapportera vad som faktiskt hittades |
| **Slutkund (båtägare, redare, maskinentreprenör)** | Att maskinen går. Helst inget stillestånd alls, och inga överraskningar |
| **Volvo Penta regionkontor / eftermarknad** | Att nätverket svarar, att varumärkeslöftet om drifttid håller |
| **Produktutveckling / kvalitet** | Återkoppling från verkstadsgolvet: var fel uppstår på riktigt |
## Personas

| Persona | Roll | Sitter | Behov i en mening |
|---|---|---|---|
| **Sam** | Analytiker drifttid, Volvo Penta | Göteborg | Vill veta om rådet följdes, om felet fanns, och om rådet var rätt – annars kan analysen inte bli bättre |
| **Rikard** | Verkstadschef, återförsäljare | Verkstad, regionalt | Vill veta vad som ska göras och på vilken motor, och kunna fördela jobbet till en tekniker |
| **Tina** | Tekniker | Vid motorn | Vill ha sitt uppdrag och underlaget i handen, och snabbt kunna rapportera vad hon hittade |
| **Markus** | Eftermarknadschef, Volvo Penta region | Göteborg | Vill se att nätverket svarar, och kunna visa effekten på drifttid |

Sam är kunden som mejlade. De tre övriga är härledda ur hans beskrivning av
flödet – han nämner återförsäljaren och teknikern uttryckligen.

Rollerna som personas motsvarar i systemet, med behörighet per roll, rad och
fält, står i [06](06-teknisk-plan.md#roller).


## Affärsmässig drivkraft

Volvo Penta säljer inte bara motorer, utan **drifttid**. Ett serviceråd som
träffar rätt i tid flyttar en reparation från *akut haveri* till *planerat
underhåll*. Det är billigare för alla i kedjan, och det är ett löfte som
skiljer Volvo Penta från en motor som bara är en motor.

## Scope

Lösningen **skapar inte** prediktionsmodellerna. Sam och hans analytiker, och
deras verktyg, finns redan. Lösningen är ledet *efter* analysen: distribution,
fördelning, uppföljning och återkoppling.

| | |
|---|---|
| **Innanför** | Ett serviceråd skapas, routas till rätt återförsäljare, fördelas till en namngiven tekniker, åtgärdas, och utfallet går tillbaka till analysen |
| **Utanför** | Prediktionsmodellerna, reservdelsbeställning, fakturering, garantiärenden, slutkundsportal och DMS-integration – se [07](07-avgransningar-risker-och-nasta-steg.md#avgränsningar-för-hela-lösningen) |

## Källor

- Volvo Penta: arbetet med uppkopplade industrimotorer
- Power Progress: Volvo Penta stärker sitt återförsäljarnät
- Volvokoncernen: om oss
