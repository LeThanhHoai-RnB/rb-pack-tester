### Kich ban `bien-ap-6-thap-meo-doc-chia-tai`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1799 -> PRECHG_DC@2099 -> CLOSE_DC@2230 -> RUN@2361

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 2401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x0, thoi gian chay 22 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 86.6 / 86.6 | 1.42 / 1.40 | 0.9988 / 0.9988 | 125 | 1078.0 | 2.5 | 5.7 | -0.0 |
| tra luoi 50 kW | 82.6 / 82.6 | 0.67 / 0.66 | 0.9992 / 0.9992 | 121 | 1121.9 | 1.7 | 5.9 | 0.0 |
| chinh luu 12.5 kW | 21.3 / 21.4 | 3.54 / 2.91 | 0.9968 / 0.9969 | 35 | 1094.6 | 0.7 | 1.5 | -0.0 |

Qua do tu luc co tai: Vdc 1073 .. 1123 V (tham chieu 1094 .. 1105), dong L1 dinh 134 A (tham chieu 127); nua bus lon nhat 563 V; lech diem giua lon nhat 3 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 12.4 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 4.3 do (nguong 20 do giu 2 ms), f do duoc 49.22 .. 51.24 Hz, |iq| chong dao lon nhat 17.3 A.
Nang bus: 581 ms tu luc bat xung toi Ready, dong dinh 32 A, bus cao nhat 1107 V.

