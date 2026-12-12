#!/usr/bin/env bash
#
# Mater kundens tva nyckeltal (svar 10) pa en korande installation.
#
#   ./mat.sh https://inlammningusecase.onrender.com
#   ./mat.sh http://localhost:8080
#
# Talen rakans av API:t, inte av det har skriptet. Skriptet loggar in, laser
# /api/analytics/accuracy och skriver ut svaret - poangen ar att matningen ska
# ga att gora om, inte att den ska ge ett snyggt tal.
#
# Mat 1: andel publicerade rad som fatt ett utfall. Baslinje ca 33 % (svar 1).
# Mat 2: traffsakerhet = Fel bekraftat / (Fel bekraftat + Inget fel hittat),
#        grupperad per radtyp. Kunde inte utfora ligger utanfor namnaren.

set -uo pipefail

BAS="${1:-http://localhost:8080}"
LOSEN='Demo!1234'

logga_in() {
    curl --silent --max-time 20 \
        --header 'Content-Type: application/json' \
        --data "{\"email\":\"$1\",\"password\":\"$LOSEN\"}" \
        "$BAS/api/auth/login" \
    | sed -E 's/.*"token":"([^"]+)".*/\1/'
}

mat() {
    local namn="$1" token="$2"

    echo "--- $namn"
    curl --silent --max-time 20 --header "Authorization: Bearer $token" \
        "$BAS/api/analytics/accuracy" \
    | sed -E 's/\},\{/},\n  {/g; s/^\{/{\n  /; s/\}$/\n}/'
    echo
    echo
}

echo "Nyckeltal uppmatta pa $BAS"
echo "Tidpunkt: $(date -u +'%Y-%m-%d %H:%M UTC')"
echo

mat 'Regionkontor Norden (hela regionen)' "$(logga_in region.norden@volvopenta.example)"
mat 'Analytiker Sam (egna rad)'           "$(logga_in sam@volvopenta.example)"
mat 'Analytiker Maja (egna rad)'          "$(logga_in maja@volvopenta.example)"

echo "--- Per verkstad (regionkontorets nedbrytning)"
curl --silent --max-time 20 \
    --header "Authorization: Bearer $(logga_in region.norden@volvopenta.example)" \
    "$BAS/api/analytics/dealer-response" \
| sed -E 's/\},\{/},\n{/g'
echo
