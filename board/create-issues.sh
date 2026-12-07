#!/usr/bin/env bash
# Skapar ett GitHub-issue per rad i backlog.csv och lägger till det på boardet.
# Kräver: gh inloggad med project-scope  ->  gh auth refresh -s project
set -euo pipefail

REPO="${REPO:-$(gh repo view --json nameWithOwner -q .nameWithOwner)}"
PROJECT="${PROJECT:-}"   # projektnummer, t.ex. 1. Tomt = hoppa över boardet.
CSV="$(dirname "$0")/backlog.csv"

echo "Repo: $REPO"

# Labels
for epic in E1 E2 E3 E4 E5 E6 E7; do
  gh label create "$epic" --repo "$REPO" --color 1F6FEB --force >/dev/null 2>&1 || true
done
gh label create "prio: Hög"   --repo "$REPO" --color D73A4A --force >/dev/null 2>&1 || true
gh label create "prio: Medel" --repo "$REPO" --color FBCA04 --force >/dev/null 2>&1 || true
gh label create "prio: Låg"   --repo "$REPO" --color 0E8A16 --force >/dev/null 2>&1 || true
for p in Must Should Could; do
  gh label create "$p" --repo "$REPO" --color A2EEEF --force >/dev/null 2>&1 || true
done

tail -n +2 "$CSV" | while IFS=, read -r id titel epic prio moscow storlek sprint; do
  [ -z "${id:-}" ] && continue
  body=$(printf '%s\n' \
    "**User story:** se [docs/04](../blob/main/docs/04-krav-och-user-stories.md) → $id" \
    "" \
    "- Epic: $epic" \
    "- Prioritet: $prio" \
    "- MoSCoW: $moscow" \
    "- Storlek: $storlek sp" \
    "- Sprint: $sprint" \
    "" \
    "Acceptanskriterierna finns i docs/04 och ska kryssas av där." )
  url=$(gh issue create --repo "$REPO" --title "$id – $titel" \
        --body "$body" --label "$epic" --label "prio: $prio" --label "$moscow")
  echo "  $id -> $url"
  if [ -n "$PROJECT" ]; then
    gh project item-add "$PROJECT" --owner "@me" --url "$url" >/dev/null
  fi
done

echo "Klart."
