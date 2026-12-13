### Ung dung P/Q, kich ban `mat-nguon`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 1100 V + 0.5 Ohm, gioi han 60 A; NGAT nguon DC tai t = 0.25 s.

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2351 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0xA08, lenh P bi bop boi cua so ap bus trong 1219 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +0.11 | +0.99 | +0.00 | 3.7 | 158.88 | 12 | 1160.0 |
| -50 | +0 | +0.07 | +0.96 | +0.00 | 2.9 | 171.86 | 10 | 1040.0 |
| -40 | +30 | +0.13 | +31.04 | +0.00 | 43.8 | 0.95 | 69 | 1039.9 |
| +0 | -30 | +0.13 | -29.06 | +0.00 | 42.9 | 0.98 | 73 | 1040.0 |
| +50 | +30 | +0.14 | +31.07 | +0.00 | 43.9 | 0.79 | 71 | 1159.9 |

Tu luc Ready: bus 1038 .. 1163 V, dong L1 dinh 105 A, nua bus lon nhat 585 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

