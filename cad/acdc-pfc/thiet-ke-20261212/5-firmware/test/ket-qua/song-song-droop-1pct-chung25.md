### 4 mo-dun chung bus DC - kich ban `droop-1pct`

droop_v = 8.8 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 868.9 | 41.1 / 57.2 / 49.4 / 52.8 | 9.0 | 60.9 / 85.1 / 73.3 / 78.4 | 0.40 / 0.29 / 0.32 / 0.25 | 0.9997 / 0.9998 / 0.9998 / 0.9998 |
| tra luoi 200 kW | 890.6 | -57.7 / -36.9 / -55.0 / -50.1 | 13.0 | 81.1 / 52.1 / 77.4 / 70.6 | 0.28 / 0.57 / 0.28 / 0.34 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 877.1 | 0.3 / 27.1 / 8.8 / 13.8 | 10.5 | 2.6 / 39.6 / 13.0 / 20.1 | 28.44 / 0.62 / 3.12 / 1.69 | 0.1996 / 0.9991 / 0.9918 / 0.9966 |

Bus chung tu luc Ready: 833 .. 942 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 159 | 471 |
| 2 | RUN | khong | 0x20A | 154 | 472 |
| 3 | RUN | khong | 0x20A | 160 | 472 |
| 4 | RUN | khong | 0x20A | 161 | 472 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 194 s.

