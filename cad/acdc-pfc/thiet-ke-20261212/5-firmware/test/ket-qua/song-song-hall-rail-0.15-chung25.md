### 4 mo-dun chung bus DC - kich ban `hall-rail-0.15`

droop_v = 17.6 V o 50 kW (bus dat 880 V); sai so do ap bus tung mo-dun: +0.3, -0.3, +0.1, +0.0 %; dien tro noi hieu dung 31 mOhm.
Bien ap: phan ro CHUNG 130 uH + 10 mOhm (so cap + luoi, mang dong ca 4 mo-dun); phan ro RIENG moi thu cap 240 uH + 30 mOhm.

Cam bien Hall DC cua mo-dun 2 hong kieu `rail` tu t = 0.15 s ke tu luc Ready. FfLost: KHONG mo-dun nao bao. Tang DC/DC ha doc: khong.

Tham so ghi de: par.ff_chk_ms = 300, par.obs_en = 0

| Che do | Bus chung tb [V] | P DC tung mo-dun [kW] | Lech lon nhat so voi trung binh [kW] | I luoi rms [A] | THD [%] | PF |
|---|---|---|---|---|---|---|
| chinh luu 200 kW | 744.9 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| tra luoi 200 kW | 599.1 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |
| chinh luu 50 kW | 599.1 | - / - / - / - | nan | - / - / - / - | - / - / - / - | - / - / - / - |

Bus chung tu luc Ready: 599 .. 880 V.

| Mo-dun | Trang thai cuoi | Loi | Canh bao | Dong L1 dinh [A] | Nua bus lon nhat [V] |
|---|---|---|---|---|---|
| 1 | FAULT | BUS_UV | 0x200 | 124 | 440 |
| 2 | FAULT | DC_OC | 0x208 | 131 | 440 |
| 3 | FAULT | BUS_UV | 0x200 | 124 | 442 |
| 4 | FAULT | BUS_UV | 0x200 | 128 | 441 |

- mo-dun 1: t = 5801 ms: bat xung, bus 566 V; t = 6401 ms: ca 4 mo-dun Ready, bus chung 880 V; t = 6680 ms: khoa xung, bus 603 V
- mo-dun 2: t = 5801 ms: bat xung, bus 566 V; t = 6651 ms: khoa xung, bus 862 V
- mo-dun 3: t = 5801 ms: bat xung, bus 566 V; t = 6680 ms: khoa xung, bus 603 V
- mo-dun 4: t = 5801 ms: bat xung, bus 566 V; t = 6680 ms: khoa xung, bus 603 V

Thoi gian chay: 134 s.

