### Kich ban `bien-ap-6-thap-meo-doc-chia-tai`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1819 -> PRECHG_DC@2037 -> CLOSE_DC@2306 -> RUN@2437

- t = 1840 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 2451 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x202, thoi gian chay 25 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 86.5 / 86.6 | 1.35 / 1.40 | 0.9988 / 0.9988 | 124 | 862.4 | 2.8 | 6.3 | -0.0 |
| tra luoi 50 kW | 82.7 / 82.6 | 0.61 / 0.66 | 0.9992 / 0.9992 | 119 | 897.6 | 2.0 | 7.4 | -0.0 |
| chinh luu 12.5 kW | 21.3 / 21.4 | 2.66 / 2.91 | 0.9969 / 0.9969 | 32 | 875.6 | 0.8 | 2.0 | -0.0 |

Qua do tu luc co tai: Vdc 849 .. 899 V (bang tham chieu bus 1100 V doi xuong 880 V: 874 .. 885), dong L1 dinh 142 A (tham chieu 127); nua bus lon nhat 451 V; lech diem giua lon nhat 5 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 12.7 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 4.1 do (nguong 20 do giu 2 ms), f do duoc 49.18 .. 51.27 Hz, |iq| chong dao lon nhat 17.7 A.
Nang bus: 611 ms tu luc bat xung toi Ready, dong dinh 30 A, bus cao nhat 885 V.

