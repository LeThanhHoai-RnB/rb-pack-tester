### 4 mo-dun chung bus DC - kich ban `obs-gain05-tu-dau-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `gain05` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.054 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.1 / 72.3 / 75.0 | 0.31 / 0.31 / 0.30 / 0.34 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 899.0 | -56.3 / -42.1 / -51.9 / -49.3 | 7.8 | 79.2 / 59.5 / 73.1 / 69.5 | 0.34 / 0.48 / 0.29 / 0.36 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.3 / 10.5 / 13.2 | 7.8 | 8.9 / 29.7 / 15.4 / 19.2 | 3.63 / 0.80 / 2.18 / 1.56 | 0.9856 / 0.9987 / 0.9952 / 0.9969 |

Bus chung tu luc Ready: 830 .. 943 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 160 | 472 |
| 2 | RUN | khong | 0x10208 | 142 | 472 |
| 3 | RUN | khong | 0x20A | 162 | 472 |
| 4 | RUN | khong | 0x20A | 162 | 472 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 170 s.

