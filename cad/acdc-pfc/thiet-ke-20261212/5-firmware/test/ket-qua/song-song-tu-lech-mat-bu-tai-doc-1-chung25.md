### 4 mo-dun chung bus DC - kich ban `tu-lech-mat-bu-tai-doc-1`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.8 / 56.2 / 49.4 / 50.0 | 6.1 | 66.5 / 83.6 / 73.4 / 74.4 | 0.37 / 0.31 / 0.29 / 0.34 | 0.9997 / 0.9998 / 0.9998 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.8 / -41.7 / -52.4 / -48.7 | 8.2 | 79.9 / 58.9 / 73.8 / 68.7 | 0.30 / 0.48 / 0.35 / 0.51 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.1 / 20.1 / 10.7 / 13.1 | 7.6 | 9.1 / 29.3 / 15.6 / 19.1 | 3.63 / 0.90 / 2.15 / 1.44 | 0.9868 / 0.9987 / 0.9954 / 0.9969 |

Bus chung tu luc Ready: 839 .. 920 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x10208 | 117 | 461 |
| 2 | RUN | khong | 0x10208 | 122 | 461 |
| 3 | RUN | khong | 0x10208 | 109 | 461 |
| 4 | RUN | khong | 0x10208 | 113 | 461 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 188 s.

