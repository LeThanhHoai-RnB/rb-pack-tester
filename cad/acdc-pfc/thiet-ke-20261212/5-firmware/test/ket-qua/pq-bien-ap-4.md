### Ung dung P/Q, kich ban `bien-ap-4`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 880 V + 0.5 Ohm, gioi han 60 A.

- t = 2801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 3401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x200, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +49.99 | +1.04 | +49.75 | 73.0 | 0.41 | 105 | 907.4 |
| -50 | +0 | -49.88 | +0.94 | -50.13 | 71.2 | 0.42 | 103 | 850.5 |
| -40 | +30 | -39.92 | +30.95 | -40.17 | 70.7 | 0.30 | 104 | 856.6 |
| +0 | -30 | +0.10 | -28.98 | -0.01 | 42.7 | 0.83 | 69 | 880.0 |
| +50 | +30 | +50.02 | +31.10 | +49.72 | 84.2 | 0.29 | 124 | 907.4 |

Tu luc Ready: bus 850 .. 908 V, dong L1 dinh 125 A, nua bus lon nhat 460 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

