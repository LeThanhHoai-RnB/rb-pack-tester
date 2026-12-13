### 4 mo-dun chung bus DC - kich ban `mot-mat-bu-tai-doc-10`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.4 / 56.3 / 49.0 / 50.8 | 6.2 | 65.1 / 82.9 / 71.9 / 74.6 | 0.41 / 0.35 / 0.35 / 0.35 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 964.3 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 964.3 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 843 .. 964 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 129 | 474 |
| 2 | FAULT | BUS_OV | 0x10208 | 120 | 479 |
| 3 | FAULT | BUS_OV | 0x208 | 130 | 476 |
| 4 | FAULT | BUS_OV | 0x208 | 131 | 477 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V; t = 6716 ms: khoa xung, bus 945 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 958 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 948 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 950 V

Thoi gian chay: 124 s.

