### 4 mo-dun chung bus DC - kich ban `khong-hong-nhanh-doc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

Tham so ghi de: par.ff_chk_ms = 50

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.0 / 72.3 / 75.0 | 0.31 / 0.32 / 0.31 / 0.33 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 898.8 | -57.7 / -41.7 / -51.4 / -48.8 | 8.2 | 81.2 / 58.9 / 72.5 / 68.8 | 0.34 / 0.48 / 0.31 / 0.38 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.9 | 5.9 / 20.4 / 10.5 / 13.2 | 7.9 | 8.8 / 29.8 / 15.3 / 19.2 | 3.50 / 0.79 / 2.20 / 1.47 | 0.9855 / 0.9987 / 0.9951 / 0.9969 |

Bus chung tu luc Ready: 847 .. 899 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 128 | 451 |
| 2 | RUN | khong | 0x200 | 130 | 450 |
| 3 | RUN | khong | 0x200 | 125 | 451 |
| 4 | RUN | khong | 0x200 | 127 | 450 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 138 s.

