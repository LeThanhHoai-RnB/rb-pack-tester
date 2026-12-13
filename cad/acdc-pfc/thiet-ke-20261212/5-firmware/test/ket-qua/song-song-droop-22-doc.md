### 4 mo-dun chung bus DC - kich ban `droop-22-doc`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1076.2 | 43.9 / 57.2 / 48.5 / 50.7 | 7.1 | 64.4 / 84.2 / 71.2 / 74.5 | 0.39 / 0.34 / 0.38 / 0.37 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1123.1 | -56.7 / -42.1 / -51.6 / -49.4 | 7.8 | 80.4 / 59.9 / 73.2 / 70.2 | 0.50 / 0.71 / 0.52 / 0.58 | 0.9998 / 0.9997 / 0.9998 / 0.9997 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.1 | 7.3 | 9.4 / 28.8 / 15.8 / 19.0 | 3.90 / 1.26 / 3.11 / 2.68 | 0.9880 / 0.9986 / 0.9952 / 0.9967 |

Bus chung tu luc Ready: 1072 .. 1123 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 122 | 563 |
| 2 | RUN | khong | 0x200 | 128 | 562 |
| 3 | RUN | khong | 0x200 | 111 | 562 |
| 4 | RUN | khong | 0x200 | 115 | 562 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2501 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 149 s.

