### 4 mo-dun chung bus DC - kich ban `tu-lech-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.8 / 56.3 / 49.4 / 50.0 | 6.2 | 66.5 / 83.7 / 73.4 / 74.2 | 0.34 / 0.30 / 0.30 / 0.34 | 0.9997 / 0.9998 / 0.9998 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.9 / -41.6 / -52.5 / -48.6 | 8.3 | 80.1 / 58.8 / 74.0 / 68.5 | 0.26 / 0.51 / 0.35 / 0.47 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.1 / 20.2 / 10.7 / 13.1 | 7.7 | 9.1 / 29.4 / 15.6 / 19.1 | 3.81 / 0.94 / 2.21 / 1.63 | 0.9863 / 0.9987 / 0.9954 / 0.9969 |

Bus chung tu luc Ready: 832 .. 937 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 150 | 469 |
| 2 | RUN | khong | 0x20A | 151 | 470 |
| 3 | RUN | khong | 0x20A | 150 | 469 |
| 4 | RUN | khong | 0x20A | 162 | 469 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 141 s.

