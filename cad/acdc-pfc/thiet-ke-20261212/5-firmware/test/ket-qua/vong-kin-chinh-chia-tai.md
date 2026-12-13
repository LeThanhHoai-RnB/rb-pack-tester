### Kich ban `chinh-chia-tai`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1819 -> PRECHG_DC@2089 -> CLOSE_DC@2358 -> RUN@2489

- t = 1840 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2501 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x208, thoi gian chay 10 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 72.6 / 72.6 | 0.73 / 0.64 | 0.9997 / 0.9998 | 105 | 1078.0 | 0.3 | 6.0 | -0.0 |
| tra luoi 50 kW | 71.7 / 71.7 | 0.66 / 0.71 | 0.9998 / 0.9998 | 104 | 1121.9 | 0.4 | 6.2 | 0.0 |
| chinh luu 12.5 kW | 18.2 / 18.2 | 3.45 / 3.43 | 0.9958 / 0.9961 | 28 | 1094.6 | 0.2 | 1.5 | -0.0 |

Qua do tu luc co tai: Vdc 1072 .. 1129 V (tham chieu 1091 .. 1112), dong L1 dinh 117 A (tham chieu 137); nua bus lon nhat 566 V; lech diem giua lon nhat 10 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 1.0 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 0.8 do (nguong 20 do giu 2 ms), f do duoc 49.94 .. 50.10 Hz, |iq| chong dao lon nhat 1.3 A.
Nang bus: 661 ms tu luc bat xung toi Ready, dong dinh 34 A, bus cao nhat 1106 V.

