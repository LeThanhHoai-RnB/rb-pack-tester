#!/usr/bin/env bash
# build_bridge.sh — pipeline đầy đủ cho board bridge (KiCad+Freerouting). CLEAN-ROOM (Red-Blue).
# Chạy trên máy đã cài KiCad10 + Freerouting + JDK25. Điều chỉnh path nếu khác.
set -e
KPY="$LOCALAPPDATA/Programs/KiCad/10.0/bin/python.exe"
KC="$LOCALAPPDATA/Programs/KiCad/10.0/bin/kicad-cli.exe"
JAVA="D:/Tools/jdk25/jdk-25.0.5.1+2/bin/java.exe"
FR="D:/Tools/freerouting/freerouting-2.6.0.jar"
HERE="$(cd "$(dirname "$0")/.." && pwd)"   # cad/
B="$HERE/bridge"

# 1) sinh PCB + DSN  (LƯU Ý: copy script sang path ASCII nếu repo ở path Unicode)
"$KPY" "$HERE/scripts/gen_bridge_pcb.py" "$B/bridge.kicad_pcb"
# 2) autoroute
"$JAVA" -Djava.awt.headless=true -jar "$FR" -de "$B/bridge.dsn" -do "$B/bridge.ses" -mp 20
# 3) import SES  (dùng scripts/import_ses.py — xem cad/README)
"$KPY" "$HERE/scripts/import_ses.py" "$B/bridge.kicad_pcb" "$B/bridge.ses"
# 4) gerber + drill
mkdir -p "$B/gerbers"
"$KC" pcb export gerbers --output "$B/gerbers/" "$B/bridge.kicad_pcb"
"$KC" pcb export drill   --output "$B/gerbers/" "$B/bridge.kicad_pcb"
# 5) 3D STEP + render
"$KC" pcb export step --output "$B/bridge.step" --no-dnp "$B/bridge.kicad_pcb"
"$KC" pcb render --output "$B/bridge-3d.png" --quality high --width 1200 --height 800 "$B/bridge.kicad_pcb"
echo "DONE: xem $B/"
