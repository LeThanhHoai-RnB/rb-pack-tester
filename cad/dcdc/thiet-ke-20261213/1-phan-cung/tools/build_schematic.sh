#!/bin/bash
# Sinh lai schematic + ERC + netlist + PDF + SVG/PNG + tach bo.  Chay tu thu muc 1-phan-cung:  bash tools/build_schematic.sh
K="$LOCALAPPDATA/Programs/KiCad/10.0/bin"
"$K/python.exe" tools/gen_schematic.py schematic || exit 1
cd schematic
"$K/kicad-cli.exe" sch erc --severity-all -o erc.rpt rb-dcdc.kicad_sch
"$K/kicad-cli.exe" sch export netlist -o rb-dcdc.net rb-dcdc.kicad_sch > /dev/null
"$K/kicad-cli.exe" sch export pdf -o rb-dcdc-schematic.pdf rb-dcdc.kicad_sch > /dev/null
rm -rf svg png; mkdir -p svg png
"$K/kicad-cli.exe" sch export svg -o svg rb-dcdc.kicad_sch > /dev/null
for f in svg/*.svg; do b=$(basename "$f" .svg); "$K/python.exe" ../tools/svg2png.py "$f" "png/$b.png" ${PXMM:-4}; done
"$K/python.exe" ../tools/check_netlist.py rb-dcdc.net | head -4
cd .. && "$K/python.exe" tools/tach_bo.py
