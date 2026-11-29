# rb-host — App host trạm test pack (PC) — CLEAN-ROOM (Red-Blue)

Phần mềm trên PC: **nạp profile + start** lên controller, **nhận telemetry**, **log DB (SQLite)**, **dashboard web**. Thuần Python stdlib (chỉ cần Python 3.8+, **không cần cài gì** cho phần lõi; dashboard cũng chỉ dùng stdlib).

## File
```
rb_host/proto.py      # giao thức TCP host<->controller (khớp controller/inc/host_proto.h)
rb_host/db.py         # SQLite: bảng runs + samples (đổi sang MySQL/PG bằng cách thay lớp DB)
rb_host/host.py       # client: nạp profile, start, nhận telemetry -> log + in live
rb_host/dashboard.py  # dashboard web (stdlib http.server): bảng run + đường cong V/I
```

## GUI soạn step (web, stdlib)
```bash
cd host
python -m rb_host.gui                     # DEMO: không cần controller
python -m rb_host.gui --controller <IP>   # nối controller thật
# mở http://localhost:8090
```
- **Soạn profile** trực quan: thêm/xoá/sửa bước (CC/CV/CP/REST/LOOP/END), target/cutoff/thời lượng/loop.
- **Lưu/Nạp** profile (JSON trong `profiles/`).
- Chọn kênh → **Gửi + Start** / **Stop** (qua `proto` tới controller).
- **Theo dõi trực tiếp**: trạng thái/err/V/I/SOC mỗi kênh + báo nối controller.
- `ControllerLink` (thread nền) giữ kết nối, nhận telemetry → cache + log DB; chế độ DEMO sinh telemetry giả phản ứng với Start/Stop để thử GUI standalone.

## Thử NGAY không cần controller (demo sinh telemetry giả)
```bash
cd host
python -m rb_host.host --demo --db rb_tester.db     # sinh 1 run giả, log vào DB
python -m rb_host.dashboard --db rb_tester.db        # mở http://localhost:8080
```
→ Chứng minh toàn chuỗi host → DB → dashboard chạy, trước khi có controller thật.

## Khi có controller
```bash
python -m rb_host.host --controller <IP-controller> --ch 0 --barcode PACK001
```
Host mở 1 TCP tới controller (cổng 7001): gửi `HT_LOAD_PROFILE` + `HT_START`,
rồi nhận các khung `HT_TELEMETRY` → log DB + in trạng thái mỗi kênh.

## Giao thức (tóm tắt — khớp host_proto.h)
- Khung: `[magic 'RH'][ver][type][len16][payload]`.
- `HT_LOAD_PROFILE`: `ch, nsteps, nsteps×{type u8, target f, v_cutoff f, i_cutoff f, duration_ms u32, loop_to i16, loop_count i16}`.
- `HT_TELEMETRY` (controller→host): N × bản ghi `tele_rec_t` (ch,state,err,pack_v,pack_i,soc,max_temp,meas_v,meas_i,online,valid,hv,step_idx).

## DB schema
- `runs(id, ch, barcode, profile, started_at, ended_at, result, err)`
- `samples(run_id, t_ms, state, step_idx, pack_v, pack_i, soc, max_temp, meas_v, meas_i)`
Self-test DB: `python -m rb_host.db` (in OK).

## TODO khớp controller
- Controller cần hiện thực `host_server.c`: mở TCP 7001, parse `HT_LOAD_PROFILE` (wire ở trên) vào `test_profile_t`, và stream `HT_TELEMETRY` định kỳ (đọc state máy + meas).
- Nâng cấp: trình soạn step GUI, export CSV, nhiều module cầu (nhiều controller), xác thực.

## Ranh giới: clean-room (code mới), không nạp/điều khiển tủ VinFast vận hành.
