### 4 mo-dun chung bus DC - kich ban `droop-22-vao-nong`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 3 mo-dun | 1076.1 | 44.2 / 57.2 / 48.8 / - | 7.1 | 64.9 / 84.2 / 71.7 / - | 0.36 / 0.34 / 0.39 / - | 0.9997 / 0.9998 / 0.9997 / - |
| 150 kW, 4 mo-dun | 1082.2 | 31.4 / 44.9 / 35.8 / 38.1 | 7.4 | 45.8 / 65.8 / 52.4 / 55.7 | 0.53 / 0.45 / 0.44 / 0.43 | 0.9994 / 0.9997 / 0.9995 / 0.9996 |

Bus chung tu luc Ready: 1065 .. 1100 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 118 | 550 |
| 2 | RUN | khong | 0x200 | 130 | 550 |
| 3 | RUN | khong | 0x200 | 126 | 551 |
| 4 | RUN | khong | 0x200 | 95 | 553 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 3 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 2651 ms: lenh chay (vao bus chung dang mang tai); t = 3502 ms: bat xung, bus 566 V

Thoi gian chay: 180 s.

