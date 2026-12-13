### 4 mo-dun chung bus DC - kich ban `tu-lech-mat-bu-tai-doc-1`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.8 / 56.2 / 49.4 / 50.0 | 6.1 | 65.7 / 82.7 / 72.6 / 73.5 | 0.39 / 0.31 / 0.35 / 0.34 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.7 / -41.8 / -52.4 / -48.7 | 8.1 | 80.4 / 59.5 / 74.4 / 69.3 | 0.36 / 0.48 / 0.36 / 0.47 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.2 / 20.1 / 10.7 / 13.1 | 7.6 | 9.1 / 29.3 / 15.5 / 19.1 | 3.25 / 0.83 / 2.25 / 1.66 | 0.9867 / 0.9986 / 0.9953 / 0.9968 |

Bus chung tu luc Ready: 839 .. 920 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x10208 | 118 | 461 |
| 2 | RUN | khong | 0x10208 | 121 | 461 |
| 3 | RUN | khong | 0x10208 | 110 | 461 |
| 4 | RUN | khong | 0x10208 | 111 | 461 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 879 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 146 s.

