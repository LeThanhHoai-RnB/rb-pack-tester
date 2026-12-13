### 4 mo-dun chung bus DC - kich ban `hall-gain05-tu-dau-nhanh`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `gain05` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.119 s. Tang DC/DC ha doc: luc 0.139 s.

Tham so ghi de: par.ff_chk_ms = 50, par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 64.6 / 84.2 / 71.4 / 74.1 | 0.39 / 0.32 / 0.35 / 0.34 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.0 | -51.1 / -57.7 / -46.7 / -44.1 | 7.8 | 72.6 / 81.7 / 66.4 / 62.7 | 0.43 / 0.37 / 0.43 / 0.47 | 0.9998 / 0.9999 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 875.7 | 3.8 / 27.0 / 8.3 / 11.0 | 14.5 | 5.8 / 39.6 / 12.1 / 16.0 | 7.84 / 2.13 / 3.44 / 2.75 | 0.9539 / 0.9956 / 0.9899 / 0.9939 |

Bus chung tu luc Ready: 847 .. 902 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 121 | 452 |
| 2 | RUN | khong | 0x10200 | 121 | 452 |
| 3 | RUN | khong | 0x200 | 127 | 452 |
| 4 | RUN | khong | 0x200 | 127 | 452 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 175 s.

