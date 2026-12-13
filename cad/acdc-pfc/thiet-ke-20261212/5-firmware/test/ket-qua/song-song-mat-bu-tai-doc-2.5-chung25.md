### 4 mo-dun chung bus DC - kich ban `mat-bu-tai-doc-2.5`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Tham so ghi de: par.ff_load = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.3 / 56.7 / 48.8 / 50.7 | 6.6 | 65.6 / 84.4 / 72.5 / 75.3 | 0.31 / 0.34 / 0.31 / 0.32 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 962.4 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 962.4 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 812 .. 962 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x10208 | 105 | 474 |
| 2 | FAULT | BUS_OV | 0x10208 | 123 | 479 |
| 3 | FAULT | BUS_OV | 0x10208 | 114 | 475 |
| 4 | FAULT | BUS_OV | 0x10208 | 119 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 879 V; t = 6737 ms: khoa xung, bus 945 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6737 ms: khoa xung, bus 957 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6737 ms: khoa xung, bus 947 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6737 ms: khoa xung, bus 950 V

Thoi gian chay: 133 s.

