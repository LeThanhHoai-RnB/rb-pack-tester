### 4 mo-dun chung bus DC - kich ban `bu-tai-khong-loc`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm; moi mo-dun mot bien ap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_tau = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.1 / 48.4 / 50.7 | 7.1 | 64.4 / 84.2 / 71.2 / 74.6 | 0.40 / 0.34 / 0.43 / 0.38 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1205.8 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 1205.8 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 1072 .. 1206 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0xA | 148 | 599 |
| 2 | FAULT | HW_TRIP, SW_OC | 0xA | 191 | 570 |
| 3 | FAULT | BUS_OV | 0xA | 170 | 601 |
| 4 | FAULT | BUS_OV | 0xA | 136 | 602 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V; t = 2711 ms: khoa xung, bus 1194 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V; t = 2697 ms: CHOT CUNG cat (|i| dinh 192 A); t = 2697 ms: khoa xung, bus 1127 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V; t = 2711 ms: khoa xung, bus 1197 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V; t = 2711 ms: khoa xung, bus 1201 V

Thoi gian chay: 41 s.

