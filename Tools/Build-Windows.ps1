param([string]$Output = 'Builds/Windows/MagicEscape.exe')
$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$env:MAGICESCAPE_BUILD_PATH=[IO.Path]::GetFullPath((Join-Path (Get-Location) $Output))
try {
    & powershell -ExecutionPolicy Bypass -File Tools/Run-Unity.ps1 -Name warehouse/s11-build -Method MagicEscape.EditorTools.WarehousePlayerBuilder.BuildWindows
    if($LASTEXITCODE -ne 0){throw "Unity build failed ($LASTEXITCODE)"}
    if (!(Test-Path -LiteralPath $env:MAGICESCAPE_BUILD_PATH)) { throw "Player executable missing" }
    Write-Output "Player: $env:MAGICESCAPE_BUILD_PATH"
} finally {Remove-Item Env:MAGICESCAPE_BUILD_PATH -ErrorAction SilentlyContinue}
