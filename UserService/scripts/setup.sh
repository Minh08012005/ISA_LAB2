#!/usr/bin/env bash
set -euo pipefail

# Bash setup script: restore and build both projects
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

echo "Cleaning bin/obj folders..."
find . -type d \( -name bin -o -name obj \) -prune -exec rm -rf '{}' + || true

echo "Running dotnet restore..."
dotnet restore

echo "Running dotnet build..."
dotnet build

echo "Setup complete. Use 'dotnet run --project <ProjectPath>' to run a service."
