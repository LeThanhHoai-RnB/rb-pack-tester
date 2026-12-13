### Ung dung P/Q, kich ban `mat-nguon`

Luoi 400 V, dien khang phia luoi 370 uH; nguon DC 880 V + 0.5 Ohm, gioi han 60 A; NGAT nguon DC tai t = 0.25 s.

- t = 1840 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2451 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0xA08, lenh P bi bop boi cua so ap bus trong 1191 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +0.04 | +1.01 | +0.00 | 3.2 | 31.60 | 10 | 928.0 |
| -50 | +0 | -0.05 | +0.96 | +0.00 | 2.9 | 151.26 | 9 | 832.0 |
| -40 | +30 | +0.12 | +30.99 | +0.00 | 43.8 | 0.61 | 65 | 832.0 |
| +0 | -30 | +0.10 | -29.00 | +0.00 | 42.8 | 0.55 | 69 | 832.2 |
| +50 | +30 | +0.12 | +31.02 | +0.00 | 43.8 | 0.74 | 67 | 928.0 |

Tu luc Ready: bus 831 .. 934 V, dong L1 dinh 104 A, nua bus lon nhat 470 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

