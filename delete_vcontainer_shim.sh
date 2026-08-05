#!/bin/sh
# Run this from the repository root to remove the VContainer shim files and commit the deletion.
# This script must be executed in a local clone with write access.

set -e

echo "Deleting VContainer shim files..."

git rm -r --quiet client/Assets/Scripts/Bootstrap/VContainerShim || true

git rm -r --quiet client/Assets/Scripts/Bootstrap/VContainerShim || true

git commit -m "chore: remove VContainer shim (replace with official package)"

echo "Shim files removed and commit created. Push the commit to the feature branch to complete deletion."
