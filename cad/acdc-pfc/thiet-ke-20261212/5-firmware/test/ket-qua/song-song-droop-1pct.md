### 4 mo-dun chung bus DC - kich ban `droop-1pct`

droop_v = 8.8 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 868.7 | 40.7 / 57.2 / 49.1 / 53.4 | 9.4 | 59.6 / 84.2 / 72.1 / 78.6 | 0.39 / 0.29 / 0.37 / 0.31 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 890.5 | -57.7 / -36.9 / -54.9 / -50.0 | 13.0 | 81.7 / 52.6 / 77.9 / 71.1 | 0.29 / 0.57 / 0.30 / 0.32 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 877.1 | 0.4 / 27.0 / 8.8 / 13.8 | 10.5 | 2.5 / 39.4 / 12.9 / 20.1 | 31.03 / 0.61 / 3.17 / 1.65 | 0.2688 / 0.9990 / 0.9914 / 0.9966 |

Bus chung tu luc Ready: 839 .. 935 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 147 | 468 |
| 2 | RUN | khong | 0x208 | 142 | 469 |
| 3 | RUN | khong | 0x208 | 149 | 468 |
| 4 | RUN | khong | 0x208 | 148 | 468 |

- mo-dun 1: t = 2801 ms: bat xung, bus 566 V; t = 3401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 2801 ms: bat xung, bus 566 V
- mo-dun 3: t = 2801 ms: bat xung, bus 566 V
- mo-dun 4: t = 2801 ms: bat xung, bus 566 V

Thoi gian chay: 140 s.

