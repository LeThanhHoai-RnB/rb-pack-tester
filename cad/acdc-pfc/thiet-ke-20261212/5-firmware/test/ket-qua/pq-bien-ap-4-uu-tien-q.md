### Ung dung P/Q, kich ban `bien-ap-4-uu-tien-q`

Luoi 342 V co meo 3 % bac 5 + 2 % bac 7, dien khang phia luoi 370 uH; nguon DC 880 V + 0.5 Ohm, gioi han 60 A; tham so them: {'par.q_prio': 1}.

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, cac canh bao da thay 0x242, lenh P bi bop boi cua so ap bus trong 0 ms

| Lenh P [kW] | Lenh Q [kvar] | P do phia luoi [kW] | Q do [kvar] | P phia DC [kW] | I luoi rms [A] | THD [%] | I L1 dinh [A] | Vdc tb [V] |
|---|---|---|---|---|---|---|---|---|
| +50 | +0 | +49.99 | +0.78 | +49.66 | 85.9 | 0.56 | 123 | 907.4 |
| -50 | +0 | -49.97 | +0.67 | -50.30 | 83.1 | 0.48 | 119 | 850.2 |
| -40 | +30 | -40.02 | +30.71 | -40.30 | 81.8 | 0.44 | 119 | 856.5 |
| +0 | -30 | +0.04 | -29.24 | -0.11 | 50.9 | 0.97 | 82 | 879.9 |
| +50 | +30 | +48.70 | +30.87 | +48.33 | 96.1 | 0.41 | 139 | 906.6 |

Tu luc Ready: bus 849 .. 909 V, dong L1 dinh 140 A, nua bus lon nhat 459 V. (P duong = luoi -> bus; Q duong = phat ra luoi; do tai diem do ap luoi cua mo hinh.)

