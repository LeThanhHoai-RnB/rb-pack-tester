### Kich ban `bien-ap-6-chia-tai`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1799 -> PRECHG_DC@2069 -> CLOSE_DC@2209 -> RUN@2340

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2351 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x208, thoi gian chay 19 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.5 / 73.5 | 0.36 / 0.46 | 0.9997 / 0.9997 | 106 | 1078.0 | 0.3 | 5.8 | -0.0 |
| tra luoi 50 kW | 71.0 / 71.0 | 0.58 / 0.44 | 0.9998 / 0.9997 | 103 | 1122.0 | 0.3 | 6.2 | -0.0 |
| chinh luu 12.5 kW | 18.2 / 18.2 | 2.78 / 2.54 | 0.9964 / 0.9966 | 29 | 1094.6 | 0.4 | 1.6 | -0.2 |

Qua do tu luc co tai: Vdc 1067 .. 1135 V (tham chieu 1086 .. 1120), dong L1 dinh 131 A (tham chieu 164); nua bus lon nhat 569 V; lech diem giua lon nhat 6 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 9.9 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 5.9 do (nguong 20 do giu 2 ms), f do duoc 49.41 .. 50.99 Hz, |iq| chong dao lon nhat 13.9 A.
Nang bus: 531 ms tu luc bat xung toi Ready, dong dinh 33 A, bus cao nhat 1106 V.

