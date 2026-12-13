### Kich ban `bien-ap-6-thap-meo-doc`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1999 -> CLOSE_K1@2549 -> BUS_RAMP@2780 -> PRECHG_DC@2998 -> CLOSE_DC@3267 -> RUN@3398

- t = 2801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 3401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x200, thoi gian chay 35 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 86.5 / 86.6 | 1.43 / 1.40 | 0.9988 / 0.9988 | 123 | 880.0 | 2.9 | 6.7 | -0.0 |
| tra luoi 50 kW | 82.7 / 82.6 | 0.66 / 0.66 | 0.9992 / 0.9992 | 118 | 880.0 | 1.9 | 7.4 | 0.0 |
| chinh luu 12.5 kW | 21.3 / 21.4 | 2.62 / 2.91 | 0.9970 / 0.9969 | 32 | 880.0 | 0.8 | 1.9 | 0.0 |

Qua do tu luc co tai: Vdc 873 .. 886 V (bang tham chieu bus 1100 V doi xuong 880 V: 874 .. 885), dong L1 dinh 139 A (tham chieu 127); nua bus lon nhat 443 V; lech diem giua lon nhat 5 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 12.2 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 4.1 do (nguong 20 do giu 2 ms), f do duoc 49.21 .. 51.21 Hz, |iq| chong dao lon nhat 17.0 A.
Nang bus: 600 ms tu luc bat xung toi Ready, dong dinh 26 A, bus cao nhat 885 V.

