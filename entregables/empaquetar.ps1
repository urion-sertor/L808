# Monta el paquete de entrega del Sprint 3:  2DAM-<grupo>_Sprint03_Final.zip   (T-X08)
#
# Uso, desde la raíz del repo, en PowerShell:
#     .\entregables\empaquetar.ps1 -Grupo G04
#
# Qué hace:
#   1. Genera el .exe del escritorio (si no está ya en entregables\)
#   2. Genera el APK del móvil (si no está ya en entregables\)
#   3. Copia el código limpio (lo que está en Git: sin venv, bin, obj, build ni .env)
#   4. Añade la memoria, las pruebas E2E y la presentación (carpeta docs\)
#   5. Lo comprime todo en un único zip en el escritorio de Windows
#
# Antes de ejecutarlo: haz commit de todo y pega el enlace del vídeo en docs\Pruebas_E2E.md.

param([string]$Grupo = "GXX")

$ErrorActionPreference = "Stop"
$raiz = Split-Path -Parent $PSScriptRoot
Set-Location $raiz
$ent = Join-Path $raiz "entregables"

function Paso($texto) { Write-Host "`n== $texto" -ForegroundColor Cyan }

# ------------------------------------------------------------------ 1. .exe del escritorio
Paso "1/5 Ejecutable del escritorio"
$exe = Join-Path $ent "L808.Recepcion.exe"
if (Test-Path $exe) { Write-Host "Ya existe: $exe" }
else { & (Join-Path $raiz "escritorio\publicar.ps1") }

# ------------------------------------------------------------------ 2. APK del móvil
Paso "2/5 APK del móvil"
$apk = Join-Path $ent "L808.apk"
if (Test-Path $apk) { Write-Host "Ya existe: $apk" }
else {
    # Java y el SDK de Android: los de Android Studio, si no están configurados
    if (-not $env:JAVA_HOME) {
        $jbr = "C:\Program Files\Android\Android Studio\jbr"
        if (Test-Path $jbr) { $env:JAVA_HOME = $jbr }
    }
    if (-not $env:ANDROID_HOME) {
        $sdk = Join-Path $env:LOCALAPPDATA "Android\Sdk"
        if (Test-Path $sdk) { $env:ANDROID_HOME = $sdk }
    }
    Push-Location (Join-Path $raiz "movil")
    try { .\gradlew.bat assembleDebug } finally { Pop-Location }
    Copy-Item (Join-Path $raiz "movil\app\build\outputs\apk\debug\app-debug.apk") $apk -Force
    Write-Host "Listo: $apk"
}

# ------------------------------------------------------------------ 3. Código limpio
Paso "3/5 Código fuente (solo lo que está en Git)"
$nombre = "2DAM-$Grupo" + "_Sprint03_Final"
$tmp = Join-Path $env:TEMP $nombre
if (Test-Path $tmp) { Remove-Item $tmp -Recurse -Force }
New-Item -ItemType Directory -Path $tmp | Out-Null

$codigoZip = Join-Path $env:TEMP "l808_codigo.zip"
git archive --format=zip -o $codigoZip HEAD
$dirCodigo = Join-Path $tmp "1_Codigo_fuente\L808"
Expand-Archive $codigoZip -DestinationPath $dirCodigo
Remove-Item $codigoZip
Copy-Item $exe (Join-Path $dirCodigo "entregables") -Force
Copy-Item $apk (Join-Path $dirCodigo "entregables") -Force

# ------------------------------------------------------------------ 4. Documentos
Paso "4/5 Memoria, pruebas E2E y presentación"
$docs = Join-Path $raiz "docs"
New-Item -ItemType Directory -Path (Join-Path $tmp "2_Memoria_tecnica"), (Join-Path $tmp "3_Pruebas_E2E"), (Join-Path $tmp "4_Presentacion") | Out-Null
Copy-Item (Join-Path $docs "Memoria_Frontend_L808.pdf") (Join-Path $tmp "2_Memoria_tecnica")
Copy-Item (Join-Path $docs "Pruebas_E2E.md") (Join-Path $tmp "3_Pruebas_E2E")
Copy-Item (Join-Path $docs "Presentacion_L808_Sprint3.pdf") (Join-Path $tmp "4_Presentacion")
Get-ChildItem $ent -Filter *.mp4 -ErrorAction SilentlyContinue | ForEach-Object {
    Copy-Item $_.FullName (Join-Path $tmp "3_Pruebas_E2E")
    Write-Host "Vídeo añadido: $($_.Name)"
}
if (Select-String -Path (Join-Path $docs "Pruebas_E2E.md") -Pattern "PEGAR_AQUI" -Quiet) {
    Write-Host "OJO: falta pegar el enlace del vídeo en docs\Pruebas_E2E.md" -ForegroundColor Yellow
}

# ------------------------------------------------------------------ 5. Zip
Paso "5/5 Comprimir"
$destino = Join-Path ([Environment]::GetFolderPath("Desktop")) "$nombre.zip"
if (Test-Path $destino) { Remove-Item $destino -Force }
Compress-Archive -Path (Join-Path $tmp "*") -DestinationPath $destino
Remove-Item $tmp -Recurse -Force

Write-Host "`nListo: $destino" -ForegroundColor Green
Write-Host "Contiene: 1_Codigo_fuente (con el APK y el .exe en entregables), 2_Memoria_tecnica, 3_Pruebas_E2E y 4_Presentacion."
