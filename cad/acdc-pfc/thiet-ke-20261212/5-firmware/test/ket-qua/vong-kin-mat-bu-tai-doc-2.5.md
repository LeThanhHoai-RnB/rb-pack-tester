### Kich ban `mat-bu-tai-doc-2.5`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1999 -> CLOSE_K1@2549 -> BUS_RAMP@2780 -> PRECHG_DC@2967 -> CLOSE_DC@3236 -> RUN@3367 -> FAULT@3690

- t = 2801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 3401 ms: RUN + Ready
- t = 3690 ms: khoa xung, quay ve mo hinh hanh vi, bus 948 V
- ket thuc: trang thai FAULT, loi ['BUS_OV'], canh bao 0x10208, thoi gian chay 18 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.4 / 73.5 | 0.36 / 0.46 | 0.9997 / 0.9997 | 106 | 862.4 | 0.4 | 6.7 | 0.0 |
| tra luoi 50 kW | (khong toi duoc cua so do) | | | | | | | |
| chinh luu 12.5 kW | (khong toi duoc cua so do) | | | | | | | |

Qua do tu luc co tai: Vdc 814 .. 948 V (bang tham chieu bus 1100 V doi xuong 880 V: 866 .. 900), dong L1 dinh 114 A (tham chieu 164); nua bus lon nhat 475 V; lech diem giua lon nhat 8 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 4.2 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 2.0 do (nguong 20 do giu 2 ms), f do duoc 49.61 .. 50.42 Hz, |iq| chong dao lon nhat 5.9 A.
Nang bus: 600 ms tu luc bat xung toi Ready, dong dinh 31 A, bus cao nhat 886 V.

