### 4 mo-dun chung bus DC - kich ban `tu-lech-freeze`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `freeze` tu t = 0.15 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.306 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.8 / 56.1 / 49.5 / 50.0 | 6.0 | 66.5 / 83.5 / 73.5 / 74.3 | 0.36 / 0.32 / 0.28 / 0.34 | 0.9997 / 0.9998 / 0.9998 / 0.9997 |
| tra luoi 200 kW | 897.0 | -51.5 / -57.7 / -47.1 / -43.3 | 7.8 | 72.6 / 81.2 / 66.4 / 61.2 | 0.31 / 0.36 / 0.39 / 0.40 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 874.9 | 6.2 / 20.1 / 10.7 / 13.1 | 7.6 | 9.1 / 29.3 / 15.7 / 19.1 | 3.87 / 1.00 / 2.19 / 1.50 | 0.9864 / 0.9987 / 0.9954 / 0.9969 |

Bus chung tu luc Ready: 847 .. 898 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 126 | 449 |
| 2 | RUN | khong | 0x10208 | 130 | 450 |
| 3 | RUN | khong | 0x208 | 130 | 449 |
| 4 | RUN | khong | 0x200 | 124 | 450 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 142 s.

