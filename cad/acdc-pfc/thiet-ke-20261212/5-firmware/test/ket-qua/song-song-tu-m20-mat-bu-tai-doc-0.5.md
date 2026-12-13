### 4 mo-dun chung bus DC - kich ban `tu-m20-mat-bu-tai-doc-0.5`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.3 / 56.8 / 48.8 / 50.6 | 6.7 | 64.9 / 83.6 / 71.6 / 74.3 | 0.34 / 0.31 / 0.37 / 0.32 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 903.5 | -53.4 / -39.4 / -49.1 / -46.4 | 7.7 | 76.4 / 56.8 / 70.3 / 66.6 | 2.05 / 2.81 / 2.25 / 2.35 | 0.9966 / 0.9936 / 0.9959 / 0.9954 |
| chinh luu 50 kW | 872.8 | 6.2 / 19.9 / 10.6 / 13.0 | 7.5 | 9.4 / 29.2 / 15.7 / 19.2 | 3.73 / 1.24 / 2.73 / 2.02 | 0.9795 / 0.9978 / 0.9922 / 0.9950 |

Bus chung tu luc Ready: 849 .. 910 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x10200 | 116 | 456 |
| 2 | RUN | khong | 0x10200 | 121 | 456 |
| 3 | RUN | khong | 0x10200 | 108 | 456 |
| 4 | RUN | khong | 0x10200 | 109 | 456 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 146 s.

