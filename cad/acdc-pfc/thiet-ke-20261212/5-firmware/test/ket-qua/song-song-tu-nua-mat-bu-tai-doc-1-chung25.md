### 4 mo-dun chung bus DC - kich ban `tu-nua-mat-bu-tai-doc-1`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.2 / 56.7 / 48.8 / 50.7 | 6.6 | 65.6 / 84.5 / 72.5 / 75.3 | 0.87 / 0.68 / 0.76 / 0.70 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.2 / -42.2 / -51.9 / -49.3 | 7.7 | 79.1 / 59.6 / 73.1 / 69.5 | 0.60 / 0.77 / 0.65 / 0.70 | 0.9998 / 0.9997 / 0.9998 / 0.9997 |
| chinh luu 50 kW | 874.9 | 6.1 / 20.2 / 10.6 / 13.1 | 7.7 | 9.0 / 29.5 / 15.5 / 19.1 | 3.83 / 0.79 / 2.29 / 1.54 | 0.9864 / 0.9986 / 0.9953 / 0.9968 |

Bus chung tu luc Ready: 839 .. 920 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x10208 | 117 | 461 |
| 2 | RUN | khong | 0x10208 | 122 | 460 |
| 3 | RUN | khong | 0x10208 | 109 | 461 |
| 4 | RUN | khong | 0x10208 | 113 | 460 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 879 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 113 s.

