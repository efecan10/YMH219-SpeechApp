$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    dotnet build -c Release --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Derleme başarısız.' }
    $exe = Join-Path (Get-Location) 'src/SpeechApp/bin/Release/net10.0-windows/SpeechApp.exe'
    $run = Start-Process -FilePath $exe -ArgumentList '--self-test' -PassThru -WindowStyle Hidden
    if (-not $run.WaitForExit(60000)) { $run.Kill(); throw 'Test zaman aşımı.' }
    Get-Content test-results.txt -Encoding UTF8
    if ($run.ExitCode -ne 0) { throw 'İşlev testi başarısız.' }
} finally { Pop-Location }
