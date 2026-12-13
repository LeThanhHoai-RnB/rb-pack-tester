### 4 mo-dun chung bus DC - kich ban `droop-22`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.2 / 48.4 / 50.7 | 7.1 | 64.4 / 84.2 / 71.2 / 74.5 | 0.39 / 0.32 / 0.38 / 0.37 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1123.1 | -56.6 / -42.1 / -51.6 / -49.4 | 7.8 | 80.3 / 59.9 / 73.2 / 70.2 | 0.51 / 0.72 / 0.55 / 0.58 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.0 | 7.3 | 9.4 / 28.8 / 15.8 / 19.0 | 3.82 / 1.27 / 2.94 / 2.55 | 0.9881 / 0.9986 / 0.9952 / 0.9967 |

Bus chung tu luc Ready: 1065 .. 1136 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 143 | 569 |
| 2 | RUN | khong | 0x208 | 130 | 569 |
| 3 | RUN | khong | 0x208 | 137 | 569 |
| 4 | RUN | khong | 0x208 | 132 | 569 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 116 s.

