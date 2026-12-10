# Genera el ejecutable de la app de escritorio (T-X07)
# Uso: desde la carpeta escritorio/, en PowerShell:   .\publicar.ps1
# Resultado: ..\entregables\L808.Recepcion.exe (un solo archivo, no necesita tener .NET instalado)

$ErrorActionPreference = "Stop"
$salida = Join-Path $PSScriptRoot "..\entregables"
$temporal = Join-Path $PSScriptRoot "publicacion"

dotnet publish (Join-Path $PSScriptRoot "L808.Recepcion\L808.Recepcion.csproj") `
    -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $temporal

New-Item -ItemType Directory -Force -Path $salida | Out-Null
Copy-Item (Join-Path $temporal "L808.Recepcion.exe") $salida -Force
Remove-Item $temporal -Recurse -Force

Write-Host ""
Write-Host "Listo: entregables\L808.Recepcion.exe" -ForegroundColor Green
Write-Host "Recuerda: la API tiene que estar encendida en http://127.0.0.1:8000 para usarlo."
