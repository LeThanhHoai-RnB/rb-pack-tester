#!/usr/bin/env python3
"""cabinet_iso_svg.py — render isometric SVG tủ (pure stdlib). CLEAN-ROOM (Red-Blue)."""
import math, os
W,D,H,T = 600.0,800.0,2000.0,2.0
boxes=[]  # (x,y,z,lx,ly,lz,fill,label)
def bx(x,y,z,lx,ly,lz,fill,lbl=""): boxes.append((x,y,z,lx,ly,lz,fill,lbl))
# vỏ (vẽ mờ) — chỉ khung trái/đáy/sau để thấy bên trong
bx(0,0,0, W,D,T,"#3a3f4b"); bx(0,0,0, T,D,H,"#3a3f4b"); bx(0,D-T,0, W,T,H,"#2d313b")
# kệ
for z in (100,350,600,850,1100,1350,1650): bx(T,T,z, W-2*T,D-2*T,T,"#4a5160")
# module
bx(60,60,1660,480,600,250,"#c0564a","AC/DC")
for i,z in enumerate((610,860,1110,1360)): bx(60,60,z,480,500,200,"#4a90c0","DC/DC%d"%(i+1))
bx(60,60,110,480,500,200,"#6a6f7a","PSU")
bx(60,60,360,320,420,15,"#2e7d32","base")               # base board
for i in range(3): bx(90,90,380+i*22,170,110,18,"#66bb6a","CAN%d"%(i+1))
for i in range(2): bx(90,230,380+i*22,170,110,18,"#ffa726","485_%d"%(i+1))
bx(300,100,378,60,260,70,"#9575cd","SBC")

A=math.radians(30)
def proj(x,y,z): return ((x-y)*math.cos(A), (x+y)*math.sin(A)-z)
pts=[]
for (x,y,z,lx,ly,lz,f,l) in boxes:
    for cx in (x,x+lx):
        for cy in (y,y+ly):
            for cz in (z,z+lz): pts.append(proj(cx,cy,cz))
xs=[p[0] for p in pts]; ys=[p[1] for p in pts]
minx,maxx,miny,maxy=min(xs),max(xs),min(ys),max(ys)
sc=900/max(maxx-minx,maxy-miny); PAD=40
def S(x,y): return ((x-minx)*sc+PAD, (y-miny)*sc+PAD)
Wd=(maxx-minx)*sc+2*PAD; Hd=(maxy-miny)*sc+2*PAD
# sắp theo depth (x+y+z tăng = xa->gần) để vẽ sau đè trước
order=sorted(range(len(boxes)), key=lambda i:-(boxes[i][0]+boxes[i][1]+boxes[i][2]))
svg=[f'<svg xmlns="http://www.w3.org/2000/svg" width="{Wd:.0f}" height="{Hd:.0f}" style="background:#0f1115">']
svg.append('<style>text{font:11px system-ui;fill:#e6e6e6}</style>')
def face(p,q,r,s,fill,op=1.0):
    pts=" ".join("%.1f,%.1f"%S(*proj(*t)) for t in (p,q,r,s))
    svg.append(f'<polygon points="{pts}" fill="{fill}" fill-opacity="{op}" stroke="#11141a" stroke-width="0.6"/>')
for i in order:
    x,y,z,lx,ly,lz,f,l=boxes[i]
    c=[(x,y,z),(x+lx,y,z),(x+lx,y+ly,z),(x,y+ly,z),(x,y,z+lz),(x+lx,y,z+lz),(x+lx,y+ly,z+lz),(x,y+ly,z+lz)]
    def sh(hex,fac):
        r=int(hex[1:3],16); g=int(hex[3:5],16); b=int(hex[5:7],16)
        return "#%02x%02x%02x"%(int(r*fac),int(g*fac),int(b*fac))
    face(c[4],c[5],c[6],c[7],sh(f,1.0))     # top
    face(c[1],c[2],c[6],c[5],sh(f,0.8))     # right
    face(c[0],c[1],c[5],c[4],sh(f,0.65))    # front
    if l:
        mx,my=S(*proj(x+lx/2,y+ly/2,z+lz)); svg.append(f'<text x="{mx:.0f}" y="{my:.0f}" text-anchor="middle">{l}</text>')
svg.append(f'<text x="{PAD}" y="{Hd-14:.0f}" style="font:14px system-ui;fill:#9aa">Tủ test pack — {W:.0f}×{D:.0f}×{H:.0f}mm (base board + CAN/485 stack)</text>')
svg.append("</svg>")
out=r"D:\A9 Charger - Khảo Sát\rb-pack-tester\cad\cabinet\cabinet-iso.svg"
os.makedirs(os.path.dirname(out),exist_ok=True)
open(out,"w",encoding="utf-8").write("\n".join(svg))
print("svg:",out,os.path.exists(out))
