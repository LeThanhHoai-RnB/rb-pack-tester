### Kich ban `bien-ap-6-goc-2.5`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1819 -> PRECHG_DC@2006 -> CLOSE_DC@2275 -> RUN@2406

- t = 1840 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2451 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x208, thoi gian chay 28 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.5 / 73.5 | 0.37 / 0.46 | 0.9998 / 0.9997 | 106 | 880.0 | 0.6 | 6.7 | -0.0 |
| tra luoi 50 kW | 71.0 / 71.0 | 0.35 / 0.44 | 0.9998 / 0.9997 | 103 | 880.0 | 0.5 | 7.4 | -0.0 |
| chinh luu 12.5 kW | 18.2 / 18.2 | 2.07 / 2.54 | 0.9965 / 0.9966 | 28 | 880.0 | 0.3 | 1.9 | -0.0 |

Qua do tu luc co tai: Vdc 860 .. 919 V (bang tham chieu bus 1100 V doi xuong 880 V: 866 .. 900), dong L1 dinh 144 A (tham chieu 164); nua bus lon nhat 461 V; lech diem giua lon nhat 7 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 10.5 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 8.2 do (nguong 20 do giu 2 ms), f do duoc 49.40 .. 51.05 Hz, |iq| chong dao lon nhat 14.7 A.
Nang bus: 611 ms tu luc bat xung toi Ready, dong dinh 33 A, bus cao nhat 886 V.

