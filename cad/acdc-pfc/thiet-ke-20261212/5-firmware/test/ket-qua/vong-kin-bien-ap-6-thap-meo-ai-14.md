### Kich ban `bien-ap-6-thap-meo-ai-14`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@4999 -> CLOSE_K1@5549 -> BUS_RAMP@5780 -> PRECHG_DC@5998 -> CLOSE_DC@6267 -> RUN@6398

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 484 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x20A, thoi gian chay 26 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 86.5 / 86.6 | 1.44 / 1.41 | 0.9988 / 0.9988 | 123 | 880.0 | 2.8 | 6.7 | 0.0 |
| tra luoi 50 kW | 82.7 / 82.6 | 0.67 / 0.70 | 0.9992 / 0.9992 | 118 | 880.0 | 2.0 | 7.4 | 0.0 |
| chinh luu 12.5 kW | 21.3 / 21.4 | 2.55 / 3.01 | 0.9971 / 0.9968 | 32 | 880.0 | 0.8 | 1.9 | -0.0 |

Qua do tu luc co tai: Vdc 855 .. 916 V (bang tham chieu bus 1100 V doi xuong 880 V: 864 .. 902), dong L1 dinh 165 A (tham chieu 182); nua bus lon nhat 459 V; lech diem giua lon nhat 6 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 14.4 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 13.0 do (nguong 20 do giu 2 ms), f do duoc 49.17 .. 51.44 Hz, |iq| chong dao lon nhat 20.1 A.
Nang bus: 600 ms tu luc bat xung toi Ready, dong dinh 26 A, bus cao nhat 886 V.

