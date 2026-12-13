### Kich ban `mat-bu-tai-doc-2.5-khong-droop`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@4999 -> CLOSE_K1@5549 -> BUS_RAMP@5780 -> PRECHG_DC@5967 -> CLOSE_DC@6236 -> RUN@6367

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x10208, thoi gian chay 10 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.5 / 73.5 | 0.33 / 0.46 | 0.9997 / 0.9997 | 105 | 880.0 | 0.4 | 6.7 | 0.0 |
| tra luoi 50 kW | 71.1 / 71.0 | 0.34 / 0.44 | 0.9998 / 0.9997 | 103 | 880.0 | 0.4 | 7.3 | -0.0 |
| chinh luu 12.5 kW | 18.2 / 18.2 | 1.83 / 2.54 | 0.9965 / 0.9966 | 28 | 880.0 | 0.3 | 1.9 | -0.0 |

Qua do tu luc co tai: Vdc 829 .. 932 V (bang tham chieu bus 1100 V doi xuong 880 V: 866 .. 900), dong L1 dinh 114 A (tham chieu 164); nua bus lon nhat 468 V; lech diem giua lon nhat 7 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 4.2 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 2.0 do (nguong 20 do giu 2 ms), f do duoc 49.59 .. 50.42 Hz, |iq| chong dao lon nhat 5.9 A.
Nang bus: 600 ms tu luc bat xung toi Ready, dong dinh 31 A, bus cao nhat 886 V.

