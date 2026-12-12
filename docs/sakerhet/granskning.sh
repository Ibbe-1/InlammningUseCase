#!/usr/bin/env bash
#
# Säkerhetsgenomgång med curl (vecka 3-metoden).
#
#   ./granskning.sh https://inlammningusecase.onrender.com
#   ./granskning.sh http://localhost:8080          # samma avbildning, lokalt
#
# Skriptet gör inga ändringar och kräver ingen åtkomst utöver demokontona. Det
# ställer frågor som en inloggad användare med legitim åtkomst skulle kunna
# ställa, och några som en utomstående kan ställa – det är den sortens hot
# missbruksberättelserna i docs/04-user-stories.md handlar om.
#
# Varje kontroll skriver ut förväntat och faktiskt värde. Ett skript som bara
# säger "OK" är ett skript man slutar läsa.
#
# Variabelnamnen är med flit utan å, ä och ö: bash tillåter dem inte i
# identifierare, och felet man får är inte uppenbart.

set -uo pipefail

BAS="${1:-http://localhost:8080}"
LOSEN='Demo!1234'

ok_antal=0
fel_antal=0

kontroll() {
    local namn="$1" vantat="$2" faktiskt="$3"

    if [ "$vantat" = "$faktiskt" ]; then
        printf '  OK    %-56s %s\n' "$namn" "$faktiskt"
        ok_antal=$((ok_antal + 1))
    else
        printf '  FEL   %-56s fick %s, vantade %s\n' "$namn" "$faktiskt" "$vantat"
        fel_antal=$((fel_antal + 1))
    fi
}

kod() {
    curl --silent --output /dev/null --write-out '%{http_code}' --max-time 20 "$@"
}

logga_in() {
    curl --silent --max-time 20 \
        --header 'Content-Type: application/json' \
        --data "{\"email\":\"$1\",\"password\":\"$LOSEN\"}" \
        "$BAS/api/auth/login" \
    | sed -E 's/.*"token":"([^"]+)".*/\1/'
}

echo "Sakerhetsgenomgang av $BAS"
echo

# ---------------------------------------------------------------- 1. Utan token
echo "1. Utan inloggning ska ingenting lamnas ut"

for vag in \
    /api/auth/me \
    /api/advisories/mine \
    /api/advisories/inbox \
    /api/technicians \
    /api/technicians/me/jobs \
    /api/dealers \
    /api/engines/VP-DEMO-GBG \
    /api/analytics/accuracy \
    /api/analytics/dealer-response
do
    kontroll "GET $vag" 401 "$(kod "$BAS$vag")"
done

echo

# -------------------------------------------------------- 2. Inloggning, konton
echo "2. Inloggningen"

kontroll 'POST /api/auth/login med fel losenord' 401 \
    "$(kod --header 'Content-Type: application/json' \
        --data '{"email":"sam@volvopenta.example","password":"fel"}' \
        "$BAS/api/auth/login")"

kontroll 'POST /api/auth/login med okant konto' 401 \
    "$(kod --header 'Content-Type: application/json' \
        --data '{"email":"finns.inte@example.com","password":"fel"}' \
        "$BAS/api/auth/login")"

ANALYTIKER="$(logga_in sam@volvopenta.example)"
CHEF_GBG="$(logga_in chef.goteborg@nordmarin.example)"
CHEF_STO="$(logga_in chef.stockholm@hamnverkstaden.example)"
TEKNIKER="$(logga_in tina@nordmarin.example)"
REGION="$(logga_in region.norden@volvopenta.example)"

kontroll 'Analytikern far en token' 1 "$([ ${#ANALYTIKER} -gt 50 ] && echo 1 || echo 0)"
kontroll 'Verkstadschefen far en token' 1 "$([ ${#CHEF_GBG} -gt 50 ] && echo 1 || echo 0)"

echo

# ------------------------------------------------------------ 3. Roller (MB-1)
echo "3. Rollgranserna - en inloggad anvandare som stracker sig for langt"

kontroll 'MB-1: verkstadschef skapar serviceraad' 403 \
    "$(kod --request POST --header "Authorization: Bearer $CHEF_GBG" \
        --header 'Content-Type: application/json' \
        --data '{"engineSerial":"VP-DEMO-GBG","signalType":"X","advisoryType":"Kontroll","priority":"Hög","observation":"Ett forsok att skapa ett rad som chef, vilket inte ar chefens roll."}' \
        "$BAS/api/advisories")"

kontroll 'MB-6: verkstadschef laser natverksjamforelsen' 403 \
    "$(kod --header "Authorization: Bearer $CHEF_GBG" "$BAS/api/analytics/dealer-response")"

kontroll 'Tekniker laser verkstadens inkorg' 403 \
    "$(kod --header "Authorization: Bearer $TEKNIKER" "$BAS/api/advisories/inbox")"

kontroll 'Tekniker listar verkstadens tekniker' 403 \
    "$(kod --header "Authorization: Bearer $TEKNIKER" "$BAS/api/technicians")"

kontroll 'Verkstadschef slar upp en motor' 403 \
    "$(kod --header "Authorization: Bearer $CHEF_GBG" "$BAS/api/engines/VP-DEMO-GBG")"

kontroll 'Regionkontor registrerar utfall' 403 \
    "$(kod --request POST --header "Authorization: Bearer $REGION" \
        --header 'Content-Type: application/json' \
        --data '{"result":"FelBekräftat","workPerformed":"X","hours":1}' \
        "$BAS/api/advisories/00000000-0000-0000-0000-000000000000/outcome")"

echo

# ----------------------------------------------- 4. Radfiltret over verkstadsgrans
echo "4. Radfiltret - samma roll, nagon annans rader (MB-2)"

RAD_GBG="$(curl --silent --max-time 20 --header "Authorization: Bearer $CHEF_GBG" \
    "$BAS/api/advisories/inbox" | sed -E 's/^\[\{"id":"([^"]+)".*/\1/')"

if [ ${#RAD_GBG} -eq 36 ]; then
    kontroll 'Goteborgschefen laser sitt eget rad' 200 \
        "$(kod --header "Authorization: Bearer $CHEF_GBG" "$BAS/api/advisories/$RAD_GBG")"

    kontroll 'MB-2: Stockholmschefen laser Goteborgs rad' 403 \
        "$(kod --header "Authorization: Bearer $CHEF_STO" "$BAS/api/advisories/$RAD_GBG")"

    kontroll 'MB-2: svarskroppen vid 403 ar tom' 0 \
        "$(curl --silent --max-time 20 --header "Authorization: Bearer $CHEF_STO" \
            "$BAS/api/advisories/$RAD_GBG" | wc -c | tr -d ' ')"

    kontroll 'Stockholmschefen laser handelseloggen pa Goteborgs rad' 403 \
        "$(kod --header "Authorization: Bearer $CHEF_STO" "$BAS/api/advisories/$RAD_GBG/events")"

    kontroll 'Stockholmschefen kvitterar Goteborgs rad' 403 \
        "$(kod --request POST --header "Authorization: Bearer $CHEF_STO" \
            "$BAS/api/advisories/$RAD_GBG/acknowledge")"
else
    echo "  HOPPAR Kunde inte lasa ut nagot rad-ID ur inkorgen"
fi

kontroll 'Okant rad-ID ger 404, inte 500' 404 \
    "$(kod --header "Authorization: Bearer $CHEF_GBG" \
        "$BAS/api/advisories/11111111-2222-3333-4444-555555555555")"

echo

# ------------------------------------------------------------ 5. Token-manipulation
echo "5. Token - det som gar att skriva om i webblasaren"

kontroll 'Pahittad token' 401 \
    "$(kod --header 'Authorization: Bearer inte-en-riktig-token' "$BAS/api/auth/me")"

# Samma token med sista tecknet i signaturen utbytt. Signaturen ska gora hela
# token ogiltig, inte bara "andrad".
TRASIG="${ANALYTIKER%?}X"
kontroll 'Token med manipulerad signatur' 401 \
    "$(kod --header "Authorization: Bearer $TRASIG" "$BAS/api/auth/me")"

# alg=none ar det klassiska felet: en server som litar pa headerns alg-falt
# slapper igenom en osignerad token.
ALG_NONE='eyJhbGciOiJub25lIiwidHlwIjoiSldUIn0.eyJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJBbmFseXRpa2VyIiwiaXNzIjoic2VydmljZXJhYWQiLCJhdWQiOiJzZXJ2aWNlcmFhZCJ9.'
kontroll 'Osignerad token (alg=none)' 401 \
    "$(kod --header "Authorization: Bearer $ALG_NONE" "$BAS/api/auth/me")"

echo

# ------------------------------------------- 6. Behorighet ur kroppen i stallet for token
echo "6. Behorighet ur anropets kropp - gar rollen att skicka med?"

kontroll 'Tekniker skickar med role i kroppen' 403 \
    "$(kod --request POST --header "Authorization: Bearer $TEKNIKER" \
        --header 'Content-Type: application/json' \
        --data '{"comment":"X","role":"Verkstadschef","dealerId":"11111111-1111-1111-1111-111111111111"}' \
        "$BAS/api/advisories/00000000-0000-0000-0000-000000000000/return")"

kontroll 'Verkstadschef skickar med dealerId i query' 200 \
    "$(kod --header "Authorization: Bearer $CHEF_STO" \
        "$BAS/api/advisories/inbox?dealerId=11111111-1111-1111-1111-111111111111")"

echo "        (200 ar ratt har: parametern ignoreras, och svaret ar Stockholms"
echo "         egen inkorg. Kontrollen nedan ar den som betyder nagot.)"

STO_INKORG="$(curl --silent --max-time 20 --header "Authorization: Bearer $CHEF_STO" \
    "$BAS/api/advisories/inbox?dealerId=11111111-1111-1111-1111-111111111111" \
    | grep -o '11111111-1111-1111-1111-111111111111' | head -1)"

kontroll 'Query-parametern andrar inte vilka rader som lamnas ut' '' "$STO_INKORG"

echo

# -------------------------------------------------------------- 7. Metoder och rutter
echo "7. Metoder och rutter som inte ska finnas (MB-7, AK-14.2)"

for metod in PUT DELETE PATCH; do
    kontroll "$metod /api/advisories/{id}/outcome" 404 \
        "$(kod --request "$metod" --header "Authorization: Bearer $ANALYTIKER" \
            "$BAS/api/advisories/00000000-0000-0000-0000-000000000000/outcome")"
done

kontroll 'PATCH /api/advisories/{id}/status finns inte' 404 \
    "$(kod --request PATCH --header "Authorization: Bearer $CHEF_GBG" \
        --header 'Content-Type: application/json' --data '{"status":"Atgardat"}' \
        "$BAS/api/advisories/00000000-0000-0000-0000-000000000000/status")"

kontroll 'Okand api-rutt ger 404, inte klienten' 404 "$(kod "$BAS/api/finns-inte")"

echo

# ----------------------------------------------------------------- 8. Filer och lackor
echo "8. Filer som inte ska ga att hamta"

# Tva svar ar bada korrekta har, och det ar vart att forsta varfor:
#   404 utan innehall - sokvagen ser ut som en fil, och MapFallbackToFile
#       hoppar over sokvagar med filandelse. Filen serveras inte, punkt.
#   200 text/html     - sokvagen ser inte ut som en fil (".git/config" slutar
#       inte pa en andelse), sa klientens reservvag svarar med index.html.
# Det som vore ett fynd ar en annan innehallstyp eller ett innehall som liknar
# den riktiga filen. Kontrollen tittar darfor pa bada.
for fil in \
    /appsettings.json \
    /appsettings.Development.json \
    /web.config \
    /.env \
    /.git/config \
    /InlammningUseCase.dll \
    /serviceraad.db
do
    # Tva anrop i stallet for ett: att dela en strang som innehaller bade
    # svarskropp och metadata gar sonder sa fort kroppen ar tom, och den forsta
    # versionen av det har skriptet gjorde precis det.
    status="$(kod "$BAS$fil")"
    typ="$(curl --silent --output /dev/null --write-out '%{content_type}' --max-time 20 "$BAS$fil")"
    kropp="$(curl --silent --max-time 20 "$BAS$fil")"

    if [ "$status" = '404' ] || [ "${typ%%;*}" = 'text/html' ]; then
        utfall='ej-utlamnad'
    else
        utfall="$status ${typ%%;*}"
    fi

    # Och oavsett statuskod: innehallet far inte vara den riktiga filen.
    case "$kropp" in
        *ConnectionStrings*|*PasswordHash*|*'[core]'*) utfall='LACKER INNEHALL' ;;
    esac

    kontroll "GET $fil ger inte filen" 'ej-utlamnad' "$utfall"
done

echo

# ------------------------------------------------------------------ 9. CORS
echo "9. CORS - far en frammande sida lasa svaren?"

CORS="$(curl --silent --include --max-time 20 \
    --header 'Origin: https://angripare.example' \
    --header "Authorization: Bearer $ANALYTIKER" \
    "$BAS/api/advisories/mine" \
    | grep -ci 'access-control-allow-origin' || true)"

kontroll 'Inget Access-Control-Allow-Origin for frammande origin' 0 "$CORS"

echo

# -------------------------------------------------------------- 10. Svarshuvuden
echo "10. Svarshuvuden"

HUVUDEN="$(curl --silent --include --max-time 20 "$BAS/" || true)"

for huvud in \
    'x-content-type-options' \
    'x-frame-options' \
    'content-security-policy' \
    'referrer-policy'
do
    kontroll "$huvud finns" 1 \
        "$(echo "$HUVUDEN" | grep -ci "^$huvud:" || true)"
done

kontroll 'Server-huvudet avslojar inte servern' 0 \
    "$(echo "$HUVUDEN" | grep -ci '^server: kestrel' || true)"

echo

# ------------------------------------------------------------ 11. Tak for forsok
echo "11. Tak for inloggningsforsok"

TAKKONTO="takkontroll-$(date +%s)@example.com"

for i in 1 2 3 4; do
    kod --header 'Content-Type: application/json' \
        --data "{\"email\":\"$TAKKONTO\",\"password\":\"fel\"}" \
        "$BAS/api/auth/login" > /dev/null
done

kontroll 'Femte forsoket ger 429' 429 \
    "$(kod --header 'Content-Type: application/json' \
        --data "{\"email\":\"$TAKKONTO\",\"password\":\"fel\"}" \
        "$BAS/api/auth/login")"

echo
echo "----------------------------------------------------------------"
printf 'OK: %d    FEL: %d\n' "$ok_antal" "$fel_antal"

[ "$fel_antal" -eq 0 ]
