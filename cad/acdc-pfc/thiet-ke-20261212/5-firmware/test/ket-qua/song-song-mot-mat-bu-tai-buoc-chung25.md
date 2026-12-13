### 4 mo-dun chung bus DC - kich ban `mot-mat-bu-tai-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.4 / 56.4 / 48.9 / 50.7 | 6.3 | 65.8 / 83.9 / 72.7 / 75.4 | 0.30 / 0.36 / 0.30 / 0.33 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 969.8 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 969.8 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 827 .. 970 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 143 | 474 |
| 2 | FAULT | BUS_OV | 0x10208 | 121 | 482 |
| 3 | FAULT | BUS_OV | 0x208 | 142 | 476 |
| 4 | FAULT | BUS_OV | 0x208 | 142 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V; t = 6703 ms: khoa xung, bus 943 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6703 ms: khoa xung, bus 963 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6703 ms: khoa xung, bus 945 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6703 ms: khoa xung, bus 946 V

Thoi gian chay: 130 s.

