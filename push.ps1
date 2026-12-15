# Crea el repo en tu usuario, lo marca como plantilla y sube todo. Requiere: git, gh (gh auth login).
param([string]$Repo = "skills-spec-driven-pedidos")
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
if (-not (Test-Path .git)) { git init -b main | Out-Null }
git add -A
git commit -m "chore: base del taller spec-driven" 2>$null
$user = gh api user --jq .login
gh repo create "$user/$Repo" --public --source . --remote origin --push
gh repo edit "$user/$Repo" --template
Write-Host "Listo: https://github.com/$user/$Repo  ->  Use this template para crear la copia del ejercicio."
