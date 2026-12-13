### 4 mo-dun chung bus DC - kich ban `tu-m20-mat-bu-tai-doc-0.5`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.3 / 56.8 / 48.8 / 50.6 | 6.7 | 65.7 / 84.5 / 72.5 / 75.2 | 0.34 / 0.28 / 0.34 / 0.30 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 903.5 | -53.5 / -39.4 / -49.1 / -46.4 | 7.7 | 75.9 / 56.3 / 69.8 / 66.1 | 1.99 / 2.77 / 2.22 / 2.35 | 0.9966 / 0.9937 / 0.9960 / 0.9955 |
| chinh luu 50 kW | 872.8 | 6.3 / 19.7 / 10.7 / 13.0 | 7.3 | 9.6 / 29.0 / 15.9 / 19.2 | 4.01 / 1.26 / 2.32 / 1.86 | 0.9764 / 0.9975 / 0.9916 / 0.9943 |

Bus chung tu luc Ready: 849 .. 910 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x10200 | 115 | 456 |
| 2 | RUN | khong | 0x10200 | 122 | 456 |
| 3 | RUN | khong | 0x10200 | 107 | 456 |
| 4 | RUN | khong | 0x10200 | 110 | 456 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 202 s.

