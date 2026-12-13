### 4 mo-dun chung bus DC - kich ban `droop-2pct-sai-so-1pct`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +1.0, -1.0, +0.5, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 856.8 | 37.2 / 57.2 / 48.9 / 57.2 | 12.9 | 55.1 / 85.1 / 72.7 / 85.1 | 0.39 / 0.31 / 0.30 / 0.31 | 0.9996 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 900.7 | -57.7 / -30.6 / -57.7 / -53.7 | 19.3 | 81.2 / 43.2 / 81.2 / 75.6 | 0.31 / 0.67 / 0.30 / 0.32 | 0.9998 / 0.9994 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.1 | -7.0 / 38.1 / 3.7 / 15.3 | 25.6 | 10.2 / 55.7 / 5.6 / 22.3 | 4.75 / 0.43 / 6.07 / 1.85 | 0.9891 / 0.9996 / 0.9620 / 0.9976 |

Bus chung tu luc Ready: 830 .. 935 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 161 | 468 |
| 2 | RUN | khong | 0x20A | 137 | 468 |
| 3 | RUN | khong | 0x20A | 164 | 468 |
| 4 | RUN | khong | 0x20A | 158 | 468 |

- mo-dun 1: t = 1840 ms: bat xung, bus 566 V; t = 2451 ms: ca 4 mo-dun Ready, bus chung 879 V
- mo-dun 2: t = 1840 ms: bat xung, bus 566 V
- mo-dun 3: t = 1840 ms: bat xung, bus 566 V
- mo-dun 4: t = 1840 ms: bat xung, bus 566 V

Thoi gian chay: 125 s.

