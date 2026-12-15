# TÓM TẮT — board giám sát cách điện (IMD) Red-Blue

Cập nhật 13/12/2026, phiên `dcdc-he-thong`. Anh Hoài giao thiết kế mới và đã duyệt IM-01…IM-05 theo đề xuất (13/12/2026): bơm áp đo ±24 V, hai chuỗi 2 MΩ, vi điều khiển riêng + CAN + 2 rơ-le, kiểm tra nhất quán khi BMS cũng đo. **Mới có nguyên lý và mô phỏng lý tưởng. Chưa có schematic, chưa chọn linh kiện, chưa đo.** Không commit.

| File | Nội dung |
|---|---|
| `01-phuong-an-va-nguyen-ly.md` | Bước 1: bảng IM-01…IM-05 (đã duyệt), nguyên lý, số tính tay, mô phỏng bản 1 |
| `02-thuat-toan-va-hong-hoc.md` | Bước 2: thuật toán bản 2 chịu BMS, kết quả 310 trường hợp, phân tích hỏng hóc của board (nháp, 11 mục) |
| `mo-phong/sim_imd.py`, `ket-qua.txt` | Mô phỏng bản 1 |
| `mo-phong/sim_imd2.py`, `ket-qua-2.txt` | Mô phỏng bản 2; chạy `python sim_imd2.py` (khoảng 1 phút) |

## Kết quả chính

- Không có BMS: đúng trong 2 %, có kết quả sau 9–13 s (mức yêu cầu 10 s — hơi quá).
- Có BMS đo song song: **chưa đạt.** Còn 1 / 310 trường hợp báo tốt hơn thật quá 15 %; vùng BMS đổi mỗi 1,3–5 s board phần lớn chỉ báo "không tin cậy". Chưa có lập luận chứng minh thuật toán luôn sai về phía an toàn.
- Hai chuỗi điện trở phải khớp cỡ 0,1 % (kết quả của bản 1; chưa chạy lại với bản 2).

## Cần để đi tiếp

Cách và nhịp đo cách điện của BMS thật (hồ sơ pack bảo mật, không ghi vào repo). Phép thử: `../03-ke-hoach-kiem-chung.md` mục 5.
