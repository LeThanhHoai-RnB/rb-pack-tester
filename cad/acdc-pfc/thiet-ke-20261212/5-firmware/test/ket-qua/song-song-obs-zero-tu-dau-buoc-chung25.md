### 4 mo-dun chung bus DC - kich ban `obs-zero-tu-dau-buoc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `zero` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.001 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.1 / 72.3 / 75.0 | 0.29 / 0.33 / 0.30 / 0.30 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.0 | -51.1 / -57.7 / -46.7 / -44.1 | 7.8 | 72.1 / 81.2 / 65.9 / 62.2 | 0.32 / 0.33 / 0.41 / 0.44 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.2 | 7.9 | 8.8 / 29.7 / 15.3 / 19.3 | 3.50 / 0.82 / 2.20 / 1.46 | 0.9856 / 0.9987 / 0.9951 / 0.9969 |

Bus chung tu luc Ready: 830 .. 941 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 161 | 471 |
| 2 | RUN | khong | 0x10208 | 144 | 472 |
| 3 | RUN | khong | 0x20A | 163 | 471 |
| 4 | RUN | khong | 0x20A | 163 | 471 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 194 s.

