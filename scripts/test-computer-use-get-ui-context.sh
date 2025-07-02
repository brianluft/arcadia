#!/bin/bash
cd "$( dirname "${BASH_SOURCE[0]}" )"
cd ..

mkdir -p temp

echo "Testing get-ui-context command..."
build/dotnet/ComputerUse.exe get-ui-context --outputFile "temp/ui-context.txt"
echo "UI context written to temp/ui-context.txt"
