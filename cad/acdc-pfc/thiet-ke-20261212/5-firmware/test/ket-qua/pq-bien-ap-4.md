### Ung dung P/Q, kich ban `bien-ap-4`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 880 V + 0.5 Ohm, gioi han 60 A.

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x200, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +50.00 | +1.04 | +49.75 | 73.1 | 0.41 | 105 | 907.4 |
| -50 | +0 | -49.89 | +0.94 | -50.13 | 71.2 | 0.39 | 104 | 850.5 |
| -40 | +30 | -39.92 | +30.96 | -40.17 | 70.7 | 0.28 | 104 | 856.6 |
| +0 | -30 | +0.09 | -28.97 | -0.01 | 42.7 | 0.81 | 69 | 880.0 |
| +50 | +30 | +50.01 | +31.09 | +49.73 | 84.2 | 0.28 | 124 | 907.4 |

Tu luc Ready: bus 850 .. 908 V, dong L1 dinh 125 A, nua bus lon nhat 460 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

