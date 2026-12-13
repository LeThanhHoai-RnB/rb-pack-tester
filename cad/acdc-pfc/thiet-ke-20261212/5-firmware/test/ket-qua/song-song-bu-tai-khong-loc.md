### 4 mo-dun chung bus DC - kich ban `bu-tai-khong-loc`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_tau = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.1 / 48.4 / 50.7 | 7.1 | 64.3 / 84.2 / 71.2 / 74.5 | 0.46 / 0.32 / 0.39 / 0.39 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1121.0 | -57.8 / -44.1 / -51.4 / -46.3 | 7.9 | 82.0 / 72.9 / 77.4 / 75.7 | 1.83 / 15.84 / 6.46 / 11.06 | 0.9988 / 0.8423 / 0.9373 / 0.8584 |
| chinh luu 50 kW | 1093.9 | 6.3 / 19.8 / 10.8 / 13.1 | 7.3 | 9.3 / 29.0 / 15.8 / 19.1 | 5.39 / 2.13 / 3.58 / 4.40 | 0.9894 / 0.9981 / 0.9941 / 0.9956 |

Bus chung tu luc Ready: 1072 .. 1131 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 153 | 566 |
| 2 | RUN | khong | 0x20A | 174 | 566 |
| 3 | RUN | khong | 0x20A | 158 | 567 |
| 4 | RUN | khong | 0x20A | 169 | 567 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2501 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 150 s.

