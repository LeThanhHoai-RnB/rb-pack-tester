### 4 mo-dun chung bus DC - kich ban `tu-nua-freeze`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `freeze` tu t = 0.15 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.306 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.3 | 44.2 / 56.8 / 48.8 / 50.6 | 6.7 | 65.6 / 84.5 / 72.5 / 75.2 | 0.88 / 0.62 / 0.73 / 0.68 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 897.1 | -51.1 / -57.7 / -46.7 / -44.1 | 7.8 | 72.0 / 81.2 / 65.9 / 62.2 | 0.65 / 0.34 / 0.80 / 0.78 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.2 | 7.9 | 8.8 / 29.7 / 15.4 / 19.2 | 4.34 / 1.02 / 2.58 / 1.70 | 0.9855 / 0.9987 / 0.9951 / 0.9969 |

Bus chung tu luc Ready: 846 .. 898 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 127 | 450 |
| 2 | RUN | khong | 0x10208 | 131 | 451 |
| 3 | RUN | khong | 0x208 | 128 | 450 |
| 4 | RUN | khong | 0x208 | 128 | 450 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 189 s.

