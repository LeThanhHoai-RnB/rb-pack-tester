### 4 mo-dun chung bus DC - kich ban `khong-droop`

droop_v = 0 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1096.1 | 28.8 / 57.1 / 57.1 / 57.1 | 21.3 | 42.6 / 85.1 / 85.1 / 85.1 | 0.86 / 0.32 / 0.33 / 0.32 | 0.9993 / 0.9998 / 0.9998 / 0.9998 |
| tra luoi 200 kW | 1104.2 | -57.8 / -26.1 / -57.8 / -57.8 | 23.8 | 81.4 / 37.0 / 81.4 / 81.4 | 0.35 / 1.19 / 0.36 / 0.37 | 0.9998 / 0.9992 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 1098.8 | -57.9 / 57.2 / 8.8 / 42.2 | 70.4 | 82.5 / 84.1 / 13.2 / 61.8 | 0.47 / 0.43 / 4.20 / 0.95 | 0.9998 / 0.9998 / 0.9786 / 0.9991 |

Bus chung tu luc Ready: 1059 .. 1155 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x24A | 160 | 578 |
| 2 | RUN | khong | 0x24A | 161 | 578 |
| 3 | RUN | khong | 0x20A | 169 | 578 |
| 4 | RUN | khong | 0x20A | 169 | 578 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2501 ms: ca 4 mo-dun Ready, bus chung 1099 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 143 s.

