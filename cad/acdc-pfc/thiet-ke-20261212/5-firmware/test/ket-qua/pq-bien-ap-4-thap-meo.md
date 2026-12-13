### Ung dung P/Q, kich ban `bien-ap-4-thap-meo`

Luoi 342 V co meo 3 % bac 5 + 2 % bac 7, dien khang phia luoi 370 uH; nguon DC 1100 V + 0.5 Ohm, gioi han 60 A.

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 2401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x242, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +50.00 | +0.79 | +49.63 | 85.9 | 0.81 | 126 | 1122.1 |
| -50 | +0 | -50.14 | +0.65 | -50.45 | 83.4 | 0.52 | 121 | 1076.6 |
| -40 | +30 | -40.14 | +30.77 | -40.47 | 82.0 | 0.49 | 121 | 1081.3 |
| +0 | -30 | -0.03 | -29.30 | -0.19 | 51.0 | 1.14 | 82 | 1099.9 |
| +50 | +30 | +50.07 | +28.11 | +49.62 | 96.0 | 0.60 | 141 | 1122.1 |

Tu luc Ready: bus 1076 .. 1123 V, dong L1 dinh 141 A, nua bus lon nhat 566 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

