# Klienten

React + TypeScript + Vite. Vyerna och reglerna är specificerade i
[../docs/05-design](../docs/05-design/README.md); den här mappen är
implementationen av dem.

## Kör lokalt

API:t först, i repots rot:

```bash
dotnet run --project InlammningUseCase
```

Sedan klienten:

```bash
npm install
npm run dev          # http://localhost:5173
```

`vite.config.ts` proxar `/api` till `http://localhost:5199`, så klienten
anropar samma relativa adresser i utveckling som i drift. I drift serveras den
byggda klienten av samma Kestrel som API:t, och då finns inget glapp att proxa.

## Vad som ligger var

| Mapp | Innehåll |
|---|---|
| `src/api/` | Typer som speglar DTO:erna, och en fetch-klient som översätter statuskoder till fel vyerna kan skilja på |
| `src/auth/` | Sessionen. Rollen läses ur `GET /api/auth/me`, alltså ur tokens claims |
| `src/components/` | Laddnings- och feltillstånd, etiketter för status, prioritet och utfall, skalet med navigationen |
| `src/pages/` | En fil per vy |

**Behörigheten ligger inte här.** Rollkravet sitter på endpointen och radfiltret
i applikationslagret (AK-13.5). Att en länk inte syns i navigationen är
bekvämlighet – den som går runt den får `403` av API:t ändå, och det är den
kontrollen som är bevisad med integrationstester.
