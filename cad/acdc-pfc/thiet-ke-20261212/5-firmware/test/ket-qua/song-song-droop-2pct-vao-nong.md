### 4 mo-dun chung bus DC - kich ban `droop-2pct-vao-nong`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| 150 kW, 3 mo-dun | 860.4 | 44.3 / 57.2 / 48.8 / - | 7.1 | 64.9 / 84.2 / 71.7 / - | 0.38 / 0.31 / 0.36 / - | 0.9997 / 0.9998 / 0.9997 / - |
| 150 kW, 4 mo-dun | nan | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 838 .. 880 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | RUN | khong | 0x200 | 126 | 440 |
| 2 | RUN | khong | 0x200 | 129 | 440 |
| 3 | RUN | khong | 0x200 | 132 | 442 |
| 4 | RUN | khong | 0x200 | 97 | 443 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 3 mo-dun Ready, bus chung 880 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V
- mo-dun 4: t = 6701 ms: lenh chay (vao bus chung dang mang tai); t = 7602 ms: bat xung, bus 566 V

Thoi gian chay: 204 s.

