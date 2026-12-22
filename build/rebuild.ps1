Set-Location -LiteralPath (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) { $csc = 'csc.exe' }
& $csc '@build.rsp'
Write-Output ("exit=" + $LASTEXITCODE)
if (Test-Path 'out\LittleWhaleCursor.exe') {
  Get-Item 'out\LittleWhaleCursor.exe' | Select-Object Length,LastWriteTime
}
