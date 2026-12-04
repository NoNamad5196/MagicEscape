param([string]$Name, [string]$Method, [switch]$Tests, [string]$TestFilter, [ValidateSet("PlayMode","EditMode")][string]$TestPlatform = "PlayMode")
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe'
$freeCommitGB = (Get-CimInstance Win32_OperatingSystem).FreeVirtualMemory / 1MB
Write-Output ('Free commit headroom: {0:N2} GB' -f $freeCommitGB)
if ($freeCommitGB -lt 6) { throw "Unity launch refused: free commit headroom $freeCommitGB GB is below 6 GB." }
$runningEditors = @(Get-CimInstance Win32_Process | Where-Object { $_.ExecutablePath -like '*\Editor\Unity.exe' })
if ($runningEditors.Count -gt 0) { throw ('Unity launch refused: Editor already running (PID ' + ($runningEditors.ProcessId -join ', ') + ').') }
$project = (Resolve-Path UnityProject).Path
$log = Join-Path (Get-Location) "docs/validation/$Name.log"
$arguments = "-batchmode -projectPath `"$project`" -logFile `"$log`""
if ($Tests) {
    $result = Join-Path (Get-Location) "docs/validation/$Name.xml"
    if (Test-Path -LiteralPath $result) { throw "Refusing to overwrite an existing test result: $result" }
    $arguments += " -runTests -testPlatform $TestPlatform -testResults `"$result`""
    if ($TestFilter) { $arguments += " -testFilter `"$TestFilter`"" }
} else { $arguments += " -quit -executeMethod $Method" }
# Snapshot before launching Unity as its initial import may also reserialize shared assets / fonts.
$preserved = @{}
if ($Tests -or $Method -like "*Warehouse*") {
    git ls-files UnityProject/Assets/DefaultVolumeProfile.asset UnityProject/Assets/UniversalRenderPipelineGlobalSettings.asset UnityProject/ProjectSettings/ProjectSettings.asset UnityProject/Assets/XR docs/validation UnityProject/Assets/Fonts UnityProject/Assets/Settings UnityProject/Assets/Prefabs UnityProject/Assets/Data UnityProject/Assets/Art/S10c/Icons UnityProject/Assets/Scenes/Classroom.unity | ForEach-Object {
        if ($_ -notlike 'docs/validation/warehouse/stage13-*' -and $_ -notlike 'docs/validation/warehouse/stage15-*' -and $_ -notlike 'UnityProject/Assets/Settings/*Warehouse*' -and $_ -ne 'docs/validation/warehouse/scene-manifest.txt' -and (Test-Path -LiteralPath $_)) {
            $preserved[$_] = [System.IO.File]::ReadAllBytes((Join-Path (Get-Location) $_))
        }
    }
}
$p = Start-Process $editor -ArgumentList $arguments -WindowStyle Hidden -PassThru
try { $p.WaitForExit() } finally {
    foreach ($file in $preserved.Keys) {
        $path = Join-Path (Get-Location) $file
        # Import workers can retain memory-mapped font files after Editor exits.
        # Do not rewrite unchanged files; retry changed files until those handles close.
        if ((Test-Path -LiteralPath $path) -and [Convert]::ToBase64String([IO.File]::ReadAllBytes($path)) -eq [Convert]::ToBase64String($preserved[$file])) { continue }
        for ($attempt = 0; ; $attempt++) {
            try { [IO.File]::WriteAllBytes($path, $preserved[$file]); break }
            catch { if ($attempt -ge 29) { throw }; Start-Sleep -Seconds 1 }
        }
    }
}
Write-Output "Unity exit=$($p.ExitCode); log=$log"
Select-String -Path $log -Pattern 'error CS','^[A-Za-z.]*Exception:','Error:' | ForEach-Object { $_.Line }
if ($Tests -and (Test-Path $result)) {
    [xml]$xml = Get-Content $result
    $xml.'test-run' | Select-Object result,total,passed,failed,skipped
    if ($xml.'test-run'.result -ne 'Passed') { exit 1 }
}
if ($Tests -and !(Test-Path -LiteralPath $result)) { throw "Unity did not produce test results: $result" }
exit $p.ExitCode

