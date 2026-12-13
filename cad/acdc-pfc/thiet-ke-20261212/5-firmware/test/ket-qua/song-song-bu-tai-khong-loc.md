### 4 mo-dun chung bus DC - kich ban `bu-tai-khong-loc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_tau = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.2 / 57.0 / 48.7 / 50.5 | 6.9 | 64.7 / 83.9 / 71.6 / 74.2 | 0.38 / 0.32 / 0.38 / 0.34 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.0 | -56.2 / -45.7 / -40.0 / -57.6 | 9.9 | 80.9 / 73.8 / 71.2 / 81.8 | 6.53 / 16.97 / 11.11 / 0.36 | 0.9846 / 0.8664 / 0.7862 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.2 | 7.9 | 8.7 / 29.7 / 15.4 / 19.3 | 6.60 / 1.27 / 5.95 / 1.98 | 0.9835 / 0.9987 / 0.9924 / 0.9965 |

Bus chung tu luc Ready: 856 .. 906 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 162 | 454 |
| 2 | RUN | khong | 0x20A | 167 | 453 |
| 3 | RUN | khong | 0x20A | 169 | 454 |
| 4 | RUN | khong | 0x20A | 152 | 454 |

- mo-dun 1: t = 1840 ms: bat xung, bus 566 V; t = 2451 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 1840 ms: bat xung, bus 566 V
- mo-dun 3: t = 1840 ms: bat xung, bus 566 V
- mo-dun 4: t = 1840 ms: bat xung, bus 566 V

Thoi gian chay: 116 s.

