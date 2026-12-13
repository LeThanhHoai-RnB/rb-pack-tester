### 4 mo-dun chung bus DC - kich ban `hall-freeze-0.15-nhanh`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `freeze` tu t = 0.15 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

Tham so ghi de: par.ff_chk_ms = 50, par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.1 / 72.3 / 75.0 | 0.31 / 0.32 / 0.29 / 0.30 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 963.0 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 963.0 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 847 .. 963 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 128 | 474 |
| 2 | FAULT | BUS_OV | 0x200 | 131 | 479 |
| 3 | FAULT | BUS_OV | 0x208 | 127 | 475 |
| 4 | FAULT | BUS_OV | 0x208 | 128 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V; t = 6719 ms: khoa xung, bus 945 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6720 ms: khoa xung, bus 957 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6720 ms: khoa xung, bus 947 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6720 ms: khoa xung, bus 950 V

Thoi gian chay: 137 s.

