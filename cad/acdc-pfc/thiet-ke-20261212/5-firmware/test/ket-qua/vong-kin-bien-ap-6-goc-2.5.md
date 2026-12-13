### Kich ban `bien-ap-6-goc-2.5`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1799 -> PRECHG_DC@2069 -> CLOSE_DC@2209 -> RUN@2340

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2351 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x20A, thoi gian chay 19 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.5 / 73.5 | 0.48 / 0.46 | 0.9997 / 0.9997 | 107 | 1100.0 | 0.5 | 6.1 | -0.0 |
| tra luoi 50 kW | 71.0 / 71.0 | 0.44 / 0.44 | 0.9998 / 0.9997 | 103 | 1100.0 | 0.4 | 6.3 | 0.0 |
| chinh luu 12.5 kW | 18.3 / 18.2 | 2.87 / 2.54 | 0.9963 / 0.9966 | 29 | 1100.0 | 0.4 | 1.8 | 0.1 |

Qua do tu luc co tai: Vdc 1084 .. 1122 V (tham chieu 1086 .. 1120), dong L1 dinh 150 A (tham chieu 164); nua bus lon nhat 562 V; lech diem giua lon nhat 6 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 10.1 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 9.5 do (nguong 20 do giu 2 ms), f do duoc 49.40 .. 51.01 Hz, |iq| chong dao lon nhat 14.2 A.
Nang bus: 531 ms tu luc bat xung toi Ready, dong dinh 33 A, bus cao nhat 1106 V.

