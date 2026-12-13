### 4 mo-dun chung bus DC - kich ban `droop-2pct-sai-so-1pct`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +1.0, -1.0, +0.5, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 856.8 | 37.2 / 57.2 / 48.9 / 57.2 | 12.9 | 55.1 / 85.1 / 72.7 / 85.1 | 0.41 / 0.32 / 0.30 / 0.31 | 0.9996 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 900.7 | -57.7 / -30.5 / -57.7 / -53.7 | 19.3 | 81.2 / 43.3 / 81.2 / 75.6 | 0.30 / 0.66 / 0.29 / 0.32 | 0.9998 / 0.9994 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.1 | -7.1 / 38.1 / 3.7 / 15.3 | 25.6 | 10.2 / 55.8 / 5.6 / 22.4 | 4.91 / 0.44 / 8.08 / 1.96 | 0.9892 / 0.9996 / 0.9622 / 0.9976 |

Bus chung tu luc Ready: 830 .. 935 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 162 | 468 |
| 2 | RUN | khong | 0x20A | 137 | 468 |
| 3 | RUN | khong | 0x20A | 163 | 468 |
| 4 | RUN | khong | 0x20A | 158 | 468 |

- mo-dun 1: t = 2801 ms: bat xung, bus 566 V; t = 3401 ms: ca 4 mo-dun Ready, bus chung 879 V
- mo-dun 2: t = 2801 ms: bat xung, bus 566 V
- mo-dun 3: t = 2801 ms: bat xung, bus 566 V
- mo-dun 4: t = 2801 ms: bat xung, bus 566 V

Thoi gian chay: 146 s.

