# Host (PC) — client giao thức host <-> controller (bước D1)

Client Python nói giao thức nhị phân R&B (khớp `controller/src/protocol.c`).

## Dùng
```powershell
# CLI
python host\host_client.py <controller-ip> status
python host\host_client.py <controller-ip> start | stop | clear
python host\host_client.py <controller-ip> setpoint --voltage 52.0 --current 10.0

# GUI (tkinter): trạng thái + đồ thị V/I realtime + nút điều khiển + setpoint
python host\host_gui.py <controller-ip>
```

## Giao thức
Khung: `[magic 0xA5 0x5A][cmd u8][seq u8][len u16 LE][payload][crc16 u16 LE]` (CRC16-CCITT).
Lệnh: `0x01` status-req · `0x02` status-rsp · `0x10` start · `0x11` stop · `0x12` clear · `0x13` ack · `0x14` setpoint.

- STATUS_RSP payload (9 byte): state, epo, bms, fault, voltage(u16 0.1V), current(i16 0.1A), soc(u8).
- SETPOINT payload (4 byte): voltage(u16 0.1V), current(i16 0.1A).

## Kiểm tra (không cần phần cứng)
- `host\protocol_selftest.c` — in khung C (compile bằng `..\tools\tcc`) để so với Python.
- Đã xác minh: C (protocol.c) == Python (host_client.py) trên cùng khung + CRC.
