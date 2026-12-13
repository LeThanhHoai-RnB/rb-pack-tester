### 4 mo-dun chung bus DC - kich ban `tu-m20-mot-mat-bu-tai-doc-10`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.0 | 44.5 / 56.3 / 49.0 / 50.8 | 6.1 | 66.0 / 83.7 / 72.7 / 75.5 | 0.32 / 0.32 / 0.31 / 0.29 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 959.5 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 959.5 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 838 .. 960 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 136 | 474 |
| 2 | FAULT | BUS_OV | 0x10208 | 121 | 478 |
| 3 | FAULT | BUS_OV | 0x208 | 133 | 476 |
| 4 | FAULT | BUS_OV | 0x208 | 134 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 879 V; t = 6715 ms: khoa xung, bus 944 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6715 ms: khoa xung, bus 952 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6715 ms: khoa xung, bus 947 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6715 ms: khoa xung, bus 948 V

Thoi gian chay: 144 s.

