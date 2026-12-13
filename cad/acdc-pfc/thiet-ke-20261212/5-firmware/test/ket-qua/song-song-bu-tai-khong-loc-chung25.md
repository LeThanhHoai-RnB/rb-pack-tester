### 4 mo-dun chung bus DC - kich ban `bu-tai-khong-loc`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Tham so ghi de: par.ff_tau = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.1 / 48.4 / 50.7 | 7.1 | 65.3 / 85.1 / 71.8 / 75.4 | 0.42 / 0.39 / 0.34 / 0.35 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1122.0 | -55.0 / -43.1 / -51.9 / -49.8 | 6.8 | 77.7 / 68.2 / 74.5 / 72.4 | 2.22 / 10.82 / 4.23 / 5.55 | 0.9954 / 0.8866 / 0.9798 / 0.9671 |
| chinh luu 50 kW | 1093.9 | 6.3 / 19.8 / 10.8 / 13.1 | 7.3 | 9.5 / 28.9 / 15.9 / 19.0 | 9.89 / 1.41 / 4.97 / 3.70 | 0.9782 / 0.9984 / 0.9940 / 0.9962 |

Bus chung tu luc Ready: 1070 .. 1131 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 136 | 568 |
| 2 | RUN | khong | 0x20A | 150 | 568 |
| 3 | RUN | khong | 0x20A | 135 | 568 |
| 4 | RUN | khong | 0x20A | 138 | 568 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 125 s.

