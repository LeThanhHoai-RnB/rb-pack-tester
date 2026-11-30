# Direct Ghidra headless launcher (bypasses launch.bat -save step which needs D:\Tools write).
param(
    [string]$Binary,
    [string]$ProjectDir,
    [string]$ProjectName,
    [string]$ScriptPath,
    [string]$PostScript,
    [string[]]$ScriptArgs
)

$java = "D:\Tools\jdk25\jdk-25.0.5.1+2\bin\java.exe"
$inst = "D:\Tools\ghidra\ghidra_12.2_PUBLIC"
$utilJar = "$inst\Ghidra\Framework\Utility\lib\Utility.jar"
$ws = "C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP"

$vmargs = @(
  "-Djava.system.class.loader=ghidra.GhidraClassLoader",
  "-Dfile.encoding=UTF8",
  "-Duser.country=US",
  "-Duser.language=en",
  "-Duser.variant=",
  "-Dsun.java2d.opengl=false",
  "-Djdk.tls.client.protocols=TLSv1.2,TLSv1.3",
  "-Dcpu.core.limit=",
  "-Dcpu.core.override=",
  "-Dfont.size.override=",
  "-Dpython.console.encoding=UTF-8",
  "-Xshare:off",
  "-XX:+UseCompactObjectHeaders",
  "-Djavax.xml.accessExternalDTD=",
  "-Djavax.xml.accessExternalSchema=",
  "-Djavax.xml.accessExternalStylesheet=",
  "--enable-native-access=ALL-UNNAMED",
  "--sun-misc-unsafe-memory-access=allow",
  "-Dapplication.settingsdir=$ws/ghidra_settings",
  "-Dapplication.cachedir=$ws/ghidra_cache",
  "-Dapplication.tempdir=$ws/ghidra_temp",
  "-Dsun.java2d.d3d=false",
  "-Dlog4j.skipJansi=true",
  "-Duser.home=C:\Users\h",
  "-Xmx2G"
)

New-Item -ItemType Directory -Force -Path "$ws\ghidra_settings","$ws\ghidra_cache","$ws\ghidra_temp","$ProjectDir" | Out-Null

$argsList = @("-cp", $utilJar, "ghidra.Ghidra", "ghidra.app.util.headless.AnalyzeHeadless",
  $ProjectDir, $ProjectName, "-import", $Binary,
  "-scriptPath", $ScriptPath, "-postScript", $PostScript) + $ScriptArgs

& $java @vmargs @argsList 2>&1
Write-Output "EXITCODE=$LASTEXITCODE"
