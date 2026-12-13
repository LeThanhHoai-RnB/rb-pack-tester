### 4 mo-dun chung bus DC - kich ban `droop-2pct-vao-nong`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 3 mo-dun | 860.4 | 44.3 / 57.2 / 48.9 / - | 7.1 | 65.5 / 84.7 / 72.3 / - | 0.30 / 0.33 / 0.29 / - | 0.9997 / 0.9998 / 0.9997 / - |
| 150 kW, 4 mo-dun | 865.3 | 31.6 / 44.5 / 36.2 / 37.9 | 6.9 | 46.6 / 65.7 / 53.3 / 55.9 | 0.40 / 0.33 / 0.38 / 0.38 | 0.9995 / 0.9997 / 0.9996 / 0.9996 |

Bus chung tu luc Ready: 835 .. 880 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 136 | 440 |
| 2 | RUN | khong | 0x200 | 136 | 440 |
| 3 | RUN | khong | 0x200 | 136 | 440 |
| 4 | RUN | khong | 0x200 | 97 | 443 |

- mo-dun 1: t = 1840 ms: bat xung, bus 566 V; t = 2451 ms: ca 3 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 1840 ms: bat xung, bus 566 V
- mo-dun 3: t = 1840 ms: bat xung, bus 566 V
- mo-dun 4: t = 2751 ms: lenh chay (vao bus chung dang mang tai); t = 3622 ms: bat xung, bus 566 V

Thoi gian chay: 195 s.

