# Manual build (direct gcc) — dùng khi ninja không chạy trong sandbox.
$ErrorActionPreference = 'Stop'
$bin = 'C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\tools\arm-none-eabi\bin'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force -Path build | Out-Null

$cflags = @('-mcpu=cortex-m4','-mthumb','-mfloat-abi=soft','-ffunction-sections','-fdata-sections','-ffreestanding','-Wall','-Wextra','-Iinc','-Igenerated','-Itest')

function Run-Gcc { param([string[]]$Flags, [string]$Src, [string]$Out)
    & "$bin\arm-none-eabi-gcc.exe" @Flags -c $Src -o $Out
    if ($LASTEXITCODE -ne 0) { throw "gcc failed on $Src" }
}

Run-Gcc -Flags @('-mcpu=cortex-m4','-mthumb') -Src 'startup/startup_stm32g4.s' -Out 'build/startup.o'
Run-Gcc -Flags $cflags -Src 'src/main.c'       -Out 'build/main.o'
Run-Gcc -Flags $cflags -Src 'src/dbc_engine.c' -Out 'build/dbc_engine.o'
Run-Gcc -Flags $cflags -Src 'src/can_bridge.c' -Out 'build/can_bridge.o'
Run-Gcc -Flags $cflags -Src 'src/safety.c'     -Out 'build/safety.o'
Run-Gcc -Flags $cflags -Src 'src/db_self_test.c' -Out 'build/db_self_test.o'

Write-Host '=== link ==='
$linkArgs = @('-mcpu=cortex-m4','-mthumb','-mfloat-abi=soft','-nostartfiles',
              '--specs=nano.specs','--specs=nosys.specs',
              '-T','linker/STM32G474VETx.ld',
              '-Wl,--gc-sections',
              '-Wl,-Map=build/rb-pack-tester.map',
              'build/startup.o','build/main.o','build/dbc_engine.o','build/can_bridge.o','build/safety.o','build/db_self_test.o',
              '-o','build/rb-pack-tester.elf')
& "$bin\arm-none-eabi-gcc.exe" @linkArgs
if ($LASTEXITCODE -ne 0) { throw 'link failed' }

& "$bin\arm-none-eabi-objcopy.exe" -O binary 'build/rb-pack-tester.elf' 'build/rb-pack-tester.bin'
& "$bin\arm-none-eabi-objcopy.exe" -O ihex   'build/rb-pack-tester.elf' 'build/rb-pack-tester.hex'
& "$bin\arm-none-eabi-size.exe" 'build/rb-pack-tester.elf'
Write-Host '=== OK: build/rb-pack-tester.elf/.bin/.hex ==='
