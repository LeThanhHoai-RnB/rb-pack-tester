# make_docx2.py — PHAN-TICH-SAU-BMS.docx
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

OUT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\PHAN-TICH-SAU-BMS.docx"
NAVY = RGBColor(0x1F, 0x3A, 0x5F)
RED = RGBColor(0xC0, 0x00, 0x00)

doc = Document()
st = doc.styles["Normal"]
st.font.name = "Times New Roman"
st.font.size = Pt(12)
st.element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
for lvl, sz in ((1, 15), (2, 13)):
    hs = doc.styles[f"Heading {lvl}"]
    hs.font.name = "Times New Roman"; hs.font.size = Pt(sz)
    hs.font.bold = True; hs.font.color.rgb = NAVY
    hs.element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
for s in doc.sections:
    s.top_margin = Cm(2.0); s.bottom_margin = Cm(2.0)
    s.left_margin = Cm(2.2); s.right_margin = Cm(2.0)


def shade(cell, hexcolor):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd"); shd.set(qn("w:val"), "clear"); shd.set(qn("w:fill"), hexcolor); tcPr.append(shd)


def add_table(headers, rows, widths, fs=9):
    t = doc.add_table(rows=1, cols=len(headers))
    t.style = "Table Grid"; t.alignment = WD_TABLE_ALIGNMENT.CENTER; t.autofit = False
    tblPr = t._tbl.tblPr
    lay = OxmlElement("w:tblLayout"); lay.set(qn("w:type"), "fixed"); tblPr.append(lay)
    hdr = t.rows[0].cells
    for i, h in enumerate(headers):
        hdr[i].text = ""
        p = hdr[i].paragraphs[0]; p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(h); r.bold = True; r.font.size = Pt(fs); r.font.name = "Times New Roman"
        shade(hdr[i], "D9E2F3")
    for row in rows:
        cells = t.add_row().cells
        for i, val in enumerate(row):
            cells[i].text = ""
            p = cells[i].paragraphs[0]
            txt = str(val)
            if txt.startswith("!") and txt.endswith("!"):
                txt = txt.strip("!")
                r = p.add_run(txt); r.bold = True; r.font.color.rgb = RED
            else:
                r = p.add_run(txt)
            r.font.size = Pt(fs); r.font.name = "Times New Roman"
    for i, w in enumerate(widths):
        t.columns[i].width = Cm(w)
        for row in t.rows:
            row.cells[i].width = Cm(w)
    doc.add_paragraph()
    return t


def para(text, bold=False, italic=False, size=12, color=None, after=4):
    p = doc.add_paragraph(); r = p.add_run(text)
    r.bold = bold; r.italic = italic; r.font.size = Pt(size); r.font.name = "Times New Roman"
    if color: r.font.color.rgb = color
    p.paragraph_format.space_after = Pt(after)


def bullet(text, size=11.5):
    p = doc.add_paragraph(style="List Bullet"); r = p.add_run(text)
    r.font.size = Pt(size); r.font.name = "Times New Roman"
    p.paragraph_format.space_after = Pt(2)


# TITLE
p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
r = p.add_run("PHÂN TÍCH SÂU"); r.bold = True; r.font.size = Pt(20); r.font.color.rgb = NAVY; r.font.name = "Times New Roman"
p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
r = p.add_run("CÁC VẤN ĐỀ CÒN LẠI — BMS CH1 (TỦ A1)"); r.bold = True; r.font.size = Pt(14); r.font.name = "Times New Roman"
p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER
r = p.add_run("Red-Blue  |  03/12/2026  |  Nội bộ"); r.italic = True; r.font.size = Pt(10.5); r.font.color.rgb = RGBColor(0x60,0x60,0x60); r.font.name = "Times New Roman"
doc.add_paragraph()
para("Phạm vi: 4 bộ BMS đã test (ELE11007071AA ×2, BCU_VF3_COMP, BCU_MGREEN_COMP). Nguồn: DBC VF3 + bms_28_id.csv.", size=11, italic=True)

# 0
doc.add_heading("0. HIỆU CHỈNH PHƯƠNG PHÁP GIẢI MÃ", level=1)
para("Lỗi ban đầu: giải mã Motorola sai → cell voltage 16390 (đúng phải 3200), SOH 8.5 % (đúng 100 %), SOC 19.7 % (đúng 17 %).", size=11.5)
para("Đúng (Vector DBC @0): start bit = MSB; trong byte 0=LSB…7=MSB; hết byte → sang byte kế tiếp vị trí MSB.", size=11.5)
para("Đã verify DBC: BMS_Voltage_Value1 : 15|16@0+, frame 1B 0C 80 0C 80 0C 80 16 → 3200 mV ✓", bold=True, size=11.5)
para("⇒ bms_28_id.csv ĐÚNG; chỉ cần đúng thuật toán.", bold=True, size=11.5)

# 1
doc.add_heading("1. KẾT QUẢ GIẢI MÃ 4 BỘ", level=1)
add_table(
    ["Tín hiệu", "Bộ 1 (ELE11007071AA)", "Bộ 2 (MGreen)", "Bộ 3 (VF3)", "Bộ 4 (CKD)"],
    [
        ["SOC (0x215)", "17 %", "!102.3 %!", "0 %", "17 %"],
        ["SOH (0x215)", "100 %", "!2 %!", "0 %", "100 %"],
        ["Sys_STS", "6", "7", "7", "6"],
        ["HVIL_STS", "1", "0", "1", "1"],
        ["IGN_Sts", "0", "0", "0", "1"],
        ["ERR_LEV", "4", "4", "4", "4"],
        ["Cell V1/V2/V3 (0x5E0)", "3200 / 3200 / 3200 mV", "0 / 0 / 0", "0 / 0 / 0", "3200 / 3200 / 3200 mV"],
        ["version (0x5E0 byte7)", "22", "56", "52", "22"],
        ["0x218 DC_Charge", "có", "!KHÔNG!", "có", "có"],
        ["0x513 NM", "13 00 …", "13 10 00 20 …", "13 10 00 20 …", "13 00 …"],
    ],
    widths=[4.0, 3.4, 3.2, 3.2, 3.0],
)

doc.add_heading("1.1 Payload 0x218 (bắt mới, bộ 4 CKD)", level=2)
para("Raw 0x218: 71 FC 2E FF FF FF FF FF", bold=True, size=11.5)
add_table(
    ["Tín hiệu", "Raw", "Giá trị"],
    [
        ["BMS_DC_Charge_input (bit16)", "0", "0"],
        ["BMS_DC_Charge_Req (bit20)", "0", "0"],
        ["BMS_DC_ChargeRelay_Sts (bit23,3)", "1", "1"],
    ],
    widths=[7.4, 3.0, 3.4],
)
para("0x214 Display_SOC: 4F FC C9 97 … → 15.3 % (≈ SOC 17 % — nhất quán).", size=11)

# 2
doc.add_heading("2. BẤT THƯỜNG PHÁT HIỆN", level=1)
doc.add_heading("2.1 Bộ 2 (MGreen) — SOC = 102.3 % (vượt 100 %)", level=2)
bullet("Raw 1023 (0x3FF, 10 bit all-ones) × 0.1 = 102.3 % — DBC max 100 % → KHÔNG hợp lệ.")
bullet("Đây là lỗi dữ liệu BMS MGreen (gửi all-ones), có thể do chưa có cell hoặc firmware.")
bullet("Hệ quả: phần mềm test kiểm tra SOC ≤100 % sẽ FAIL oan bộ MGreen.")
doc.add_heading("2.2 Bộ 2 (MGreen) — SOH = 2 %", level=2)
bullet("Raw 4 × 0.5 = 2 % (quá thấp so 100 %). Kèm SOC 102.3 % → nghi firmware trả dữ liệu mặc định sai.")
doc.add_heading("2.3 Bộ 3 (VF3) — SOC/SOH/cell = 0", level=2)
bullet("Không có cell → 0 hợp lý. Nhưng AllowDischgCurr/AllowChgCurr = 0 A (bộ khác = 6553.5 = không giới hạn).")
doc.add_heading("2.4 Bộ 1/4 (ELE11007071AA) — giá trị default", level=2)
bullet("Cell 3200 mV ×3, SOC 17 %, SOH 100 %, SOE 17 % dù KHÔNG có cell → giá trị default/test của BMS master.")
bullet("⇒ Không thể đánh giá SOC/SOH thật khi không có cell — cần pack có cell.")
doc.add_heading("2.5 Sys_STS 6 vs 7", level=2)
bullet("Cùng điều kiện (BMS+/KL15, không cell, không HV) nhưng bộ 1/4 báo 6, bộ 2/3 báo 7 — cần xác nhận nghĩa.")
doc.add_heading("2.6 0x513 (NM) khác", level=2)
bullet("Bộ 1/4: 13 00 00 00 00 00 00 00. Bộ 2/3: 13 10 00 20 00 00 00 00 — trạng thái NM khác (cần DBC 0x513).")
doc.add_heading("2.7 IGN_Sts = 1 chỉ ở bộ 4", level=2)
bullet("Cùng KL15 đóng nhưng chỉ bộ 4 báo IGN=1 — có thể do thời điểm bắt khung hoặc khác firmware.")

# 3
doc.add_heading("3. VẤN ĐỀ CÒN LẠI", level=1)
add_table(
    ["#", "Vấn đề", "Mức"],
    [
        ["1", "MGreen SOC 102.3 % / SOH 2 % — firmware trả giá trị sai", "!Chặn!"],
        ["2", "MGreen thiếu 0x218 (BMS_DC_Charge)", "!Chặn!"],
        ["3", "Chưa có pack có cell → SOC/SOH/cell default", "!Chặn!"],
        ["4", "0x218 payload chỉ bắt được trên bộ CKD; cần bắt trên VF3", "Cần"],
        ["5", "Sys_STS 6 vs 7 — chưa rõ nghĩa", "Cần"],
        ["6", "0x513 NM khác — cần DBC 0x513", "Cần"],
        ["7", "Firmware BMS không đọc được (UDS timeout)", "Cần"],
        ["8", "Gói VinFast thiếu CANET + instruction CAN", "Cần"],
        ["9", "DWST5 register map chưa chốt", "Cần"],
        ["10", "A2 chưa test (off)", "Cần"],
        ["11", "E-STOP chưa test nhấn/nhả", "Cần"],
        ["12", "Victor SOURce→CH mapping chưa xác nhận", "Cần"],
        ["13", "R23 MỤC 5-8 chưa chạy", "Cần"],
    ],
    widths=[0.9, 12.2, 3.1],
)

# 4
doc.add_heading("4. KHUYẾN NGHỊ", level=1)
bullet("Ưu tiên 1: gửi VF xác nhận SOC 102.3 % + SOH 2 % + thiếu 0x218 trên MGreen.")
bullet("Ưu tiên 2: test với pack có cell để có SOC/SOH/cell thật.")
bullet("Ưu tiên 3: bắt raw 0x218 trên bộ VF3; bổ sung DBC 0x513.")
bullet("Xin VF: file S19 3 bộ + bản cập nhật gói cài đặt (có CANET/BMS).")
bullet("Hoàn tất R23 MỤC 4-8 (E-STOP nhấn, DWST5, A2, nhiệt, tháp).")

# 5
doc.add_heading("5. CÂU HỎI CHO VF (bổ sung)", level=1)
add_table(
    ["#", "Câu hỏi"],
    [
        ["1", "SOC 102.3 % trên MGreen — firmware gửi all-ones hay lỗi?"],
        ["2", "SOH 2 % trên MGreen — do không cell hay lỗi?"],
        ["3", "Sys_STS 6 và 7 nghĩa là gì?"],
        ["4", "0x513 NM byte1=0x10, byte3=0x20 nghĩa là gì?"],
        ["5", "BMS master báo cell 3200 mV khi không cell — có phải default?"],
        ["6", "Có cần test với pack có cell để đánh giá SOC/SOH không?"],
    ],
    widths=[0.9, 15.3],
)

# footer
fp = doc.sections[0].footer.paragraphs[0]
fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
fr = fp.add_run("Red-Blue — Phân tích sâu BMS — 03/12/2026 — Trang ")
fr.font.size = Pt(8.5); fr.font.name = "Times New Roman"; fr.font.color.rgb = RGBColor(0x70,0x70,0x70)
run2 = fp.add_run()
f1 = OxmlElement("w:fldChar"); f1.set(qn("w:fldCharType"), "begin")
it = OxmlElement("w:instrText"); it.set(qn("xml:space"), "preserve"); it.text = " PAGE "
f2 = OxmlElement("w:fldChar"); f2.set(qn("w:fldCharType"), "end")
run2._r.append(f1); run2._r.append(it); run2._r.append(f2)
run2.font.size = Pt(8.5); run2.font.name = "Times New Roman"

doc.save(OUT)
print("SAVED", OUT)
