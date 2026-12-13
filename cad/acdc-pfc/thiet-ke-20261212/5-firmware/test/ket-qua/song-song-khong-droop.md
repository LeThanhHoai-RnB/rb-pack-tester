### 4 mo-dun chung bus DC - kich ban `khong-droop`

droop_v = 0.0 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 876.2 | 28.8 / 57.2 / 57.2 / 57.2 | 21.3 | 42.0 / 84.2 / 84.2 / 84.2 | 0.57 / 0.24 / 0.25 / 0.24 | 0.9994 / 0.9998 / 0.9998 / 0.9998 |
| tra luoi 200 kW | 883.7 | -57.7 / -26.6 / -57.7 / -57.7 | 23.3 | 81.7 / 38.0 / 81.8 / 81.8 | 0.30 / 0.79 / 0.31 / 0.31 | 0.9998 / 0.9993 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 878.6 | -57.7 / 57.2 / 12.6 / 38.2 | 70.2 | 81.7 / 84.2 / 18.4 / 55.9 | 0.39 / 0.31 / 2.08 / 0.50 | 0.9998 / 0.9998 / 0.9938 / 0.9994 |

Bus chung tu luc Ready: 836 .. 942 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x248 | 146 | 471 |
| 2 | RUN | khong | 0x248 | 149 | 472 |
| 3 | RUN | khong | 0x208 | 152 | 472 |
| 4 | RUN | khong | 0x208 | 152 | 472 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 879 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 193 s.

