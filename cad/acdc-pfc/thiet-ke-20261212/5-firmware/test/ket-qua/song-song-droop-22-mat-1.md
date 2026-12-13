### 4 mo-dun chung bus DC - kich ban `droop-22-mat-1`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 4 mo-dun | 1082.2 | 31.3 / 44.9 / 35.8 / 38.1 | 7.4 | 45.8 / 65.8 / 52.4 / 55.7 | 0.54 / 0.45 / 0.45 / 0.44 | 0.9994 / 0.9997 / 0.9995 / 0.9996 |
| 150 kW, con 3 mo-dun | 1076.6 | 43.3 / 56.9 / - / 50.1 | 6.8 | 63.4 / 83.8 / - / 73.6 | 0.39 / 0.34 / - / 0.36 | 0.9997 / 0.9998 / - / 0.9997 |

Bus chung tu luc Ready: 1073 .. 1101 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 99 | 550 |
| 2 | RUN | khong | 0x208 | 125 | 551 |
| 3 | FAULT | EPO | 0x208 | 92 | 552 |
| 4 | RUN | khong | 0x208 | 113 | 552 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2501 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V; t = 2771 ms: MO PHONG: EPO mo-dun nay (mat 1 mo-dun khi dang mang tai); t = 2772 ms: khoa xung, bus 1083 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 63 s.

