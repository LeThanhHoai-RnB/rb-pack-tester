### 4 mo-dun chung bus DC - kich ban `tu-nua-doc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.2 / 56.9 / 48.8 / 50.6 | 6.7 | 64.8 / 83.7 / 71.6 / 74.3 | 0.86 / 0.56 / 0.73 / 0.70 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 898.9 | -57.7 / -41.7 / -51.4 / -48.8 | 8.2 | 81.8 / 59.4 / 73.0 / 69.3 | 0.41 / 0.99 / 0.66 / 0.74 | 0.9998 / 0.9996 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 5.9 / 20.4 / 10.5 / 13.2 | 7.9 | 8.7 / 29.8 / 15.3 / 19.2 | 3.63 / 0.90 / 2.53 / 1.65 | 0.9855 / 0.9987 / 0.9953 / 0.9969 |

Bus chung tu luc Ready: 849 .. 900 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 125 | 451 |
| 2 | RUN | khong | 0x200 | 130 | 451 |
| 3 | RUN | khong | 0x200 | 118 | 451 |
| 4 | RUN | khong | 0x200 | 121 | 451 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 177 s.

