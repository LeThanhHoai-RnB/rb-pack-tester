### 4 mo-dun chung bus DC - kich ban `tu-m20-doc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.3 / 56.9 / 48.8 / 50.6 | 6.8 | 64.9 / 83.8 / 71.6 / 74.3 | 0.36 / 0.31 / 0.36 / 0.33 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 899.3 | -56.2 / -42.3 / -51.8 / -49.2 | 7.6 | 79.7 / 60.2 / 73.6 / 70.0 | 0.33 / 0.51 / 0.37 / 0.47 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.8 | 6.1 / 20.3 / 10.5 / 13.2 | 7.8 | 8.9 / 29.6 / 15.3 / 19.2 | 3.08 / 0.81 / 2.41 / 1.59 | 0.9868 / 0.9987 / 0.9952 / 0.9969 |

Bus chung tu luc Ready: 848 .. 899 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 125 | 451 |
| 2 | RUN | khong | 0x200 | 129 | 451 |
| 3 | RUN | khong | 0x200 | 119 | 451 |
| 4 | RUN | khong | 0x200 | 123 | 451 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 140 s.

