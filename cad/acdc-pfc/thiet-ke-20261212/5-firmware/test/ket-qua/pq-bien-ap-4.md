### Ung dung P/Q, kich ban `bien-ap-4`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 1100 V + 0.5 Ohm, gioi han 60 A.

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2351 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x200, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +50.01 | +1.07 | +49.73 | 73.1 | 0.51 | 106 | 1122.2 |
| -50 | +0 | -50.02 | +0.95 | -50.27 | 71.4 | 0.51 | 103 | 1076.6 |
| -40 | +30 | -40.05 | +31.00 | -40.30 | 70.9 | 0.44 | 105 | 1081.4 |
| +0 | -30 | +0.03 | -29.06 | -0.12 | 42.9 | 0.75 | 73 | 1099.9 |
| +50 | +30 | +49.97 | +31.12 | +49.63 | 84.1 | 0.35 | 123 | 1122.1 |

Tu luc Ready: bus 1076 .. 1122 V, dong L1 dinh 124 A, nua bus lon nhat 566 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

