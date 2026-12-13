### 4 mo-dun chung bus DC - kich ban `tu-m20-mat-bu-tai-doc-1`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.3 / 56.8 / 48.8 / 50.6 | 6.7 | 65.7 / 84.5 / 72.5 / 75.3 | 0.31 / 0.27 / 0.34 / 0.29 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 899.3 | -56.2 / -42.3 / -51.8 / -49.2 | 7.6 | 79.1 / 59.7 / 73.0 / 69.4 | 0.37 / 0.44 / 0.43 / 0.45 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.8 | 6.2 / 20.1 / 10.6 / 13.1 | 7.6 | 9.1 / 29.3 / 15.5 / 19.1 | 3.68 / 0.97 / 2.29 / 1.44 | 0.9866 / 0.9987 / 0.9954 / 0.9969 |

Bus chung tu luc Ready: 838 .. 920 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x10208 | 117 | 461 |
| 2 | RUN | khong | 0x10208 | 122 | 461 |
| 3 | RUN | khong | 0x10208 | 108 | 461 |
| 4 | RUN | khong | 0x10208 | 112 | 461 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 203 s.

