### 4 mo-dun chung bus DC - kich ban `tu-m20-freeze`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `freeze` tu t = 0.15 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.305 s. Tang DC/DC ha doc: khong.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.3 / 56.8 / 48.8 / 50.6 | 6.7 | 64.9 / 83.7 / 71.6 / 74.3 | 0.36 / 0.30 / 0.37 / 0.32 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 897.3 | -51.0 / -57.7 / -46.7 / -44.1 | 7.8 | 72.5 / 81.8 / 66.4 / 62.8 | 0.43 / 0.33 / 0.51 / 0.53 | 0.9998 / 0.9998 / 0.9997 / 0.9997 |
| chinh luu 50 kW | 874.8 | 6.1 / 20.2 / 10.5 / 13.2 | 7.7 | 9.0 / 29.4 / 15.3 / 19.2 | 3.12 / 0.81 / 2.32 / 1.64 | 0.9866 / 0.9987 / 0.9953 / 0.9968 |

Bus chung tu luc Ready: 848 .. 900 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x208 | 124 | 451 |
| 2 | RUN | khong | 0x10208 | 129 | 451 |
| 3 | RUN | khong | 0x208 | 125 | 451 |
| 4 | RUN | khong | 0x208 | 125 | 451 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V

Thoi gian chay: 142 s.

