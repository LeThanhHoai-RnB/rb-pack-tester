### Ung dung P/Q, kich ban `bien-ap-4-uu-tien-q`

Luoi 342 V co meo 3 % bac 5 + 2 % bac 7, dien khang phia luoi 370 uH; nguon DC 1100 V + 0.5 Ohm, gioi han 60 A; tham so them: {'par.q_prio': 1}.

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 2501 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x242, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +50.01 | +0.80 | +49.64 | 85.9 | 0.82 | 126 | 1122.1 |
| -50 | +0 | -50.14 | +0.66 | -50.47 | 83.4 | 0.54 | 121 | 1076.6 |
| -40 | +30 | -40.13 | +30.76 | -40.47 | 82.0 | 0.48 | 121 | 1081.3 |
| +0 | -30 | -0.01 | -29.30 | -0.19 | 51.0 | 1.26 | 82 | 1099.9 |
| +50 | +30 | +48.61 | +30.90 | +48.20 | 96.0 | 0.49 | 142 | 1121.5 |

Tu luc Ready: bus 1076 .. 1123 V, dong L1 dinh 142 A, nua bus lon nhat 566 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

