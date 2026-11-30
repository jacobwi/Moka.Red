#!/usr/bin/env bash
# Fails when a package in the given folder holds contentFiles. NuGet adds those to every consuming project as items of
# its own, so a stylesheet there becomes a wwwroot file of the app or library that references the package, and ships a
# second time with it. Static web assets go out under staticwebassets/ instead.
# Usage: scripts/check-package-contents.sh <folder with .nupkg files>
set -euo pipefail

folder="${1:?folder with .nupkg files}"

shopt -s nullglob
packages=("$folder"/*.nupkg)
if (( ${#packages[@]} == 0 )); then
  echo "::error::No packages in $folder"
  exit 1
fi

found=0
for package in "${packages[@]}"; do
  # Listed once into a variable: piping unzip into grep -q can end unzip with SIGPIPE, which pipefail reports as a miss.
  files=$(unzip -Z1 "$package")
  content=$(grep -E '^contentFiles/' <<< "$files" || true)
  if [[ -n "$content" ]]; then
    echo "::error::$(basename "$package") hands consumers content files:"
    echo "$content"
    found=1
  fi
done

if (( found )); then
  exit 1
fi
echo "None of the ${#packages[@]} packages hands its consumers content files."
