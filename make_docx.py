# make_docx.py — tạo BAO-CAO-TONG-KET-3-BMS.docx từ báo cáo markdown
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

OUT = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\BAO-CAO-TONG-KET-3-BMS.docx"

NAVY = RGBColor(0x1F, 0x3A, 0x5F)

doc = Document()

# --- base styles ---
st = doc.styles["Normal"]
st.font.name = "Times New Roman"
st.font.size = Pt(12)
st.element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")

for level, size in ((1, 15), (2, 13)):
    hs = doc.styles[f"Heading {level}"]
    hs.font.name = "Times New Roman"
    hs.font.size = Pt(size)
    hs.font.bold = True
    hs.font.color.rgb = NAVY
    hs.element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")

# page margins
for s in doc.sections:
    s.top_margin = Cm(2.0); s.bottom_margin = Cm(2.0)
    s.left_margin = Cm(2.2); s.right_margin = Cm(2.0)


def shade(cell, hexcolor):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear")
    shd.set(qn("w:fill"), hexcolor)
    tcPr.append(shd)


def add_table(headers, rows, widths=None, font_size=9.5):
    t = doc.add_table(rows=1, cols=len(headers))
    t.style = "Table Grid"
    t.alignment = WD_TABLE_ALIGNMENT.CENTER
    t.autofit = False
    from docx.oxml import OxmlElement as _OE
    _trPr = t.rows[0]._tr.get_or_add_trPr(); _cs = _OE('w:cantSplit'); _trPr.append(_cs)
    hdr = t.rows[0].cells
    for i, h in enumerate(headers):
        hdr[i].text = ""
        p = hdr[i].paragraphs[0]
        r = p.add_run(h)
        r.bold = True
        r.font.size = Pt(font_size)
        r.font.name = "Times New Roman"
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        shade(hdr[i], "D9E2F3")
    for row in rows:
        pass  # placeholder
        newrow = t.add_row(); _trPr = newrow._tr.get_or_add_trPr(); _cs = OxmlElement('w:cantSplit'); _trPr.append(_cs); cells = newrow.cells
        for i, val in enumerate(row):
            cells[i].text = ""
            p = cells[i].paragraphs[0]
            txt = str(val)
            if txt.startswith("!") and txt.endswith("!"):
                txt = txt.strip("!")
                r = p.add_run(txt)
                r.bold = True
                r.font.color.rgb = RGBColor(0xC0, 0x00, 0x00)
            else:
                r = p.add_run(txt)
            r.font.size = Pt(font_size)
            r.font.name = "Times New Roman"
    if widths:
        # fixed layout + set grid + every cell width
        tblPr = t._tbl.tblPr
        layout = OxmlElement("w:tblLayout")
        layout.set(qn("w:type"), "fixed")
        tblPr.append(layout)
        for i, w in enumerate(widths):
            t.columns[i].width = Cm(w)
            for row in t.rows:
                row.cells[i].width = Cm(w)
    doc.add_paragraph()
    return t


def para(text, bold=False, italic=False, size=12, space_after=4, color=None):
    p = doc.add_paragraph()
    r = p.add_run(text)
    r.bold = bold
    r.italic = italic
    r.font.size = Pt(size)
    r.font.name = "Times New Roman"
    if color:
        r.font.color.rgb = color
    p.paragraph_format.space_after = Pt(space_after)
    return p


def bullet(text, size=11.5):
    p = doc.add_paragraph(style="List Bullet")
    r = p.add_run(text)
    r.font.size = Pt(size)
    r.font.name = "Times New Roman"
    p.paragraph_format.space_after = Pt(2)
    return p


# ===================== TITLE =====================
p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
r = p.add_run("BÁO CÁO TỔNG KẾT")
r.bold = True
r.font.size = Pt(20)
r.font.color.rgb = NAVY
r.font.name = "Times New Roman"

p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
r = p.add_run("KIỂM TRA 3 BỘ BMS (CH1) & ĐỐI CHIẾU THÔNG TIN VINFAST")
r.bold = True
r.font.size = Pt(14)
r.font.name = "Times New Roman"

p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
r = p.add_run("Red-Blue  |  Ngày lập: 03/12/2026  |  Nội bộ")
r.italic = True
r.font.size = Pt(10.5)
r.font.color.rgb = RGBColor(0x60, 0x60, 0x60)
r.font.name = "Times New Roman"

doc.add_paragraph()

para("Người nhận phản hồi: Trần Trung Hiếu (FVN-KSX-NMVFHT) — v.hieutt504@futurevn.com", bold=True, size=11.5)
para("Mục đích: tổng kết kiểm tra 3 bộ BMS, so sánh với thông tin VinFast cung cấp, nêu sai khác và yêu cầu VF xác nhận.", size=11.5, italic=True)
para("Quy ước: báo cáo KHÔNG ghi SW P/N / version phần mềm BMS (theo yêu cầu). Chỉ ghi kết quả kết nối/tín hiệu.", size=11, italic=True)
para("Điều kiện đo: tủ A1, CH1, A2 off, không cell; E-STOP COM5 echo 0x41 (nhả); BMS+/KL15 qua DO2/DO3; nghe .5:4001 trong 60 s.", size=11, italic=True)

doc.add_paragraph()

# ===================== 1 =====================
doc.add_heading("1. THÔNG TIN VINFAST ĐÃ CUNG CẤP", level=1)
para("Gói cài đặt “Vinfast方案和指令” (solutions & instructions) gồm:", size=11.5)
add_table(
    ["Thành phần", "Nội dung", "Đánh giá"],
    [
        ["1232.dev (7,5 KB)", "5 thiết bị: DWST5 (COM6@9600), PCI1734, VICTOR 2015H-A (10.227.234.3:8010), VICTOR 2015H-B (.4:8010), ESTOP (COM5@9600)", "Khớp thực tế"],
        ["Instructions.ins (233 KB)", "70 instruction: IDO0..IDO27 (DO), BMS+/C1 Close/Open, Check ESTOP", "Khớp; KHÔNG có instruction CAN/BMS/Victor"],
        ["CAN-bus-ZCANPRO_Setup.rar", "Tool ZCANPRO", "Có"],
        ["HuayunIOT Ethernet Setup Tool", "Tool cấu hình CANET", "Có"],
        ["Xnavi_DAQ20221030.exe", "DAQNavi (PCI-1734)", "Có"],
        ["runtime + MongoDB installer", "Runtime .NET + MongoDB", "Có"],
    ],
    widths=[4.2, 8.0, 4.4],
)
para("Thiếu so với cấu hình chạy thực tế (MongoDB TestDB):", bold=True, size=11.5)
bullet("KHÔNG có CANET 4E_U (2 thiết bị, IP 10.227.234.5/.6, cổng 4001–4004) — chỉ có trong MongoDB Device (17 thiết bị).")
bullet("KHÔNG có instruction CAN (Append_0x199/0x217/AppendCycleMessage_VF3) + Victor (SOURce) — chỉ có trong MongoDB Instruction (112 bản ghi).")
bullet("KHÔNG có file firmware BMS (S19) — gói chỉ có installer.")

# ===================== 2 =====================
doc.add_heading("2. KẾT QUẢ KIỂM TRA 3 BỘ BMS (CH1)", level=1)
add_table(
    ["#", "Tên / nhãn", "VF P/N", "Supplier", "Số ID", "0x218", "Kết nối"],
    [
        ["1", "BMS_MASTER_CONTROLLER", "ELE11007071AA (DJG2307A)", "0003088", "!28!", "Có", "OK"],
        ["2", "BCU_VF3_COMP", "ELE11007107HA-01", "0003088", "!28!", "Có", "OK"],
        ["3", "BMS_MASTER_CONTROLLER (CKD)", "ELE11007071AA (DJG2307A)", "2100086", "!28!", "Có", "OK"],
    ],
    widths=[0.9, 4.8, 4.4, 2.3, 1.4, 1.4, 1.5],
)
para("Cả 3 bộ: kết nối OK — 28/28 ID khớp DBC (bms_28_id.csv).", bold=True, size=11.5)
para("Đo thêm 1 bộ BCU_MGREEN_COMP: 27 ID, thiếu 0x218 (xem mục 4).", size=11, italic=True)
para("28 ID (bộ 1): 0x125, 0x126, 0x174, 0x176, 0x177, 0x205, 0x206, 0x209, 0x214, 0x215, 0x216, 0x218, 0x225, 0x245, 0x248, 0x249, 0x305, 0x330, 0x332, 0x375, 0x455, 0x493, 0x513, 0x5E0, 0x5E1, 0x5E2, 0x5E3, 0x5E4.", size=10.5)
add_table(
    ["ID (bộ 1)", "FrameData (hex)"],
    [
        ["0x215", "02 1C 41 18 AA C8 22 00"],
        ["0x5E0", "1B 0C 80 0C 80 0C 80 16"],
        ["0x513", "13 00 00 00 00 00 00 00"],
    ],
    widths=[4.0, 12.6],
)

# ===================== 3 =====================
doc.add_heading("3. SO SÁNH 3 BỘ", level=1)
add_table(
    ["Tiêu chí", "Bộ 1 (ELE11007071AA)", "Bộ 2 (BCU_VF3_COMP)", "Bộ 3 (CKD)"],
    [
        ["Số ID", "28", "28", "28"],
        ["0x218 (BMS_DC_Charge)", "Có", "Có", "Có"],
        ["0x215 raw", "02 1C 41 18 AA C8 22 00", "06 19 41 1C 00 00 00 00", "DC 5C 41 18 AA C8 22 00"],
        ["0x5E0 raw", "1B 0C 80 0C 80 0C 80 16", "19 00 00 00 00 00 00 34", "1B 0C 80 0C 80 0C 80 16"],
        ["0x513 raw", "13 00 00 00 00 00 00 00", "13 10 00 20 00 00 00 00", "13 00 00 00 00 00 00 00"],
        ["Chu kỳ nhanh / trung / chậm", "20 / 50 / 100 ms", "20 / 50 / 100 ms", "20 / 50 / 100 ms"],
        ["Kết nối", "OK", "OK", "OK"],
    ],
    widths=[3.9, 4.2, 4.3, 4.2],
)
para("Nhận xét:", bold=True, size=11.5)
bullet("3 bộ đều 28 ID — kết nối và bộ khung giống nhau.")
bullet("Raw 0x215/0x5E0/0x513 khác giữa bộ 2 (BCU_VF3_COMP) và bộ 1/3 (ELE11007071AA) — do firmware khác, không phải lỗi kết nối.")

# ===================== 4 =====================
doc.add_heading("4. SAI KHÁC / LƯU Ý", level=1)
doc.add_heading("4.1 Bộ BCU_MGREEN_COMP (ELE11007097HA-01) — 27 ID", level=2)
bullet("Đo riêng: 27 ID, THIẾU 0x218 (BMS_DC_Charge_0x218).")
bullet("So với DBC bms_28_id.csv (có 0x218).")
bullet("Đây là bộ KHÁC firmware (MGreen) — không thuộc 3 bộ báo cáo chính nhưng cần nêu vì ảnh hưởng nghiệm thu.")

doc.add_heading("4.2 Firmware BMS không đọc được", level=2)
bullet("Phần mềm Haosen: chỉ GHI (S19Burn: UDS 0x34/0x36/0x37), không có đọc.")
bullet("UDS probe (0x765/0x76D): timeout (0x10/0x22/0x3E).")
bullet("Không có file S19 trên máy/gói VinFast.")
bullet("Không có file để đối chiếu firmware giữa 3 bộ.")

doc.add_heading("4.3 Cấu hình CANET không có trong gói VinFast", level=2)
bullet("Gói VinFast (1232.dev) không có CANET 4E_U; cấu hình CANET nằm trong MongoDB TestDB (17 Device).")
bullet("Nếu clone/cài lại từ gói VinFast, CANET/BMS sẽ không kết nối (thiếu device + instruction CAN).")

# ===================== 5 =====================
doc.add_heading("5. YÊU CẦU VF XÁC NHẬN", level=1)
add_table(
    ["#", "Câu hỏi", "Mức"],
    [
        ["1", "BCU_MGREEN_COMP (ELE11007097HA-01) không phát 0x218 — có chủ đích (firmware bỏ message) hay lỗi?", "!Chặn!"],
        ["2", "3 bộ BMS có cùng firmware không? (raw 0x215/0x5E0/0x513 khác giữa bộ 2 và bộ 1/3)", "Cần"],
        ["3", "Gói 1232.dev thiếu CANET/BMS — có bản cập nhật không?", "Chặn (nếu cài lại)"],
        ["4", "File firmware S19 cho 3 bộ — VF cung cấp được không?", "Cần"],
        ["5", "Có cần phân biệt bộ BMS theo raw 0x5E0/0x513 không?", "Cần"],
    ],
    widths=[1.0, 11.6, 3.6],
)

# ===================== 6 =====================
doc.add_heading("6. PHẢN HỒI (tóm tắt gửi VF)", level=1)
para("Kính gửi anh Hiếu,", size=11.5)
para("Đã kiểm tra 3 bộ BMS trên tủ A1 (CH1): cả 3 kết nối OK, 28/28 ID khớp DBC, không có lỗi kết nối.", size=11.5)
para("Có 3 điểm cần VF xác nhận:", size=11.5)
bullet("BCU_MGREEN_COMP (ELE11007097HA-01) chỉ phát 27 ID (thiếu 0x218 - BMS_DC_Charge). Đề nghị xác nhận firmware có chủ đích bỏ message này không.")
bullet("Raw frame 0x215/0x5E0/0x513 khác nhau giữa bộ 2 (BCU_VF3_COMP) và bộ 1/3 (ELE11007071AA). Đề nghị xác nhận 3 bộ có cùng firmware không.")
bullet("Gói cài đặt 1232.dev (VinFast gửi) thiếu CANET 4E_U + instruction CAN — nếu cài lại từ gói này sẽ không kết nối được BMS. Đề nghị cung cấp bản cập nhật.")
para("Ngoài ra, đề nghị VF cung cấp file firmware S19 của 3 bộ để đối chiếu (hiện phần mềm không có chức năng đọc, UDS timeout).", size=11.5)
para("Trân trọng.", size=11.5)

# footer
sec = doc.sections[0]
fp = sec.footer.paragraphs[0]
fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
fr = fp.add_run("Red-Blue — Báo cáo tổng kết 3 bộ BMS — 03/12/2026 — Trang ")
fr.font.size = Pt(8.5)
fr.font.name = "Times New Roman"
fr.font.color.rgb = RGBColor(0x70, 0x70, 0x70)
from docx.oxml import OxmlElement as _OE2
run2 = fp.add_run()
fld1 = _OE2("w:fldChar"); fld1.set(qn("w:fldCharType"), "begin")
instr = _OE2("w:instrText"); instr.set(qn("xml:space"), "preserve"); instr.text = " PAGE "
fld2 = _OE2("w:fldChar"); fld2.set(qn("w:fldCharType"), "end")
run2._r.append(fld1); run2._r.append(instr); run2._r.append(fld2)
run2.font.size = Pt(8.5); run2.font.name = "Times New Roman"

doc.save(OUT)
print("SAVED", OUT)

