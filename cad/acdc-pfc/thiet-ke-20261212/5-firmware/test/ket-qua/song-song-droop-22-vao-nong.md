### 4 mo-dun chung bus DC - kich ban `droop-22-vao-nong`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm; moi mo-dun mot bien ap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 3 mo-dun | 1076.1 | 44.2 / 57.2 / 48.8 / - | 7.1 | 64.9 / 84.2 / 71.6 / - | 0.40 / 0.34 / 0.38 / - | 0.9997 / 0.9998 / 0.9997 / - |
| 150 kW, 4 mo-dun | 1082.2 | 31.3 / 44.9 / 35.8 / 38.1 | 7.4 | 45.8 / 65.8 / 52.4 / 55.7 | 0.53 / 0.43 / 0.48 / 0.45 | 0.9994 / 0.9997 / 0.9995 / 0.9996 |

Bus chung tu luc Ready: 1067 .. 1100 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x0 | 109 | 550 |
| 2 | RUN | khong | 0x0 | 131 | 550 |
| 3 | RUN | khong | 0x0 | 118 | 551 |
| 4 | RUN | khong | 0x0 | 95 | 553 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 3 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 2651 ms: lenh chay (vao bus chung dang mang tai); t = 3502 ms: bat xung, bus 566 V

Thoi gian chay: 75 s.

