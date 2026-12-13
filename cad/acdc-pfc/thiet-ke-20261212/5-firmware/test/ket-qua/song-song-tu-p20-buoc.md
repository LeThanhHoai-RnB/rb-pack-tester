### 4 mo-dun chung bus DC - kich ban `tu-p20-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.6 | 44.0 / 57.2 / 48.6 / 50.5 | 7.1 | 64.5 / 84.3 / 71.4 / 74.2 | 0.39 / 0.30 / 0.33 / 0.35 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 898.8 | -56.4 / -42.1 / -51.9 / -49.3 | 7.8 | 80.0 / 59.9 / 73.7 / 70.0 | 0.38 / 0.51 / 0.36 / 0.39 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 5.9 / 20.5 / 10.4 / 13.2 | 8.0 | 8.7 / 29.9 / 15.2 / 19.2 | 3.34 / 0.89 / 2.32 / 1.54 | 0.9859 / 0.9987 / 0.9951 / 0.9969 |

Bus chung tu luc Ready: 844 .. 922 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 145 | 461 |
| 2 | RUN | khong | 0x208 | 130 | 462 |
| 3 | RUN | khong | 0x208 | 143 | 462 |
| 4 | RUN | khong | 0x208 | 141 | 462 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 141 s.

