param(
  [Parameter(Mandatory)][int]$Port,
  [Parameter(Mandatory)][string]$Label,
  [string]$ReportDir
)

Write-Host "==================== $Label (port $Port) ===================="
$principal = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
Write-Host "Diagnostics shell elevated: $($principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))"

Write-Host '--- Wv2Host processes'
Get-CimInstance Win32_Process -Filter "Name='Wv2Host.exe'" |
  Select-Object ProcessId, ParentProcessId, CommandLine | Format-List | Out-String | Write-Host

Write-Host '--- msedgewebview2.exe browser processes (no --type=)'
Get-CimInstance Win32_Process -Filter "Name='msedgewebview2.exe'" |
  Where-Object { $_.CommandLine -notmatch '--type=' } |
  Select-Object ProcessId, ParentProcessId, CommandLine | Format-List | Out-String -Width 4096 | Write-Host

Write-Host "--- Listening on $Port"
Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue |
  Select-Object LocalAddress, LocalPort, OwningProcess | Format-Table | Out-String | Write-Host

Write-Host '--- localhost resolves to'
[Net.Dns]::GetHostAddresses('localhost') | ForEach-Object { Write-Host "  $_" }

Write-Host '--- /json/version'
foreach ($h in '127.0.0.1', 'localhost', '[::1]') {
  try {
    $r = Invoke-WebRequest -UseBasicParsing -TimeoutSec 5 "http://${h}:$Port/json/version"
    $body = $r.Content -replace '\s+', ' '
    Write-Host "  $h -> $($r.StatusCode) $($body.Substring(0, [Math]::Min(160, $body.Length)))"
  } catch {
    Write-Host "  $h -> FAILED: $($_.Exception.Message)"
  }
}

if ($ReportDir -and (Test-Path $ReportDir)) {
  Write-Host "--- Reports written by Wv2Host ($ReportDir)"
  Get-ChildItem $ReportDir -Filter 'report-*.txt' | ForEach-Object { Get-Content $_.FullName | ForEach-Object { Write-Host "  $_" } }
}
