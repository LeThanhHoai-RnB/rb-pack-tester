### 4 mo-dun chung bus DC - kich ban `hall-gain05-tu-dau`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `gain05` tu t = -1.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

Tham so ghi de: par.ff_chk_ms = 300, par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.1 / 72.3 / 75.0 | 0.30 / 0.36 / 0.29 / 0.32 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 895.8 | -57.7 / -57.7 / -43.4 / -40.8 | 9.1 | 81.2 / 81.2 / 61.3 / 57.6 | 0.29 / 0.28 / 0.46 / 0.51 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 876.0 | 3.0 / 29.2 / 7.5 / 10.3 | 16.7 | 4.7 / 42.8 / 11.1 / 15.0 | 8.46 / 1.04 / 3.40 / 2.82 | 0.9422 / 0.9987 / 0.9904 / 0.9948 |

Bus chung tu luc Ready: 844 .. 928 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 128 | 465 |
| 2 | RUN | khong | 0x200 | 122 | 465 |
| 3 | RUN | khong | 0x208 | 130 | 465 |
| 4 | RUN | khong | 0x208 | 130 | 465 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 174 s.

