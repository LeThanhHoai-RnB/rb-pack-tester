#!/bin/bash
# xuat_san_xuat.sh <ten bo>...  - xuat Gerber, khoan, toa do dat linh kien, thong ke cho tung bo vao 9-gia-cong/pcb/<ten bo>/ (xoa ban cu truoc).
# Chay tu thu muc thiet-ke-20261212:  bash tools/xuat_san_xuat.sh rb-acdc-s rb-acdc-p1 ...
K="$LOCALAPPDATA/Programs/KiCad/10.0/bin/kicad-cli.exe"
for b in "$@"; do
  o="9-gia-cong/pcb/$b"; rm -rf "$o"; mkdir -p "$o"
  L="F.Cu,B.Cu,F.Mask,B.Mask,F.Paste,B.Paste,F.SilkS,B.SilkS,Edge.Cuts"; grep -q '"In1.Cu"' "3-layout/$b.kicad_pcb" && L="F.Cu,In1.Cu,In2.Cu,B.Cu,F.Mask,B.Mask,F.Paste,B.Paste,F.SilkS,B.SilkS,Edge.Cuts"
  "$K" pcb export gerbers -o "$o/" -l "$L" "3-layout/$b.kicad_pcb" > /dev/null 2>&1
  "$K" pcb export drill -o "$o/" --excellon-separate-th --generate-map --map-format pdf "3-layout/$b.kicad_pcb" > /dev/null 2>&1
  "$K" pcb export pos -o "$o/$b-pos.csv" --format csv --units mm "3-layout/$b.kicad_pcb" > /dev/null 2>&1
  echo "$b: $(ls "$o" | wc -l) file, DRC: $(grep -h 'Found' "3-layout/$b-drc.rpt" | tr -d '*\n' )"
done
