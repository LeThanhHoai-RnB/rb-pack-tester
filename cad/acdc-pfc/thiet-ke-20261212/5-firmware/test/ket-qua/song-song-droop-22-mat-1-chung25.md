### 4 mo-dun chung bus DC - kich ban `droop-22-mat-1`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 4 mo-dun | 1082.2 | 31.3 / 44.9 / 35.8 / 38.1 | 7.4 | 46.2 / 66.3 / 52.8 / 56.2 | 0.55 / 0.53 / 0.51 / 0.52 | 0.9994 / 0.9997 / 0.9995 / 0.9996 |
| 150 kW, con 3 mo-dun | 1076.5 | 43.3 / 56.9 / - / 50.1 | 6.8 | 63.9 / 84.3 / - / 74.1 | 0.47 / 0.39 / - / 0.41 | 0.9997 / 0.9998 / - / 0.9997 |

Bus chung tu luc Ready: 1071 .. 1100 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 101 | 550 |
| 2 | RUN | khong | 0x200 | 126 | 550 |
| 3 | FAULT | EPO | 0x208 | 99 | 551 |
| 4 | RUN | khong | 0x208 | 115 | 552 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V; t = 2621 ms: MO PHONG: EPO mo-dun nay (mat 1 mo-dun khi dang mang tai); t = 2622 ms: khoa xung, bus 1083 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 100 s.

