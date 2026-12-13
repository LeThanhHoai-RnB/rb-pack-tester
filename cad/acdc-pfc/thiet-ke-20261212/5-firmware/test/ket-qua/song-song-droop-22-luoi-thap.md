### 4 mo-dun chung bus DC - kich ban `droop-22-luoi-thap`

droop_v = 22 V o 50 kW; sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm; moi mo-dun mot bien ap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 1075.9 | 44.7 / 54.9 / 49.2 / 51.5 | 5.4 | 77.2 / 95.4 / 85.2 / 89.2 | 1.67 / 0.49 / 1.39 / 1.33 | 0.9988 / 0.9991 / 0.9988 / 0.9988 |
| tra luoi 200 kW | 1123.1 | -56.7 / -42.1 / -51.6 / -49.4 | 7.8 | 93.5 / 69.7 / 85.2 / 81.6 | 0.53 / 0.96 / 0.65 / 0.77 | 0.9993 / 0.9992 / 0.9992 / 0.9993 |
| chinh luu 50 kW | 1093.9 | 6.3 / 19.8 / 10.8 / 13.0 | 7.3 | 11.0 / 33.9 / 18.5 / 22.3 | 8.40 / 1.47 / 4.26 / 3.16 | 0.9889 / 0.9984 / 0.9958 / 0.9970 |

Bus chung tu luc Ready: 1065 .. 1132 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x8 | 160 | 566 |
| 2 | RUN | khong | 0xA | 155 | 567 |
| 3 | RUN | khong | 0x8 | 149 | 567 |
| 4 | RUN | khong | 0xA | 148 | 567 |

- mo-dun 1: t = 1820 ms: bat xung, bus 484 V; t = 2401 ms: ca 4 mo-dun Ready, bus chung 1099 V
- mo-dun 2: t = 1820 ms: bat xung, bus 484 V
- mo-dun 3: t = 1820 ms: bat xung, bus 484 V
- mo-dun 4: t = 1820 ms: bat xung, bus 484 V

Thoi gian chay: 67 s.

