#!/bin/bash
# xuat_san_xuat.sh <ten bo>...  - xuat Gerber, khoan, toa do dat linh kien cho tung bo vao layout/gia-cong-nhap/<ten bo>/ (xoa ban cu truoc).
# Chay tu thu muc 1-phan-cung:  bash tools/xuat_san_xuat.sh rb-dcdc-pd rb-dcdc-gd-u rb-dcdc-gd-l rb-dcdc-sd
# BAN NHAP: chua duoc ky su dien tu cong suat duyet - KHONG gui di gia cong.
K="$LOCALAPPDATA/Programs/KiCad/10.0/bin/kicad-cli.exe"
for b in "$@"; do
  o="layout/gia-cong-nhap/$b"; rm -rf "$o"; mkdir -p "$o"
  L="F.Cu,B.Cu,F.Mask,B.Mask,F.Paste,B.Paste,F.SilkS,B.SilkS,Edge.Cuts"; grep -q '"In1.Cu"' "layout/$b.kicad_pcb" && L="F.Cu,In1.Cu,In2.Cu,B.Cu,F.Mask,B.Mask,F.Paste,B.Paste,F.SilkS,B.SilkS,Edge.Cuts"
  "$K" pcb export gerbers -o "$o/" -l "$L" "layout/$b.kicad_pcb" > /dev/null 2>&1
  "$K" pcb export drill -o "$o/" --excellon-separate-th --generate-map --map-format pdf "layout/$b.kicad_pcb" > /dev/null 2>&1
  "$K" pcb export pos -o "$o/$b-pos.csv" --format csv --units mm "layout/$b.kicad_pcb" > /dev/null 2>&1
  echo "$b: $(ls "$o" | wc -l) file, DRC: $(grep -h 'Found' "layout/$b-drc.rpt" | tr -d '*\n' )"
done
