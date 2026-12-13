### Ung dung P/Q, kich ban `luoi-cung`

Luoi 400 V, dien khang phia luoi 50 uH; nguon DC 1100 V + 0.5 Ohm, gioi han 60 A.

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2501 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x200, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +50.00 | +1.09 | +49.75 | 72.3 | 0.59 | 105 | 1122.2 |
| -50 | +0 | -50.00 | +0.91 | -50.26 | 72.1 | 0.76 | 104 | 1076.7 |
| -40 | +30 | -40.07 | +30.97 | -40.30 | 72.8 | 0.63 | 107 | 1081.4 |
| +0 | -30 | +0.02 | -28.99 | -0.10 | 42.0 | 1.23 | 72 | 1100.0 |
| +50 | +30 | +49.95 | +31.09 | +49.64 | 84.8 | 0.51 | 125 | 1122.1 |

Tu luc Ready: bus 1077 .. 1122 V, dong L1 dinh 125 A, nua bus lon nhat 566 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

