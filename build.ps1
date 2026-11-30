# Build rb-pack-tester (clean-room module cầu firmware)
$ErrorActionPreference = 'Stop'

$tools = 'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\tools'
$env:PATH = "$tools\arm-none-eabi\bin;$tools\cmake\bin;$tools\ninja;$env:PATH"

Set-Location $PSScriptRoot

cmake -B build -G Ninja -DCMAKE_TOOLCHAIN_FILE="cmake/arm-none-eabi-toolchain.cmake"
if ($LASTEXITCODE -ne 0) { Write-Host "CONFIGURE FAILED" -ForegroundColor Red; exit $LASTEXITCODE }

cmake --build build
exit $LASTEXITCODE
