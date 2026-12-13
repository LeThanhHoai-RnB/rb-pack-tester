### 4 mo-dun chung bus DC - kich ban `obs-freeze-0.15-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `freeze` tu t = 0.15 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.304 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 64.6 / 84.3 / 71.5 / 74.2 | 0.39 / 0.32 / 0.34 / 0.36 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.0 | -51.2 / -57.7 / -46.7 / -44.1 | 7.8 | 72.6 / 81.8 / 66.4 / 62.7 | 0.40 / 0.37 / 0.44 / 0.45 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.2 | 7.9 | 8.8 / 29.7 / 15.3 / 19.2 | 3.29 / 0.86 / 2.39 / 1.49 | 0.9858 / 0.9987 / 0.9952 / 0.9968 |

Bus chung tu luc Ready: 838 .. 940 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 149 | 473 |
| 2 | RUN | khong | 0x10208 | 134 | 471 |
| 3 | RUN | khong | 0x208 | 149 | 473 |
| 4 | RUN | khong | 0x208 | 150 | 473 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 180 s.

