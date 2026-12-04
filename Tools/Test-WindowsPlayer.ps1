param(
    [string]$Player = 'Builds/Windows/MagicEscape.exe',
    [string]$Evidence = 'Builds/PlayerSmoke'
)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$running = @(Get-CimInstance Win32_Process | Where-Object {
    $_.ExecutablePath -like '*\Editor\Unity.exe' -or $_.ExecutablePath -eq [IO.Path]::GetFullPath($Player)
})
if ($running.Count -gt 0) { throw 'Close Unity Editor and the existing player before smoke validation.' }
$headroom = (Get-CimInstance Win32_OperatingSystem).FreeVirtualMemory / 1MB
if ($headroom -lt 6) { throw 'Player launch refused: free commit headroom below 6 GB.' }
$exe = (Resolve-Path -LiteralPath $Player).Path
$destination = [IO.Path]::GetFullPath((Join-Path (Get-Location) $Evidence))
if (Test-Path -LiteralPath $destination) { throw "Use a new evidence directory: $destination" }
New-Item -ItemType Directory -Path $destination | Out-Null
$log = Join-Path $destination 'Player.log'
# No --desktop override: exercise Automatic startup on this no-HMD machine.
$p = Start-Process $exe -ArgumentList "-logFile `"$log`" --warehouse-smoke `"$destination`"" -WindowStyle Hidden -PassThru
if (!$p.WaitForExit(130000)) {
    $p.Kill(); $p.WaitForExit()
    throw "Player smoke timed out; inspect $log"
}
if ($p.ExitCode -ne 0) { throw "Player exited $($p.ExitCode); inspect $log" }
$result = Get-Content (Join-Path $destination 'result.json') -Raw | ConvertFrom-Json
if (!$result.passed -or $result.managedErrors -ne 0) { throw 'Player smoke did not pass.' }
$failures = @(Select-String -LiteralPath $log -Pattern 'Exception:', 'Assertion failed', '(^|\s)Error:', '\[Error\s*\]', 'XR_ERROR_', 'PLAYER_SMOKE timeout')
if ($failures.Count -gt 0) { throw "Player.log contains error diagnostics; inspect $log" }
Write-Output "PASS player exit=0; managed errors=0; evidence=$destination; log=$log"
