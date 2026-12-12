#!/bin/bash
# Sinh lai schematic + ERC + netlist + PDF + SVG + PNG xem nhanh.  Chay tu thu muc thiet-ke-20261212
K="$LOCALAPPDATA/Programs/KiCad/10.0/bin"
"$K/python.exe" tools/gen_schematic.py 1-schematic || exit 1
cd 1-schematic
"$K/kicad-cli.exe" sch erc --severity-all -o erc.rpt rb-acdc.kicad_sch
"$K/kicad-cli.exe" sch export netlist -o rb-acdc.net rb-acdc.kicad_sch
"$K/kicad-cli.exe" sch export pdf -o rb-acdc-schematic.pdf rb-acdc.kicad_sch > /dev/null
rm -rf svg png; mkdir -p svg png
"$K/kicad-cli.exe" sch export svg -o svg rb-acdc.kicad_sch > /dev/null
for f in svg/*.svg; do b=$(basename "$f" .svg); "$K/python.exe" ../tools/svg2png.py "$f" "png/$b.png" ${PXMM:-5}; done
"$K/python.exe" ../tools/check_netlist.py rb-acdc.net
cd .. && "$K/python.exe" tools/tach_bo.py
