### 4 mo-dun chung bus DC - kich ban `droop-2pct-luoi-thap`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.1 | 44.8 / 55.0 / 49.4 / 51.2 | 5.3 | 77.3 / 95.5 / 85.4 / 88.6 | 1.62 / 0.39 / 1.37 / 1.27 | 0.9988 / 0.9991 / 0.9989 / 0.9989 |
| tra luoi 200 kW | 899.0 | -56.3 / -42.2 / -51.9 / -49.3 | 7.7 | 92.9 / 69.9 / 85.8 / 81.5 | 0.43 / 0.91 / 0.54 / 0.62 | 0.9993 / 0.9992 / 0.9993 / 0.9992 |
| chinh luu 50 kW | 874.9 | 6.0 / 20.4 / 10.5 / 13.2 | 7.9 | 10.3 / 34.9 / 17.8 / 22.4 | 7.17 / 1.15 / 3.26 / 2.25 | 0.9894 / 0.9985 / 0.9959 / 0.9973 |

Bus chung tu luc Ready: 835 .. 931 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x20A | 167 | 466 |
| 2 | RUN | khong | 0x20A | 150 | 466 |
| 3 | RUN | khong | 0x20A | 166 | 466 |
| 4 | RUN | khong | 0x20A | 166 | 466 |

- mo-dun 1: t = 1840 ms: bat xung, bus 484 V; t = 2451 ms: ca 4 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 1840 ms: bat xung, bus 484 V
- mo-dun 3: t = 1840 ms: bat xung, bus 484 V
- mo-dun 4: t = 1840 ms: bat xung, bus 484 V

Thoi gian chay: 120 s.

