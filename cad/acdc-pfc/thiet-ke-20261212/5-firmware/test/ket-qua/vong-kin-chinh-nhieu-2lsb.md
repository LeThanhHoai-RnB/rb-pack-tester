### Kich ban `chinh-nhieu-2lsb`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1799 -> PRECHG_DC@2069 -> CLOSE_DC@2338 -> RUN@2469

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2501 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x208, thoi gian chay 22 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 72.6 / 72.6 | 0.55 / 0.64 | 0.9997 / 0.9998 | 106 | 1100.0 | 0.6 | 6.1 | 0.0 |
| tra luoi 50 kW | 71.8 / 71.7 | 0.63 / 0.71 | 0.9998 / 0.9998 | 104 | 1100.0 | 0.6 | 6.4 | -0.0 |
| chinh luu 12.5 kW | 18.1 / 18.2 | 3.25 / 3.43 | 0.9956 / 0.9961 | 29 | 1100.0 | 0.6 | 1.6 | -0.0 |

Qua do tu luc co tai: Vdc 1091 .. 1114 V (tham chieu 1091 .. 1112), dong L1 dinh 126 A (tham chieu 137); nua bus lon nhat 558 V; lech diem giua lon nhat 10 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 1.0 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 1.2 do (nguong 20 do giu 2 ms), f do duoc 49.94 .. 50.10 Hz, |iq| chong dao lon nhat 1.4 A.
Nang bus: 681 ms tu luc bat xung toi Ready, dong dinh 34 A, bus cao nhat 1106 V.

