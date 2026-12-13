### Kich ban `chinh-goc-2.5`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1819 -> PRECHG_DC@2006 -> CLOSE_DC@2275 -> RUN@2406

- t = 1840 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2451 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x208, thoi gian chay 20 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 72.6 / 72.6 | 0.48 / 0.64 | 0.9997 / 0.9998 | 104 | 880.0 | 0.4 | 6.6 | -0.0 |
| tra luoi 50 kW | 71.8 / 71.7 | 0.59 / 0.71 | 0.9998 / 0.9998 | 103 | 880.0 | 0.5 | 7.2 | 0.0 |
| chinh luu 12.5 kW | 18.2 / 18.2 | 3.03 / 3.43 | 0.9962 / 0.9961 | 28 | 880.0 | 0.3 | 1.7 | -0.0 |

Qua do tu luc co tai: Vdc 869 .. 902 V (bang tham chieu bus 1100 V doi xuong 880 V: 871 .. 892), dong L1 dinh 127 A (tham chieu 137); nua bus lon nhat 452 V; lech diem giua lon nhat 7 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 1.0 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 0.9 do (nguong 20 do giu 2 ms), f do duoc 49.94 .. 50.10 Hz, |iq| chong dao lon nhat 1.4 A.
Nang bus: 611 ms tu luc bat xung toi Ready, dong dinh 34 A, bus cao nhat 886 V.

