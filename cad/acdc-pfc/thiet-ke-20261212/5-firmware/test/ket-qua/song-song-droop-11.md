### 4 mo-dun chung bus DC - kich ban `droop-11`

droop_v = 11 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1086.8 | 40.6 / 57.2 / 49.0 / 53.3 | 9.5 | 59.5 / 84.3 / 72.1 / 78.5 | 0.55 / 0.33 / 0.46 / 0.40 | 0.9996 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 1112.5 | -57.8 / -36.6 / -54.7 / -50.5 | 13.3 | 81.9 / 52.1 / 77.6 / 71.7 | 0.45 / 0.59 / 0.39 / 0.41 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1096.6 | 0.9 / 26.3 / 9.4 / 13.6 | 13.8 | 2.6 / 38.4 / 13.7 / 19.8 | 28.74 / 0.65 / 3.33 / 2.33 | 0.4883 / 0.9991 / 0.9926 / 0.9968 |

Bus chung tu luc Ready: 1067 .. 1142 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 148 | 571 |
| 2 | RUN | khong | 0x208 | 130 | 572 |
| 3 | RUN | khong | 0x208 | 149 | 572 |
| 4 | RUN | khong | 0x208 | 148 | 572 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 116 s.

