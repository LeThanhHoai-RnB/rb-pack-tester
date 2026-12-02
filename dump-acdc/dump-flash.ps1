param(
  [string]$Ccxml   = "F28379D_XDS100v2.ccxml",
  [string]$OutFile = "acdc-dsp.bin",
  [string]$Start   = "0x080000",
  [string]$Size    = "0x40000",   # 256KB (0x40000); F28379D 1MB = 0x100000
  [string]$DsLite  = ""
)

# ---- Tim dslite.bat cua UniFlash (neu khong truyen tham so) ----
if (-not $DsLite) {
  $candidates = Get-ChildItem -Path "C:\ti" -Filter "dslite.bat" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
  if (-not $candidates) {
    Write-Error "KHONG tim thay dslite.bat. Truyen -DsLite 'C:\ti\uniflash_9.7.2\dslite.bat'"
    exit 1
  }
  $DsLite = $candidates
}

Write-Host "DsLite : $DsLite"
Write-Host "Target  : $Ccxml"
Write-Host "Addr    : $Start  size $Size"
Write-Host "Output  : $OutFile"

# ---- Doc (export) flash: dslite --mode memory ----
# GHI CHU: mode 'memory' = export bo nho ra file (DOC). mode 'flash' = NAP (GHI) - KHONG dung.
& $DsLite --mode memory --config $Ccxml --addr $Start --size $Size --output $OutFile

if ($LASTEXITCODE -ne 0) {
  Write-Host "dslite exit=$LASTEXITCODE (co the CSM chan, sai chip, hoac chua co XDS)"
  Write-Host "Kiem tra cu phap: dslite.bat --mode memory --help"
  exit $LASTEXITCODE
}

# ---- SHA256 ----
if (Test-Path $OutFile) {
  $h = Get-FileHash -LiteralPath $OutFile -Algorithm SHA256
  Write-Host ""
  Write-Host "OK -> $OutFile"
  Write-Host "size  : $((Get-Item $OutFile).Length) bytes"
  Write-Host "sha256: $($h.Hash)"
} else {
  Write-Error "Khong tao duoc file output"
  exit 1
}
