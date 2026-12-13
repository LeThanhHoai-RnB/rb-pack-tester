### 4 mo-dun chung bus DC - kich ban `obs-zero-tu-dau`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `zero` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.001 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.1 / 72.3 / 75.0 | 0.30 / 0.32 / 0.31 / 0.31 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 898.9 | -57.7 / -41.7 / -51.4 / -48.8 | 8.2 | 81.2 / 58.9 / 72.5 / 68.8 | 0.34 / 0.50 / 0.31 / 0.36 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.2 | 7.8 | 8.9 / 29.7 / 15.4 / 19.2 | 3.60 / 0.82 / 2.15 / 1.36 | 0.9858 / 0.9987 / 0.9952 / 0.9969 |

Bus chung tu luc Ready: 845 .. 899 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 127 | 451 |
| 2 | RUN | khong | 0x10208 | 123 | 450 |
| 3 | RUN | khong | 0x200 | 130 | 451 |
| 4 | RUN | khong | 0x200 | 130 | 451 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 198 s.

