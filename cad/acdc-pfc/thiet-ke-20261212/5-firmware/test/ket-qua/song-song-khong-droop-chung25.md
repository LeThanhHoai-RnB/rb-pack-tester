### 4 mo-dun chung bus DC - kich ban `khong-droop`

droop_v = 0.0 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 876.2 | 28.9 / 57.2 / 57.2 / 57.2 | 21.2 | 42.8 / 85.1 / 85.1 / 85.1 | 0.69 / 0.28 / 0.26 / 0.29 | 0.9993 / 0.9998 / 0.9998 / 0.9998 |
| tra luoi 200 kW | 963.9 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 963.9 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 829 .. 964 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 152 | 474 |
| 2 | FAULT | BUS_OV | 0x208 | 135 | 480 |
| 3 | FAULT | BUS_OV | 0x208 | 144 | 475 |
| 4 | FAULT | BUS_OV | 0x208 | 137 | 476 |

- mo-dun 1: t = 2801 ms: bat xung, bus 566 V; t = 3401 ms: ca 4 mo-dun Ready, bus chung 879 V; t = 3702 ms: khoa xung, bus 947 V
- mo-dun 2: t = 2801 ms: bat xung, bus 566 V; t = 3702 ms: khoa xung, bus 957 V
- mo-dun 3: t = 2801 ms: bat xung, bus 566 V; t = 3702 ms: khoa xung, bus 947 V
- mo-dun 4: t = 2801 ms: bat xung, bus 566 V; t = 3702 ms: khoa xung, bus 949 V

Thoi gian chay: 106 s.

