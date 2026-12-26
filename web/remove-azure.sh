#!/usr/bin/env bash
# Takes Multimine off Azure. Run it in Azure Cloud Shell: bash remove-azure.sh
# It deletes the resource group that setup-azure.sh made, and touches nothing else.
set -euo pipefail
GROUP=multimine

echo "Using this Azure subscription:"
az account show --query name --output tsv
if [ "$(az group exists --name $GROUP)" != "true" ]; then
  echo "There is no \"$GROUP\" group here, so there is nothing to remove."
  exit 0
fi

FOUND=$(az resource list --resource-group $GROUP --query "[].[type, name]" --output tsv)
echo
echo "The \"$GROUP\" group holds:"
echo "${FOUND:-(nothing)}"
OTHER=$(echo "$FOUND" | grep -viE '^microsoft\.web/(serverfarms[[:space:]]+multimine|sites[[:space:]]+multimine-[a-z0-9-]+)$' | grep -v '^$' || true)
if [ -n "$OTHER" ]; then
  echo
  echo "STOPPED: setup-azure.sh didn't make these, so nothing was deleted:"
  echo "$OTHER"
  exit 1
fi

echo
echo "Deleting it can't be undone. The website address and password will be gone."
read -r -p "Type delete to go ahead: " ANSWER || true
if [ "${ANSWER:-}" != "delete" ]; then
  echo "Nothing was deleted."
  exit 1
fi
echo "Deleting. This can take a few minutes..."
az group delete --name $GROUP --yes
if [ "$(az group exists --name $GROUP)" = "false" ]; then
  echo "Done. Multimine is off Azure."
else
  echo "Azure still lists the group. Look again in a few minutes in the Azure portal."
  exit 1
fi
