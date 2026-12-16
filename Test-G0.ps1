param([string]$Unity = 'C:\Program Files\Unity\Hub\Editor\6000.2.9f1\Editor\Unity.exe')
$ErrorActionPreference = "Stop"
$logs = Join-Path $PSScriptRoot Logs
New-Item -ItemType Directory -Force $logs | Out-Null
foreach ($mode in 'EditMode','PlayMode') {
    $result = Join-Path $logs "$mode.xml"
    $log = Join-Path $logs "$mode.log"
    $arguments = "-batchmode -nographics -projectPath `"$PSScriptRoot`" -runTests -testPlatform $mode -testResults `"$result`" -logFile `"$log`""
    $start = Get-Date
    $process = Start-Process -FilePath $Unity -WindowStyle Hidden -ArgumentList $arguments -Wait -PassThru
    Write-Output "$mode exit $($process.ExitCode)"
    if ($process.ExitCode -ne 0 -or (Get-Item $result).LastWriteTime -lt $start) { throw "Check $log" }
    $report = ([xml](Get-Content $result -Raw)).'test-run'
    Write-Output "$($report.passed) passed, $($report.failed) failed"
    if ($report.result -ne 'Passed' -or [int]$report.passed -lt 1) { throw "Check $result" }
}
