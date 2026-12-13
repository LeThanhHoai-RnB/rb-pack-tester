### 4 mo-dun chung bus DC - kich ban `droop-22-doc`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.2 / 48.5 / 50.7 | 7.1 | 65.2 / 85.1 / 72.0 / 75.4 | 0.43 / 0.41 / 0.39 / 0.39 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1123.1 | -56.7 / -42.1 / -51.6 / -49.4 | 7.8 | 79.8 / 59.4 / 72.7 / 69.6 | 0.42 / 0.52 / 0.38 / 0.38 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.0 | 7.3 | 9.4 / 28.9 / 15.9 / 19.0 | 4.34 / 1.04 / 2.63 / 2.20 | 0.9875 / 0.9985 / 0.9951 / 0.9967 |

Bus chung tu luc Ready: 1070 .. 1123 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 124 | 563 |
| 2 | RUN | khong | 0x200 | 131 | 562 |
| 3 | RUN | khong | 0x200 | 118 | 562 |
| 4 | RUN | khong | 0x200 | 123 | 562 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 128 s.

