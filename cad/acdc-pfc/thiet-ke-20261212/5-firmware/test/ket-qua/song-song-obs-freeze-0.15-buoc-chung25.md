### 4 mo-dun chung bus DC - kich ban `obs-freeze-0.15-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `freeze` tu t = 0.15 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.1 / 48.7 / 50.5 | 7.0 | 65.5 / 85.0 / 72.3 / 75.1 | 0.31 / 0.34 / 0.32 / 0.29 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 971.6 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 971.6 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 832 .. 972 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 141 | 474 |
| 2 | FAULT | BUS_OV | 0x208 | 140 | 483 |
| 3 | FAULT | BUS_OV | 0x208 | 141 | 475 |
| 4 | FAULT | BUS_OV | 0x208 | 141 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V; t = 6703 ms: khoa xung, bus 941 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6704 ms: khoa xung, bus 965 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6704 ms: khoa xung, bus 943 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6704 ms: khoa xung, bus 943 V

Thoi gian chay: 137 s.

