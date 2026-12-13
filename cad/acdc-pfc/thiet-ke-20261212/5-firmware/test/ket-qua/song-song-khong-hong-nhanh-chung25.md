### 4 mo-dun chung bus DC - kich ban `khong-hong-nhanh`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

Tham so ghi de: par.ff_chk_ms = 50

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.2 / 57.0 / 48.7 / 50.5 | 6.9 | 65.5 / 84.8 / 72.4 / 75.1 | 0.31 / 0.34 / 0.32 / 0.32 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.0 | -56.3 / -42.2 / -51.9 / -49.2 | 7.7 | 79.2 / 59.6 / 73.1 / 69.4 | 0.33 / 0.49 / 0.30 / 0.38 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 5.9 / 20.4 / 10.5 / 13.2 | 7.9 | 8.8 / 29.8 / 15.4 / 19.2 | 3.38 / 0.75 / 2.19 / 1.52 | 0.9855 / 0.9987 / 0.9952 / 0.9969 |

Bus chung tu luc Ready: 832 .. 937 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 155 | 469 |
| 2 | RUN | khong | 0x20A | 140 | 469 |
| 3 | RUN | khong | 0x20A | 154 | 469 |
| 4 | RUN | khong | 0x20A | 153 | 469 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 157 s.

