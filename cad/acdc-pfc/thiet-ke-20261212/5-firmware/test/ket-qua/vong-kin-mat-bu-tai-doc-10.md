### Kich ban `mat-bu-tai-doc-10`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@4999 -> CLOSE_K1@5549 -> BUS_RAMP@5780 -> PRECHG_DC@5967 -> CLOSE_DC@6236 -> RUN@6367 -> FAULT@6657

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 6401 ms: RUN + Ready
- t = 6657 ms: khoa xung, quay ve mo hinh hanh vi, bus 951 V
- ket thuc: trang thai FAULT, loi ['BUS_OV'], canh bao 0x10208, thoi gian chay 30 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.4 / 73.5 | 0.38 / 0.46 | 0.9998 / 0.9997 | 106 | 862.4 | 0.4 | 6.7 | 0.0 |
| tra luoi 50 kW | (khong toi duoc cua so do) | | | | | | | |
| chinh luu 12.5 kW | (khong toi duoc cua so do) | | | | | | | |

Qua do tu luc co tai: Vdc 790 .. 951 V (bang tham chieu bus 1100 V doi xuong 880 V: 866 .. 900), dong L1 dinh 118 A (tham chieu 164); nua bus lon nhat 476 V; lech diem giua lon nhat 7 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 5.1 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 2.8 do (nguong 20 do giu 2 ms), f do duoc 49.49 .. 50.16 Hz, |iq| chong dao lon nhat 7.1 A.
Nang bus: 600 ms tu luc bat xung toi Ready, dong dinh 31 A, bus cao nhat 886 V.

