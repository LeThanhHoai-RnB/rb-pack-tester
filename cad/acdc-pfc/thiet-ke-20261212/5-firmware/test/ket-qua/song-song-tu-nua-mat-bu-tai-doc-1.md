### 4 mo-dun chung bus DC - kich ban `tu-nua-mat-bu-tai-doc-1`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.2 / 56.8 / 48.8 / 50.6 | 6.7 | 64.8 / 83.6 / 71.6 / 74.4 | 0.82 / 0.59 / 0.70 / 0.76 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.2 / -42.2 / -51.9 / -49.3 | 7.7 | 79.7 / 60.1 / 73.7 / 70.0 | 0.60 / 0.72 / 0.60 / 0.65 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.1 / 20.2 / 10.6 / 13.1 | 7.7 | 9.0 / 29.4 / 15.4 / 19.1 | 3.13 / 0.93 / 2.42 / 1.61 | 0.9866 / 0.9986 / 0.9953 / 0.9969 |

Bus chung tu luc Ready: 839 .. 920 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x10208 | 117 | 461 |
| 2 | RUN | khong | 0x10208 | 121 | 461 |
| 3 | RUN | khong | 0x10208 | 110 | 461 |
| 4 | RUN | khong | 0x10208 | 112 | 461 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 103 s.

