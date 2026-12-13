### 4 mo-dun chung bus DC - kich ban `droop-1pct`

droop_v = 8.8 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 868.7 | 40.7 / 57.2 / 49.1 / 53.4 | 9.4 | 59.6 / 84.2 / 72.1 / 78.6 | 0.35 / 0.29 / 0.34 / 0.30 | 0.9996 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 890.5 | -57.7 / -36.9 / -55.0 / -50.0 | 13.0 | 81.7 / 52.6 / 78.0 / 71.1 | 0.28 / 0.57 / 0.34 / 0.34 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 877.1 | 0.4 / 27.0 / 8.8 / 13.8 | 10.5 | 2.5 / 39.4 / 13.0 / 20.1 | 45.90 / 0.75 / 3.12 / 1.67 | 0.2479 / 0.9991 / 0.9918 / 0.9969 |

Bus chung tu luc Ready: 839 .. 935 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 147 | 468 |
| 2 | RUN | khong | 0x208 | 141 | 469 |
| 3 | RUN | khong | 0x208 | 149 | 468 |
| 4 | RUN | khong | 0x208 | 148 | 468 |

- mo-dun 1: t = 1840 ms: bat xung, bus 566 V; t = 2451 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 1840 ms: bat xung, bus 566 V
- mo-dun 3: t = 1840 ms: bat xung, bus 566 V
- mo-dun 4: t = 1840 ms: bat xung, bus 566 V

Thoi gian chay: 117 s.

