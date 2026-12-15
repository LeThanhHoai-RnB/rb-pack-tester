#!/bin/bash
# Dung lai toan bo tu dau: schematic + ERC + tach bo, 4 bo mach + DRC, file gia cong nhap, BOM. Chay tu thu muc 1-phan-cung:  bash tools/build_all.sh
# Freerouting can Java: neu java khong nam tren PATH thi dat truoc  export RB_JAVA=<duong dan java.exe>
K="$LOCALAPPDATA/Programs/KiCad/10.0/bin"
bash tools/build_schematic.sh 2>&1 | grep -v "^(" | grep -E "tach bo|LOI|GIAC" ; grep Found schematic/erc.rpt
for g in gd sd pd; do "$K/python.exe" tools/gen_pcb_$g.py 2>&1 | grep -E "^rb-dcdc|hong:"; done
rm -f layout/*.kicad_prl
bash tools/xuat_san_xuat.sh rb-dcdc-pd rb-dcdc-gd-u rb-dcdc-gd-l rb-dcdc-sd
"$K/python.exe" tools/gen_bom.py
