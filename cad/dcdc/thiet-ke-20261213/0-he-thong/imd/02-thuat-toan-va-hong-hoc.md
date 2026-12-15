# 02 — Board giám sát cách điện RB: thuật toán chịu BMS và phân tích hỏng hóc (bước 2)

13/12/2026, phiên `dcdc-he-thong`. Tiếp theo `01-phuong-an-va-nguyen-ly.md` (IM-01…IM-05 đã duyệt). **Vẫn là mô phỏng lý tưởng trên máy tính; chưa có schematic, chưa chọn linh kiện.** Mô hình BMS và nhiễu là giả định của tôi. Phần phân tích hỏng hóc là bản nháp để kỹ sư an toàn soát, chưa phải bản đã duyệt.

## 1. Thuật toán (bản 2)

Script `mo-phong/sim_imd2.py`, kết quả `mo-phong/ket-qua-2.txt`.

| Khối | Cách làm |
|---|---|
| Điện trở cách điện tổng | Lấy từ **hiệu** hai nửa chu kỳ: tổng độ dẫn = −(hiệu tổng dòng hai chuỗi) / (hiệu điện thế điểm giữa mạng). Không cần áp bus, không phụ thuộc lệch giữa hai cực |
| Tách từng cực | Từ cân bằng một chiều cả chu kỳ; chỉ làm khi bus có điện và mạng đứng yên |
| Hai chế độ | **Nhanh:** nửa chu kỳ 2,0 / 2,6 s xen kẽ, ngoại suy hàm mũ. **Chậm:** 12 / 15 s xen kẽ, trung bình có cửa sổ, dùng khi có nhiễu đóng cắt dày. Chu kỳ xen kẽ để không nguồn nhiễu nào đồng bộ mãi với board |
| Phát hiện bước nhảy ngoài | Trung bình từng khối 100 ms trong nửa chu kỳ phải giống hàm mũ tắt dần đúng chiều; sai chiều hoặc lớn dần = có thứ khác (BMS, pack vào / ra) vừa đổi mạng |
| Điều kiện tin kết quả | Chế độ nhanh: chu kỳ không có bước nhảy; độ dẫn không âm; bước điện thế đúng cỡ của nguồn đo; điện thế từng nửa chu kỳ lặp lại so với một chu kỳ sạch trước đó (0,5 V + 8 %). Chế độ chậm: mỗi nửa chu kỳ có ≥ 8 bước nhảy (≥ 2 chu kỳ BMS trọn) và hai chu kỳ liên tiếp khớp 15 % |
| Không tin | Quá 45 s không có kết quả tin được → trạng thái "không tin cậy"; trạm xử lý theo thời hạn (đề xuất ở mục 4) |
| Đường nhanh thô | Điện áp cực thấp hơn so với vỏ < 8 % áp bus liên tục 2 s → báo lỗi một cực ngay, không chờ phép đo |

## 2. Kết quả mô phỏng

310 trường hợp: 10 mức lỗi (từ không lỗi tới 10 kΩ, một cực và đối xứng) × 31 cấu hình (không BMS; BMS 1 MΩ kiểu luân phiên hai cực và kiểu có khoảng nghỉ, đổi mỗi 0,3 / 0,5 / 1,3 / 2 / 3 / 5 / 10 s; điện dung mạng 1 và 5 µF). Mỗi trường hợp chạy 240 s, lỗi có sẵn từ đầu.

| Tình huống | Có kết quả tin được | Sai số (đo / thật) | Thời gian có kết quả đầu |
|---|---|---|---|
| Không BMS, bus 880 V, 1 µF | 10 / 10 | 0,98–1,00 | 9–13 s |
| Không BMS, bus 880 V, 5 µF | 10 / 10 | 0,98–1,00 | 9–72 s (lúc khởi động mạng nạp chậm) |
| Không BMS, bus 0 V | 10 / 10 | 0,98–1,00 | 9 s |
| BMS đổi nhanh ≤ 1,3 s (kiểu luân phiên), ≤ 0,5 s (kiểu có nghỉ) | 98 / 100 | 0,60–1,00 — đọc thấp hơn vì điện trở của BMS thật sự mắc song song | 63–87 s |
| BMS đổi 2–5 s (kiểu luân phiên), 1,3–5 s (kiểu có nghỉ) | 43 / 140 | 0,65–1,02, **một trường hợp 1,40** | 28–249 s |
| BMS đổi 10 s | 24 / 40 | 0,77–1,06 | 9–37 s |

Đường nhanh thô: lỗi một cực 10–100 kΩ được báo sau 2,0–3,8 s khi không có BMS; có BMS thì 2–13 s và chỉ chắc chắn với lỗi từ khoảng 50 kΩ trở xuống. Lỗi đối xứng hai cực không kích đường này.

### Kết luận

1. **Không có BMS: đạt.** Đúng trong 2 %, có kết quả sau 9–13 s — hơi quá mức 10 s của B-04; rút ngắn chu kỳ thì mất độ chính xác ở điện dung lớn. Cần chốt lại con số 10 s.
2. **Có BMS: chưa đạt.** Sau ba vòng sửa, còn **1 / 310 trường hợp báo tốt hơn thật quá 15 %** (đọc 70 kΩ khi thật là 50 kΩ; cả hai vẫn dưới ngưỡng lỗi 100 kΩ và đường nhanh thô đã báo sau 5 s). Kết quả nhạy với tham số: mỗi lần chỉnh, các trường hợp xấu đổi chỗ. Tôi chưa có lập luận chứng minh thuật toán luôn sai về phía an toàn.
3. **Vùng BMS đổi mỗi 1,3–5 s gần như mù:** 97 / 140 trường hợp board chỉ báo "không tin cậy". Nếu BMS thật đo ở nhịp này thì trạm sẽ không chạy được khi coi "không tin cậy" là lỗi.
4. Khi BMS đo nhanh, board đọc thấp hơn thật (tới 40 %) vì cộng cả điện trở của BMS → cần tham số "điện trở mạch đo BMS" trong hồ sơ pack để bù, đúng như G-03.

## 3. Phân tích hỏng hóc của chính board (nháp)

| Mã | Hỏng gì | Hậu quả nếu không có biện pháp | Biện pháp trong thiết kế | Còn hở |
|---|---|---|---|---|
| H-01 | Một điện trở trong chuỗi ghép bị chập | Dòng qua board tăng nhẹ; kết quả lệch vài % | Chuỗi ≥ 10 điện trở, mỗi con chịu ≤ 100 V; chập một con đổi 10 % giá trị chuỗi → tự kiểm bằng điện trở chuẩn phát hiện | Chưa chọn loại điện trở; chưa tính chập hai con |
| H-02 | Chuỗi ghép hở mạch (một cực) | Board mất nửa tín hiệu, có thể đọc cách điện "tốt" | Kiểm tính hợp lý: áp bus do board tự đo phải khớp áp bus trạm gửi qua CAN; dòng hai chuỗi phải ngược dấu khi bus có điện | Lúc bus không điện không kiểm được bằng cách này → dựa tự kiểm |
| H-03 | Đứt dây nối vỏ của board | Board không đo được gì, đọc "rất tốt" | Hai dây vỏ đi riêng tới hai điểm; board kiểm thông mạch giữa hai dây | Mạch kiểm chưa thiết kế |
| H-04 | Nguồn đo ±24 V hỏng hoặc cầu đảo chiều kẹt | Không có bước tín hiệu → kết quả vô nghĩa | Đo lại điện áp nguồn đo mỗi nửa chu kỳ; bước điện thế phải đúng cỡ (đã có trong điều kiện tin kết quả) | — |
| H-05 | ADC kẹt, tham chiếu trôi | Đọc sai có hệ thống | Tự kiểm định kỳ bằng điện trở chuẩn đóng vào từng cực (B-09); kênh đo tham chiếu | Chu kỳ tự kiểm chưa chọn; rơ-le cao áp cho tự kiểm là linh kiện khó |
| H-06 | Rơ-le tự kiểm dính (điện trở chuẩn nối mãi) | Board tự tạo lỗi cách điện thật | Điện trở chuẩn đủ lớn để không nguy hiểm (ví dụ 300 kΩ → báo cảnh báo, không gây chạm trực tiếp); board thấy giá trị không về sau tự kiểm → báo lỗi board | Giá trị chưa chốt |
| H-07 | Vi điều khiển treo | Không cập nhật | Watchdog; rơ-le báo lỗi loại mất điện = báo lỗi, phải được làm tươi bằng xung (không giữ bằng mức) ; trạm coi mất bản tin CAN quá 3 s là lỗi | — |
| H-08 | Rơ-le báo dính ở vị trí "tốt" | Mất đường cắt cứng | Hai rơ-le nối tiếp hoặc rơ-le có tiếp điểm dẫn hướng cưỡng bức, đọc lại tiếp điểm; trạm so tiếp điểm với CAN | Chưa chọn |
| H-09 | Cầu chì đầu vào của board đứt | Như H-02 | Như H-02 | — |
| H-10 | Board làm mạng mất đối xứng hoặc rò | Board là một đường rò 1 MΩ có chủ ý | Rơ-le ngắt mạch đo (B-10) cho lúc thử chịu áp và lúc dùng thiết bị giám sát khác | Mở rơ-le thì mất giám sát → phải có khoá liên động với trạm |
| H-11 | Sét, xung quá áp trên bus | Hỏng đầu vào đo | Điện trở chuỗi giới hạn dòng; kẹp áp ở chân chuỗi | Chưa tính |

## 4. Việc cần quyết ở bước sau (chưa xin anh quyết bây giờ)

1. **Số liệu BMS thật:** cách và nhịp đo cách điện của BMS từng loại pack (thuộc hồ sơ pack bảo mật, không ghi vào repo). Không có số này thì không chọn được hướng: nếu BMS đo nhịp nhanh hoặc rất chậm, bản 2 dùng được; nếu rơi vào 1,3–5 s thì phải đổi cách (khớp mô hình theo từng đoạn giữa hai bước nhảy, hoặc trạm yêu cầu BMS tạm dừng phép đo nếu BMS cho phép).
2. Thời hạn chấp nhận "không tin cậy" trước khi dừng, và thời gian phát hiện cho phép (10 s hiện không đạt khi có BMS).
3. Sau đó mới tới chọn linh kiện và schematic.

## 5. Đã kiểm và chưa kiểm

Đã chạy: `sim_imd2.py` (310 trường hợp, một hạt giống nhiễu, lỗi có sẵn từ đầu). Chưa chạy: lỗi xuất hiện giữa chừng; pack vào / ra làm điện dung nhảy; bus đang nâng áp; điện áp đồng pha và xung 16 kHz của bộ biến đổi; hai chuỗi lệch 0,1 % với thuật toán bản 2; BMS có điện trở khác 1 MΩ; nhiều hạt giống nhiễu. Chưa có đo thật nào.
