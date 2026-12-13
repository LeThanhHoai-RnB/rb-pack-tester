### 4 mo-dun chung bus DC - kich ban `droop-11`

droop_v = 11 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1086.8 | 40.6 / 57.1 / 49.1 / 53.3 | 9.4 | 60.2 / 85.1 / 73.0 / 79.4 | 0.42 / 0.34 / 0.39 / 0.36 | 0.9996 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1112.5 | -57.8 / -36.6 / -54.7 / -50.5 | 13.3 | 81.4 / 51.7 / 77.0 / 71.2 | 0.36 / 0.71 / 0.35 / 0.45 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1096.7 | 0.9 / 26.2 / 9.3 / 13.5 | 13.7 | 2.7 / 38.3 / 13.7 / 19.8 | 43.52 / 0.92 / 3.17 / 2.10 | 0.5057 / 0.9991 / 0.9931 / 0.9966 |

Bus chung tu luc Ready: 1062 .. 1148 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 161 | 574 |
| 2 | RUN | khong | 0x20A | 141 | 575 |
| 3 | RUN | khong | 0x20A | 161 | 574 |
| 4 | RUN | khong | 0x20A | 160 | 574 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 127 s.

