### 4 mo-dun chung bus DC - kich ban `tu-nua-doc`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `none` tu t = 9.00 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.2 / 56.8 / 48.8 / 50.6 | 6.7 | 65.6 / 84.5 / 72.5 / 75.2 | 0.90 / 0.61 / 0.76 / 0.70 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.1 | -56.3 / -42.2 / -51.9 / -49.2 | 7.8 | 79.3 / 59.5 / 73.1 / 69.4 | 0.55 / 0.86 / 0.62 / 0.70 | 0.9998 / 0.9997 / 0.9998 / 0.9997 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.5 / 10.5 / 13.2 | 8.0 | 8.8 / 29.8 / 15.3 / 19.2 | 3.92 / 0.86 / 2.41 / 1.62 | 0.9857 / 0.9987 / 0.9952 / 0.9968 |

Bus chung tu luc Ready: 846 .. 900 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 127 | 451 |
| 2 | RUN | khong | 0x200 | 131 | 451 |
| 3 | RUN | khong | 0x200 | 125 | 451 |
| 4 | RUN | khong | 0x200 | 128 | 451 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 191 s.

