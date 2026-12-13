### 4 mo-dun chung bus DC - kich ban `droop-1pct`

droop_v = 8.8 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 868.7 | 40.8 / 57.2 / 49.1 / 53.4 | 9.3 | 60.5 / 85.1 / 72.9 / 79.4 | 0.41 / 0.31 / 0.33 / 0.27 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 890.5 | -57.7 / -36.9 / -54.9 / -50.0 | 13.0 | 81.2 / 52.2 / 77.4 / 70.5 | 0.28 / 0.56 / 0.30 / 0.32 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 877.1 | 0.4 / 27.0 / 8.8 / 13.8 | 10.5 | 2.5 / 39.4 / 12.8 / 20.1 | 37.01 / 0.72 / 3.26 / 1.67 | 0.3377 / 0.9991 / 0.9915 / 0.9966 |

Bus chung tu luc Ready: 833 .. 942 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 158 | 471 |
| 2 | RUN | khong | 0x20A | 154 | 472 |
| 3 | RUN | khong | 0x20A | 161 | 472 |
| 4 | RUN | khong | 0x20A | 161 | 472 |

- mo-dun 1: t = 1840 ms: bat xung, bus 566 V; t = 2451 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 1840 ms: bat xung, bus 566 V
- mo-dun 3: t = 1840 ms: bat xung, bus 566 V
- mo-dun 4: t = 1840 ms: bat xung, bus 566 V

Thoi gian chay: 125 s.

