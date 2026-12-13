### 4 mo-dun chung bus DC - kich ban `tu-nua-xen-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 64.6 / 84.2 / 71.4 / 74.1 | 0.90 / 0.33 / 0.80 / 0.62 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.3 / -42.1 / -51.9 / -49.3 | 7.8 | 79.8 / 60.0 / 73.7 / 70.0 | 0.75 / 1.04 / 0.68 / 0.90 | 0.9998 / 0.9997 / 0.9998 / 0.9997 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.4 / 13.2 | 7.9 | 8.8 / 29.8 / 15.2 / 19.2 | 3.49 / 0.90 / 2.71 / 1.58 | 0.9859 / 0.9987 / 0.9953 / 0.9969 |

Bus chung tu luc Ready: 837 .. 932 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 143 | 473 |
| 2 | RUN | khong | 0x208 | 129 | 470 |
| 3 | RUN | khong | 0x208 | 142 | 473 |
| 4 | RUN | khong | 0x208 | 142 | 470 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 175 s.

