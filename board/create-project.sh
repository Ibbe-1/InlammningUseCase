#!/usr/bin/env bash
# ---------------------------------------------------------------------------
# Skapar GitHub Projectet för Del A och fyller det med backloggen.
#
# Kräver INTE att din vanliga gh-inloggning får nya behörigheter.
# Skicka in en engångstoken via GH_TOKEN i stället:
#
#   GH_TOKEN=github_pat_xxx bash board/create-project.sh
#
# Tokenen används bara av den här processen och sparas ingenstans.
# Radera den på GitHub när skriptet är klart.
# ---------------------------------------------------------------------------
set -uo pipefail

TITLE="${TITLE:-Serviceråd – Volvo Penta}"
CSV="$(dirname "$0")/backlog.csv"

if [ -z "${GH_TOKEN:-}" ]; then
  echo "FEL: GH_TOKEN är inte satt."
  echo "Kör:  GH_TOKEN=<din-token> bash board/create-project.sh"
  exit 1
fi

if [ ! -f "$CSV" ]; then
  echo "FEL: hittar inte $CSV"
  exit 1
fi

echo "Skapar projektet \"$TITLE\" …"
NUM=$(gh project create --owner "@me" --title "$TITLE" --format json -q .number) || {
  echo "FEL: kunde inte skapa projektet. Har tokenen behörighet till Projects?"
  exit 1
}
URL=$(gh project view "$NUM" --owner "@me" --format json -q .url)
PID=$(gh project view "$NUM" --owner "@me" --format json -q .id)
echo "  projekt #$NUM  $URL"

# --- fält ------------------------------------------------------------------
echo "Skapar fält …"
gh project field-create "$NUM" --owner "@me" --name "Epic" \
  --data-type SINGLE_SELECT --single-select-options "E1,E2,E3,E4,E5,E6,E7" >/dev/null \
  && echo "  Epic" || echo "  ! Epic misslyckades"
gh project field-create "$NUM" --owner "@me" --name "Priority" \
  --data-type SINGLE_SELECT --single-select-options "Hög,Medel,Låg" >/dev/null \
  && echo "  Priority" || echo "  ! Priority misslyckades"
gh project field-create "$NUM" --owner "@me" --name "MoSCoW" \
  --data-type SINGLE_SELECT --single-select-options "Must,Should,Could" >/dev/null \
  && echo "  MoSCoW" || echo "  ! MoSCoW misslyckades"
gh project field-create "$NUM" --owner "@me" --name "Sprint" \
  --data-type SINGLE_SELECT --single-select-options "Sprint 1,Sprint 2,Sprint 3,Sprint 4" >/dev/null \
  && echo "  Sprint" || echo "  ! Sprint misslyckades"
gh project field-create "$NUM" --owner "@me" --name "Size" \
  --data-type NUMBER >/dev/null \
  && echo "  Size" || echo "  ! Size misslyckades"

field_id()  { gh project field-list "$NUM" --owner "@me" --limit 50 \
              --format json -q ".fields[] | select(.name==\"$1\") | .id"; }
option_id() { gh project field-list "$NUM" --owner "@me" --limit 50 \
              --format json -q ".fields[] | select(.name==\"$1\") | .options[] | select(.name==\"$2\") | .id"; }

F_EPIC=$(field_id "Epic")
F_PRIO=$(field_id "Priority")
F_MOSCOW=$(field_id "MoSCoW")
F_SPRINT=$(field_id "Sprint")
F_SIZE=$(field_id "Size")

# --- kort ------------------------------------------------------------------
echo "Lägger in korten …"
tail -n +2 "$CSV" | tr -d '\r' | while IFS=, read -r id titel epic prio moscow storlek sprint usecases; do
  [ -z "${id:-}" ] && continue

  BODY="User story: $id – se docs/04-user-stories.md
Use case: ${usecases//;/, } – se docs/03-use-cases.md

Epic: $epic
Prioritet: $prio
MoSCoW: $moscow
Storlek: $storlek sp
Sprint: $sprint

Acceptanskriterierna finns i docs/04 och kryssas av där.
En branch och en PR per story, se README, Arbetssätt i Del B."

  ITEM=$(gh project item-create "$NUM" --owner "@me" \
           --title "$id – $titel" --body "$BODY" --format json -q .id) || {
    echo "  ! $id kunde inte läggas in"; continue; }

  set_sel() {  # fält-id, optionsnamn-i-fältet
    [ -z "$1" ] && return 0
    local oid; oid=$(option_id "$3" "$2")
    [ -z "$oid" ] && return 0
    gh project item-edit --id "$ITEM" --project-id "$PID" \
      --field-id "$1" --single-select-option-id "$oid" >/dev/null 2>&1
  }
  set_sel "$F_EPIC"   "$epic"           "Epic"
  set_sel "$F_PRIO"   "$prio"           "Priority"
  set_sel "$F_MOSCOW" "$moscow"         "MoSCoW"
  set_sel "$F_SPRINT" "Sprint $sprint"  "Sprint"
  if [ -n "$F_SIZE" ]; then
    gh project item-edit --id "$ITEM" --project-id "$PID" \
      --field-id "$F_SIZE" --number "$storlek" >/dev/null 2>&1
  fi

  echo "  $id  $titel"
done

echo
echo "Klart.  $URL"
echo
echo "Kvar att göra i webbgränssnittet (gh kan inte ändra standardfältet Status):"
echo "  Status-alternativen heter Backlog / Sprint / In progress / In review / Done i GitHubs mall och behålls som de är"
echo "  eller lämna GitHubs standard – kolumnerna är ändå dokumenterade i board/README.md"
echo
echo "Glöm inte att radera engångstokenen på GitHub när du är klar."
