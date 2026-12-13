### 4 mo-dun chung bus DC - kich ban `droop-11`

droop_v = 11 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm; moi mo-dun mot bien ap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1086.8 | 40.6 / 57.2 / 49.1 / 53.3 | 9.5 | 59.5 / 84.3 / 72.1 / 78.5 | 0.60 / 0.38 / 0.51 / 0.44 | 0.9996 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 1112.5 | -57.8 / -36.6 / -54.7 / -50.5 | 13.3 | 81.9 / 52.2 / 77.6 / 71.7 | 0.48 / 0.66 / 0.39 / 0.40 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1096.6 | 1.0 / 26.2 / 9.3 / 13.5 | 13.7 | 2.7 / 38.2 / 13.6 / 19.7 | 50.26 / 0.95 / 4.12 / 2.65 | 0.5184 / 0.9992 / 0.9935 / 0.9970 |

Bus chung tu luc Ready: 1069 .. 1139 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x8 | 153 | 569 |
| 2 | RUN | khong | 0x8 | 136 | 570 |
| 3 | RUN | khong | 0x8 | 140 | 570 |
| 4 | RUN | khong | 0x8 | 139 | 570 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 57 s.

