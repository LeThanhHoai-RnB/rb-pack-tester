### 4 mo-dun chung bus DC - kich ban `tu-lech-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.8 / 56.3 / 49.4 / 49.9 | 6.2 | 65.6 / 82.9 / 72.6 / 73.3 | 0.38 / 0.31 / 0.34 / 0.35 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.9 / -41.6 / -52.5 / -48.6 | 8.3 | 80.7 / 59.2 / 74.5 / 69.1 | 0.35 / 0.47 / 0.36 / 0.46 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.1 / 20.2 / 10.6 / 13.1 | 7.7 | 9.0 / 29.5 / 15.5 / 19.0 | 3.26 / 0.85 / 2.42 / 1.71 | 0.9861 / 0.9987 / 0.9954 / 0.9968 |

Bus chung tu luc Ready: 838 .. 930 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 146 | 465 |
| 2 | RUN | khong | 0x208 | 129 | 466 |
| 3 | RUN | khong | 0x208 | 145 | 465 |
| 4 | RUN | khong | 0x208 | 144 | 466 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 165 s.

