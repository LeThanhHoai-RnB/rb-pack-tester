### Ung dung P/Q, kich ban `mat-nguon`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 880 V + 0.5 Ohm, gioi han 60 A; NGAT nguon DC tai t = 0.25 s.

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0xA00, lenh P bi bop boi cua so ap bus trong 1189 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +0.06 | +0.99 | +0.00 | 3.2 | 32.18 | 11 | 928.0 |
| -50 | +0 | -0.06 | +1.00 | +0.00 | 2.9 | 157.87 | 9 | 832.0 |
| -40 | +30 | +0.11 | +31.01 | +0.00 | 43.8 | 0.63 | 65 | 832.0 |
| +0 | -30 | +0.10 | -28.98 | +0.00 | 42.7 | 0.56 | 69 | 832.4 |
| +50 | +30 | +0.08 | +31.05 | +0.00 | 43.9 | 0.99 | 67 | 928.0 |

Tu luc Ready: bus 831 .. 931 V, dong L1 dinh 69 A, nua bus lon nhat 470 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

