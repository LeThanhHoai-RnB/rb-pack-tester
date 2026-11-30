# Host (PC) — client giao thức host <-> controller (bước D1)

Client Python nói giao thức nhị phân R&B (khớp `controller/src/protocol.c`).

## Dùng
```powershell
python host\host_client.py <controller-ip> --port 5000 status
python host\host_client.py <controller-ip> start
python host\host_client.py <controller-ip> stop
python host\host_client.py <controller-ip> clear
```

## Giao thức
Khung: `[magic 0xA5 0x5A][cmd u8][seq u8][len u16 LE][payload][crc16 u16 LE]` (CRC16-CCITT).
Lệnh: `0x01` status-req · `0x02` status-rsp · `0x10` start · `0x11` stop · `0x12` clear · `0x13` ack.

## Kiểm tra (không cần phần cứng)
- `host\protocol_selftest.c` — in khung C (compile bằng `..\tools\tcc`) để so với Python.
- Đã xác minh: C (protocol.c) == Python (host_client.py) trên cùng khung + CRC.
