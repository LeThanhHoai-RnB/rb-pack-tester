### 4 mo-dun chung bus DC - kich ban `droop-22`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.1 / 48.4 / 50.7 | 7.1 | 65.2 / 85.1 / 72.0 / 75.4 | 0.44 / 0.39 / 0.39 / 0.40 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1123.1 | -56.6 / -42.1 / -51.6 / -49.4 | 7.8 | 79.7 / 59.4 / 72.7 / 69.6 | 0.39 / 0.54 / 0.39 / 0.41 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.0 | 7.3 | 9.4 / 28.9 / 15.8 / 19.1 | 4.13 / 1.03 / 2.69 / 2.04 | 0.9871 / 0.9986 / 0.9950 / 0.9967 |

Bus chung tu luc Ready: 1060 .. 1142 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 153 | 571 |
| 2 | RUN | khong | 0x20A | 140 | 572 |
| 3 | RUN | khong | 0x20A | 150 | 571 |
| 4 | RUN | khong | 0x20A | 144 | 571 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2501 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 140 s.

