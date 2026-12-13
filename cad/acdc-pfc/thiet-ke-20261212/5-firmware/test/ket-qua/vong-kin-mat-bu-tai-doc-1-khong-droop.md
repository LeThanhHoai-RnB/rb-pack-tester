### Kich ban `mat-bu-tai-doc-1-khong-droop`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1999 -> CLOSE_K1@2549 -> BUS_RAMP@2780 -> PRECHG_DC@2967 -> CLOSE_DC@3236 -> RUN@3367

- t = 2801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 3401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x10200, thoi gian chay 36 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.4 / 73.5 | 0.34 / 0.46 | 0.9998 / 0.9997 | 106 | 880.0 | 0.5 | 6.7 | -0.0 |
| tra luoi 50 kW | 71.1 / 71.0 | 0.33 / 0.44 | 0.9998 / 0.9997 | 103 | 880.2 | 2.7 | 7.3 | 0.0 |
| chinh luu 12.5 kW | 18.3 / 18.2 | 1.98 / 2.54 | 0.9968 / 0.9966 | 29 | 879.6 | 3.6 | 1.9 | -0.0 |

Qua do tu luc co tai: Vdc 857 .. 902 V (bang tham chieu bus 1100 V doi xuong 880 V: 866 .. 900), dong L1 dinh 109 A (tham chieu 164); nua bus lon nhat 452 V; lech diem giua lon nhat 8 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 1.9 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 1.7 do (nguong 20 do giu 2 ms), f do duoc 49.83 .. 50.17 Hz, |iq| chong dao lon nhat 2.4 A.
Nang bus: 600 ms tu luc bat xung toi Ready, dong dinh 31 A, bus cao nhat 886 V.

