### 4 mo-dun chung bus DC - kich ban `tu-m20-zero`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `zero` tu t = 0.15 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.154 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.2 / 57.2 / 48.7 / 50.5 | 7.0 | 65.5 / 85.1 / 72.3 / 75.0 | 0.34 / 0.26 / 0.34 / 0.30 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 899.3 | -56.2 / -42.2 / -51.9 / -49.3 | 7.7 | 79.1 / 59.6 / 73.1 / 69.4 | 0.37 / 0.47 / 0.39 / 0.42 | 0.9998 / 0.9997 / 0.9998 / 0.9998 |
| chinh luu 50 kW | 874.8 | 6.1 / 20.3 / 10.5 / 13.2 | 7.8 | 9.0 / 29.5 / 15.4 / 19.2 | 3.66 / 0.90 / 2.26 / 1.49 | 0.9863 / 0.9987 / 0.9953 / 0.9969 |

Bus chung tu luc Ready: 844 .. 903 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 127 | 453 |
| 2 | RUN | khong | 0x10208 | 132 | 454 |
| 3 | RUN | khong | 0x208 | 127 | 453 |
| 4 | RUN | khong | 0x200 | 131 | 453 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 202 s.

