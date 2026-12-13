### 4 mo-dun chung bus DC - kich ban `tu-m20-freeze`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `freeze` tu t = 0.15 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.305 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.2 / 57.2 / 48.7 / 50.5 | 7.0 | 65.5 / 85.1 / 72.3 / 75.0 | 0.33 / 0.27 / 0.36 / 0.30 | 0.9997 / 0.9998 / 0.9997 / 0.9997 |
| tra luoi 200 kW | 897.3 | -51.1 / -57.7 / -46.7 / -44.1 | 7.8 | 72.0 / 81.2 / 65.8 / 62.2 | 0.37 / 0.33 / 0.40 / 0.41 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 874.8 | 6.1 / 20.3 / 10.5 / 13.2 | 7.8 | 9.0 / 29.5 / 15.4 / 19.3 | 3.60 / 0.99 / 2.32 / 1.45 | 0.9865 / 0.9987 / 0.9953 / 0.9969 |

Bus chung tu luc Ready: 844 .. 898 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 126 | 450 |
| 2 | RUN | khong | 0x10208 | 132 | 450 |
| 3 | RUN | khong | 0x208 | 127 | 450 |
| 4 | RUN | khong | 0x208 | 131 | 450 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 204 s.

