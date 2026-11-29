# cad/ — Pipeline CAD tự động (KiCad + Freerouting + FreeCAD) — CLEAN-ROOM (Red-Blue)

> PoC đã chạy: **tự động sinh PCB → định tuyến → gerber/3D**, và **mô hình tủ 3D**. ⚠️ Đây là **PoC pipeline + layout khởi đầu** — pin assignment chưa phải pinout cuối (cần CubeMX); **PCB công suất HV để EE định tuyến tay + review**. Freerouting chỉ dùng cho **board tín hiệu**.

## Công cụ (đã cài trên máy)
| Tool | Phiên bản | Đường dẫn |
|---|---|---|
| KiCad (pcbnew + kicad-cli) | 10.0.8 | `%LOCALAPPDATA%\Programs\KiCad\10.0\bin\` |
| FreeCAD (freecadcmd) | 1.1.4 | `%LOCALAPPDATA%\Programs\FreeCAD 1.1\bin\` |
| Freerouting | 2.6.0 | `D:\Tools\freerouting\freerouting-2.6.0.jar` |
| Java (cho Freerouting) | **JDK 25** | `D:\Tools\jdk25\...\bin\java.exe` |
| Python | 3.12 | — |

## Pipeline 1 board (đã chạy cho `bridge/`)
```
1. pcbnew python  : scripts/gen_<board>.py  -> <board>.kicad_pcb + <board>.dsn  (ExportSpecctraDSN)
2. Freerouting    : java -jar freerouting.jar -de <board>.dsn -do <board>.ses -mp 20
3. import SES      : pcbnew ImportSpecctraSES(board, ses) -> lưu .kicad_pcb (track+via)
4. gerber/drill    : kicad-cli pcb export gerbers|drill --output gerbers/ <board>.kicad_pcb
5. 3D STEP + render : kicad-cli pcb export step ... ; kicad-cli pcb render --output 3d.png ...
```
**Kết quả `bridge/` (board Bridge CAN-FD B2):** 17 linh kiện, 21 net → Freerouting **0 chưa route, 0 vi phạm** (181 track, 23 via) → gerber + STEP + render 3D. Lệnh đầy đủ: `scripts/build_bridge.sh`.

## GOTCHA quan trọng (đã gặp + cách tránh)
1. **freecadcmd CRASH với đường dẫn script Unicode** (vd "Khảo Sát"). → **copy script sang path ASCII** (vd scratchpad) rồi chạy; output ghi về path Unicode thì OK.
2. **FreeCAD `Part.export([objects], file)` crash** trong build 1.1 headless. → gộp shape `Part.makeCompound(shapes)` rồi **`shape.exportStep(file)`** (không qua doc object).
3. **Freerouting 2.6 cần Java ≥25** (class 69). JDK 21 báo UnsupportedClassVersionError → dùng JDK 25.
4. **KiCad 10 `kicad-cli` KHÔNG có export Specctra DSN** → dùng **pcbnew `ExportSpecctraDSN`**.
5. Chạy Freerouting thêm `-Djava.awt.headless=true`.

## Nhân bản cho các board sau (dùng AGENT)
Pipeline đã chứng minh → mỗi board **logic/tín hiệu** (relay-IO, sensing control-side, safety logic) giao 1 agent: copy `gen_bridge_pcb.py` → sửa danh sách linh kiện/net/placement theo `hardware/HW-0x`, chạy pipeline 1→5. **Board công suất (AC/DC, DC/DC):** chỉ sinh schematic + placement khung, **EE định tuyến + review**.

## Cấu trúc
```
cad/
├─ scripts/gen_bridge_pcb.py   # sinh PCB bridge (mẫu để nhân bản)
├─ scripts/gen_cabinet.py      # mô hình tủ FreeCAD -> cabinet.step
├─ scripts/cabinet_iso_svg.py  # render isometric SVG tủ
├─ bridge/   bridge.kicad_pcb/.dsn/.ses, gerbers/, bridge.step, bridge-3d.png, bridge-top.svg
└─ cabinet/  cabinet.step, cabinet-iso.svg
```
