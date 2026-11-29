#!/usr/bin/env python3
"""add_gndplane.py — thêm GND zone (pour) lớp đáy SAU khi đã route+import SES, rồi fill.
Chuẩn nghề: đổ copper plane sau định tuyến để không chặn autorouter. (CLEAN-ROOM, Red-Blue)
Chạy: <KiCad python> add_gndplane.py <board.kicad_pcb>"""
import sys, pcbnew
def mm(v): return pcbnew.FromMM(v)
def main(f):
    b = pcbnew.LoadBoard(f)
    gnd = b.FindNet("GND")
    if gnd is None: print("GND net? none"); return
    bb = b.GetBoardEdgesBoundingBox()
    x0,y0 = bb.GetLeft()+mm(1), bb.GetTop()+mm(1)
    x1,y1 = bb.GetRight()-mm(1), bb.GetBottom()-mm(1)
    z = pcbnew.ZONE(b); z.SetLayer(pcbnew.B_Cu); z.SetNet(gnd)
    poly = z.Outline(); poly.NewOutline()
    for (x,y) in [(x0,y0),(x1,y0),(x1,y1),(x0,y1)]:
        poly.Append(x,y)
    b.Add(z)
    pcbnew.ZONE_FILLER(b).Fill(b.Zones())
    pcbnew.SaveBoard(f, b)
    print("GND plane added+filled on B_Cu; zones=", len(list(b.Zones())))
if __name__ == "__main__":
    main(sys.argv[1])
