### 4 mo-dun chung bus DC - kich ban `bu-tai-khong-loc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_tau = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.2 / 57.0 / 48.7 / 50.5 | 6.9 | 64.7 / 83.9 / 71.6 / 74.3 | 0.37 / 0.33 / 0.39 / 0.36 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 895.8 | -57.0 / -44.2 / -40.7 / -57.6 | 9.2 | 81.1 / 74.4 / 71.9 / 81.8 | 3.11 / 18.75 / 15.51 / 0.36 | 0.9963 / 0.8352 / 0.7879 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.2 | 7.9 | 8.9 / 29.7 / 15.3 / 19.2 | 7.26 / 1.23 / 6.73 / 2.03 | 0.9824 / 0.9988 / 0.9918 / 0.9963 |

Bus chung tu luc Ready: 856 .. 906 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 146 | 454 |
| 2 | RUN | khong | 0x20A | 168 | 454 |
| 3 | RUN | khong | 0x20A | 168 | 455 |
| 4 | RUN | khong | 0x20A | 150 | 455 |

- mo-dun 1: t = 2801 ms: bat xung, bus 566 V; t = 3401 ms: ca 4 mo-dun Ready, bus chung 879 V
- mo-dun 2: t = 2801 ms: bat xung, bus 566 V
- mo-dun 3: t = 2801 ms: bat xung, bus 566 V
- mo-dun 4: t = 2801 ms: bat xung, bus 566 V

Thoi gian chay: 139 s.

