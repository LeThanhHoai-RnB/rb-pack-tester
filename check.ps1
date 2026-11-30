# check.ps1 — tự động hoá gen -> build -> test (tương đương `make check`)
# Chạy:  .\check.ps1
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$TOOLS = 'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\tools'
$py    = 'C:\Users\h\AppData\Local\Programs\Python\Python312\python.exe'
$tcc   = Join-Path $TOOLS 'tcc\tcc\tcc.exe'
$failed = $false

function Step([string]$name) { Write-Host "`n=== $name ===" -ForegroundColor Cyan }

# 1) gen bảng DBC từ file .dbc
Step '1/4 gen dbc_table.h'
& $py tools\dbc_tool.py gen-c tools\example.dbc | Out-File generated\dbc_table.h -Encoding ascii
if ($LASTEXITCODE -ne 0) { Write-Host 'GEN FAIL' -ForegroundColor Red; $failed = $true }

# 2) build firmware (arm-none-eabi-gcc)
Step '2/4 build firmware'
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force
& .\build-manual.ps1
if ($LASTEXITCODE -ne 0) { Write-Host 'BUILD FAIL' -ForegroundColor Red; $failed = $true }

# 3) host self-test: decode + encode (C vs Python)
Step '3/4 host self-test (C vs Python)'
& $tcc -I inc -I generated -I test test\db_self_test_host.c src\dbc_engine.c -o build\db_self_test_host.exe
if ($LASTEXITCODE -ne 0) {
    Write-Host 'TCC FAIL' -ForegroundColor Red; $failed = $true
} else {
    $out = & .\build\db_self_test_host.exe
    $out
    if ($LASTEXITCODE -ne 0) { Write-Host 'HOST TEST FAIL' -ForegroundColor Red; $failed = $true }
}

# 4) python encode/decode round-trip (reference)
Step '4/4 python encode/decode round-trip'
$pycode = @'
import sys
sys.path.insert(0, r"tools")
from dbc import parse_dbc, encode_message, decode_message
db = parse_dbc(r"tools/example.dbc")
msg = db.get(0x101)
data = encode_message(msg, {"pack_voltage": 52.0, "pack_current": 10.0})
vals = decode_message(msg, data)
ok = abs(vals["pack_voltage"] - 52.0) < 0.01 and abs(vals["pack_current"] - 10.0) < 0.01
print("encode:", data.hex(" ").upper())
print("decode:", vals, "->", "OK" if ok else "FAIL")
sys.exit(0 if ok else 1)
'@
$out = $pycode | & $py -
$out
if ($LASTEXITCODE -ne 0) { Write-Host 'PYTHON FAIL' -ForegroundColor Red; $failed = $true }

# summary
Write-Host ''
if ($failed) { Write-Host 'CHECK FAILED' -ForegroundColor Red; exit 1 }
else { Write-Host 'CHECK OK - all steps passed' -ForegroundColor Green; exit 0 }
