### Kich ban `mat-bu-tai`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1819 -> PRECHG_DC@2006 -> CLOSE_DC@2275 -> RUN@2406 -> FAULT@2702

- t = 1840 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2451 ms: RUN + Ready
- t = 2702 ms: khoa xung, quay ve mo hinh hanh vi, bus 952 V
- ket thuc: trang thai FAULT, loi ['BUS_OV'], canh bao 0x10208, thoi gian chay 25 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.4 / 73.5 | 0.38 / 0.46 | 0.9997 / 0.9997 | 106 | 862.4 | 0.4 | 6.7 | 0.0 |
| tra luoi 50 kW | (khong toi duoc cua so do) | | | | | | | |
| chinh luu 12.5 kW | (khong toi duoc cua so do) | | | | | | | |

Qua do tu luc co tai: Vdc 787 .. 952 V (bang tham chieu bus 1100 V doi xuong 880 V: 866 .. 900), dong L1 dinh 117 A (tham chieu 164); nua bus lon nhat 477 V; lech diem giua lon nhat 8 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 5.2 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 3.6 do (nguong 20 do giu 2 ms), f do duoc 49.49 .. 50.05 Hz, |iq| chong dao lon nhat 7.2 A.
Nang bus: 611 ms tu luc bat xung toi Ready, dong dinh 33 A, bus cao nhat 886 V.

