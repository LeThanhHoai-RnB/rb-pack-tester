### 4 mo-dun chung bus DC - kich ban `khong-droop`

droop_v = 0 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm; moi mo-dun mot bien ap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1096.1 | 28.6 / 57.2 / 57.2 / 57.2 | 21.4 | 41.8 / 84.3 / 84.2 / 84.3 | 0.84 / 0.39 / 0.39 / 0.39 | 0.9993 / 0.9998 / 0.9998 / 0.9998 |
| tra luoi 200 kW | 1104.2 | -57.8 / -26.2 / -57.8 / -57.8 | 23.7 | 81.9 / 37.4 / 81.9 / 81.9 | 0.36 / 0.91 / 0.34 / 0.35 | 0.9998 / 0.9992 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1099.1 | -57.8 / 57.2 / -6.3 / 57.2 | 70.4 | 81.9 / 84.3 / 9.1 / 84.2 | 0.42 / 0.34 / 6.46 / 0.32 | 0.9998 / 0.9998 / 0.9850 / 0.9998 |

Bus chung tu luc Ready: 1067 .. 1146 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x48 | 154 | 573 |
| 2 | RUN | khong | 0x48 | 140 | 574 |
| 3 | RUN | khong | 0x8 | 145 | 574 |
| 4 | RUN | khong | 0x48 | 140 | 574 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1099 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 56 s.

