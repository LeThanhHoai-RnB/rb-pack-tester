### 4 mo-dun chung bus DC - kich ban `hall-zero-tu-dau-tre-100`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `zero` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.029 s. Tang DC/DC ha doc: luc 0.129 s.

Tham so ghi de: par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.1 / 72.3 / 75.0 | 0.30 / 0.33 / 0.31 / 0.32 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.0 | -51.1 / -57.7 / -46.7 / -44.1 | 7.8 | 72.1 / 81.2 / 65.9 / 62.2 | 0.34 / 0.31 / 0.38 / 0.43 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 873.9 | 8.5 / 12.9 / 13.0 / 15.6 | 4.0 | 13.0 / 23.1 / 19.3 / 22.9 | 8.93 / 15.12 / 5.85 / 4.34 | 0.9430 / 0.8445 / 0.9750 / 0.9846 |

Bus chung tu luc Ready: 843 .. 940 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 131 | 471 |
| 2 | RUN | khong | 0x10200 | 122 | 470 |
| 3 | RUN | khong | 0x208 | 132 | 471 |
| 4 | RUN | khong | 0x200 | 132 | 471 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 881 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 184 s.

