### 4 mo-dun chung bus DC - kich ban `droop-2pct-vao-nong`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 3 mo-dun | 860.4 | 44.3 / 57.2 / 48.8 / - | 7.1 | 64.9 / 84.2 / 71.7 / - | 0.39 / 0.31 / 0.36 / - | 0.9997 / 0.9998 / 0.9997 / - |
| 150 kW, 4 mo-dun | 865.3 | 31.6 / 44.5 / 36.2 / 38.0 | 6.9 | 46.2 / 65.2 / 52.9 / 55.5 | 0.55 / 0.31 / 0.39 / 0.39 | 0.9994 / 0.9997 / 0.9996 / 0.9996 |

Bus chung tu luc Ready: 838 .. 880 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 125 | 440 |
| 2 | RUN | khong | 0x200 | 130 | 440 |
| 3 | RUN | khong | 0x200 | 132 | 442 |
| 4 | RUN | khong | 0x200 | 97 | 443 |

- mo-dun 1: t = 2801 ms: bat xung, bus 566 V; t = 3401 ms: ca 3 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 2801 ms: bat xung, bus 566 V
- mo-dun 3: t = 2801 ms: bat xung, bus 566 V
- mo-dun 4: t = 3701 ms: lenh chay (vao bus chung dang mang tai); t = 4602 ms: bat xung, bus 566 V

Thoi gian chay: 205 s.

