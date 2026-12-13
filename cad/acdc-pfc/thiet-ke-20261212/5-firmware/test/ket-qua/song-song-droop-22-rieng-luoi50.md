### 4 mo-dun chung bus DC - kich ban `droop-22`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 50 uH + 5 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 320 uH + 35 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.1 / 48.4 / 50.7 | 7.1 | 64.7 / 84.6 / 71.5 / 74.9 | 0.46 / 0.34 / 0.38 / 0.40 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1123.1 | -56.6 / -42.1 / -51.6 / -49.4 | 7.8 | 80.0 / 59.7 / 73.0 / 69.8 | 0.40 / 0.63 / 0.48 / 0.48 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.0 | 7.3 | 9.4 / 28.9 / 15.8 / 19.0 | 3.91 / 1.14 / 3.35 / 2.40 | 0.9861 / 0.9985 / 0.9952 / 0.9967 |

Bus chung tu luc Ready: 1064 .. 1137 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x8 | 145 | 569 |
| 2 | RUN | khong | 0x8 | 132 | 569 |
| 3 | RUN | khong | 0x8 | 139 | 569 |
| 4 | RUN | khong | 0x8 | 133 | 569 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 141 s.

