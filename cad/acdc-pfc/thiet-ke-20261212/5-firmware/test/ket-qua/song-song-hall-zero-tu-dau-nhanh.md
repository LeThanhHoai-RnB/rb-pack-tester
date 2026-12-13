### 4 mo-dun chung bus DC - kich ban `hall-zero-tu-dau-nhanh`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `zero` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.030 s. Tang DC/DC ha doc: luc 0.051 s.

Tham so ghi de: par.ff_chk_ms = 50, par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 64.6 / 84.2 / 71.4 / 74.2 | 0.41 / 0.34 / 0.36 / 0.36 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.0 | -51.1 / -57.7 / -46.7 / -44.1 | 7.8 | 72.6 / 81.8 / 66.4 / 62.7 | 0.40 / 0.38 / 0.44 / 0.47 | 0.9998 / 0.9998 / 0.9998 / 0.9997 |
| chinh luu 50 kW | 874.0 | 8.1 / 14.1 / 12.6 / 15.3 | 4.4 | 12.4 / 24.3 / 18.7 / 22.5 | 8.91 / 14.43 / 5.62 / 4.70 | 0.9417 / 0.8601 / 0.9751 / 0.9825 |

Bus chung tu luc Ready: 860 .. 940 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 118 | 471 |
| 2 | RUN | khong | 0x10200 | 121 | 471 |
| 3 | RUN | khong | 0x200 | 118 | 471 |
| 4 | RUN | khong | 0x200 | 119 | 471 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 881 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 167 s.

