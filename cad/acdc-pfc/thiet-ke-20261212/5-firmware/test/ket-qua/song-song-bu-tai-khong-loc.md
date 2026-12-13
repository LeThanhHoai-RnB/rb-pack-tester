### 4 mo-dun chung bus DC - kich ban `bu-tai-khong-loc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_tau = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.0 / 48.7 / 50.6 | 6.9 | 64.7 / 83.9 / 71.6 / 74.3 | 0.40 / 0.32 / 0.35 / 0.34 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.0 | -56.7 / -46.2 / -39.0 / -57.6 | 10.9 | 81.1 / 73.9 / 71.0 / 81.8 | 5.38 / 16.12 / 13.02 / 0.37 | 0.9906 / 0.8781 / 0.7688 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.5 / 10.4 / 13.2 | 7.9 | 8.9 / 29.8 / 15.2 / 19.3 | 6.48 / 1.01 / 5.68 / 2.01 | 0.9828 / 0.9987 / 0.9921 / 0.9965 |

Bus chung tu luc Ready: 856 .. 906 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 161 | 454 |
| 2 | RUN | khong | 0x20A | 168 | 454 |
| 3 | RUN | khong | 0x20A | 169 | 455 |
| 4 | RUN | khong | 0x20A | 150 | 455 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 214 s.

