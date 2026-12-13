### Kich ban `luoi-yeu`

Trinh tu (ms): INIT@0 -> STANDBY@285 -> PRECHG_AC@1018 -> CLOSE_K1@1568 -> BUS_RAMP@1799 -> PRECHG_DC@2069 -> CLOSE_DC@2209 -> RUN@2340

- t = 1820 ms: bat xung, chuyen sang mach luc chuyen mach, bus 566 V
- t = 2351 ms: RUN + Ready
- ket thuc: trang thai RUN, loi khong, canh bao 0x208, thoi gian chay 19 s

| Che do | I luoi rms [A] fw / tham chieu | THD [%] fw / tham chieu | PF fw / tham chieu | I L1 dinh [A] | Vdc tb [V] | Gon Vdc pp [V] | Gon diem giua pp [V] | Lech diem giua tb [V] |
|---|---|---|---|---|---|---|---|---|
| chinh luu 50 kW | 72.6 / 72.6 | 0.59 / 0.57 | 0.9997 / 0.9997 | 106 | 1100.0 | 0.4 | 5.9 | 0.0 |
| tra luoi 50 kW | 71.8 / 71.8 | 0.55 / 0.54 | 0.9998 / 0.9997 | 104 | 1100.0 | 0.4 | 6.2 | -0.0 |
| chinh luu 12.5 kW | 18.2 / nan | 3.14 / nan | 0.9961 / nan | 29 | 1100.0 | 0.3 | 1.6 | -0.0 |

Qua do tu luc co tai: Vdc 1087 .. 1119 V (tham chieu 1089 .. 1117), dong L1 dinh 148 A (tham chieu 158); nua bus lon nhat 560 V; lech diem giua lon nhat 7 V.
Do du cua bao ve tach dao trong qua do tai: |ROCOF| lon nhat 5.9 Hz/s (nguong 5 Hz/s giu 100 ms), nhay goc lon nhat 5.5 do (nguong 20 do giu 2 ms), f do duoc 49.64 .. 50.60 Hz, |iq| chong dao lon nhat 8.4 A.
Nang bus: 531 ms tu luc bat xung toi Ready, dong dinh 33 A, bus cao nhat 1106 V.

