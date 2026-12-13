### 4 mo-dun chung bus DC - kich ban `droop-22`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm; moi mo-dun mot bien ap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.2 / 48.4 / 50.7 | 7.1 | 64.4 / 84.2 / 71.2 / 74.5 | 0.40 / 0.36 / 0.40 / 0.39 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1123.1 | -56.6 / -42.1 / -51.6 / -49.4 | 7.8 | 80.3 / 59.9 / 73.2 / 70.2 | 0.52 / 0.69 / 0.56 / 0.61 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.1 | 7.3 | 9.4 / 28.8 / 15.8 / 19.0 | 4.11 / 1.22 / 3.30 / 2.89 | 0.9871 / 0.9986 / 0.9950 / 0.9966 |

Bus chung tu luc Ready: 1067 .. 1132 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x8 | 135 | 566 |
| 2 | RUN | khong | 0x8 | 131 | 567 |
| 3 | RUN | khong | 0x8 | 126 | 566 |
| 4 | RUN | khong | 0x8 | 122 | 567 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 41 s.

