Param()

# PowerShell setup script: restore and build both projects
$Root = Split-Path -Parent $MyInvocation.MyCommand.Definition
Set-Location $Root

Write-Host "Cleaning bin/obj folders..."
Get-ChildItem -Path . -Include bin,obj -Recurse -Directory -Force | ForEach-Object { Remove-Item $_.FullName -Recurse -Force -ErrorAction SilentlyContinue }

Write-Host "Running dotnet restore..."
dotnet restore

Write-Host "Running dotnet build..."
dotnet build

Write-Host "Setup complete. Use 'dotnet run --project <ProjectPath>' to run a service."
