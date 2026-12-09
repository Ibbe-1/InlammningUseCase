#!/usr/bin/env bash
# Skapar ett GitHub-issue per rad i backlog.csv och lägger till det på boardet.
# Kräver: gh inloggad med project-scope  ->  gh auth refresh -s project
#
# Länkarna i issuetexten pekar på docs/04-user-stories.md och på rätt use case
# i docs/03-use-cases.md. Ankarna beräknas med samma regel som GitHub använder
# för rubriker, så att de följer med om en rubrik skrivs om – se slug().
set -euo pipefail

REPO="${REPO:-$(gh repo view --json nameWithOwner -q .nameWithOwner)}"
PROJECT="${PROJECT:-}"   # projektnummer, t.ex. 1. Tomt = hoppa över boardet.
CSV="$(dirname "$0")/backlog.csv"
DOCS="https://github.com/$REPO/blob/main/docs"

echo "Repo: $REPO"

# GitHubs ankarregel: gemener, bort med allt som inte är bokstav, siffra, _, -
# eller mellanslag, och mellanslag till bindestreck.
slug() {
  printf '%s' "$1" | perl -CSD -ne 'chomp; $_=lc; s/[^\w\- ]//g; s/ /-/g; print'
}

# Rubrikens ankare för ett ID, hämtat ur dokumentet självt.
anchor_for() {
  local id="$1" file="$2" level="$3"
  local head
  head=$(grep -m1 -E "^$level $id( |\$)" "$(dirname "$0")/../docs/$file" | sed -E "s/^$level //")
  [ -z "$head" ] && { echo ""; return; }
  slug "$head"
}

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

tail -n +2 "$CSV" | tr -d '\r' | while IFS=, read -r id titel epic prio moscow storlek sprint usecases; do
  [ -z "${id:-}" ] && continue

  story_anchor=$(anchor_for "$id" "04-user-stories.md" "####")

  # En länk per use case storyn realiserar, med rubrikens eget ankare.
  uc_links=""
  IFS=';' read -ra ucs <<< "${usecases:-}"
  for uc in "${ucs[@]}"; do
    [ -z "$uc" ] && continue
    uc_anchor=$(anchor_for "$uc" "03-use-cases.md" "##")
    uc_links="${uc_links:+$uc_links · }[$uc]($DOCS/03-use-cases.md#$uc_anchor)"
  done

  body=$(printf '%s\n' \
    "**$id** · use case: ${uc_links:-–} · [user story och acceptanskriterier]($DOCS/04-user-stories.md#$story_anchor)" \
    "" \
    "- Epic: $epic" \
    "- Priority (MoSCoW): $moscow" \
    "- Kundprioritet: $prio" \
    "- Size: $storlek sp" \
    "- Sprint: $sprint" \
    "" \
    "Acceptanskriterierna (\`AK-xx.n\`) är källan i docs/04 och kryssas av här på kortet." \
    "" \
    "Arbetssätt: **en branch och en PR per story** – \`story/$id-<kort-beskrivning>\`, PR:en stänger det här issuet. Se [README, Arbetssätt i Del B](https://github.com/$REPO#arbetssätt-i-del-b)." )

  url=$(gh issue create --repo "$REPO" --title "$id – $titel" \
        --body "$body" --label "$epic" --label "prio: $prio" --label "$moscow")
  echo "  $id -> $url"
  if [ -n "$PROJECT" ]; then
    gh project item-add "$PROJECT" --owner "@me" --url "$url" >/dev/null
  fi
done

echo "Klart."
