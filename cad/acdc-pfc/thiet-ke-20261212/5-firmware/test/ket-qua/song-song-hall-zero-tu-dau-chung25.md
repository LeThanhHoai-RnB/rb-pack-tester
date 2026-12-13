### 4 mo-dun chung bus DC - kich ban `hall-zero-tu-dau`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `zero` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.279 s. Tang DC/DC ha doc: luc 0.379 s.

Tham so ghi de: par.ff_chk_ms = 300, par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 65.4 / 85.1 / 72.3 / 75.0 | 0.30 / 0.33 / 0.31 / 0.32 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 963.1 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 963.1 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 843 .. 963 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 131 | 474 |
| 2 | FAULT | BUS_OV | 0x200 | 122 | 480 |
| 3 | FAULT | BUS_OV | 0x208 | 132 | 475 |
| 4 | FAULT | BUS_OV | 0x208 | 132 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 881 V; t = 6716 ms: khoa xung, bus 944 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 957 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 947 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 949 V

Thoi gian chay: 128 s.

