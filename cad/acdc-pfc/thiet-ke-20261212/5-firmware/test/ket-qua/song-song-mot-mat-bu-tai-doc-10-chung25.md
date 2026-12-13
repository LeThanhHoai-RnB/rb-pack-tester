### 4 mo-dun chung bus DC - kich ban `mot-mat-bu-tai-doc-10`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.4 / 56.3 / 48.9 / 50.8 | 6.2 | 65.8 / 83.9 / 72.7 / 75.5 | 0.34 / 0.37 / 0.32 / 0.33 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 966.0 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 966.0 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 840 .. 966 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 134 | 474 |
| 2 | FAULT | BUS_OV | 0x10208 | 121 | 481 |
| 3 | FAULT | BUS_OV | 0x208 | 132 | 475 |
| 4 | FAULT | BUS_OV | 0x208 | 133 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V; t = 6716 ms: khoa xung, bus 944 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6717 ms: khoa xung, bus 960 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 947 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 947 V

Thoi gian chay: 128 s.

