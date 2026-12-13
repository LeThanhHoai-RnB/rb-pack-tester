### 4 mo-dun chung bus DC - kich ban `droop-22-luoi-thap`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 290 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 80 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1075.6 | 45.2 / 53.5 / 49.7 / 51.8 | 4.9 | 80.4 / 95.3 / 88.5 / 92.4 | 3.12 / 1.01 / 2.60 / 2.39 | 0.9938 / 0.9958 / 0.9944 / 0.9946 |
| tra luoi 200 kW | 1124.6 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 1124.6 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 1050 .. 1151 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | SW_OC | 0xA | 188 | 575 |
| 2 | FAULT | HW_TRIP, SW_OC | 0xA | 192 | 576 |
| 3 | FAULT | SW_OC | 0xA | 189 | 575 |
| 4 | FAULT | SW_OC | 0xA | 188 | 575 |

- mo-dun 1: t = 1820 ms: bat xung, bus 484 V; t = 2401 ms: ca 4 mo-dun Ready, bus chung 1100 V; t = 2705 ms: khoa xung, bus 1105 V
- mo-dun 2: t = 1820 ms: bat xung, bus 484 V; t = 2705 ms: CHOT CUNG cat (|i| dinh 192 A); t = 2705 ms: khoa xung, bus 1119 V
- mo-dun 3: t = 1820 ms: bat xung, bus 484 V; t = 2705 ms: khoa xung, bus 1104 V
- mo-dun 4: t = 1820 ms: bat xung, bus 484 V; t = 2705 ms: khoa xung, bus 1104 V

Thoi gian chay: 120 s.

