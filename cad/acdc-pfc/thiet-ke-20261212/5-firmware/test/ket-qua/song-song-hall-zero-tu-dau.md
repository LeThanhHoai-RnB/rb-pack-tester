### 4 mo-dun chung bus DC - kich ban `hall-zero-tu-dau`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 0 uH + 0 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 480 uH + 40 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `zero` tu t = -1.00 s ke tu luc Ready. FfLost: mo-dun 2 luc 0.280 s. Tang DC/DC ha doc: luc 0.381 s.

Tham so ghi de: par.ff_chk_ms = 300, par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 860.4 | 44.1 / 57.2 / 48.7 / 50.5 | 7.1 | 64.6 / 84.2 / 71.5 / 74.2 | 0.39 / 0.34 / 0.36 / 0.35 | 0.9997 / 0.9998 / 0.9997 / 0.9998 |
| tra luoi 200 kW | 968.3 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 968.3 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 846 .. 968 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_OV | 0x208 | 127 | 474 |
| 2 | FAULT | BUS_OV | 0x200 | 121 | 481 |
| 3 | FAULT | BUS_OV | 0x208 | 128 | 475 |
| 4 | FAULT | BUS_OV | 0x208 | 129 | 476 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 881 V; t = 6716 ms: khoa xung, bus 945 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 962 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 948 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6716 ms: khoa xung, bus 950 V

Thoi gian chay: 122 s.

