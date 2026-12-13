### 4 mo-dun chung bus DC - kich ban `droop-2pct-mat-1`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 4 mo-dun | 865.3 | 31.6 / 44.5 / 36.2 / 37.9 | 6.9 | 46.6 / 65.7 / 53.3 / 55.9 | 0.38 / 0.32 / 0.38 / 0.34 | 0.9995 / 0.9997 / 0.9996 / 0.9996 |
| 150 kW, con 3 mo-dun | 860.6 | 43.7 / 56.5 / - / 50.1 | 6.4 | 64.6 / 83.7 / - / 74.1 | 0.30 / 0.34 / - / 0.29 | 0.9997 / 0.9998 / - / 0.9997 |

Bus chung tu luc Ready: 846 .. 880 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 102 | 441 |
| 2 | RUN | khong | 0x200 | 124 | 441 |
| 3 | FAULT | EPO | 0x208 | 104 | 442 |
| 4 | RUN | khong | 0x208 | 115 | 443 |

- mo-dun 1: t = 1840 ms: bat xung, bus 566 V; t = 2451 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 1840 ms: bat xung, bus 566 V
- mo-dun 3: t = 1840 ms: bat xung, bus 566 V; t = 2721 ms: MO PHONG: EPO mo-dun nay (mat 1 mo-dun khi dang mang tai); t = 2722 ms: khoa xung, bus 867 V
- mo-dun 4: t = 1840 ms: bat xung, bus 566 V

Thoi gian chay: 101 s.

