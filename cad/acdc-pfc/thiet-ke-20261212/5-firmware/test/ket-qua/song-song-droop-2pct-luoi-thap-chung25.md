### 4 mo-dun chung bus DC - kich ban `droop-2pct-luoi-thap`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.0 | 45.1 / 54.1 / 49.7 / 51.5 | 5.0 | 79.3 / 95.5 / 87.5 / 90.7 | 1.77 / 0.42 / 1.45 / 1.38 | 0.9986 / 0.9989 / 0.9987 / 0.9987 |
| tra luoi 200 kW | 899.0 | -56.3 / -42.2 / -51.9 / -49.2 | 7.7 | 92.1 / 69.2 / 84.9 / 80.7 | 0.44 / 0.91 / 0.54 / 0.57 | 0.9993 / 0.9992 / 0.9993 / 0.9993 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.1 | 7.9 | 10.3 / 35.0 / 17.9 / 22.5 | 7.36 / 1.18 / 3.39 / 2.31 | 0.9891 / 0.9984 / 0.9959 / 0.9973 |

Bus chung tu luc Ready: 828 .. 938 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 180 | 469 |
| 2 | RUN | khong | 0x20A | 160 | 470 |
| 3 | RUN | khong | 0x20A | 179 | 469 |
| 4 | RUN | khong | 0x20A | 178 | 469 |

- mo-dun 1: t = 2801 ms: bat xung, bus 484 V; t = 3401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 2801 ms: bat xung, bus 484 V
- mo-dun 3: t = 2801 ms: bat xung, bus 484 V
- mo-dun 4: t = 2801 ms: bat xung, bus 484 V

Thoi gian chay: 149 s.

