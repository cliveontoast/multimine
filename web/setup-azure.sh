#!/bin/bash
# Puts Multimine on Azure's Free (F1) plan, or updates it. Run it in Azure Cloud Shell:
#   unzip -o multimine-online.zip -d multimine && bash multimine/setup-azure.sh
# Run again, it updates the site that is there. To name the site to overwrite:
#   bash multimine/setup-azure.sh multimine-xxxxxx
# F1 stops when its daily allowance is used up. It cannot charge.
set -euo pipefail
cd "$(dirname "$0")"
GROUP=multimine
REGION=australiaeast
WANTED=""
for given in "$@"; do
  given="${given#http*://}"
  given="${given%%.*}"
  case "$given" in
    multimine-*) WANTED="${given%%/*}" ;;
    *[!a-z0-9]* | "") echo "STOPPED: \"$given\" is not a site name like multimine-xxxxxx, or a region. Nothing was changed."; exit 1 ;;
    *) REGION="$given" ;;
  esac
done

echo "Using this Azure subscription:"
az account show --query name --output tsv

if [ -n "$WANTED" ]; then
  SITES=$(az webapp list --resource-group $GROUP --query "[].name" --output tsv 2>/dev/null || true)
  if ! grep -qxF -- "$WANTED" <<< "$SITES"; then
    echo "STOPPED: there is no $WANTED in the \"$GROUP\" group. Nothing was changed. The sites there are:"
    echo "${SITES:-(none)}"
    exit 1
  fi
fi

NAME="$WANTED"
if [ "$(az group exists --name $GROUP)" = "true" ]; then
  [ -n "$NAME" ] || NAME=$(az webapp list --resource-group $GROUP --query "[0].name" --output tsv)
else
  az group create --name $GROUP --location "$REGION" --output none
fi

if [ -z "$NAME" ]; then
  echo "Creating the free plan..."
  az appservice plan create --name $GROUP --resource-group $GROUP --location "$REGION" --sku F1 --is-linux --output none
fi

# Nothing goes further unless every plan here is the free one.
SKUS=$(az appservice plan list --resource-group $GROUP --query "[].sku.name" --output tsv | sort -u)
if [ "$SKUS" != "F1" ]; then
  echo "STOPPED: expected only the free plan F1, but found: ${SKUS:-none}. Nothing was put online."
  exit 1
fi

if [ -z "$NAME" ]; then
  letters() { LC_ALL=C tr -dc a-z < <(head -c 4096 /dev/urandom) | head -c "$1"; }
  NAME="multimine-$(letters 6)"
  # Azure's own name for Node.js 24, whichever way it spells it today.
  RUNTIME=$(az webapp list-runtimes --os linux --output tsv | grep -ioE 'node[:|]24[-a-z]*' | head -1 | tr '|' ':' || true)
  echo "Creating the website..."
  az webapp create --name "$NAME" --resource-group $GROUP --plan $GROUP --runtime "${RUNTIME:-NODE:24-lts}" --output none
  az webapp update --name "$NAME" --resource-group $GROUP --https-only true --output none
  az webapp config set --name "$NAME" --resource-group $GROUP --http20-enabled true --output none
  az webapp config appsettings set --name "$NAME" --resource-group $GROUP --output none \
    --settings "MULTIMINE_PASSWORD=$(letters 12)" SCM_DO_BUILD_DURING_DEPLOYMENT=false
fi

echo "Sending the game to $NAME..."
rm -f /tmp/multimine-site.zip
zip -qr /tmp/multimine-site.zip server.mjs package.json public
az webapp deploy --name "$NAME" --resource-group $GROUP --src-path /tmp/multimine-site.zip --type zip --output none

EXTRA=$(az resource list --resource-group $GROUP --query "[].type" --output tsv | grep -viE '^microsoft\.web/(serverfarms|sites)$' || true)
if [ -n "$EXTRA" ]; then
  echo "WARNING: Azure also made these, which may be able to charge. Tell Claude before going on:"
  echo "$EXTRA"
fi

PASSWORD=$(az webapp config appsettings list --name "$NAME" --resource-group $GROUP --query "[?name=='MULTIMINE_PASSWORD'].value" --output tsv)
ADDRESS=$(az webapp show --name "$NAME" --resource-group $GROUP --query defaultHostName --output tsv)

echo "Waiting for it to wake up. This can take a few minutes..."
for try in $(seq 30); do
  if curl -fsS -m 20 "https://$ADDRESS/api/info" 2>/dev/null | grep -q multimine; then READY=yes; break; fi
  sleep 10
done
[ -n "${READY:-}" ] || echo "It has not answered yet. Try the address below in a few minutes, and tell Claude if it still fails."
echo
echo "Multimine is at:  https://$ADDRESS"
echo "The password is:  $PASSWORD"
echo "After a quiet spell, the first visit can take a minute."
