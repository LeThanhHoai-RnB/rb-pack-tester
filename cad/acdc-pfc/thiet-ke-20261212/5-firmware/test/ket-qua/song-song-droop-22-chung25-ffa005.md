### 4 mo-dun chung bus DC - kich ban `droop-22`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Tham so ghi de: par.ff_a = 0.05

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1075.8 | 44.7 / 54.8 / 49.2 / 51.5 | 5.4 | 68.7 / 83.3 / 75.2 / 78.5 | 6.54 / 4.89 / 5.82 / 5.52 | 0.9537 / 0.9692 / 0.9612 / 0.9641 |
| tra luoi 200 kW | 1123.1 | -56.7 / -42.1 / -51.6 / -49.4 | 7.8 | 79.7 / 59.4 / 72.7 / 69.6 | 0.36 / 0.51 / 0.35 / 0.41 | 0.9997 / 0.9996 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 1093.9 | 6.4 / 19.8 / 10.8 / 13.0 | 7.3 | 9.4 / 28.9 / 15.8 / 19.0 | 5.12 / 1.42 / 3.70 / 2.36 | 0.9867 / 0.9985 / 0.9950 / 0.9966 |

Bus chung tu luc Ready: 1063 .. 1139 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0xA | 175 | 569 |
| 2 | RUN | khong | 0xA | 145 | 570 |
| 3 | RUN | khong | 0xA | 158 | 569 |
| 4 | RUN | khong | 0xA | 150 | 570 |

- mo-dun 1: t = 1820 ms: bat xung, bus 566 V; t = 2351 ms: ca 4 mo-dun Ready, bus chung 1100 V
- mo-dun 2: t = 1820 ms: bat xung, bus 566 V
- mo-dun 3: t = 1820 ms: bat xung, bus 566 V
- mo-dun 4: t = 1820 ms: bat xung, bus 566 V

Thoi gian chay: 141 s.

