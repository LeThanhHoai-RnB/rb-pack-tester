### 4 mo-dun chung bus DC - kich ban `khong-droop`

droop_v = 0 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1096.1 | 28.7 / 57.2 / 57.2 / 57.2 | 21.4 | 41.8 / 84.3 / 84.2 / 84.2 | 0.76 / 0.36 / 0.38 / 0.36 | 0.9993 / 0.9998 / 0.9998 / 0.9998 |
| tra luoi 200 kW | 1104.2 | -57.8 / -26.2 / -57.8 / -57.8 | 23.7 | 81.9 / 37.4 / 81.9 / 81.9 | 0.36 / 0.93 / 0.37 / 0.36 | 0.9998 / 0.9992 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1098.8 | -57.8 / 57.2 / 9.1 / 41.8 | 70.4 | 81.9 / 84.2 / 13.5 / 61.2 | 0.40 / 0.36 / 3.56 / 0.70 | 0.9998 / 0.9998 / 0.9852 / 0.9993 |

Bus chung tu luc Ready: 1064 .. 1150 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x248 | 145 | 575 |
| 2 | RUN | khong | 0x248 | 149 | 576 |
| 3 | RUN | khong | 0x208 | 154 | 575 |
| 4 | RUN | khong | 0x208 | 153 | 576 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2501 ms: ca 4 mo-dun Ready, bus chung 1099 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 152 s.

