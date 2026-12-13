### Kich ban `bien-ap-6-thap-meo-ai-14`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1819 -> PRECHG_DC@2037 -> CLOSE_DC@2306 -> RUN@2437

- t = 1840 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 2451 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x20A, thoi gian chay 25 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 86.5 / 86.6 | 1.49 / 1.41 | 0.9987 / 0.9988 | 123 | 880.0 | 3.0 | 6.6 | 0.0 |
| tra luoi 50 kW | 82.7 / 82.6 | 0.66 / 0.70 | 0.9993 / 0.9992 | 118 | 880.0 | 2.2 | 7.4 | -0.0 |
| chinh luu 12.5 kW | 21.3 / 21.4 | 2.47 / 3.01 | 0.9970 / 0.9968 | 32 | 880.0 | 0.8 | 1.9 | -0.0 |

Qua do tu luc co tai: Vdc 855 .. 916 V (bang tham chieu bus 1100 V doi xuong 880 V: 864 .. 902), dong L1 dinh 163 A (tham chieu 182); nua bus lon nhat 459 V; lech diem giua lon nhat 7 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 14.5 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 12.8 do (nguong 20 do giu 2 ms), f do duoc 49.17 .. 51.44 Hz, |iq| chong dao lon nhat 20.2 A.
Nang bus: 611 ms tu luc bat xung toi Ready, dong dinh 30 A, bus cao nhat 886 V.

