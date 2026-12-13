### Kich ban `bien-ap-6-goc-2.5`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@4999 -> CLOSE_K1@5549 -> BUS_RAMP@5780 -> PRECHG_DC@5967 -> CLOSE_DC@6236 -> RUN@6367

- t = 5801 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 6401 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x208, thoi gian chay 31 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 73.5 / 73.5 | 0.37 / 0.46 | 0.9997 / 0.9997 | 106 | 880.0 | 0.5 | 6.7 | -0.0 |
| tra luoi 50 kW | 71.0 / 71.0 | 0.38 / 0.44 | 0.9998 / 0.9997 | 102 | 880.0 | 0.4 | 7.3 | -0.0 |
| chinh luu 12.5 kW | 18.2 / 18.2 | 2.16 / 2.54 | 0.9964 / 0.9966 | 28 | 880.0 | 0.3 | 1.9 | 0.0 |

Qua do tu luc co tai: Vdc 860 .. 918 V (bang tham chieu bus 1100 V doi xuong 880 V: 866 .. 900), dong L1 dinh 144 A (tham chieu 164); nua bus lon nhat 461 V; lech diem giua lon nhat 5 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 10.4 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 8.1 do (nguong 20 do giu 2 ms), f do duoc 49.40 .. 51.04 Hz, |iq| chong dao lon nhat 14.6 A.
Nang bus: 600 ms tu luc bat xung toi Ready, dong dinh 31 A, bus cao nhat 886 V.

