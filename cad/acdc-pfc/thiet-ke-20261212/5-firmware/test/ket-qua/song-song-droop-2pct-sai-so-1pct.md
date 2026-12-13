### 4 mo-dun chung bus DC - kich ban `droop-2pct-sai-so-1pct`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +1.0, -1.0, +0.5, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 856.8 | 37.1 / 57.2 / 48.9 / 57.2 | 13.0 | 54.3 / 84.2 / 71.8 / 84.2 | 0.36 / 0.27 / 0.32 / 0.28 | 0.9996 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 900.7 | -57.7 / -30.6 / -57.7 / -53.7 | 19.3 | 81.8 / 43.6 / 81.8 / 76.1 | 0.41 / 0.73 / 0.41 / 0.39 | 0.9998 / 0.9995 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.1 | -7.1 / 38.1 / 3.7 / 15.3 | 25.6 | 10.2 / 55.8 / 5.6 / 22.4 | 4.63 / 0.38 / 6.43 / 1.32 | 0.9893 / 0.9996 / 0.9631 / 0.9977 |

Bus chung tu luc Ready: 837 .. 928 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 146 | 464 |
| 2 | RUN | khong | 0x208 | 126 | 465 |
| 3 | RUN | khong | 0x208 | 149 | 465 |
| 4 | RUN | khong | 0x208 | 147 | 465 |

- mo-dun 1: t = 1840 ms: bat xung, bus 566 V; t = 2451 ms: ca 4 mo-dun Ready, bus chung 879 V
- mo-dun 2: t = 1840 ms: bat xung, bus 566 V
- mo-dun 3: t = 1840 ms: bat xung, bus 566 V
- mo-dun 4: t = 1840 ms: bat xung, bus 566 V

Thoi gian chay: 118 s.

