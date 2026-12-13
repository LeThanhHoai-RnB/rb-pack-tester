### 4 mo-dun chung bus DC - kich ban `bu-tai-khong-loc`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_tau = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.1 / 48.4 / 50.7 | 7.1 | 64.4 / 84.2 / 71.2 / 74.5 | 0.40 / 0.33 / 0.44 / 0.35 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1121.0 | -57.5 / -46.8 / -49.8 / -45.4 | 7.6 | 81.9 / 73.2 / 76.0 / 75.5 | 2.92 / 16.67 / 6.58 / 11.73 | 0.9969 / 0.8937 / 0.9246 / 0.8448 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.1 | 7.3 | 9.4 / 29.0 / 15.8 / 19.0 | 5.57 / 1.99 / 4.22 / 6.15 | 0.9887 / 0.9983 / 0.9940 / 0.9940 |

Bus chung tu luc Ready: 1072 .. 1131 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 152 | 566 |
| 2 | RUN | khong | 0x20A | 170 | 566 |
| 3 | RUN | khong | 0x20A | 153 | 567 |
| 4 | RUN | khong | 0x20A | 168 | 566 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 116 s.

