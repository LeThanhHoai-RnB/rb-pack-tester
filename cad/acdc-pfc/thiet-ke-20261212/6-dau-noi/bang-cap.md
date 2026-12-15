# Bảng cáp (sinh tự động bằng `tools/gen_dau_noi.py` — không sửa tay)

Chiều dài là ước lượng từ mô hình khối 3D (đường đi vuông góc + 200 mm dư), sai số ±30 %; phải đo lại trên mẫu thật.

## Mạch lực và nối đất

| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |
|---|---|---|---|---|---|
| W01 | Cầu đấu lưới J1 → cầu chì F1–F3 | A35 | 3 | 650 | Đầu cốt M8 |
| W02 | Cầu chì F1–F3 → cuộn chặn đồng pha FL1 | A35 | 3 | 400 |  |
| W03 | FL1 → cọc lưới X4 trên bo rơ-le R | A35 | 3 | 500 | Đầu cốt M6 |
| W04 | Cọc X5 trên bo rơ-le R → cuộn cảm 300 µH | A35 | 3 | 750 | Đầu cốt M6; cuộn L6 nằm ở khoang sau nên pha C ngắn hơn |
| W06 | Cuộn 300 µH → luồn qua cảm biến Hall U1–U3 → cọc AC X1 trên bo P1 | A35 | 6 | 1100 | MỘT sợi cáp liền cho mỗi pha, luồn qua lỗ cảm biến (bảng tách làm 2 đoạn để kiểm net; chiều dài là tổng 2 đoạn). Mang điện áp xung PWM — đi trong khe 26 mm bên trái tản nhiệt rồi lên mép trước bo, xa dây tín hiệu; đầu cốt M6 |
| W07 | Cọc DC X2 trên P1 → cầu chì DC F5, F6 | D16 | 2 | 600 | Đầu cốt M6; đi sát nhau thành cặp; đoạn CHƯA có bảo vệ — giữ ngắn, cách điện kép |
| W08 | F5 → luồn qua Hall U4 → K3, K5; F6 → K4; K3, K4 → cầu đấu cổng DC J2 | D16 | 5 | 700 | F5 → K3 là một sợi liền luồn qua lỗ U4. Cọc contactor M5, cọc J2 M8 |
| W09 | Nối đất: J1, J2 → cọc PE vỏ | PE16 | 2 | 400 |  |
| W10 | Nối đất bo P2 (X15) → cọc PE vỏ | PE4 | 1 | 500 | Đường xả của bộ chống sét — càng ngắn càng tốt |

## Nhánh phụ cao áp (bo P2, điện trở nạp / dập / xả)

| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |
|---|---|---|---|---|---|
| W11 | Đầu vào FL1 → cầu chì nhánh FB1/4/7 (đoạn chưa có bảo vệ) | A2.5K | 3 | 450 | Giữ ngắn nhất có thể; cách điện kép, đi tách khỏi vỏ |
| W12 | FB1/4/7 → P2 X11 (phía lưới: MOV, tụ X) | A2.5 | 3 | 600 | Sau cầu chì 20 A |
| W13 | Cọc lưới X4 của bo R → cầu chì nhánh FB2/5/8 (đoạn chưa có bảo vệ) | A2.5K | 3 | 350 | Giữ ngắn nhất có thể; cách điện kép, đi tách khỏi vỏ |
| W14 | FB2/5/8 → P2 X12 (tụ X phía bộ biến đổi) | A2.5 | 3 | 550 | Sau cầu chì 20 A |
| W15 | Contactor nạp K2 → 3 điện trở nạp AC R1, R3, R5 | A2.5 | 3 | 450 | Sau cầu chì 20 A |
| W15B | FB2/5/8 → contactor nạp K2 (chung cọc cầu chì với W14) | A2.5 | 3 | 600 | Sau cầu chì 20 A; K2 gắn ray DIN (duyệt 13/12) |
| W16 | Điện trở nạp AC → cầu chì FB10–12 | A2.5 | 3 | 600 | Sau cầu chì 20 A |
| W16A | Cọc X5 của bo R (phía tải K1) → cầu chì FB10–12 (đoạn chưa có bảo vệ) | A2.5K | 3 | 400 | Đế cầu chì bắt sát bo R; giữ ngắn nhất có thể; cách điện kép |
| W17 | Đầu vào cuộn 300 µH → cầu chì nhánh FB3/6/9 (đoạn chưa có bảo vệ) | A2.5K | 3 | 600 | Giữ ngắn nhất có thể; cách điện kép; mang dòng gợn tần số đóng cắt |
| W18 | FB3/6/9 → 3 điện trở dập Rd (R2, R4, R6) | A2.5 | 3 | 550 | Sau cầu chì 25 A; ngắn, xoắn 3 sợi |
| W19 | Điện trở dập Rd → P2 X14 (tụ lọc Cf) | A2.5 | 3 | 700 | Ngắn, xoắn 3 sợi |
| W20 | P1 X3 → điện trở xả R31 → K6 → cầu chì F4 → DC− | D2.5 | 5 | 900 | 1000 V DC; F4 2 A gPV bảo vệ ngắn mạch nhánh xả; đoạn X3.1–R31 và F6–F4 CHƯA có bảo vệ: ngắn, cách điện kép |
| W21 | Nhánh nạp DC: K3 (phía bus) → K5 → điện trở nạp R32 → K3 (phía cổng) | D2.5 | 3 | 500 | 1000 V DC, 5 A đỉnh; sau cầu chì F5 |

## Dây lấy mẫu cao áp sang bo S

| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |
|---|---|---|---|---|---|
| W23 | P1 X7 → cầu chì dây đo FS4–FS6 (đoạn chưa có bảo vệ) | HV0.5 | 3 | 350 | Giữ ngắn nhất có thể, đi tách khỏi vỏ |
| W24 | FS4–FS6 → S X19 (áp bus) | HV0.5 | 3 | 900 | Sau cầu chì 1 A 1500 V DC |
| W25 | P2 X17 → S X18 (áp lưới; cầu chì dây đo FS1–FS3 nằm trên bo P2) | HV0.5 | 3 | 400 | Sau cầu chì nhánh 20 A và cầu chì 1 A trên P2 |
| W27 | Cầu đấu cổng DC J2 → cầu chì dây đo FS7, FS8 (đoạn chưa có bảo vệ) | HV0.5 | 2 | 350 | Giữ ngắn nhất có thể, đi tách khỏi vỏ |
| W28 | FS7, FS8 → S X20 (áp cổng DC) | HV0.5 | 2 | 400 | Sau cầu chì 1 A 1500 V DC |

## Tín hiệu

| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |
|---|---|---|---|---|---|
| W30 | Tín hiệu đo áp: S X21 ↔ C X28 (nối 1–1) | TP8 | 16 | 1000 | Mỗi cặp vi sai VS_*_P/N nằm trên một đôi xoắn |
| W31 | PWM + nguồn driver: C X29 ↔ G-A X23 (nối 1–1) | TP6 | 14 | 400 | Đi xa dây lực; bọc chống nhiễu nối GND một đầu phía bo C |
| W32 | PWM + nguồn driver: C X30 ↔ G-B X25 (nối 1–1) | TP6 | 14 | 450 | Đi xa dây lực; bọc chống nhiễu nối GND một đầu phía bo C |
| W33 | PWM + nguồn driver: C X31 ↔ G-C X27 (nối 1–1) | TP6 | 14 | 550 | Đi xa dây lực; bọc chống nhiễu nối GND một đầu phía bo C |
| W34 | Cảm biến Hall U1 (gắn khung) ↔ C X32 | S3 | 3 | 450 | Tín hiệu dòng (1:2000), điện trở tải nằm trên bo C |
| W35 | Cảm biến Hall U2 (gắn khung) ↔ C X33 | S3 | 3 | 450 | Tín hiệu dòng (1:2000), điện trở tải nằm trên bo C |
| W36 | Cảm biến Hall U3 (gắn khung) ↔ C X34 | S3 | 3 | 600 | Tín hiệu dòng (1:2000), điện trở tải nằm trên bo C |
| W37 | Cảm biến Hall U4 (gắn khung) ↔ C X35 | S3 | 3 | 1100 | Tín hiệu dòng (1:2000), điện trở tải nằm trên bo C |
| W38 | 3 NTC tản nhiệt ↔ C X36 (3 đôi) | TP1 | 6 | 650 | NTC loại đầu cốt cách điện, bắt lên đế tản nhiệt cạnh từng mô-đun |

## Điều khiển 24 V (qua cầu đấu XT1)

| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |
|---|---|---|---|---|---|
| W40 | C X37 → cầu đấu XT1 (cực 1–9) | C0.75 | 9 | 600 | Cực 1–2 của XT1 bắc cầu thành thanh +24V_SAFE 8 ngả |
| W41 | C X38 → cầu đấu XT1 (cực 9–12) | C0.75 | 4 | 600 | Cực 9 bắc cầu thành thanh +24V 3 ngả |
| W42 | XT1 → bo rơ-le R giắc X6 (cuộn hút + giữ K1, tiếp điểm phụ) | C0.75 | 5 | 950 | Cáp 5 lõi; K1_AUX = 3 tiếp điểm thường đóng nối tiếp |
| W43 | XT1 → cuộn K3 | C0.75 | 2 | 600 | Một đôi xoắn cho mỗi cuộn; contactor ECK100B có sẵn dây cuộn dài 300 mm — nối dài bằng đầu nối bọc co nhiệt |
| W44 | XT1 → cuộn K4 | C0.75 | 2 | 650 | Một đôi xoắn cho mỗi cuộn; contactor ECK100B có sẵn dây cuộn dài 300 mm — nối dài bằng đầu nối bọc co nhiệt |
| W45 | XT1 → cuộn K2 | C0.75 | 2 | 850 | Một đôi xoắn cho mỗi cuộn; contactor ECK100B có sẵn dây cuộn dài 300 mm — nối dài bằng đầu nối bọc co nhiệt |
| W46 | XT1 → cuộn K5 | C0.75 | 2 | 700 | Một đôi xoắn cho mỗi cuộn; contactor ECK100B có sẵn dây cuộn dài 300 mm — nối dài bằng đầu nối bọc co nhiệt |
| W47 | XT1 → cuộn K6 | C0.75 | 2 | 750 | Một đôi xoắn cho mỗi cuộn; contactor ECK100B có sẵn dây cuộn dài 300 mm — nối dài bằng đầu nối bọc co nhiệt |
| W49 | XT1 → tiếp điểm phụ K3 | C0.75 | 2 | 600 | Một đôi xoắn |
| W50 | XT1 → tiếp điểm phụ K4 | C0.75 | 2 | 650 | Một đôi xoắn |

## Thiết bị chưa có trong schematic

| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |
|---|---|---|---|---|---|
| W60 | Nguồn phụ 24 V → C J7 | C1.5 | 2 | 500 | Nguồn phụ 240 W (chưa chọn mã) |
| W66 | Giắc 230 V phụ (mặt sau) → nguồn phụ | C1.5 | 2 | 1000 | 230 V lấy từ PHÍA SƠ CẤP biến áp cách ly (lưới đã nối đất), qua áp-tô-mát riêng 6 A ở tủ đầu vào; không lấy từ mạng nổi |
| W61 | C J8 → đường điều tốc và báo tốc độ của quạt (quạt 4 dây) | C0.75 | 2 | 650 | J8.2 là cực máng hở: kéo xuống = quạt chậm, hở mạch = quạt 100 %. J8.1 để trống. Chỉ quạt số 1 báo tốc độ |
| W65 | Nguồn phụ 24 V → cầu chì quạt FQ 8 A → 6 quạt | C1.5 | 2 | 650 | Quạt lấy điện thẳng từ nguồn phụ, không qua bo C |
| W62 | C J6 → giắc E-STOP mặt trước (tiếp điểm thường đóng) | C0.75 | 2 | 600 | Mạch an toàn: đứt dây = cắt +24V_SAFE |
| W63 | C J5 → 2 giắc CAN mặt trước (vào/ra) | CAN | 4 | 600 | Bọc chống nhiễu nối vỏ tại mặt trước |
| W64 | Dây nối đất vỏ: nguồn phụ, nắp, vách ngăn, đế tản nhiệt → cọc PE | PE4 | 4 | 1100 | Mỗi phần kim loại một dây riêng về cọc PE |

## Cắm trực tiếp bo–bo

| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |
|---|---|---|---|---|---|
| W70 | Bo driver G-A X22 cắm lên P1 X8 | CAM | 9 | — | Không dây; bo úp ngang trên mô-đun, giữ bằng 4 trụ nhựa M3 × 11 |
| W71 | Bo driver G-B X24 cắm lên P1 X9 | CAM | 9 | — | Không dây; bo úp ngang trên mô-đun, giữ bằng 4 trụ nhựa M3 × 11 |
| W72 | Bo driver G-C X26 cắm lên P1 X10 | CAM | 9 | — | Không dây; bo úp ngang trên mô-đun, giữ bằng 4 trụ nhựa M3 × 11 |

## Loại dây

| Mã loại | Mô tả | Tổng dài ước lượng |
|---|---|---|
| A35 | Dây đồng mềm lớp 5, 35 mm², 0,6/1 kV, cách điện ≥ 90 °C (hoặc thanh cái — chốt ở bước thanh cái) | 10.2 m |
| D16 | Dây đồng mềm 16 mm², điện áp định mức 1,5 kV DC, cách điện kép ≥ 90 °C | 3.8 m |
| PE16 | Dây nối đất vàng-xanh 16 mm² | 0.8 m |
| PE4 | Dây nối đất vàng-xanh 4 mm² | 4.2 m |
| A2.5 | Dây đồng mềm 2,5 mm², 0,6/1 kV, cách điện ≥ 90 °C | 11.6 m |
| A2.5K | Dây 2,5 mm² cách điện kép 0,6/1 kV (đoạn ngắn trước cầu chì nhánh, đi tách khỏi vỏ và dây khác) | 5.2 m |
| D2.5 | Dây đồng mềm 2,5 mm², 1,5 kV DC, cách điện kép | 4.3 m |
| HV0.5 | Dây đo cao áp H1Z2Z2-K 1 × 1,5 mm² (EN 50618, 1,5 kV DC, cách điện kép), đi tách từng sợi | 6.5 m |
| TP8 | Cáp 8 đôi xoắn dạng dẹt bước 1,27 mm (AWG 28), đầu IDC 2×8 bước 2,54 mm, dài ≤ 0,5 m | 1.0 m |
| TP6 | Cáp 7 đôi xoắn dạng dẹt bước 1,27 mm (AWG 28), đầu IDC 2×7 bước 2,54 mm (Würth WR-BHD 14 cực), dài ≤ 0,5 m | 1.4 m |
| S3 | Cáp 3 lõi 0,25 mm² có bọc chống nhiễu | 2.6 m |
| TP1 | Đôi dây xoắn 0,25 mm² | 1.6 m |
| C0.75 | Dây điều khiển 0,75 mm², 300 V, xoắn đôi theo từng cuộn | 24.6 m |
| C1.5 | Dây 1,5 mm², 300 V | 4.3 m |
| CAN | Cáp CAN 2 đôi xoắn 0,22 mm², 120 Ω, có bọc chống nhiễu | 0.6 m |
| CAM | Cắm trực tiếp bo–bo (cụm chân cắm 9 cực, bo driver úp ngang trên mô-đun), không có dây | — |

## Từng lõi

| Mã cáp | Lõi | Đầu A | Đầu B | Net | Màu / đánh dấu |
|---|---|---|---|---|---|
| W01 | 1 | J1.1 | F1.1 | GRID_L1 | nâu L1 |
| W01 | 2 | J1.2 | F2.1 | GRID_L2 | đen L2 |
| W01 | 3 | J1.3 | F3.1 | GRID_L3 | xám L3 |
| W02 | 1 | F1.2 | FL1.1 | VG_A | nâu L1 |
| W02 | 2 | F2.2 | FL1.3 | VG_B | đen L2 |
| W02 | 3 | F3.2 | FL1.5 | VG_C | xám L3 |
| W03 | 1 | FL1.2 | R X4.1 | VC_A | nâu L1 |
| W03 | 2 | FL1.4 | R X4.2 | VC_B | đen L2 |
| W03 | 3 | FL1.6 | R X4.3 | VC_C | xám L3 |
| W04 | 1 | R X5.1 | L2.1 | LM_A | nâu L1 |
| W04 | 2 | R X5.2 | L4.1 | LM_B | đen L2 |
| W04 | 3 | R X5.3 | L6.1 | LM_C | xám L3 |
| W06 | 1 | L2.2 | U1.P+ | Net-(L2-Pad2) | nâu L1 |
| W06 | 2 | L4.2 | U2.P+ | Net-(L4-Pad2) | đen L2 |
| W06 | 3 | L6.2 | U3.P+ | Net-(L6-Pad2) | xám L3 |
| W06 | 4 | U1.P- | P1 X1.1 | PHA_SW | nâu L1 |
| W06 | 5 | U2.P- | P1 X1.2 | PHB_SW | đen L2 |
| W06 | 6 | U3.P- | P1 X1.3 | PHC_SW | xám L3 |
| W07 | 1 | P1 X2.1 | F5.1 | DCP | đỏ DC+ |
| W07 | 2 | P1 X2.2 | F6.1 | DCN | đen DC− |
| W08 | 1 | F5.2 | U4.P+ | Net-(F5-Pad2) | đỏ DC+ |
| W08 | 2 | U4.P- | K3.1 | DCF_P | đỏ DC+ |
| W08 | 3 | F6.2 | K4.1 | Net-(F6-Pad2) | đen DC− |
| W08 | 4 | K3.2 | J2.1 | OUT_P | đỏ DC+ |
| W08 | 5 | K4.2 | J2.2 | OUT_N | đen DC− |
| W09 | 1 | J1.4 | Cọc PE vỏ | PE | vàng-xanh |
| W09 | 2 | J2.3 | Cọc PE vỏ | PE | vàng-xanh |
| W10 | 1 | P2 X15.1 | Cọc PE vỏ | PE | vàng-xanh |
| W11 | 1 | FL1.1 | FB1.1 | VG_A | nâu L1 |
| W11 | 2 | FL1.3 | FB4.1 | VG_B | đen L2 |
| W11 | 3 | FL1.5 | FB7.1 | VG_C | xám L3 |
| W12 | 1 | FB1.2 | P2 X11.1 | FVG_A | nâu L1 |
| W12 | 2 | FB4.2 | P2 X11.2 | FVG_B | đen L2 |
| W12 | 3 | FB7.2 | P2 X11.3 | FVG_C | xám L3 |
| W13 | 1 | R X4.1 | FB2.1 | VC_A | nâu L1 |
| W13 | 2 | R X4.2 | FB5.1 | VC_B | đen L2 |
| W13 | 3 | R X4.3 | FB8.1 | VC_C | xám L3 |
| W14 | 1 | FB2.2 | P2 X12.1 | FVC_A | nâu L1 |
| W14 | 2 | FB5.2 | P2 X12.2 | FVC_B | đen L2 |
| W14 | 3 | FB8.2 | P2 X12.3 | FVC_C | xám L3 |
| W15 | 1 | K2.2 | R1.1 | Net-(K2-Pad2) | nâu L1 |
| W15 | 2 | K2.4 | R3.1 | Net-(K2-Pad4) | đen L2 |
| W15 | 3 | K2.6 | R5.1 | Net-(K2-Pad6) | xám L3 |
| W15B | 1 | FB2.2 | K2.1 | FVC_A | nâu L1 |
| W15B | 2 | FB5.2 | K2.3 | FVC_B | đen L2 |
| W15B | 3 | FB8.2 | K2.5 | FVC_C | xám L3 |
| W16 | 1 | R1.2 | FB10.2 | PRF_A | nâu L1 |
| W16 | 2 | R3.2 | FB11.2 | PRF_B | đen L2 |
| W16 | 3 | R5.2 | FB12.2 | PRF_C | xám L3 |
| W16A | 1 | R X5.1 | FB10.1 | LM_A | nâu L1 |
| W16A | 2 | R X5.2 | FB11.1 | LM_B | đen L2 |
| W16A | 3 | R X5.3 | FB12.1 | LM_C | xám L3 |
| W17 | 1 | L2.1 | FB3.1 | LM_A | nâu L1 |
| W17 | 2 | L4.1 | FB6.1 | LM_B | đen L2 |
| W17 | 3 | L6.1 | FB9.1 | LM_C | xám L3 |
| W18 | 1 | FB3.2 | R2.1 | CFF_A | nâu L1 |
| W18 | 2 | FB6.2 | R4.1 | CFF_B | đen L2 |
| W18 | 3 | FB9.2 | R6.1 | CFF_C | xám L3 |
| W19 | 1 | R2.2 | P2 X14.1 | CFT_A | nâu L1 |
| W19 | 2 | R4.2 | P2 X14.2 | CFT_B | đen L2 |
| W19 | 3 | R6.2 | P2 X14.3 | CFT_C | xám L3 |
| W20 | 1 | P1 X3.1 | R31.1 | DCP | đỏ |
| W20 | 2 | P1 X3.2 | R31.2 | DIS_R | trắng |
| W20 | 3 | R31.2 | K6.1 | DIS_R | trắng |
| W20 | 4 | K6.2 | F4.1 | Net-(F4-Pad1) | đen |
| W20 | 5 | F4.2 | F6.1 | DCN | đen |
| W21 | 1 | K3.1 | K5.1 | DCF_P | đỏ |
| W21 | 2 | K5.2 | R32.1 | PRE_DC | trắng |
| W21 | 3 | R32.2 | K3.2 | OUT_P | đỏ |
| W23 | 1 | P1 X7.1 | FS4.1 | DCP | đỏ DCP |
| W23 | 2 | P1 X7.2 | FS5.1 | NP | trắng NP |
| W23 | 3 | P1 X7.3 | FS6.1 | DCN | đen DCN |
| W24 | 1 | FS4.2 | S X19.1 | S_DCP | đỏ DCP |
| W24 | 2 | FS5.2 | S X19.2 | S_NP | trắng NP |
| W24 | 3 | FS6.2 | S X19.3 | S_DCN | đen DCN |
| W25 | 1 | P2 X17.1 | S X18.1 | S_VG_A | nâu L1 |
| W25 | 2 | P2 X17.2 | S X18.2 | S_VG_B | đen L2 |
| W25 | 3 | P2 X17.3 | S X18.3 | S_VG_C | xám L3 |
| W27 | 1 | J2.1 | FS7.1 | OUT_P | đỏ OUT_P |
| W27 | 2 | J2.2 | FS8.1 | OUT_N | đen OUT_N |
| W28 | 1 | FS7.2 | S X20.1 | S_OUT_P | đỏ OUT_P |
| W28 | 2 | FS8.2 | S X20.2 | S_OUT_N | đen OUT_N |
| W30 | 1 | S X21.1 | C X28.1 | VS_VGA_P | đôi 1 |
| W30 | 2 | S X21.2 | C X28.2 | VS_VGA_N | đôi 1 |
| W30 | 3 | S X21.3 | C X28.3 | VS_VGB_P | đôi 2 |
| W30 | 4 | S X21.4 | C X28.4 | VS_VGB_N | đôi 2 |
| W30 | 5 | S X21.5 | C X28.5 | VS_VGC_P | đôi 3 |
| W30 | 6 | S X21.6 | C X28.6 | VS_VGC_N | đôi 3 |
| W30 | 7 | S X21.7 | C X28.7 | VS_VDCP_P | đôi 4 |
| W30 | 8 | S X21.8 | C X28.8 | VS_VDCP_N | đôi 4 |
| W30 | 9 | S X21.9 | C X28.9 | VS_VDCN_P | đôi 5 |
| W30 | 10 | S X21.10 | C X28.10 | VS_VDCN_N | đôi 5 |
| W30 | 11 | S X21.11 | C X28.11 | VS_VOUT_P | đôi 6 |
| W30 | 12 | S X21.12 | C X28.12 | VS_VOUT_N | đôi 6 |
| W30 | 13 | S X21.13 | C X28.13 | +3V3A | đôi 7 |
| W30 | 14 | S X21.14 | C X28.14 | AGND | đôi 7 |
| W30 | 15 | S X21.15 | C X28.15 | +5V | đôi 8 |
| W30 | 16 | S X21.16 | C X28.16 | GND | đôi 8 |
| W31 | 1 | C X29.1 | G-A X23.1 | +24V_DRV | đôi 1 |
| W31 | 2 | C X29.2 | G-A X23.2 | GND | đôi 1 |
| W31 | 3 | C X29.3 | G-A X23.3 | +3V3 | đôi 2 |
| W31 | 4 | C X29.4 | G-A X23.4 | GND | đôi 2 |
| W31 | 5 | C X29.5 | G-A X23.5 | PWM_1A | đôi 3 |
| W31 | 6 | C X29.6 | G-A X23.6 | PWM_2A | đôi 3 |
| W31 | 7 | C X29.7 | G-A X23.7 | PWM_3A | đôi 4 |
| W31 | 8 | C X29.8 | G-A X23.8 | PWM_4A | đôi 4 |
| W31 | 9 | C X29.9 | G-A X23.9 | DRV_FLT_A# | đôi 5 |
| W31 | 10 | C X29.10 | G-A X23.10 | DRV_RDY | đôi 5 |
| W31 | 11 | C X29.11 | G-A X23.11 | DRV_RST# | đôi 6 |
| W31 | 12 | C X29.12 | G-A X23.12 | GND | đôi 6 |
| W31 | 13 | C X29.13 | G-A X23.13 | +24V_DRV | đôi 7 |
| W31 | 14 | C X29.14 | G-A X23.14 | GND | đôi 7 |
| W32 | 1 | C X30.1 | G-B X25.1 | +24V_DRV | đôi 1 |
| W32 | 2 | C X30.2 | G-B X25.2 | GND | đôi 1 |
| W32 | 3 | C X30.3 | G-B X25.3 | +3V3 | đôi 2 |
| W32 | 4 | C X30.4 | G-B X25.4 | GND | đôi 2 |
| W32 | 5 | C X30.5 | G-B X25.5 | PWM_1B | đôi 3 |
| W32 | 6 | C X30.6 | G-B X25.6 | PWM_2B | đôi 3 |
| W32 | 7 | C X30.7 | G-B X25.7 | PWM_3B | đôi 4 |
| W32 | 8 | C X30.8 | G-B X25.8 | PWM_4B | đôi 4 |
| W32 | 9 | C X30.9 | G-B X25.9 | DRV_FLT_B# | đôi 5 |
| W32 | 10 | C X30.10 | G-B X25.10 | DRV_RDY | đôi 5 |
| W32 | 11 | C X30.11 | G-B X25.11 | DRV_RST# | đôi 6 |
| W32 | 12 | C X30.12 | G-B X25.12 | GND | đôi 6 |
| W32 | 13 | C X30.13 | G-B X25.13 | +24V_DRV | đôi 7 |
| W32 | 14 | C X30.14 | G-B X25.14 | GND | đôi 7 |
| W33 | 1 | C X31.1 | G-C X27.1 | +24V_DRV | đôi 1 |
| W33 | 2 | C X31.2 | G-C X27.2 | GND | đôi 1 |
| W33 | 3 | C X31.3 | G-C X27.3 | +3V3 | đôi 2 |
| W33 | 4 | C X31.4 | G-C X27.4 | GND | đôi 2 |
| W33 | 5 | C X31.5 | G-C X27.5 | PWM_1C | đôi 3 |
| W33 | 6 | C X31.6 | G-C X27.6 | PWM_2C | đôi 3 |
| W33 | 7 | C X31.7 | G-C X27.7 | PWM_3C | đôi 4 |
| W33 | 8 | C X31.8 | G-C X27.8 | PWM_4C | đôi 4 |
| W33 | 9 | C X31.9 | G-C X27.9 | DRV_FLT_C# | đôi 5 |
| W33 | 10 | C X31.10 | G-C X27.10 | DRV_RDY | đôi 5 |
| W33 | 11 | C X31.11 | G-C X27.11 | DRV_RST# | đôi 6 |
| W33 | 12 | C X31.12 | G-C X27.12 | GND | đôi 6 |
| W33 | 13 | C X31.13 | G-C X27.13 | +24V_DRV | đôi 7 |
| W33 | 14 | C X31.14 | G-C X27.14 | GND | đôi 7 |
| W34 | 1 | C X32.1 | U1.V+ | +15V_H | đỏ +15 V |
| W34 | 2 | C X32.2 | U1.M | IHALL_A | trắng tín hiệu |
| W34 | 3 | C X32.3 | U1.V- | -15V_H | xanh −15 V |
| W35 | 1 | C X33.1 | U2.V+ | +15V_H | đỏ +15 V |
| W35 | 2 | C X33.2 | U2.M | IHALL_B | trắng tín hiệu |
| W35 | 3 | C X33.3 | U2.V- | -15V_H | xanh −15 V |
| W36 | 1 | C X34.1 | U3.V+ | +15V_H | đỏ +15 V |
| W36 | 2 | C X34.2 | U3.M | IHALL_C | trắng tín hiệu |
| W36 | 3 | C X34.3 | U3.V- | -15V_H | xanh −15 V |
| W37 | 1 | C X35.1 | U4.V+ | +15V_H | đỏ +15 V |
| W37 | 2 | C X35.2 | U4.M | IHALL_DC | trắng tín hiệu |
| W37 | 3 | C X35.3 | U4.V- | -15V_H | xanh −15 V |
| W38 | 1 | C X36.1 | RT1.1 | NTC1 | đôi 1 |
| W38 | 2 | C X36.3 | RT2.1 | NTC2 | đôi 2 |
| W38 | 3 | C X36.5 | RT3.1 | NTC3 | đôi 3 |
| W38 | 4 | C X36.2 | RT1.2 | AGND | đôi 1 |
| W38 | 5 | C X36.4 | RT2.2 | AGND | đôi 2 |
| W38 | 6 | C X36.6 | RT3.2 | AGND | đôi 3 |
| W40 | 1 | C X37.1 | XT1 24S | +24V_SAFE | đỏ |
| W40 | 2 | C X37.2 | XT1 24S | +24V_SAFE | đỏ |
| W40 | 3 | C X37.3 | XT1 K1 | COIL_K1 | trắng |
| W40 | 4 | C X37.4 | XT1 K2 | COIL_K2 | trắng |
| W40 | 5 | C X37.5 | XT1 K3 | COIL_K3 | trắng |
| W40 | 6 | C X37.6 | XT1 K4 | COIL_K4 | trắng |
| W40 | 7 | C X37.7 | XT1 K5 | COIL_K5 | trắng |
| W40 | 8 | C X37.8 | XT1 K6 | COIL_K6 | trắng |
| W40 | 9 | C X37.9 | XT1 K1H | COIL_K1H | trắng |
| W41 | 1 | C X38.1 | XT1 24V | +24V | đỏ |
| W41 | 2 | C X38.2 | XT1 A1 | K1_AUX | trắng |
| W41 | 3 | C X38.3 | XT1 A3 | K3_AUX | trắng |
| W41 | 4 | C X38.4 | XT1 A4 | K4_AUX | trắng |
| W42 | 1 | XT1 24S | R X6.1 | +24V_SAFE | đỏ |
| W42 | 2 | XT1 K1 | R X6.2 | COIL_K1 | trắng |
| W42 | 3 | XT1 K1H | R X6.3 | COIL_K1H | vàng |
| W42 | 4 | XT1 24V | R X6.4 | +24V | đỏ sọc |
| W42 | 5 | XT1 A1 | R X6.5 | K1_AUX | xanh lá |
| W43 | 1 | XT1 24S | K3.A1 | +24V_SAFE | đỏ |
| W43 | 2 | XT1 K3 | K3.A2 | COIL_K3 | trắng |
| W44 | 1 | XT1 24S | K4.A1 | +24V_SAFE | đỏ |
| W44 | 2 | XT1 K4 | K4.A2 | COIL_K4 | trắng |
| W45 | 1 | XT1 24S | K2.A1 | +24V_SAFE | đỏ |
| W45 | 2 | XT1 K2 | K2.A2 | COIL_K2 | trắng |
| W46 | 1 | XT1 24S | K5.A1 | +24V_SAFE | đỏ |
| W46 | 2 | XT1 K5 | K5.A2 | COIL_K5 | trắng |
| W47 | 1 | XT1 24S | K6.A1 | +24V_SAFE | đỏ |
| W47 | 2 | XT1 K6 | K6.A2 | COIL_K6 | trắng |
| W49 | 1 | XT1 24V | K3.13 | +24V | đỏ |
| W49 | 2 | XT1 A3 | K3.14 | K3_AUX | trắng |
| W50 | 1 | XT1 24V | K4.13 | +24V | đỏ |
| W50 | 2 | XT1 A4 | K4.14 | K4_AUX | trắng |
| W60 | 1 | Nguồn phụ +24V | C J7.1 | +24V_IN | đỏ |
| W60 | 2 | Nguồn phụ 0V | C J7.2 | GND | xanh dương |
| W66 | 1 | Giắc 230 V phụ L | Nguồn phụ L | (ngoài schematic) | nâu |
| W66 | 2 | Giắc 230 V phụ N | Nguồn phụ N | (ngoài schematic) | xanh dương |
| W61 | 1 | C J8.2 | Quạt PWM | FAN_SW | xanh dương |
| W61 | 2 | C J8.3 | Quạt TACH-1 | FAN_TACH | vàng |
| W65 | 1 | Nguồn phụ +24V | Quạt +24V | (ngoài schematic) | đỏ |
| W65 | 2 | Nguồn phụ 0V | Quạt 0V | (ngoài schematic) | xanh dương |
| W62 | 1 | C J6.1 | Mặt trước EPO-1 | +24V | đỏ |
| W62 | 2 | C J6.2 | Mặt trước EPO-2 | +24V_SAFE | đỏ |
| W63 | 1 | C J5.1 | Mặt trước CAN_H | CAN_H | đôi 1 |
| W63 | 2 | C J5.2 | Mặt trước CAN_L | CAN_L | đôi 1 |
| W63 | 3 | C J5.3 | Mặt trước GND_CAN | GND_CAN | đôi 2 |
| W63 | 4 | C J5.4 | Mặt trước +5V_CAN | +5V_CAN | đôi 2 |
| W64 | 1 | Nguồn phụ PE | Cọc PE vỏ | (ngoài schematic) | vàng-xanh |
| W64 | 2 | Nắp | Cọc PE vỏ | (ngoài schematic) | vàng-xanh |
| W64 | 3 | Vách ngăn | Cọc PE vỏ | (ngoài schematic) | vàng-xanh |
| W64 | 4 | Đế tản nhiệt | Cọc PE vỏ | (ngoài schematic) | vàng-xanh |
