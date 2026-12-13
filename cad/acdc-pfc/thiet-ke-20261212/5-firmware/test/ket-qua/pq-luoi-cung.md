### Ung dung P/Q, kich ban `luoi-cung`

Luoi 400 V, dien khang phia luoi 50 uH; nguon DC 880 V + 0.5 Ohm, gioi han 60 A.

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x200, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +50.03 | +1.09 | +49.79 | 72.3 | 0.45 | 104 | 907.4 |
| -50 | +0 | -49.90 | +0.91 | -50.14 | 71.9 | 0.48 | 104 | 850.5 |
| -40 | +30 | -39.97 | +30.92 | -40.19 | 72.6 | 0.39 | 106 | 856.5 |
| +0 | -30 | +0.10 | -28.98 | -0.01 | 42.0 | 0.98 | 68 | 880.0 |
| +50 | +30 | +49.98 | +31.07 | +49.69 | 84.8 | 0.43 | 124 | 907.4 |

Tu luc Ready: bus 850 .. 908 V, dong L1 dinh 125 A, nua bus lon nhat 460 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

