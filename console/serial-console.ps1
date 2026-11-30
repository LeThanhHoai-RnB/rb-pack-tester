param(
  [string]$Port = 'COM9',
  [int]$Baud = 115200,
  [string]$Dir = 'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\console'
)
$LogFile   = Join-Path $Dir 'uart.log'
$CmdFile   = Join-Path $Dir 'uart.cmd'
$StateFile = Join-Path $Dir 'uart.state'

$ErrorActionPreference = 'Continue'

function Set-State([string]$s) { Set-Content -LiteralPath $StateFile -Value $s -Encoding ASCII }
function Log([string]$t) { if ($t) { Add-Content -LiteralPath $LogFile -Value $t -NoNewline -Encoding ASCII } }

Set-State 'STARTING'

$p = New-Object System.IO.Ports.SerialPort($Port, $Baud, 'None', 8, 'One')
$p.ReadTimeout  = 150
$p.WriteTimeout = 500
$p.DtrEnable    = $false
$p.RtsEnable    = $false
$p.Handshake    = 'None'
$p.Encoding     = [System.Text.Encoding]::ASCII

try { $p.Open() } catch { Set-State "OPEN_FAIL: $($_.Exception.Message)"; exit 1 }

Set-State 'OPEN'
Log "`r`n=== CONSOLE START $(Get-Date -Format o)  port=$Port baud=$Baud ===`r`n"

$buf = ''
$interrupted = $false
$sentLines = 0

while ($p.IsOpen) {
  # ---- RX ----
  try {
    $chunk = $p.ReadExisting()
    if ($chunk -and $chunk.Length -gt 0) {
      $buf += $chunk
      Log $chunk
      if ($buf.Length -gt 8192) { $buf = $buf.Substring($buf.Length - 4096) }
      if (-not $interrupted -and ($buf -match 'autoboot')) {
        Start-Sleep -Milliseconds 150
        $p.Write("`r")
        Log "`r`n<<<AUTO-INTERRUPT(ENTER)>>>`r`n"
        $interrupted = $true
        Set-State 'U-BOOT-INTERRUPTED'
      }
      elseif ($buf -match 'STM32MP>') { Set-State 'AT_UBOOT_PROMPT' }
      elseif ($buf -match 'login:') { Set-State 'AT_LOGIN_PROMPT' }
    }
  } catch { }

  # ---- TX queue (line-based; RAW:<hex> => raw bytes; else line + CR) ----
  if (Test-Path -LiteralPath $CmdFile) {
    $lines = Get-Content -LiteralPath $CmdFile -Encoding ASCII
    if ($lines -and $lines.Count -gt $sentLines) {
      for ($i = $sentLines; $i -lt $lines.Count; $i++) {
        $ln = $lines[$i]
        if ($ln -match '^RAW:([0-9A-Fa-f\s]+)$') {
          $hex = ($Matches[1] -replace '\s','')
          if (($hex.Length % 2) -eq 0 -and $hex.Length -gt 0) {
            $bytes = New-Object byte[] ($hex.Length/2)
            for ($j=0; $j -lt $bytes.Length; $j++) { $bytes[$j] = [Convert]::ToByte($hex.Substring($j*2,2),16) }
            $p.Write($bytes,0,$bytes.Length)
            Log "`r`n<<<TX RAW: $hex>>>`r`n"
          }
        } else {
          $p.Write($ln + "`r")
          Log "`r`n<<<TX: $ln>>>`r`n"
        }
      }
      $sentLines = $lines.Count
    }
  }

  Start-Sleep -Milliseconds 40
}

Set-State 'CLOSED'
