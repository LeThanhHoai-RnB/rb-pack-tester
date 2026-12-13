### 4 mo-dun chung bus DC - kich ban `droop-1pct`

droop_v = 8.8 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 868.7 | 40.8 / 57.2 / 49.1 / 53.4 | 9.3 | 60.4 / 85.1 / 72.9 / 79.4 | 0.40 / 0.29 / 0.32 / 0.25 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 890.5 | -57.7 / -36.9 / -54.9 / -50.0 | 13.0 | 81.2 / 52.2 / 77.3 / 70.6 | 0.29 / 0.56 / 0.32 / 0.31 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 877.1 | 0.4 / 27.0 / 8.8 / 13.8 | 10.5 | 2.6 / 39.4 / 12.9 / 20.1 | 20.40 / 0.59 / 2.82 / 1.67 | 0.2563 / 0.9991 / 0.9924 / 0.9969 |

Bus chung tu luc Ready: 833 .. 942 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 159 | 471 |
| 2 | RUN | khong | 0x20A | 154 | 472 |
| 3 | RUN | khong | 0x20A | 160 | 471 |
| 4 | RUN | khong | 0x20A | 161 | 472 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 208 s.

