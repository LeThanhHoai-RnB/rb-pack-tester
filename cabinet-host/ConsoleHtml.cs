// ConsoleHtml.cs — Trang đơn (SPA) của console RB: đăng nhập + điều hướng + 10 trang, song ngữ VI/EN. CLEAN-ROOM Red-Blue.
namespace RbCabinetHost;

public static class ConsoleHtml
{
    public const string Page = """
<!doctype html><html lang=vi><head><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1">
<title>RB Pack Tester</title>
<style>
:root{--bg:#0b0f14;--panel:#121923;--panel2:#18212d;--line:#263243;--txt:#dce3ea;--mut:#8aa0b4;--acc:#2d6cdf;--ok:#3fbf7f;--warn:#e0a84a;--bad:#e0776a}
*{box-sizing:border-box}
body{margin:0;font:14px/1.45 system-ui,"Segoe UI",sans-serif;background:var(--bg);color:var(--txt);display:flex;min-height:100vh}
nav{width:208px;flex:none;background:var(--panel);border-right:1px solid var(--line);padding:14px 10px;display:flex;flex-direction:column;gap:2px}
nav .brand{font-weight:700;font-size:16px;padding:4px 8px 12px}
nav .brand small{display:block;font-weight:400;color:var(--mut);font-size:12px}
nav a{display:block;padding:8px 10px;border-radius:6px;color:var(--txt);text-decoration:none;cursor:pointer}
nav a:hover{background:var(--panel2)} nav a.sel{background:var(--acc);color:#fff}
nav .sp{flex:1} #lang{display:flex;gap:4px;padding:6px 4px}
button,select,input,textarea{font:inherit;color:var(--txt);background:var(--panel2);border:1px solid var(--line);border-radius:6px;padding:5px 9px}
select,input{max-width:100%} .card .row select{width:100%}
button{cursor:pointer} button:hover{border-color:var(--acc)} button.pri{background:var(--acc);border-color:var(--acc);color:#fff}
button.danger{color:var(--bad)} button.sel{background:var(--acc);border-color:var(--acc);color:#fff} button:disabled{opacity:.45;cursor:default}
textarea{width:100%;font-family:ui-monospace,Consolas,monospace;font-size:12.5px}
main{flex:1;min-width:0;padding:18px 22px 40px}
h1{font-size:19px;margin:0 0 4px} .sub{color:var(--mut);margin:0 0 14px}
.banner{background:#2a2110;border:1px solid #6b5420;color:#f0d28a;border-radius:8px;padding:8px 12px;margin:0 0 14px}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(250px,1fr));gap:12px}
.card{background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:12px 14px}
.card h3{margin:0 0 8px;font-size:15px;display:flex;justify-content:space-between;align-items:center}
.kv{display:grid;grid-template-columns:auto 1fr;gap:2px 12px} .kv span:nth-child(odd){color:var(--mut)}
.big{font-size:22px;font-weight:600;font-variant-numeric:tabular-nums}
.tag{display:inline-block;white-space:nowrap;border-radius:999px;padding:1px 9px;font-size:12px;border:1px solid var(--line);color:var(--mut)}
.tag.ok{color:var(--ok);border-color:#1f5c40} .tag.bad{color:var(--bad);border-color:#6a2c26} .tag.warn{color:var(--warn);border-color:#6b5420} .tag.run{color:#7fb0ff;border-color:#27447a}
.bar{height:6px;background:var(--panel2);border-radius:3px;overflow:hidden;margin:6px 0} .bar i{display:block;height:100%;background:var(--acc)}
.tw{overflow-x:auto} table{border-collapse:collapse;width:100%} th,td{border-bottom:1px solid var(--line);padding:6px 10px;text-align:left;vertical-align:top}
th{color:var(--mut);font-weight:500;white-space:nowrap} tr.click{cursor:pointer} tr.click:hover{background:var(--panel)}
.row{display:flex;flex-wrap:wrap;gap:8px;align-items:center;margin:0 0 10px} .mut{color:var(--mut)} .ok{color:var(--ok)} .bad{color:var(--bad)}
pre{background:var(--panel);border:1px solid var(--line);border-radius:8px;padding:10px;white-space:pre-wrap;overflow-wrap:anywhere;margin:6px 0;font-size:12.5px;max-height:340px;overflow:auto}
.two{display:grid;grid-template-columns:1fr 1fr;gap:14px} .step{margin:0 0 10px} .step.done{border-color:#1f5c40}
.login{max-width:380px;margin:9vh auto 0} .login label{display:block;margin:0 0 10px;color:var(--mut)} .login input{display:block;width:100%;margin-top:3px}
#usr{padding:8px 8px 4px;border-top:1px solid var(--line);font-size:13px} #usr b{display:block;overflow:hidden;text-overflow:ellipsis}
.kpis{display:grid;grid-template-columns:repeat(auto-fill,minmax(170px,1fr));gap:10px;margin:0 0 14px} .kpis .card{padding:9px 12px} .kpis .big{font-size:18px;white-space:nowrap} .kpis small{display:block;color:var(--mut)}
.fl{display:block;color:var(--mut);margin:0 0 8px} .fl input{display:block;width:100%;margin-top:3px} .rhead{margin:0 0 14px} .signs{display:grid;grid-template-columns:repeat(3,1fr);gap:20px;margin-top:46px;text-align:center} .signs div{border-top:1px solid var(--line);padding-top:6px;color:var(--mut)}
h3.sec{margin:20px 0 8px;font-size:15px} .cellx{background:var(--panel);border:1px solid var(--line);border-radius:5px;padding:2px 4px 4px;font-size:10.5px;color:var(--mut);position:relative;overflow:hidden} .cellx b{display:block;color:var(--txt);font-size:12px;font-variant-numeric:tabular-nums} .cellx i{position:absolute;left:0;bottom:0;height:2px;background:var(--acc)} td.num,th.num{text-align:right;font-variant-numeric:tabular-nums} a.lnk{color:#7fb0ff;cursor:pointer;text-decoration:underline}
@media print{nav,.noprint{display:none!important} body{background:#fff;color:#000;display:block} main{padding:0} .card,pre,svg{background:#fff!important;border-color:#bbb!important} .mut,.sub,th,.kv span:nth-child(odd),.kpis small{color:#444!important}}
@media(max-width:820px){body{flex-direction:column}nav{width:auto;flex-direction:row;overflow-x:auto;border-right:0;border-bottom:1px solid var(--line);padding:8px}
 nav .brand{padding:6px 10px;white-space:nowrap} nav .brand small{display:none} nav a{white-space:nowrap} nav .sp{display:none} main{padding:14px 16px 30px} .two{grid-template-columns:1fr}}
</style></head><body>
<nav><div class=brand>RB Pack Tester<small id=brandsub></small></div><div id=menu style="display:contents"></div><div class=sp></div><div id=usr></div><div id=lang></div></nav>
<main id=main></main>
<script>
const L={vi:{_n:"Tiếng Việt",sub:"trạm test pack A9",
 m_over:"Tổng quan",m_chan:"Kênh",m_flow:"Quy trình",m_his:"Lịch sử",m_dev:"Thiết bị",m_wiz:"Nghiệm thu",m_stat:"Trạng thái phần mềm",m_acc:"Tài khoản",
 login:"Đăng nhập",logout:"Đăng xuất",user:"Tên đăng nhập",pass:"Mật khẩu",pass2:"Nhập lại mật khẩu",login_s:"Đăng nhập để dùng console.",
 setup_t:"Tạo tài khoản quản trị",setup_s:"Lần chạy đầu: chưa có người dùng nào. Đặt tên và mật khẩu cho tài khoản quản trị đầu tiên (mật khẩu tối thiểu 8 ký tự, chỉ lưu dạng băm).",create:"Tạo tài khoản",mismatch:"Hai mật khẩu không giống nhau.",
 r_Viewer:"Chỉ xem",r_Operator:"Vận hành",r_Admin:"Quản trị",roleNote:"Chỉ xem: xem mọi trang · Vận hành: chạy mô phỏng, lưu quy trình, kiểm thiết bị · Quản trị: thêm quản lý người dùng, xem nhật ký.",
 needOp:"Tài khoản chỉ-xem: không chạy, không lưu được.",acc_t:"Tài khoản",acc_s:"Tài khoản của bạn, người dùng và nhật ký thao tác.",mypass:"Đổi mật khẩu",oldpass:"Mật khẩu hiện tại",newpass:"Mật khẩu mới (≥ 8 ký tự)",change:"Đổi",changed:"Đã đổi mật khẩu.",
 authOff:"Console đang chạy với --no-auth: không đăng nhập, mọi người dùng trên máy này có quyền Quản trị.",users:"Người dùng",adduser:"Thêm / sửa người dùng",passOpt:"Mật khẩu (để trống = giữ nguyên khi sửa)",apply:"Lưu người dùng",audit:"Nhật ký thao tác (200 dòng mới nhất)",when:"Lúc",who:"Ai",action:"Thao tác",detail:"Chi tiết",confirmDel:"Xoá",
 e_login_required:"Cần đăng nhập.",e_forbidden:"Tài khoản không đủ quyền.",e_bad_login:"Sai tên hoặc mật khẩu.",e_locked:"Sai quá 5 lần — thử lại sau 60 giây.",e_weak_pass:"Mật khẩu phải có ít nhất 8 ký tự.",e_bad_user:"Tên chỉ gồm chữ, số, dấu . _ - (tối đa 32).",
 e_bad_role:"Vai trò không hợp lệ.",e_last_admin:"Phải còn ít nhất một tài khoản quản trị.",e_self_delete:"Không tự xoá tài khoản đang đăng nhập.",e_no_user:"Không có người dùng này.",e_bad_old_pass:"Mật khẩu hiện tại không đúng.",e_setup_done:"Đã có tài khoản — hãy đăng nhập.",
 e_bad_channel:"Kênh phải từ 1 đến 4.",e_channel_busy:"Kênh đang chạy.",e_no_run:"Không có lần chạy này.",e_no_flow:"Không có quy trình này.",e_no_route:"Không có đường dẫn này.",e_auth_off:"Đang tắt đăng nhập.",
 simBanner:"MÔ PHỎNG trên PC — console này không điều khiển phần cứng. Lệnh năng lượng thật chỉ chạy qua các lệnh --rig-* có E-STOP.",
 over_t:"Tổng quan trạm",over_s:"4 kênh và thiết bị ngoại vi",chan_t:"Kênh — chạy mô phỏng",chan_s:"Chọn quy trình rồi chạy thử trên mô hình pin 52 Ah; kết quả ghi vào Lịch sử.",
 flow_t:"Soạn quy trình test",flow_s:"Bước, setpoint và điều kiện cắt. Mỗi dòng cắt: Loại ≥/≤ giá trị Hành động (Next / Stop / JumpTo n).",
 his_t:"Lịch sử chạy",his_s:"Bấm một dòng để xem đồ thị, bất thường và báo cáo.",dev_t:"Thiết bị",dev_s:"Kiểm kết nối chỉ-đọc (thử TCP, truy vấn *IDN?). Không mở card DO, không phát CAN.",
 wiz_t:"Nghiệm thu trạm",wiz_s:"Danh mục bring-up trên rig. Self-test ở đây chạy trên thiết bị giả lập.",stat_t:"Trạng thái phần mềm",stat_s:"Mức kiểm chứng của từng phần.",
 ch:"Kênh",status:"Trạng thái",step:"Bước",flow:"Quy trình",model:"Model",barcode:"Mã sản xuất",run:"Chạy mô phỏng",stop:"Dừng",def:"(mặc định: CC 52 A tới SOC 31 % → nghỉ)",
 elapsed:"Thời gian (mô phỏng)",viewres:"Xem kết quả →",stepOf:"Bước",newflow:"Mới",delflow:"Xoá quy trình",dup:"nhân đôi",unit:"Đơn vị",cutErr:"Dòng cắt sai ở bước",confirmFlowDel:"Xoá quy trình đã lưu",
 filter:"Lọc theo model, quy trình, mã sản xuất…",all:"Tất cả",shown:"đang hiện",dl:"Tải CSV",print:"In phiếu",info:"Thông tin lần chạy",runid:"Mã lần chạy",started:"Bắt đầu",ended:"Kết thúc",steps:"Theo từng bước",avgI:"Dòng TB (A)",tmax:"T max (°C)",cap:"Dung lượng (Ah)",legend:"Vạch dọc = chuyển bước. Mỗi đường tự co theo khoảng giá trị của nó.",
 probe:"Kiểm kết nối",probeWarn:"Chỉ kiểm khi KHÔNG có phiên phần cứng (--rig-*) đang chạy: mở TCP tới CANET có thể chiếm kết nối của phiên đó. Tiếp tục?",devHint:"Console không tự kiểm khi mở trang. Bấm nút để kiểm; kết quả giữ tới lần kiểm sau.",never:"chưa kiểm lần nào",
 dr_canet12:"CAN tới BMS kênh 1–2",dr_canet34:"CAN tới BMS kênh 3–4",dr_crash:"tín hiệu crash (4,17 Hz)",dr_cab:"tủ nguồn HV + realtime",dr_estop:"dừng khẩn (echo TX-RX)",dr_th:"nhiệt ẩm môi trường",dr_do:"relay C1/R1/BMS+/KL15",
 dn_unchecked:"chưa kiểm",dn_ports:"{a}",dn_idn:"{a}",dn_noidn:"không đáp *IDN?",dn_tcp_ok:"cổng {a} nhận kết nối (tự kiểm, không hỏi *IDN?)",dn_tcp_fail:"cổng {a} không nhận kết nối",dn_cab_ok:"nối được cổng lệnh",dn_cab_fail:"không nối được (tủ tắt hoặc rớt cáp Ethernet 2)",dn_com_estop:"có cổng {a} — trạng thái nút đọc bằng --estop-check",dn_com_ok:"có cổng {a}",dn_com_missing:"không thấy {a}",dn_no_serial:"bản build này không có hỗ trợ serial",dn_do_skip:"không kiểm ở đây: mở card sẽ ghi DO. Dùng --rig-io.",
 s_Idle:"Rảnh",s_Running:"Đang chạy",s_Pass:"Đạt",s_Fail:"Không đạt",s_Stopped:"Đã dừng",
 name:"Tên",mode:"Chế độ",sp:"Setpoint (A / V / W · Loop: từ bước)",volt:"Áp CV (V) · Loop: số lần",cut:"Điều kiện cắt",add:"+ Thêm bước",save:"Lưu",load:"Nạp",val:"Chạy thử (dry-run)",fname:"Tên quy trình",json:"JSON",result:"Kết quả chạy thử",saved:"Đã lưu",del:"xoá",
 time:"Bắt đầu",res:"Kết quả",samples:"Mẫu",none:"Chưa có lần chạy nào. Vào trang Kênh để chạy mô phỏng.",anom:"Bất thường",noanom:"Không phát hiện bất thường.",report:"Báo cáo",back:"← Danh sách",csv:"File mẫu",
 dname:"Thiết bị",addr:"Địa chỉ",role:"Vai trò",state:"Kết quả kiểm",refresh:"Kiểm lại",reach:"Kết nối được",unreach:"Không kết nối",nocheck:"Không kiểm",checked:"Kiểm lúc",
 selftest:"Chạy self-test (giả lập)",done:"xong",note:"ghi chú…",saveprog:"Lưu tiến độ",loadprog:"Nạp tiến độ",
 w1:"Self-test thiết bị",w1d:"Kiểm E-STOP / DO / CAN / guard trước khi chạy.",w2:"E-STOP",w2d:"Nhấn E-STOP → toàn bộ 32 DO về 0. Nhả + ARM → mới cho ghi.",
 w3:"Relay / DO",w3d:"Đóng BMS+ / KL15 đúng kênh, đo 12 V tại đầu nối BMS; nhả → về 0.",w4:"Kết nối BMS",w4d:"Crash → BMS+ → 1,5 s → KL15 → rest-bus; BMS phải gửi khung trạng thái 0x215.",
 w5:"Chuỗi Start",w5d:"Cách điện → xả R1 → nạp C1 → HV On → nạp recipe → khởi động.",w6:"Chốt điểm đối chiếu driver",w6d:"Khung CANET, lệnh khởi động, tham số bước, cắt SOC, bảng thanh ghi DWST5.",
 liveBanner:"TRỰC TIẾP — tủ {ip}. Lệnh đi qua E-STOP, chỉ nhận từ máy này. Quy trình chỉ gồm bước NGHỈ: gửi thẳng xuống tủ. Quy trình có sạc/xả: chạy chuỗi CÓ PACK (BMS, cách điện, HV, OCV) — cần model đã duyệt, mã sản xuất và model đã được cấu hình chạy có pack.",live_t:"Tủ thật",sim_t:"Mô phỏng trên PC",pauseAfter:"tạm dừng ngay sau Start",alarm:"Cảnh báo",limit:"Giới hạn tủ",conn_ok:"đang nối",conn_no:"MẤT KẾT NỐI",conn_rig:"lần chạy có pack đang giữ kết nối tủ",rt:"realtime",
 b_start:"Start",b_hold:"Tạm dừng",b_resume:"Tiếp tục",b_jump:"Nhảy bước",b_stop:"Stop",b_clear:"Xoá lỗi",yes:"Xác nhận",no:"Huỷ",sending:"đang gửi…",oplog:"Nhật ký lệnh gần nhất",
 rig_lock:"Lần chạy có pack đang giữ tủ — dừng bằng nút Dừng lần chạy ở trang Tổng quan",q_start:"Start kênh {ch} · model «{md}» · mã «{bc}» · quy trình «{fl}». Quy trình chỉ nghỉ: nạp bước rồi Start, không tự Stop. Quy trình có sạc/xả: chạy chuỗi có pack, tự dừng khi xong. Tiếp tục?",defLive:"(mặc định: 3 bước nghỉ × 60 s)",q_hold:"Gửi Tạm dừng cho kênh {ch}?",q_resume:"Gửi Tiếp tục cho kênh {ch}?",q_jump:"Nhảy kênh {ch} tới bước {st}? (chỉ khi quy trình đang chạy/tạm dừng)",q_stop:"Gửi Stop cho kênh {ch}?",q_clear:"Gửi xoá lỗi cho kênh {ch}?",
 ls_Charge:"Sạc",ls_Discharge:"Xả",ls_Shelve:"Nghỉ",ls_Protect:"Bảo vệ",ls_Pause:"Tạm dừng",ls_Stop:"Dừng",ls_Complete:"Hoàn tất",ls_ErrRestart:"Lỗi/khởi động lại",ls_InQueue:"Hàng đợi",ls_Disconnect:"Mất kết nối",
 cab_t:"Tủ nguồn (đọc trực tiếp)",cab_read:"Đọc từ tủ",cab_hint:"Bấm để đọc module và lịch sử cảnh báo qua cổng chỉ-đọc 10004.",fw:"Phiên bản firmware",dcmod:"Module DC",acmod:"Module AC",comm:"Truyền thông",work:"Trạng thái",vbus:"V bus",vbat:"V pin",vport:"V cổng",curA:"Dòng (A)",temp:"T (°C)",
 ws_0:"sẵn sàng",ws_15:"đang khởi động",ws_m2:"tắt",c_ok:"tốt",c_bad:"lỗi",hist:"Lịch sử cảnh báo của tủ (40 bản ghi mới nhất)",h_who:"Nguồn",h_code:"Mã A / B (≈ tên suy ra, chưa kiểm chứng)",h_from:"Từ",h_to:"Đến",h_open:"còn hiệu lực",clockNote:"Giờ trong bảng là đồng hồ của tủ (đang ở năm 2000, trạm không đồng bộ giờ).",
 e_live_off:"Chưa nối tủ thật.",e_bad_op:"Thao tác không hỗ trợ.",liveRun:"Lần chạy thật trên tủ được ghi vào Lịch sử kèm model và mã sản xuất.",
 m_mdl:"Model pack",m_set:"Cài đặt",set_t:"Cài đặt trạm",set_s:"Thông tin khách hàng, nhà cung cấp và trạm — in ở đầu mọi báo cáo.",cust:"Khách hàng",vend:"Nhà cung cấp thiết bị",f_name:"Tên công ty",f_addr:"Địa chỉ",f_phone:"Điện thoại",f_email:"Email",f_web:"Website",f_contact:"Người liên hệ",
 stn:"Trạm",f_plant:"Nhà máy",f_line:"Dây chuyền",f_station:"Tên trạm",reqBc:"Bắt buộc nhập mã sản xuất (mã vạch) trước khi Start trên tủ thật",sw:"Phần mềm",ver:"Phiên bản",datadir:"Thư mục dữ liệu",needAdm:"Chỉ tài khoản Quản trị sửa được.",
 mdl_t:"Model pack",mdl_s:"Mỗi model gắn một quy trình test và một mẫu mã sản xuất. Thêm pack mới: soạn quy trình ở trang Quy trình, rồi thêm model ở đây.",pn:"Mẫu mã sản xuất",pnHint:"khớp đúng, hoặc tiền tố kết thúc bằng * (ví dụ ABC123*); nhiều mã cách nhau bằng ;",addmdl:"Thêm / sửa model",nomdl:"Chưa có model nào.",edit:"sửa",confirmMdlDel:"Xoá model",toFlow:"Soạn quy trình mới →",noflowSel:"(chưa gắn quy trình)",
 pnrep:"Báo cáo theo mã sản xuất",pnrep_t:"BÁO CÁO TEST PACK",run_t:"PHIẾU KẾT QUẢ LẦN CHẠY",prodno:"Mã sản xuất",verdict:"Kết luận",runsOf:"Các lần chạy",norun:"Không có lần chạy nào với mã này.",printed:"In lúc",detail2:"chi tiết",sign_op:"Người vận hành",sign_qc:"Kiểm tra / QC",sign_cu:"Đại diện khách hàng",lastRule:"Kết luận lấy theo lần chạy đã kết thúc gần nhất.",autoMdl:"— tự nhận theo mã —",src:"Nguồn",src_live:"tủ thật",src_sim:"mô phỏng",src_replay:"phát lại khung CAN đã ghi",
 e_need_barcode:"Cần nhập mã sản xuất (mã vạch) trước khi Start.",e_no_model:"Không có model này.",e_bad_model:"Tên model không hợp lệ.",
 crit:"Tiêu chí Đạt/Không đạt",crit_t:"Tiêu chí nghiệm thu — số đo đối chiếu giới hạn",crit_run:"Lần chạy gần nhất:",up_t:"Phiên bản phần mềm",up_cur:"Đang chạy",up_branch:"Nhánh",up_check:"Kiểm bản mới",up_wait:"Đang kiểm…",up_new:"Có bản mới",up_none:"Đang ở bản mới nhất.",up_apply:"Cập nhật mã nguồn",up_commit:"commit",up_dirtyNote:"Mã nguồn có thay đổi chưa commit — nút Cập nhật bị khoá.",up_busyNote:"Đang có lần chạy — cập nhật khi tủ rảnh.",up_done:"Đã cập nhật mã nguồn. Hãy build lại (bản rig) và khởi động lại console để áp dụng.",up_norepo:"Chưa cấu hình kho mã nguồn (--repo) — không kiểm được bản mới.",up_fail:"Cập nhật lỗi",e_busy_run:"Đang có lần chạy — cập nhật khi tủ rảnh.",e_repo_dirty:"Mã nguồn có thay đổi chưa commit.",e_no_repo:"Chưa cấu hình kho mã nguồn.",fullrep:"Báo cáo đầy đủ",e_no_profile:"Model chưa khai hồ sơ giới hạn (Profile).",e_no_model_flow:"Model chưa gắn quy trình.",e_no_tool:"Không tìm thấy công cụ báo cáo trong kho mã.",e_report_failed:"Tạo báo cáo đầy đủ lỗi (kiểm python và hồ sơ).",cm_lim:"Giới hạn",cm_meas:"Đo được",cm_res:"Kết quả",cl_soc:"SOC cuối",cl_vmin:"Áp thấp nhất",cl_vmax:"Áp cao nhất",cl_tmax:"Nhiệt cao nhất",st_pass:"Đạt",st_fail:"Không đạt",st_skip:"Chưa xét",crit_none:"Model không đặt tiêu chí Đạt/Không đạt.",critHint:"Để trống = không xét. SOC cuối chỉ xét được khi có SOC từ BMS.",c_soc:"SOC cuối (%)",c_v:"Áp pack (V)",c_t:"Nhiệt tối đa (°C)",min:"từ",max:"đến",appr:"Duyệt",ap_approved:"đã duyệt",ap_none:"chưa duyệt",ap_stale:"quy trình đã sửa — duyệt lại",approve:"duyệt",why:"Lý do",
 reqAp:"Chạy tủ thật theo model: chỉ cho chạy quy trình của model đã được Quản trị duyệt",backup:"Sao lưu dữ liệu",backupHint:"Nén quy trình, model, cài đặt, lịch sử chạy và nhật ký thành một file zip trên máy này. Không kèm tài khoản và mật khẩu.",backupDone:"Đã sao lưu {n} file vào",
 e_not_approved:"Quy trình của model này chưa được duyệt (hoặc đã sửa sau khi duyệt). Quản trị duyệt ở trang Model pack.",e_flow_mismatch:"Quy trình đang chọn khác quy trình gắn với model.",e_pack_need_model:"Quy trình có sạc/xả chỉ chạy theo model: chọn model hoặc nhập mã sản xuất khớp mẫu mã của model.",e_pack_not_configured:"Model này chưa được cấu hình chạy có pack (mục PackRun trong settings.json của trạm).",e_pack_channel:"Kênh này chưa được phép chạy có pack (PackRunChannels trong settings.json).",e_pack_no_pause:"Chạy có pack không dùng \"tạm dừng ngay sau Start\".",e_rig_busy:"Đang có một lần chạy có pack khác.",
 lv_hw:"Đã chạy trên phần cứng",lv_sim:"Mới mô phỏng / selftest",lv_wait:"Chờ đặc tả hoặc thiết bị",lv_todo:"Chưa làm",area:"Mảng",item:"Hạng mục",level:"Mức",err:"Lỗi"},
en:{_n:"English",sub:"A9 pack test station",
 m_over:"Overview",m_chan:"Channels",m_flow:"Test flows",m_his:"History",m_dev:"Devices",m_wiz:"Commissioning",m_stat:"Software status",m_acc:"Account",
 login:"Sign in",logout:"Sign out",user:"User name",pass:"Password",pass2:"Repeat password",login_s:"Sign in to use the console.",
 setup_t:"Create the administrator account",setup_s:"First run: there are no users yet. Choose a name and password for the first administrator (at least 8 characters; only a hash is stored).",create:"Create account",mismatch:"The two passwords differ.",
 r_Viewer:"Viewer",r_Operator:"Operator",r_Admin:"Admin",roleNote:"Viewer: read every page · Operator: run simulations, save flows, check devices · Admin: also manage users and read the audit log.",
 needOp:"Viewer account: cannot run or save.",acc_t:"Account",acc_s:"Your account, users and the audit log.",mypass:"Change password",oldpass:"Current password",newpass:"New password (≥ 8 characters)",change:"Change",changed:"Password changed.",
 authOff:"The console runs with --no-auth: no sign-in, every user of this PC has Admin rights.",users:"Users",adduser:"Add / edit user",passOpt:"Password (empty = keep when editing)",apply:"Save user",audit:"Audit log (latest 200 lines)",when:"When",who:"Who",action:"Action",detail:"Detail",confirmDel:"Delete",
 e_login_required:"Sign-in required.",e_forbidden:"This account lacks permission.",e_bad_login:"Wrong name or password.",e_locked:"5 wrong attempts — try again in 60 seconds.",e_weak_pass:"Password needs at least 8 characters.",e_bad_user:"Name: letters, digits, . _ - only (max 32).",
 e_bad_role:"Invalid role.",e_last_admin:"At least one admin account must remain.",e_self_delete:"You cannot delete the account you are signed in with.",e_no_user:"No such user.",e_bad_old_pass:"Current password is wrong.",e_setup_done:"An account already exists — please sign in.",
 e_bad_channel:"Channel must be 1 to 4.",e_channel_busy:"Channel is running.",e_no_run:"No such run.",e_no_flow:"No such flow.",e_no_route:"No such route.",e_auth_off:"Sign-in is disabled.",
 simBanner:"PC SIMULATION — this console does not drive hardware. Real energy commands only run through the --rig-* commands with E-STOP.",
 over_t:"Station overview",over_s:"4 channels and peripherals",chan_t:"Channels — simulated run",chan_s:"Pick a flow and run it on a 52 Ah battery model; results go to History.",
 flow_t:"Test flow editor",flow_s:"Steps, setpoints and cutoffs. One cutoff per line: Type >=/<= value Action (Next / Stop / JumpTo n).",
 his_t:"Run history",his_s:"Click a row for chart, anomalies and report.",dev_t:"Devices",dev_s:"Read-only connectivity checks (TCP, *IDN?). Never opens the DO card or sends CAN.",
 wiz_t:"Station commissioning",wiz_s:"Rig bring-up checklist. The self-test here runs on mock devices.",stat_t:"Software status",stat_s:"How far each part has been verified.",
 ch:"Channel",status:"Status",step:"Step",flow:"Flow",model:"Model",barcode:"Barcode",run:"Run simulation",stop:"Stop",def:"(default: CC 52 A to SOC 31 % → rest)",
 elapsed:"Time (simulated)",viewres:"View result →",stepOf:"Step",newflow:"New",delflow:"Delete flow",dup:"duplicate",unit:"Unit",cutErr:"Bad cutoff line in step",confirmFlowDel:"Delete saved flow",
 filter:"Filter by model, flow, barcode…",all:"All",shown:"shown",dl:"Download CSV",print:"Print report",info:"Run details",runid:"Run id",started:"Started",ended:"Ended",steps:"Per step",avgI:"Avg current (A)",tmax:"T max (°C)",cap:"Capacity (Ah)",legend:"Vertical lines = step changes. Each trace is scaled to its own range.",
 probe:"Check connections",probeWarn:"Only check when NO hardware session (--rig-*) is running: opening TCP to the CANET may take over that session's connection. Continue?",devHint:"The console does not probe when the page opens. Press the button to check; results are kept until the next check.",never:"never checked",
 dr_canet12:"CAN to BMS channels 1–2",dr_canet34:"CAN to BMS channels 3–4",dr_crash:"crash signal (4.17 Hz)",dr_cab:"HV power cabinet + realtime",dr_estop:"emergency stop (TX-RX echo)",dr_th:"ambient temperature/humidity",dr_do:"relays C1/R1/BMS+/KL15",
 dn_unchecked:"not checked",dn_ports:"{a}",dn_idn:"{a}",dn_noidn:"no answer to *IDN?",dn_tcp_ok:"port {a} accepts a connection (auto-check, no *IDN?)",dn_tcp_fail:"port {a} refuses the connection",dn_cab_ok:"command port reachable",dn_cab_fail:"not reachable (cabinet off or Ethernet 2 cable down)",dn_com_estop:"port {a} present — read the button state with --estop-check",dn_com_ok:"port {a} present",dn_com_missing:"{a} not found",dn_no_serial:"this build has no serial support",dn_do_skip:"not checked here: opening the card writes DO. Use --rig-io.",
 s_Idle:"Idle",s_Running:"Running",s_Pass:"Pass",s_Fail:"Fail",s_Stopped:"Stopped",
 name:"Name",mode:"Mode",sp:"Setpoint (A / V / W · Loop: from step)",volt:"CV voltage (V) · Loop: count",cut:"Cutoffs",add:"+ Add step",save:"Save",load:"Load",val:"Dry-run",fname:"Flow name",json:"JSON",result:"Dry-run result",saved:"Saved",del:"del",
 time:"Started",res:"Result",samples:"Samples",none:"No runs yet. Go to Channels to run a simulation.",anom:"Anomalies",noanom:"No anomalies detected.",report:"Report",back:"← List",csv:"Sample file",
 dname:"Device",addr:"Address",role:"Role",state:"Check result",refresh:"Check again",reach:"Reachable",unreach:"Not reachable",nocheck:"Not checked",checked:"Checked at",
 selftest:"Run self-test (mock)",done:"done",note:"note…",saveprog:"Save progress",loadprog:"Load progress",
 w1:"Device self-test",w1d:"Check E-STOP / DO / CAN / guard before running.",w2:"E-STOP",w2d:"Press E-STOP → all 32 DO go to 0. Release + ARM → writes allowed.",
 w3:"Relays / DO",w3d:"Close BMS+ / KL15 on the right channel, measure 12 V at the BMS connector; release → 0.",w4:"BMS connection",w4d:"Crash → BMS+ → 1.5 s → KL15 → rest-bus; BMS must send status frame 0x215.",
 w5:"Start sequence",w5d:"Insulation → R1 discharge → C1 precharge → HV On → load recipe → start.",w6:"Confirm driver reference points",w6d:"CANET frame, start command, step parameters, SOC cutoff, DWST5 register map.",
 liveBanner:"LIVE — cabinet {ip}. Commands go through E-STOP and are accepted from this PC only. REST-only flows go straight to the cabinet. Flows with charge/discharge run the PACK sequence (BMS, insulation, HV, OCV) — needs an approved model, a serial number and a model configured for pack runs.",live_t:"Real cabinet",sim_t:"PC simulation",pauseAfter:"pause right after Start",alarm:"Alarms",limit:"Cabinet limits",conn_ok:"connected",conn_no:"DISCONNECTED",conn_rig:"the pack run holds the cabinet link",rt:"realtime",
 b_start:"Start",b_hold:"Pause",b_resume:"Continue",b_jump:"Jump to step",b_stop:"Stop",b_clear:"Clear fault",yes:"Confirm",no:"Cancel",sending:"sending…",oplog:"Latest command log",
 rig_lock:"A pack run holds the cabinet — stop it with Stop this run on the Overview page",q_start:"Start channel {ch} · model «{md}» · number «{bc}» · flow «{fl}». Rest-only flow: load steps then Start, no automatic Stop. Flow with charge/discharge: runs the pack sequence and stops by itself. Continue?",defLive:"(default: 3 rest steps × 60 s)",q_hold:"Send Pause to channel {ch}?",q_resume:"Send Continue to channel {ch}?",q_jump:"Jump channel {ch} to step {st}? (only while the flow is running/paused)",q_stop:"Send Stop to channel {ch}?",q_clear:"Send clear-fault to channel {ch}?",
 ls_Charge:"Charge",ls_Discharge:"Discharge",ls_Shelve:"Rest",ls_Protect:"Protect",ls_Pause:"Paused",ls_Stop:"Stopped",ls_Complete:"Complete",ls_ErrRestart:"Error/restart",ls_InQueue:"Queued",ls_Disconnect:"Disconnected",
 cab_t:"Power cabinet (live read)",cab_read:"Read from cabinet",cab_hint:"Press to read modules and the alarm history over the read-only port 10004.",fw:"Firmware versions",dcmod:"DC modules",acmod:"AC modules",comm:"Comms",work:"State",vbus:"Bus V",vbat:"Battery V",vport:"Port V",curA:"Current (A)",temp:"T (°C)",
 ws_0:"ready",ws_15:"starting",ws_m2:"off",c_ok:"ok",c_bad:"fault",hist:"Cabinet alarm history (latest 40 records)",h_who:"Source",h_code:"Code A / B (≈ inferred name, unverified)",h_from:"From",h_to:"To",h_open:"still active",clockNote:"Times are the cabinet's own clock (currently in year 2000; this station does not sync time).",
 e_live_off:"Real cabinet not connected.",e_bad_op:"Unsupported operation.",liveRun:"Real runs on the cabinet are recorded in History with model and production number.",
 m_mdl:"Pack models",m_set:"Settings",set_t:"Station settings",set_s:"Customer, supplier and station details — printed at the top of every report.",cust:"Customer",vend:"Equipment supplier",f_name:"Company name",f_addr:"Address",f_phone:"Phone",f_email:"Email",f_web:"Website",f_contact:"Contact person",
 stn:"Station",f_plant:"Plant",f_line:"Line",f_station:"Station name",reqBc:"Require a production number (barcode) before Start on the real cabinet",sw:"Software",ver:"Version",datadir:"Data folder",needAdm:"Only an Admin account can edit.",
 mdl_t:"Pack models",mdl_s:"Each model has one test flow and one production-number pattern. New pack: write its flow on the Test flows page, then add the model here.",pn:"Production-number pattern",pnHint:"exact match, or a prefix ending in * (e.g. ABC123*); separate several codes with ;",addmdl:"Add / edit model",nomdl:"No models yet.",edit:"edit",confirmMdlDel:"Delete model",toFlow:"Write a new flow →",noflowSel:"(no flow assigned)",
 pnrep:"Report by production number",pnrep_t:"PACK TEST REPORT",run_t:"RUN RESULT SHEET",prodno:"Production number",verdict:"Verdict",runsOf:"Runs",norun:"No runs with this number.",printed:"Printed",detail2:"details",sign_op:"Operator",sign_qc:"Inspection / QC",sign_cu:"Customer representative",lastRule:"The verdict is that of the latest finished run.",autoMdl:"— detect from number —",src:"Source",src_live:"real cabinet",src_sim:"simulation",src_replay:"replay of recorded CAN frames",
 e_need_barcode:"Enter the production number (barcode) before Start.",e_no_model:"No such model.",e_bad_model:"Invalid model name.",
 crit:"Pass/fail criteria",crit_t:"Acceptance criteria — measured vs limit",crit_run:"Latest run:",up_t:"Software version",up_cur:"Running",up_branch:"Branch",up_check:"Check for update",up_wait:"Checking…",up_new:"Update available",up_none:"On the latest version.",up_apply:"Update source",up_commit:"commits",up_dirtyNote:"Source has uncommitted changes — Update is disabled.",up_busyNote:"A run is in progress — update when the cabinet is idle.",up_done:"Source updated. Rebuild (rig) and restart the console to apply.",up_norepo:"No source repo configured (--repo) — cannot check for updates.",up_fail:"Update failed",e_busy_run:"A run is in progress — update when idle.",e_repo_dirty:"Source has uncommitted changes.",e_no_repo:"No source repo configured.",fullrep:"Full report",e_no_profile:"Model has no limits profile set.",e_no_model_flow:"Model has no flow.",e_no_tool:"Report tool not found in the repo.",e_report_failed:"Full report failed (check python and profile).",cm_lim:"Limit",cm_meas:"Measured",cm_res:"Result",cl_soc:"Final SOC",cl_vmin:"Lowest voltage",cl_vmax:"Highest voltage",cl_tmax:"Max temperature",st_pass:"Pass",st_fail:"Fail",st_skip:"Not checked",crit_none:"The model sets no pass/fail criteria.",critHint:"Empty = not checked. Final SOC can only be checked when the BMS reports SOC.",c_soc:"Final SOC (%)",c_v:"Pack voltage (V)",c_t:"Max temperature (°C)",min:"from",max:"to",appr:"Approval",ap_approved:"approved",ap_none:"not approved",ap_stale:"flow edited — approve again",approve:"approve",why:"Reason",
 reqAp:"Real-cabinet runs by model: only the model's flow, approved by an Admin, may run",backup:"Back up data",backupHint:"Zips flows, models, settings, run history and the audit log into one file on this PC. Accounts and passwords are not included.",backupDone:"Backed up {n} files to",
 e_not_approved:"This model's flow is not approved (or was edited after approval). An Admin approves it on the Pack models page.",e_flow_mismatch:"The selected flow differs from the model's flow.",e_pack_need_model:"Flows with charge/discharge run by model only: pick a model or enter a serial number matching the model pattern.",e_pack_not_configured:"This model is not configured for pack runs (PackRun in the station settings.json).",e_pack_channel:"This channel is not allowed for pack runs (PackRunChannels in settings.json).",e_pack_no_pause:"Pack runs do not use \"pause right after Start\".",e_rig_busy:"Another pack run is in progress.",
 lv_hw:"Run on real hardware",lv_sim:"Simulation / self-test only",lv_wait:"Waiting for spec or device",lv_todo:"Not done",area:"Area",item:"Item",level:"Level",err:"Error"}};
let lang=new URLSearchParams(location.search).get('lang')||(()=>{try{return localStorage.getItem('lang')}catch(e){return null}})()||'vi'; if(!L[lang])lang='vi';
const CAB='A9', chn=n=>CAB+'-'+n;   /* tên tủ + kênh: A9-1…A9-4 */
const t=k=>(L[lang][k]??L.vi[k]??k), $=s=>document.querySelector(s), esc=s=>String(s??'').replace(/[&<>"]/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c]));
const PAGES=['over','chan','flow','mdl','his','dev','wiz','stat','set','acc']; let page=(location.hash||'#over').slice(1); if(!PAGES.includes(page))page='over';
let tok=null;try{tok=sessionStorage.getItem('rbtok')}catch(e){} const setTok=v=>{tok=v;try{v?sessionStorage.setItem('rbtok',v):sessionStorage.removeItem('rbtok')}catch(e){}};
let me={auth:false,user:'local',role:'Admin'},authed=false; const RANK={Viewer:0,Operator:1,Admin:2}, can=r=>(RANK[me.role]??-1)>=RANK[r];
const em=c=>L[lang]['e_'+c]??L.vi['e_'+c]??String(c);
let timer=null; const raw=(p,o={})=>fetch(p,Object.assign({},o,{headers:Object.assign({},o.headers,tok?{Authorization:'Bearer '+tok}:{})}));
const api=async(p,o)=>{const r=await raw(p,o);if(r.status===401&&authed){authed=false;setTok(null);boot();throw new Error(em('login_required'))}
 const x=await r.json().catch(()=>({error:'bad json'}));if(!r.ok)throw new Error(em(x.error||r.status));return x};
const post=(p,b)=>api(p,{method:'POST',body:typeof b==='string'?b:JSON.stringify(b)});
/* ghi chú do máy chủ sinh bằng tiếng Việt -> dịch theo mẫu khi xem tiếng Anh */
const NT=[[/^bước (\d+)\/(\d+) '(.*)' (\w+)$/,"step $1/$2 '$3' $4"],[/^bước (\d+) '(.*)' cắt → hoàn tất$/,"step $1 '$2' cut off → complete"],[/^hết bước → hoàn tất$/,"no more steps → complete"],
 [/^VƯỢT tổng (\d+)s — DỪNG an toàn$/,"total time limit $1 s exceeded — safe stop"],[/^bước (\d+) '(.*)' VƯỢT (\d+)s \(cutoff không đạt\) — DỪNG an toàn$/,"step $1 '$2' exceeded $3 s (cutoff not reached) — safe stop"],
 [/^SOC đứng khi sạc \(Δ=(.*)% suốt (\d+) mẫu\) — nghi BMS\/đấu nối$/,"SOC stalled while charging (Δ=$1% over $2 samples) — suspect BMS/wiring"],[/^nhiệt tăng (.*)°C giữa 2 mẫu — nghi quá nhiệt$/,"temperature rose $1°C between 2 samples — suspect overheating"],
 [/^áp tụt (.*)V khi sạc — nghi mất kết nối$/,"voltage dropped $1 V while charging — suspect lost connection"],[/^đọc được, tín hiệu=đóng \((.*)\)$/,"readable, signal=closed ($1)"],[/^đọc được, tín hiệu=MẤT \((.*)\)$/,"readable, signal=LOST ($1)"],[/^(\d+) ngõ ra$/,"$1 outputs"]];
const tn=x=>{x=String(x??'');if(lang==='vi')return x;for(const[r,o]of NT)if(r.test(x))return x.replace(r,o);return x};
const hms=x=>{x=Math.round(x||0);const h=Math.floor(x/3600),m=Math.floor(x%3600/60),c=x%60;return h+':'+String(m).padStart(2,'0')+':'+String(c).padStart(2,'0')};
function nav(){$('#brandsub').textContent=t('sub');$('#menu').innerHTML=authed?PAGES.map(p=>`<a data-p="${p}" class="${p===page?'sel':''}">${t('m_'+p)}</a>`).join(''):'';
 document.querySelectorAll('#menu a').forEach(a=>a.onclick=()=>go(a.dataset.p));
 $('#usr').innerHTML=authed?`<b>${esc(me.user)}</b><span class="tag ${me.role==='Admin'?'warn':me.role==='Operator'?'run':''}">${t('r_'+me.role)}</span>${me.auth?` <a class=lnk id=lo>${t('logout')}</a>`:''}`:'';
 if($('#lo'))$('#lo').onclick=async()=>{try{await post('/api/logout','{}')}catch(e){}setTok(null);boot()};
 $('#lang').innerHTML=Object.keys(L).map(c=>`<button data-l="${c}" class="${c===lang?'sel':''}">${L[c]._n}</button>`).join('');
 document.querySelectorAll('#lang button').forEach(b=>b.onclick=()=>{lang=b.dataset.l;try{localStorage.setItem('lang',lang)}catch(e){}document.documentElement.lang=lang;nav();authed?render():gate()});}
function go(p){page=p;location.hash=p;hisSel=null;nav();render()}
/* ── cổng: tạo admin lần đầu / đăng nhập ── */
function gate(){clearInterval(timer);timer=null;const su=me.setup;
 $('#main').innerHTML=`<div class="card login"><h1>${su?t('setup_t'):'RB Pack Tester'}</h1><p class=sub>${su?t('setup_s'):t('login_s')}</p><form id=lf>
  <label>${t('user')}<input id=lu autocomplete=username required></label><label>${t('pass')}<input id=lp type=password autocomplete="${su?'new-password':'current-password'}" required></label>
  ${su?`<label>${t('pass2')}<input id=lp2 type=password autocomplete=new-password required></label>`:''}<div class=row><button class=pri>${su?t('create'):t('login')}</button><span id=lm class=bad></span></div></form></div>`;
 $('#lu').focus();$('#lf').onsubmit=async ev=>{ev.preventDefault();$('#lm').textContent='';if(su&&$('#lp').value!==$('#lp2').value){$('#lm').textContent=t('mismatch');return}
  try{const r=await raw(su?'/api/setup':'/api/login',{method:'POST',body:JSON.stringify({user:$('#lu').value.trim(),pass:$('#lp').value})}),x=await r.json();
   if(!r.ok){$('#lm').textContent=em(x.error);if(x.error==='setup_done')boot();return}setTok(x.token);boot()}catch(e){$('#lm').textContent=t('err')+': '+e.message}}}
async function boot(){clearInterval(timer);timer=null;try{const r=await raw('/api/me');me=await r.json()}catch(e){$('#main').innerHTML=`<p class=bad>${t('err')}: ${esc(e.message)}</p>`;return}
 authed=!me.auth||!!me.user;nav();authed?render():gate()}
function head(k){return `<h1>${t(k+'_t')}</h1><p class=sub>${t(k+'_s')}</p>`}
function render(){clearInterval(timer);timer=null;({over:pOver,chan:pChan,flow:pFlow,mdl:pMdl,his:pHis,dev:pDev,wiz:pWiz,stat:pStat,set:pSet,acc:pAcc})[page]()}
function spark(a,col,w=220,h=42){if(!a||a.length<2)return'';const mn=Math.min(...a),mx=Math.max(...a),rg=mx-mn||1;
 return `<svg viewBox="0 0 ${w} ${h}" width=100% height=${h} preserveAspectRatio=none><polyline fill=none stroke="${col}" stroke-width=1.6 points="${a.map((v,i)=>`${(i/(a.length-1)*w).toFixed(1)},${(h-2-(v-mn)/rg*(h-4)).toFixed(1)}`).join(' ')}"/></svg>`}
const resTag=r=>{const k={pass:'Pass',fail:'Fail',stopped:'Stopped',running:'Running'}[String(r||'').toLowerCase()];return k?stTag(k):esc(r)};
const stTag=s=>`<span class="tag ${s==='Running'?'run':s==='Pass'?'ok':s==='Fail'?'bad':s==='Stopped'?'warn':''}">${t('s_'+s)}</span>`;

/* ── đầu phiếu: nhà cung cấp + khách hàng + trạm (lấy từ Cài đặt) ── */
let SET=null;const setGet=async()=>{try{SET=await api('/api/settings')}catch(e){}return SET};
const party=(p,k)=>p&&(p.Name||p.Address||p.Phone||p.Email)?`<div><small class=mut>${t(k)}</small><div><b>${esc(p.Name)}</b></div><div>${esc(p.Address)}</div><div class=mut>${[p.Contact,p.Phone,p.Email,p.Website].filter(Boolean).map(esc).join(' · ')}</div></div>`:'';
const rhead=()=>{const s=SET&&SET.settings;if(!s)return'';const a=party(s.Vendor,'vend'),b=party(s.Customer,'cust'),c=[s.Plant,s.Line,s.Station].filter(Boolean).map(esc).join(' · ');
 return a||b||c?`<div class="card rhead"><div class=two>${a||'<div></div>'}${b||'<div></div>'}</div>${c?`<div class=mut style="margin-top:6px">${t('stn')}: ${c}</div>`:''}</div>`:''};
const signs=()=>`<div class=signs><div>${t('sign_op')}</div><div>${t('sign_qc')}</div><div>${t('sign_cu')}</div></div>`;

/* ── Cài đặt ── */
async function pSet(){const adm=can('Admin');await setGet();const s=(SET&&SET.settings)||{},dis=adm?'':'disabled';
 const F=[['Name','f_name'],['Address','f_addr'],['Contact','f_contact'],['Phone','f_phone'],['Email','f_email'],['Website','f_web']];
 const blk=(k,title)=>`<div class=card><h3>${t(title)}</h3>${F.map(([f,l])=>`<label class=fl>${t(l)}<input data-s="${k}.${f}" value="${esc((s[k]||{})[f]||'')}" ${dis}></label>`).join('')}</div>`;
 $('#main').innerHTML=head('set')+(adm?'':`<p class=mut>${t('needAdm')}</p>`)+`<div class=two>${blk('Customer','cust')}${blk('Vendor','vend')}</div>
  <div class=two style="margin-top:14px"><div class=card><h3>${t('stn')}</h3>${[['Plant','f_plant'],['Line','f_line'],['Station','f_station']].map(([f,l])=>`<label class=fl>${t(l)}<input data-s="${f}" value="${esc(s[f]||'')}" ${dis}></label>`).join('')}
   <label><input type=checkbox id=rb ${s.RequireBarcode!==false?'checked':''} ${dis}> ${t('reqBc')}</label><br><label><input type=checkbox id=ra ${s.RequireApproval!==false?'checked':''} ${dis}> ${t('reqAp')}</label></div>
  <div class=card><h3>${t('sw')}</h3><div class=kv><span>${t('ver')}</span><span>${esc(SET?SET.version:'—')}</span><span>${t('datadir')}</span><span>${esc(SET?SET.dataDir:'—')}</span></div><p class=mut style="margin:12px 0 6px">${t('backupHint')}</p><div class=row><button id=bkp ${dis}>${t('backup')}</button></div><div id=bkm class=mut style="overflow-wrap:anywhere"></div></div></div>
  <div class=row style="margin-top:14px"><button id=ss class=pri ${dis}>${t('save')}</button><span id=sm class=mut></span></div><div class=card style="margin-top:18px" id=wmsc></div>`;wmsCard(adm);
 $('#bkp').onclick=async()=>{$('#bkm').textContent='…';try{const r=await post('/api/backup','{}');$('#bkm').className='ok';$('#bkm').textContent=t('backupDone').replace('{n}',r.files)+' '+r.path}catch(e){$('#bkm').className='bad';$('#bkm').textContent=e.message}};
 $('#ss').onclick=async()=>{const o={Customer:{},Vendor:{},RequireBarcode:$('#rb').checked,RequireApproval:$('#ra').checked};document.querySelectorAll('[data-s]').forEach(i=>{const k=i.dataset.s.split('.');if(k.length===2)o[k[0]][k[1]]=i.value;else o[k[0]]=i.value});
  try{await post('/api/settings',o);$('#sm').className='ok';$('#sm').textContent=t('saved');await setGet()}catch(e){$('#sm').className='bad';$('#sm').textContent=e.message}}}

/* ── Cài đặt → Kết nối WMS (hợp đồng e09: RB-WMS gọi vào trạm) ── */
async function wmsCard(adm){const en=lang==='en',box=$('#wmsc');if(!box)return;let w;try{w=await api('/api/wms')}catch(e){box.innerHTML=`<h3>${en?'WMS connection':'Kết nối WMS'}</h3><p class=bad>${esc(e.message)}</p>`;return}
 const c=w.cfg,dis=adm?'':'disabled',bins=n=>Object.entries(c.BinMap||{}).filter(([b,ch])=>ch===n).map(([b])=>b).join(', ');
 const stTxt={listening:en?'listening':'đang nghe',starting:en?'starting':'đang mở',error:en?'could not open the port':'không mở được cổng',off:en?'off':'đang tắt',sim:en?'simulation console: the port is opened only when the console is connected to the real cabinet':'console mô phỏng: cổng chỉ mở khi console nối tủ thật'}[w.state]||w.state;
 const src={settings:en?'saved on this page':'đã lưu trên trang này',args:en?'from the start-up command line (not yet saved here)':'lấy từ dòng lệnh khởi động (chưa lưu ở đây)',default:en?'not declared yet':'chưa khai báo'}[w.source];
 const ips=[{ip:'localhost',name:en?'this PC only':'chỉ máy này'}].concat(w.ips||[]);if(!ips.some(x=>x.ip===c.Bind))ips.push({ip:c.Bind,name:en?'not present on this PC now':'hiện không có trên máy'});
 box.innerHTML=`<h3>${en?'WMS connection':'Kết nối WMS'}</h3><p class=mut style="margin:0 0 8px">${en?'RB-WMS calls this station (HTTP): POST /jobs, GET /jobs/{id}, GET /jobs/{id}/result. Each job names a bin; the table below says which channel a bin belongs to. A job starts a REAL run on the cabinet.':'RB-WMS gọi vào trạm này (HTTP): POST /jobs, GET /jobs/{id}, GET /jobs/{id}/result. Mỗi job nêu một bin; bảng dưới cho biết bin thuộc kênh nào. Một job là một lần chạy THẬT trên tủ.'}</p>
  <div class=kv style="margin-bottom:10px"><span>${en?'State':'Trạng thái'}</span><span class="${w.state==='listening'?'ok':w.state==='error'?'bad':''}">${esc(stTxt)}${w.state==='listening'?` — http://${esc(c.Bind)}:${c.Port}`:''}${w.error?' — '+esc(w.error):''}</span>
   <span>${en?'Configuration':'Cấu hình'}</span><span>${esc(src)}</span>
   <span>${en?'Calls received':'Số lượt gọi đã nhận'}</span><span>${w.stats.requests}${w.stats.lastAt?` · ${en?'last':'gần nhất'} ${esc(w.stats.lastAt)} ${en?'from':'từ'} ${esc(w.stats.lastFrom)} · ${esc(w.stats.lastPath)}`:''}</span></div>
  <label><input type=checkbox id=we ${c.Enabled?'checked':''} ${dis}> ${en?'Accept jobs from RB-WMS':'Nhận job từ RB-WMS'}</label>
  <div class=two style="margin-top:8px"><div><label class=fl>${en?'Address of this PC that WMS calls':'Địa chỉ của máy trạm mà WMS gọi tới'}<select id=wb ${dis}>${ips.map(x=>`<option value="${esc(x.ip)}" ${x.ip===c.Bind?'selected':''}>${esc(x.ip)} — ${esc(x.name)}</option>`).join('')}</select></label>
    <label class=fl>${en?'Port':'Cổng'}<input id=wp type=number min=1024 max=65535 value="${c.Port}" ${dis}></label>
    <label class=fl>${en?'Access key (X-API-Key)':'Khoá truy cập (X-API-Key)'} — ${c.keySet?(en?'set':'đang có'):(en?'none':'không dùng')}<input id=wk type=password autocomplete=new-password placeholder="${en?'leave empty = keep as is':'để trống = giữ nguyên'}" ${dis}></label>
    <label class=mut><input type=checkbox id=wkc ${dis}> ${en?'remove the key':'bỏ khoá'}</label></div>
   <div><div class=mut style="margin-bottom:4px">${en?'Bins of each channel (comma-separated, e.g. bin-19)':'Bin của từng kênh (cách nhau bằng dấu phẩy, ví dụ bin-19)'}</div>${[1,2,3,4].map(n=>`<label class=fl>${chn(n)}<input data-wbin=${n} value="${esc(bins(n))}" ${dis}></label>`).join('')}</div></div>
  <p class=mut style="margin:8px 0">${en?'Windows Firewall is not changed from this page: the port must also be allowed there for the WMS machine. Saving re-opens the port at once and clears the list of jobs held in memory; it is refused while a run is in progress.':'Trang này không đổi tường lửa Windows: cổng phải được mở ở đó cho máy WMS. Lưu là mở lại cổng ngay và xoá danh sách job đang nhớ; bị từ chối khi đang có lần chạy.'}</p>
  <div class=row><button id=ws class=pri ${dis}>${en?'Save and apply':'Lưu và áp dụng'}</button><button id=wr>${en?'Refresh':'Làm mới'}</button><span id=wm class=mut></span></div>
  ${w.jobs&&w.jobs.length?`<div class=mut style="margin-top:10px">${en?'Recent jobs (since the port was opened)':'Job gần đây (từ lúc mở cổng)'}</div><div class=tw><table><tr><th>job_id<th>bin<th>${t('ch')}<th>${en?'status':'trạng thái'}<th>${en?'run':'lần chạy'}</tr>${w.jobs.map(j=>`<tr><td>${esc(j.job_id)}<td>${esc(j.bin)}<td>${j.channel?chn(j.channel):'—'}<td>${esc(j.status)}${j.result?' · <b>'+esc(j.result)+'</b>':''}${j.cause?' · '+esc(j.cause):''}${j.error?' · '+esc(j.error):''}<td>${esc(j.run_id||'—')}</tr>`).join('')}</table></div>`:''}`;
 $('#wr').onclick=()=>wmsCard(adm);
 $('#ws').onclick=async()=>{const m=$('#wm'),bm={};let bad='';document.querySelectorAll('[data-wbin]').forEach(i=>i.value.split(',').map(x=>x.trim()).filter(Boolean).forEach(b=>{if(bm[b]&&bm[b]!==+i.dataset.wbin)bad=b;bm[b]=+i.dataset.wbin}));
  if(bad){m.className='bad';m.textContent=(en?'Bin declared on two channels: ':'Bin khai ở hai kênh: ')+bad;return}
  if(!confirm(en?'Save and re-open the WMS port with this configuration?':'Lưu và mở lại cổng WMS theo cấu hình này?'))return;
  const o={Enabled:$('#we').checked,Bind:$('#wb').value,Port:+$('#wp').value,BinMap:bm};if($('#wkc').checked)o.Key='';else if($('#wk').value)o.Key=$('#wk').value;
  const E={wms_busy:en?'A run is in progress — try again when it has finished.':'Đang có lần chạy — thử lại khi xong.',wms_bad_bind:en?'That address is not on this PC.':'Địa chỉ này không có trên máy.',wms_bad_port:en?'Port must be 1024–65535.':'Cổng phải trong khoảng 1024–65535.',wms_bad_bin:en?'Bin names: letters, digits, - _ . only.':'Tên bin chỉ gồm chữ, số, - _ .',wms_bad_channel:en?'Channel must be 1–4.':'Kênh phải từ 1 tới 4.'};
  try{await post('/api/wms',o);m.className='ok';m.textContent=t('saved');setTimeout(()=>wmsCard(adm),900)}catch(e){m.className='bad';m.textContent=E[e.message]||e.message}}}

/* ── Model pack ── */
async function pMdl(){const adm=can('Admin');let flows=[],ms=[];try{flows=await api('/api/flows');ms=await api('/api/models')}catch(e){}
 $('#main').innerHTML=head('mdl')+`<div class=tw><table id=mt></table></div>`+(adm?`<h3 class=sec>${t('addmdl')}</h3><div class=card><form id=mf><div class=row><input id=mn placeholder="${t('model')}" required size=16><input id=mp placeholder="${t('pn')}" title="${t('pnHint')}" size=44><select id=mfl style="width:auto"><option value="">${t('noflowSel')}</option>${flows.map(f=>`<option>${esc(f)}</option>`).join('')}</select></div>
  <div class=row><span class=mut>${t('c_soc')}</span><input id=c1 type=number step=any placeholder="${t('min')}" style="width:80px"><input id=c2 type=number step=any placeholder="${t('max')}" style="width:80px"><span class=mut>${t('c_v')}</span><input id=c3 type=number step=any placeholder="${t('min')}" style="width:80px"><input id=c4 type=number step=any placeholder="${t('max')}" style="width:80px"><span class=mut>${t('c_t')}</span><input id=c5 type=number step=any style="width:80px"></div><div class=mut style="margin:0 0 10px">${t('crit')}: ${t('critHint')}</div>
  <div class=row><input id=mno placeholder="${t('note')}" style="flex:1;min-width:200px"><button class=pri>${t('save')}</button><a class=lnk onclick="go('flow')">${t('toFlow')}</a></div><div class=mut>${t('pn')}: ${t('pnHint')}</div><div id=mm class=mut></div></form></div>`:`<p class=mut>${t('needAdm')}</p>`)+`<div id=mcf class=banner hidden style="margin-top:12px"></div>`;
 const nv=x=>x==null?'':x,rg=(a,b,u)=>a==null&&b==null?'':`${a??'…'}–${b??'…'} ${u}`,crit=m=>[m.SocEndMin!=null||m.SocEndMax!=null?'SOC '+rg(m.SocEndMin,m.SocEndMax,'%'):'',m.PackVMin!=null||m.PackVMax!=null?'V '+rg(m.PackVMin,m.PackVMax,'V'):'',m.TempMax!=null?'T ≤ '+m.TempMax+' °C':''].filter(Boolean).join(' · ')||'—',num=id=>$(id).value===''?null:+$(id).value;
 const draw=()=>{$('#mt').innerHTML=ms.length?`<tr><th>${t('model')} · ${t('pn')}<th>${t('flow')} · ${t('crit')}<th>${t('appr')}</tr>`+ms.map((m,i)=>`<tr style="vertical-align:top"><td><b>${esc(m.Name)}</b><div style="font-family:monospace;font-size:12px;word-break:break-all">${m.PnPattern?m.PnPattern.split(/[;,\s]+/).filter(x=>x).map(esc).join('<br>'):'—'}</div>${m.Note?`<div class=mut style="font-size:12px">${esc(m.Note)}</div>`:''}<td>${m.Flow?esc(m.Flow):`<span class="tag warn">${t('noflowSel')}</span>`}<div class=mut>${crit(m)}</div><td><span class="tag ${m.Approval==='approved'?'ok':m.Approval==='stale'?'bad':'warn'}">${t('ap_'+m.Approval)}</span>${m.Approval==='approved'?`<div class=mut>${esc(m.ApprovedBy)} · ${esc(m.ApprovedAt)}</div>`:''}${adm?`<div style="margin-top:6px;display:flex;gap:6px;flex-wrap:wrap">${m.Flow&&m.Approval!=='approved'?`<button class=pri data-ma=${i}>${t('approve')}</button>`:''}<button data-me=${i}>${t('edit')}</button><button class=danger data-md=${i}>${t('del')}</button></div>`:''}</tr>`).join(''):`<tr><td class=mut>${t('nomdl')}</td></tr>`;
  document.querySelectorAll('[data-me]').forEach(b=>b.onclick=()=>{const m=ms[+b.dataset.me];$('#mn').value=m.Name;$('#mp').value=m.PnPattern||'';$('#mfl').value=m.Flow||'';$('#mno').value=m.Note||'';$('#c1').value=nv(m.SocEndMin);$('#c2').value=nv(m.SocEndMax);$('#c3').value=nv(m.PackVMin);$('#c4').value=nv(m.PackVMax);$('#c5').value=nv(m.TempMax);$('#mn').focus()});
  document.querySelectorAll('[data-ma]').forEach(b=>b.onclick=async()=>{const m=ms[+b.dataset.ma];try{await post('/api/models/approve?name='+encodeURIComponent(m.Name),'{}');ms=await api('/api/models');draw()}catch(e){alert(e.message)}});
  document.querySelectorAll('[data-md]').forEach(b=>b.onclick=()=>{const m=ms[+b.dataset.md],c=$('#mcf');c.hidden=false;c.innerHTML=`<div class=row style="margin:0"><span>${t('confirmMdlDel')} «${esc(m.Name)}»?</span><button class=pri id=my>${t('yes')}</button><button id=mx>${t('no')}</button></div>`;
   $('#mx').onclick=()=>{c.hidden=true};$('#my').onclick=async()=>{c.hidden=true;try{await post('/api/models/delete?name='+encodeURIComponent(m.Name),'{}');ms=await api('/api/models');draw()}catch(e){alert(e.message)}}})};
 draw();if(adm)$('#mf').onsubmit=async ev=>{ev.preventDefault();try{await post('/api/models',{name:$('#mn').value.trim(),pnPattern:$('#mp').value.trim(),flow:$('#mfl').value,note:$('#mno').value,socEndMin:num('#c1'),socEndMax:num('#c2'),packVMin:num('#c3'),packVMax:num('#c4'),tempMax:num('#c5')});ms=await api('/api/models');draw();$('#mf').reset();$('#mm').className='ok';$('#mm').textContent=t('saved')}catch(e){$('#mm').className='bad';$('#mm').textContent=e.message}}}

/* ── Báo cáo theo mã sản xuất ── */
async function pPn(bc){$('#main').innerHTML=`<div class="row noprint"><button id=bk>${t('back')}</button><button id=pr class=pri>${t('print')}</button></div><div id=rd class=mut>…</div>`;
 $('#bk').onclick=()=>{hisSel=null;render()};$('#pr').onclick=()=>print();
 try{const d=await api('/api/report?barcode='+encodeURIComponent(bc));SET=Object.assign(SET||{},{settings:d.settings});const ts=x=>esc((x||'—').replace('T',' ').slice(0,19));$('#rd').className='';
  $('#rd').innerHTML=rhead()+`<h1>${t('pnrep_t')}</h1><p class=sub>${t('printed')}: ${esc(d.printed)}</p><div class=kpis><div class=card><small>${t('prodno')}</small><div class=big>${esc(d.barcode)}</div></div><div class=card><small>${t('model')}</small><div class=big>${esc(d.model||'—')}</div></div>
   <div class=card><small>${t('verdict')}</small><div class=big>${d.verdict?resTag(d.verdict):'—'}</div></div><div class=card><small>${t('runsOf')}</small><div class=big>${d.runs.length}</div></div></div>
  <h3 class=sec>${t('runsOf')}</h3><div class=tw><table><tr><th>#<th>${t('time')}<th>${t('ended')}<th>${t('ch')}<th>${t('model')}<th>${t('flow')}<th>${t('src')}<th>${t('res')}<th class=num>${t('cl_soc')}<th class=num>${t('cl_tmax')}<th>${t('why')}<th class=num>${t('samples')}<th class=noprint></tr>
   ${d.runs.length?d.runs.map((x,i)=>`<tr><td>${i+1}<td>${ts(x.StartIso)}<td>${ts(x.EndIso)}<td>${chn(x.Channel)}<td>${esc(x.Model)}<td>${esc(x.Flow)}<td>${x.Source?t('src_'+x.Source):'—'}<td>${resTag(x.Result)}<td class=num>${x.socEnd!=null?x.socEnd+' %':'—'}<td class=num>${x.tMax!=null?x.tMax+' °C':'—'}<td class=mut>${esc(x.Reasons||'')}<td class=num>${x.samples}<td class=noprint><a class=lnk data-rid="${esc(x.Id)}">${t('detail2')}</a></tr>`).join(''):`<tr><td colspan=13 class=mut>${t('norun')}</td></tr>`}</table></div>
  ${d.criteria&&d.criteria.length?`<h3 class=sec>${t('crit_t')}</h3><p class=mut>${t('crit_run')} ${esc(d.criteriaRun)}</p><div class=tw><table><tr><th>${t('crit')}<th>${t('cm_lim')}<th class=num>${t('cm_meas')}<th>${t('cm_res')}</tr>${d.criteria.map(c=>`<tr><td>${esc(t('cl_'+c.Key)||c.Key)}<td>${esc(c.Limit)}<td class=num>${c.Measured?esc(c.Measured):'—'}<td>${c.Status==='pass'?`<span class="tag ok">${t('st_pass')}</span>`:c.Status==='fail'?`<span class="tag bad">${t('st_fail')}</span>`:`<span class="tag">${t('st_skip')}</span>`}</tr>`).join('')}</table></div>`:''}
  <p class=mut>${t('lastRule')}</p>${signs()}`;
  document.querySelectorAll('[data-rid]').forEach(a=>a.onclick=()=>{hisSel=a.dataset.rid;render()})}catch(e){$('#rd').textContent=t('err')+': '+e.message}}

/* ── tủ thật (chỉ khi máy chủ chạy --live) ── */
let LIVE={live:false};const liveGet=async()=>{try{LIVE=await api('/api/live')}catch(e){LIVE={live:false}}return LIVE};
const LS={Charge:'run',Discharge:'run',Shelve:'run',Protect:'bad',ErrRestart:'bad',Pause:'warn',Complete:'ok'};
const lsTag=x=>`<span class="tag ${LS[x]||''}">${esc(L[lang]['ls_'+x]??L.vi['ls_'+x]??x)}</span>`;
const chs=s=>(s.Channels||[]).filter(c=>c.Ch>=1&&c.Ch<=4).sort((a,b)=>a.Ch-b.Ch);
const stp=x=>{const m=/^(\d+)\/(\d+) t(\d+) (\d+)s$/.exec(x||'');return m?(+m[2]===0?'—':`${m[1]} / ${m[2]} · ${hms(+m[4])}`):esc(x)};
const liveBanner=s=>`<div class=banner style="background:#10261b;border-color:#1f5c40;color:#9fe0bd">${t('liveBanner').replace('{ip}',esc(s.Ip))} <b class="${s.Connected||(s.Rig&&!s.Rig.Done)?'':'bad'}">${s.Connected?t('conn_ok'):(s.Rig&&!s.Rig.Done)?t('conn_rig'):t('conn_no')}</b> · ${t('rt')} ${s.RtRateHz} Hz · ${esc(s.LastRt)}</div>`+((s.Rigs&&s.Rigs.length?s.Rigs:(s.Rig?[s.Rig]:[])).map(rigPanel).join(''));
const rigTele=(r,en,f)=>{const c=(r.Cells||[]).filter(v=>v!=null),tp=(r.Temps||[]).filter(v=>v!=null),T=r.Tele||{},mv=c.length&&c.reduce((a,b)=>a+b,0)/c.length>100,u=mv?' mV':' V',d=mv?0:3;
 return (c.length?`<span>${en?'Cells':'Cell'} ${c.length}: ${Math.min(...c).toFixed(d)} … ${Math.max(...c).toFixed(d)}${u} · Δ ${(Math.max(...c)-Math.min(...c)).toFixed(d)}${u}</span>`:'')+(tp.length?`<span>${en?'Probes':'Đầu dò nhiệt'} ${tp.length}: ${Math.min(...tp).toFixed(0)} … ${Math.max(...tp).toFixed(0)} °C</span>`:'')
  +(T.AhChg!=null?`<span>Ah ${en?'in':'sạc'} ${f(T.AhChg,'',3)} · ${en?'out':'xả'} ${f(T.AhDis,'',3)}${T.DcirPackMohm!=null?' · DCIR pack '+f(T.DcirPackMohm,' mΩ'):''}</span>`:'')
  +(!r.Done&&can('Operator')?`<button class=danger onclick="rigStop(${r.Ch})">${en?'Stop this run':'Dừng lần chạy'} (A9-${r.Ch})</button>`:'')
  +(r.HisId?`<a class=lnk onclick="page='his';hisSel='${esc(r.HisId)}';history.replaceState(null,'','#his:${esc(r.HisId)}');nav();render()">${en?'Charts, cells, resistance →':'Đồ thị, cell, nội trở →'}</a>`:'')};
async function rigStop(ch){const en=lang==='en';if(!confirm((en?'Stop the running pack test on A9-':'Dừng lần chạy có pack trên A9-')+ch+(en?' in sequence (Stop to cabinet, then HV off)?':' theo trình tự (Stop tới tủ, rồi cắt HV)?')))return;try{await post('/api/rig/stop?ch='+ch,{})}catch(e){alert(t('err')+': '+e.message)}}
const rigPanel=r=>{if(!r)return '';const f=(x,u,d)=>x==null?'—':(+x).toFixed(d==null?1:d)+u;const en=lang==='en';
 return `<div class=banner style="background:${r.Done?'#1a2230':'#2a2410'};border-color:${r.Done?'#35507a':'#8a6d1f'};color:#e8e2c8">
 <b>${en?'Pack run':'Lần chạy có pack'} · A9-${r.Ch} · ${esc(r.Stage)} · ${esc(r.Model||'')}</b> — ${r.Done?(en?'FINISHED':'ĐÃ XONG'):(en?'RUNNING':'ĐANG CHẠY')} · ${esc(r.At)} · t=${r.Elapsed}s
 <div style="margin-top:4px"><b>${esc(r.Phase)}</b> — ${esc((s=>s.startsWith(r.Phase+' — ')?s.slice(r.Phase.length+3):s)(String((r.Done?r.Result:r.Note)||'')))}</div>
 <div style="margin-top:6px;display:flex;gap:18px;flex-wrap:wrap;font-family:monospace">
 <span>BMS: ${f(r.BmsV,' V')} · ${f(r.BmsI,' A')} · SOC ${f(r.Soc,' %')} · ${f(r.TempMax,' °C',0)}</span>
 <span>HV ${r.Hv===2?'ON':'OFF'} · HVIL ${r.HvilOk?(en?'closed':'kín'):(en?'open':'hở')} · ${en?'insulation':'cách điện'} ${f(r.InsKohm,' kΩ',0)} · ${en?'allowed':'cho phép sạc'} ${f(r.AllowChg,' A')}</span>
 <span>${en?'Cabinet':'Tủ'}: ${esc(r.CabStatus||'—')} · ${f(r.CabV,' V')} · ${f(r.CabI,' A')} · ${en?'step':'bước'} ${esc(r.CabStep||'—')}</span>${rigTele(r,en,f)}</div>
 <pre style="margin:6px 0 0;max-height:190px;overflow:auto;font-size:12px;white-space:pre-wrap">${esc((r.Log||[]).join('\n'))}</pre></div>`};
const liveBody=c=>`<h3>${chn(c.Ch)} ${lsTag(c.Status)}</h3><div class=big>${c.V.toFixed(1)} V · ${c.I.toFixed(1)} A</div>
 <div class=kv style="margin:6px 0"><span>T</span><span>${c.T?c.T.toFixed(1)+' °C':'—'}</span><span>${t('step')}</span><span>${stp(c.Step)}</span><span>${t('alarm')}</span><span class="${c.Alarm==='—'?'':'bad'}">${esc(c.Alarm)}</span><span>${t('limit')}</span><span>${esc(c.Limit||'—')}</span></div>${spark(c.VHist,'#3fbf7f')}`;

/* ── Tổng quan ── */
async function pOver(){await liveGet();const lv=LIVE.live;$('#main').innerHTML=head('over')+`<div id=bn>${lv?'':`<div class=banner>${t('simBanner')}</div>`}</div><div class=grid id=cards></div><h1 style="margin-top:22px">${lang==='en'?'Connections and devices':'Kết nối và thiết bị'}</h1><div id=conn></div>`;
 const tick=async()=>{try{if(lv){const s=(await api('/api/live')).state;if(!s)return;$('#bn').innerHTML=liveBanner(s);$('#cards').innerHTML=chs(s).map(c=>`<div class=card>${liveBody(c)}</div>`).join('');return}
  const s=await api('/api/channels');$('#cards').innerHTML=s.channels.map(c=>`<div class=card><h3>${chn(c.Ch)} ${stTag(c.Status)}</h3>
  <div class=big>${c.V.toFixed(1)} V · ${c.I.toFixed(1)} A</div><div class=bar><i style="width:${c.Soc.toFixed(0)}%"></i></div>
  <div class=kv><span>SOC</span><span>${c.Soc.toFixed(1)} %</span><span>T</span><span>${c.T.toFixed(1)} °C</span><span>${t('step')}</span><span>${esc(c.Step)}${c.StepCount&&c.Status==='Running'?` (${c.StepIdx}/${c.StepCount})`:''}</span><span>${t('flow')}</span><span>${esc(c.Flow||'—')}</span></div>${spark(c.VHist,'#3fbf7f')}</div>`).join('')}catch(e){}};
 tick();timer=setInterval(tick,1000);
 connPanel(lv);const ctm=setInterval(()=>{if(page!=='over'||!$('#conn')){clearInterval(ctm);return}connPanel(lv)},5000)}

/* ── Tổng quan → Kết nối và thiết bị: tủ (trực tiếp), module DC (lần đọc tủ gần nhất), thiết bị ngoại vi (lần kiểm gần nhất), WMS ── */
async function connPanel(lv){const en=lang==='en',box=$('#conn');if(!box)return;const op=can('Operator');
 const g=async p=>{try{return await api(p)}catch(e){return null}};
 const [d,au,w,cab,ls]=await Promise.all([g('/api/devices'),g('/api/devices/auto'),g('/api/wms'),lv?g('/api/live/cabinet'):null,lv?g('/api/live'):null]);if(!$('#conn'))return;
 const s=ls&&ls.state,rig=s&&s.Rig&&!s.Rig.Done?s.Rig:null,tag=(c,x)=>`<span class="tag ${c}">${esc(x)}</span>`,row=(n,a,st,dt)=>`<tr><td><b>${esc(n)}</b><td class=mut>${esc(a)}<td>${st}<td>${dt}</tr>`;
 const R=[];
 if(lv&&s){R.push(row(en?'Charger cabinet (AC→DC)':'Tủ sạc (AC→DC)',s.Ip+':10001',s.Connected?tag('ok',en?'connected':'đang nối'):rig?tag('warn',en?'held by the pack run':'lần chạy có pack đang giữ'):tag('bad',en?'NO CONNECTION':'mất kết nối'),s.Connected?`realtime ${s.RtRateHz} Hz · ${esc(s.LastRt)}`:rig?(en?'the run talks to the cabinet; live data is in the run box above':'lần chạy đang nói chuyện với tủ; số trực tiếp ở ô lần chạy phía trên'):(en?'cabinet off, not started, or Ethernet 2 cable down':'tủ tắt, chưa Start, hoặc rớt cáp Ethernet 2')));
  (s.Channels||[]).slice(0,4).forEach(c=>R.push(row(chn(c.Ch),en?'channel':'kênh',lsTag(c.Status),`${c.V.toFixed(1)} V · ${c.I.toFixed(1)} A${c.Alarm&&c.Alarm!=='—'?' · <span class=bad>'+esc(c.Alarm)+'</span>':''}`)));
  if(cab&&cab.dc&&cab.dc.length)cab.dc.forEach(m=>R.push(row((en?'DC module ':'Module DC ')+m.module,en?'in the cabinet':'trong tủ',m.comm!==0?tag('bad',(en?'comm fault ':'lỗi truyền thông ')+m.comm):m.alarms&&m.alarms.length?tag('bad',en?'alarm':'cảnh báo'):tag('ok',m.work===0?(en?'ready':'sẵn sàng'):(en?'state ':'trạng thái ')+m.work),`bus ${Number(m.vbus).toFixed(0)} V · ${Number(m.cur).toFixed(1)} A · ${Number(m.temp).toFixed(0)} °C${m.alarms&&m.alarms.length?' · <span class=bad>'+esc(m.alarms.join(', '))+'</span>':''} <span class=mut>· ${en?'read at':'đọc lúc'} ${esc(cab.at)}</span>`)));
  else R.push(row(en?'DC modules':'Module DC',en?'in the cabinet':'trong tủ',tag('',en?'not read yet':'chưa đọc'),en?'Read on the Devices page, or turn on auto-check below.':'Đọc ở trang Thiết bị, hoặc bật tự kiểm bên dưới.'));
  if(rig)R.push(row('BMS '+chn(rig.Ch),'CAN',rig.BmsV!=null?tag('ok',en?'online':'đang trả lời'):tag('warn',en?'waiting':'đang chờ'),`${rig.BmsV!=null?Number(rig.BmsV).toFixed(1)+' V':'—'} · SOC ${rig.Soc!=null?Number(rig.Soc).toFixed(1)+' %':'—'} · HV ${rig.Hv===2?'ON':'OFF'} · HVIL ${rig.HvilOk?(en?'closed':'kín'):(en?'open':'hở')}`))}
 if(d&&d.devices)d.devices.filter(x=>!(lv&&x.rk==='cab')).forEach(x=>R.push(row(x.name,x.addr,x.check==='none'?tag('',t('nocheck')):rig?tag('warn',en?'in use by the run':'lần chạy đang dùng'):x.ok?tag('ok',t('reach')):tag('bad',t('unreach')),esc(t('dn_'+x.nk).replace('{a}',x.arg||''))+(x.check==='none'||!d.at?'':` <span class=mut>· ${t('checked')} ${esc(d.at)}${d.auto?(en?' (auto)':' (tự kiểm)'):''}</span>`))));
 if(w){const st=w.state,c=w.cfg;R.push(row('RB-WMS',st==='listening'||st==='starting'||st==='error'?`${c.Bind}:${c.Port}`:'—',st==='listening'?(w.stats.requests?tag('ok',en?'listening · WMS has called':'đang nghe · WMS đã gọi'):tag('warn',en?'listening · no call yet':'đang nghe · chưa có lượt gọi')):st==='error'?tag('bad',en?'port not open':'không mở được cổng'):tag('',st==='sim'?(en?'simulation':'mô phỏng'):(en?'off':'đang tắt')),
   st==='listening'?(w.stats.requests?`${w.stats.requests} ${en?'calls · last':'lượt gọi · gần nhất'} ${esc(w.stats.lastAt)} ${en?'from':'từ'} ${esc(w.stats.lastFrom)} · ${esc(w.stats.lastPath)}`:(en?'WMS is the caller: nothing shows here until it calls.':'WMS là bên gọi: chưa gọi thì chưa có gì ở đây.'))+` · bin: ${esc(Object.entries(c.BinMap||{}).map(([b,ch])=>b+'→'+chn(ch)).join(', ')||'—')}`:esc(w.error||'')))}
 box.innerHTML=`<div class=tw><table><tr><th>${t('dname')}<th>${t('addr')}<th>${en?'Status':'Trạng thái'}<th>${en?'Detail':'Chi tiết'}</tr>${R.join('')}</table></div>
  <div class=row style="margin-top:8px">${lv&&au?`<label class=mut><input type=checkbox id=apb ${au.on?'checked':''} ${op?'':'disabled'}> ${en?'Auto-check every 30 s while the cabinet is idle (TCP / COM port only, no command is sent; paused during a run)':'Tự kiểm mỗi 30 s khi tủ rảnh (chỉ thử TCP / cổng COM, không gửi lệnh nào; tạm ngưng khi đang có lần chạy)'}</label>`:''}<a class=lnk onclick="go('dev')">${t('m_dev')} →</a><a class=lnk onclick="go('set')">${en?'WMS connection →':'Kết nối WMS →'}</a></div>`;
 const cb=$('#apb');if(cb)cb.onchange=async()=>{try{await post('/api/devices/auto',{on:cb.checked})}catch(e){cb.checked=!cb.checked}}}

/* ── Kênh (mô phỏng) ── */
async function pChan(){let flows=[],models=[];try{flows=await api('/api/flows');models=await api('/api/models')}catch(e){} const op=can('Operator');
 await liveGet();const lv=LIVE.live;
 const ctl=n=>`<div class=row style="margin:8px 0 0"><select id=lf${n} title="${t('flow')}"><option value="">${t('defLive')}</option>${flows.map(f=>`<option>${esc(f)}</option>`).join('')}</select><label class=mut><input type=checkbox id=pa${n}> ${t('pauseAfter')}</label></div>
  <div class=row style="margin:6px 0 0"><select id=lm${n} title="${t('model')}"><option value="">${t('model')} ${t('autoMdl')}</option>${models.map(m=>`<option>${esc(m.Name)}</option>`).join('')}</select><input id=lb${n} placeholder="${t('prodno')}" title="${t('prodno')}" style="flex:1;min-width:120px" maxlength=64></div>
  <div class=row style="margin:6px 0 0"><button class=pri data-lop=start data-ch=${n}>${t('b_start')}</button><button data-lop=hold data-ch=${n}>${t('b_hold')}</button><button data-lop=resume data-ch=${n}>${t('b_resume')}</button></div>
  <div class=row style="margin:6px 0 0"><button data-lop=jump data-ch=${n}>${t('b_jump')}</button><input type=number id=js${n} min=1 max=99 value=2 style="width:62px"><button class=danger data-lop=stop data-ch=${n}>${t('b_stop')}</button><button data-lop=clear data-ch=${n}>${t('b_clear')}</button></div>`;
 $('#main').innerHTML=(lv?`<h1>${t('m_chan')} — ${t('live_t')}</h1><p class=sub>${t('liveRun')}</p><div id=bn></div>${op?'':`<p class=mut>${t('needOp')}</p>`}<div class=grid>${[1,2,3,4].map(n=>`<div class=card><div id=ld${n}></div>${ctl(n)}<details style="margin-top:10px"><summary class=mut>${t('sim_t')}</summary><div id=sm${n}></div></details></div>`).join('')}</div>
   <div id=cf class=banner hidden style="margin-top:12px"></div><div class=mut style="margin-top:12px">${t('oplog')}</div><pre id=oplog>—</pre>`:head('chan')+`<div class=banner>${t('simBanner')}</div>${op?'':`<p class=mut>${t('needOp')}</p>`}<div class=grid id=cc></div>`);
 let sending=false,rigBusy=false;if(lv){const lock=d=>{sending=d;document.querySelectorAll('[data-lop]').forEach(b=>{b.disabled=d||!op||rigBusy;b.title=rigBusy?t('rig_lock'):''})};lock(false);
  [1,2,3,4].forEach(n=>{const pick=()=>{const m=models.find(x=>x.Name===$('#lm'+n).value);if(m&&m.Flow&&flows.includes(m.Flow))$('#lf'+n).value=m.Flow};$('#lm'+n).onchange=pick;
   $('#lb'+n).oninput=()=>{const v=$('#lb'+n).value.trim().toLowerCase(),m=models.find(x=>x.PnPattern&&(x.PnPattern.endsWith('*')?v.startsWith(x.PnPattern.slice(0,-1).toLowerCase()):v===x.PnPattern.toLowerCase()));if(m){$('#lm'+n).value=m.Name;pick()}}});
  const send=async(o,n)=>{const out=$('#oplog');out.textContent=t('sending');lock(true);try{const r=await post('/api/live/op',{channel:n,op:o,step:+($('#js'+n).value)||2,flow:o==='start'?$('#lf'+n).value:'',pauseAfter:o==='start'&&$('#pa'+n).checked,model:o==='start'?$('#lm'+n).value:'',barcode:o==='start'?$('#lb'+n).value.trim():''});out.textContent=r.log}catch(e){out.textContent=t('err')+': '+e.message}lock(false)};
  document.querySelectorAll('[data-lop]').forEach(b=>b.onclick=()=>{const n=+b.dataset.ch,o=b.dataset.lop,c=$('#cf');c.hidden=false;
   c.innerHTML=`<div class=row style="margin:0"><span>${esc(t('q_'+o).replace('{ch}',chn(n)).replace('{st}',$('#js'+n).value).replace('{fl}',$('#lf'+n).value||t('defLive')).replace('{md}',$('#lm'+n).value||'—').replace('{bc}',$('#lb'+n).value.trim()||'—'))}</span><button class=pri id=cy>${t('yes')}</button><button id=cn>${t('no')}</button></div>`;
   $('#cn').onclick=()=>{c.hidden=true};$('#cy').onclick=()=>{c.hidden=true;send(o,n)}})}
 const ltick=async()=>{if(!lv)return;try{const s=(await api('/api/live')).state;if(!s)return;$('#bn').innerHTML=liveBanner(s);const rb=(s.Rigs&&s.Rigs.length?s.Rigs:(s.Rig?[s.Rig]:[])).some(r=>!r.Done);if(rb!==rigBusy){rigBusy=rb;document.querySelectorAll('[data-lop]').forEach(b=>{b.disabled=sending||!op||rigBusy;b.title=rigBusy?t('rig_lock'):''})}chs(s).forEach(c=>{const e=$('#ld'+c.Ch);if(e)e.innerHTML=liveBody(c)})}catch(e){}};
 const draw=s=>{const cards=s.channels.map(c=>{const run=c.Status==='Running',lock=run||!op;return (lv?`<div style="margin:6px 0">${stTag(c.Status)}</div>`:`<div class=card><h3>${chn(c.Ch)} ${stTag(c.Status)}</h3>`)+`
  <div class=big>${c.V.toFixed(1)} V · ${c.I.toFixed(1)} A</div><div class=bar><i style="width:${c.Soc.toFixed(0)}%"></i></div>
  <div class=kv style="margin-bottom:8px"><span>SOC</span><span>${c.Soc.toFixed(1)} %</span><span>T</span><span>${c.T.toFixed(1)} °C</span>
   <span>${t('step')}</span><span>${esc(c.Step)}${c.StepCount?` (${c.StepIdx}/${c.StepCount})`:''}</span><span>${t('elapsed')}</span><span>${hms(c.ElapsedS)} · ${c.Ah.toFixed(2)} Ah</span></div>
  ${spark(c.SocHist,'#7fb0ff',220,30)}
  <div class=row><select id=f${c.Ch} ${lock?'disabled':''}><option value="">${t('def')}</option>${flows.map(f=>`<option ${f===c.Flow?'selected':''}>${esc(f)}</option>`).join('')}</select></div>
  <div class=row><input id=m${c.Ch} list=mdlist value="${esc(c.Model||(models[0]?models[0].Name:''))}" size=10 placeholder="${t('model')}" title="${t('model')}" ${lock?'disabled':''}><input id=b${c.Ch} value="${esc(c.BarCode||'')}" size=14 placeholder="${t('barcode')}" title="${t('barcode')}" ${lock?'disabled':''}></div>
  <div class=row><button class=pri data-run=${c.Ch} ${lock?'disabled':''}>${t('run')}</button><button class=danger data-stop=${c.Ch} ${run&&op?'':'disabled'}>${t('stop')}</button>
   ${!run&&c.RunId?`<a class=lnk data-res="${esc(c.RunId)}">${t('viewres')}</a>`:''}</div>
  <div class=mut>${esc(tn(c.Note))}</div>`+(lv?'':'</div>')});
  if(!$('#mdlist')){const dl=document.createElement('datalist');dl.id='mdlist';dl.innerHTML=models.map(m=>`<option value="${esc(m.Name)}">`).join('');$('#main').appendChild(dl)}
  if(lv)s.channels.forEach((c,i)=>{const e=$('#sm'+c.Ch);if(e)e.innerHTML=cards[i]});else $('#cc').innerHTML=cards.join('');
  document.querySelectorAll('[data-run]').forEach(b=>b.onclick=async()=>{const n=+b.dataset.run;try{await post('/api/sim/start',{channel:n,flow:$('#f'+n).value,model:$('#m'+n).value,barcode:$('#b'+n).value})}catch(e){alert(e.message)}force=true;tick()});
  document.querySelectorAll('[data-stop]').forEach(b=>b.onclick=async()=>{try{await post('/api/sim/stop',{channel:+b.dataset.stop})}catch(e){alert(e.message)}force=true;tick()});
  document.querySelectorAll('[data-res]').forEach(b=>b.onclick=()=>{page='his';hisSel=b.dataset.res;history.replaceState(null,'','#his:'+hisSel);nav();render()})};
 let last='',force=true;const tick=async()=>{try{const s=await api('/api/channels');const sig=s.channels.map(c=>c.Status).join();
  const busy=document.activeElement&&['INPUT','SELECT'].includes(document.activeElement.tagName);
  if(force||(!busy&&(sig!==last||sig.includes('Running')))){draw(s);last=sig;force=false}}catch(e){}};
 tick();ltick();timer=setInterval(()=>{tick();ltick()},1000)}

/* ── Quy trình ── */
const MODES=['Rest','CC','CV','CP','CR','CCCV','PackCccv','Cpcv','Pulse','Dcir','Loop'], TWO=['CCCV','PackCccv','Cpcv','Loop'];
const lc=o=>Array.isArray(o)?o.map(lc):(o&&typeof o==='object')?Object.fromEntries(Object.entries(o).map(([k,v])=>[k[0].toLowerCase()+k.slice(1),lc(v)])):o;
let fl={name:'my-flow',steps:[{name:'Charge',mode:'CC',sp:52,volt:0,cut:'Soc >= 31 Next'},{name:'Rest',mode:'Rest',sp:0,volt:0,cut:'Time >= 300 Next'},{name:'Discharge',mode:'CC',sp:-52,volt:0,cut:'Soc <= 25 Stop'}]};
function cutsOf(txt){return txt.split('\n').map(x=>x.trim()).filter(Boolean).map(l=>{const m=l.match(/^(\w+)\s*(>=|<=|≥|≤)\s*(-?[\d.]+)\s*(next|stop|jumpto)?\s*(\d+)?$/i);if(!m)throw new Error('"'+l+'"');
 const a=(m[4]||'next').toLowerCase();return {type:m[1][0].toUpperCase()+m[1].slice(1),cmp:(m[2]==='>='||m[2]==='≥')?'Ge':'Le',value:+m[3],action:a==='stop'?'Stop':a==='jumpto'?'JumpTo':'Next',jumpTo:+(m[5]||0)}})}
function flowJson(){return {name:fl.name,steps:fl.steps.map(s=>{const o={name:s.name,mode:s.mode,cutoffs:cutsOf(s.cut)};
 if(['CC','CCCV','PackCccv','Pulse','Dcir'].includes(s.mode))o.current=+s.sp; if(s.mode==='CV')o.voltage=+s.sp; if(['CCCV','PackCccv','Cpcv'].includes(s.mode))o.voltage=+s.volt; if(['CP','CR','Cpcv'].includes(s.mode))o.power=+s.sp;
 if(s.mode==='Loop'){o.loopStart=Math.round(+s.sp)||1;o.loopCount=Math.round(+s.volt)||1} return o})}}
function flowFrom(j){j=lc(j);fl={name:j.name||fl.name,steps:(j.steps||[]).map(s=>({name:s.name||'',mode:s.mode||'Rest',sp:s.mode==='Loop'?s.loopStart:s.mode==='CV'?s.voltage:(['CP','CR','Cpcv'].includes(s.mode)?s.power:(s.current||0)),volt:s.mode==='Loop'?s.loopCount:(s.voltage||0),
 cut:(s.cutoffs||[]).map(c=>`${c.type} ${c.cmp==='Le'?'<=':'>='} ${c.value} ${c.action||'Next'}${c.action==='JumpTo'?' '+c.jumpTo:''}`).join('\n')}))}}
const UNIT={Rest:'',CC:'A',CV:'V',CP:'W',CR:'W',CCCV:'A',PackCccv:'A',Cpcv:'W',Pulse:'A',Dcir:'A',Loop:'#'};
function flowJsonChecked(){fl.steps.forEach((s,i)=>{try{cutsOf(s.cut)}catch(e){throw new Error(t('cutErr')+' '+(i+1)+': '+e.message)}});return flowJson()}
async function pFlow(){let names=[];try{names=await api('/api/flows')}catch(e){} const op=can('Operator');
 $('#main').innerHTML=head('flow')+`<div class=row><label>${t('fname')} <input id=fn value="${esc(fl.name)}"></label><button id=bs class=pri ${op?'':'disabled'}>${t('save')}</button><button id=bv>${t('val')}</button><button id=bn>${t('newflow')}</button>
   <span style="flex:1"></span><select id=fsel><option value="">—</option>${names.map(n=>`<option>${esc(n)}</option>`).join('')}</select><button id=bl>${t('load')}</button><button id=bd class=danger ${op?'':'disabled'}>${t('delflow')}</button></div>
  <div class=row><span id=msg class=mut>${op?'':t('needOp')}</span></div>
  <div class=tw><table id=ft></table></div><div class=row style="margin-top:8px"><button id=ba>${t('add')}</button></div>
  <div class=two><div><div class=mut>${t('json')}</div><pre id=fj></pre></div><div><div class=mut>${t('result')}</div><pre id=fr>—</pre></div></div>`;
 const say=(x,bad)=>{$('#msg').textContent=x;$('#msg').className=bad?'bad':'ok'};
 const names2=async()=>{const n=await api('/api/flows');$('#fsel').innerHTML='<option value="">—</option>'+n.map(x=>`<option>${esc(x)}</option>`).join('')};
 const sync=()=>{fl.name=$('#fn').value;document.querySelectorAll('#ft [data-i]').forEach(e=>{fl.steps[+e.dataset.i][e.dataset.k]=e.value});try{$('#fj').textContent=JSON.stringify(flowJsonChecked(),null,1)}catch(e){$('#fj').textContent=t('err')+': '+e.message}};
 const draw=()=>{$('#ft').innerHTML=`<tr><th>#<th>${t('name')}<th>${t('mode')}<th>${t('sp')}<th>${t('unit')}<th>${t('volt')}<th>${t('cut')}<th></tr>`+fl.steps.map((s,i)=>`<tr><td>${i+1}<td><input data-i=${i} data-k=name value="${esc(s.name)}" size=10>
  <td><select data-i=${i} data-k=mode>${MODES.map(m=>`<option ${m===s.mode?'selected':''}>${m}</option>`).join('')}</select><td><input data-i=${i} data-k=sp type=number step=any value="${s.sp}" style="width:90px" ${s.mode==='Rest'?'disabled':''}><td class=mut>${UNIT[s.mode]||''}
  <td><input data-i=${i} data-k=volt type=number step=any value="${s.volt}" style="width:90px" ${TWO.includes(s.mode)?'':'disabled'}><td style="min-width:190px"><textarea data-i=${i} data-k=cut rows=2>${esc(s.cut)}</textarea>
  <td style="white-space:nowrap"><button data-up=${i} title="↑">↑</button> <button data-dn=${i} title="↓">↓</button> <button data-dup=${i} title="${t('dup')}">⧉</button> <button class=danger data-del=${i}>${t('del')}</button></tr>`).join('');
  document.querySelectorAll('#ft [data-i]').forEach(e=>e.oninput=()=>{sync();if(e.dataset.k==='mode')draw()});
  const mv=(i,d)=>{sync();const j=i+d;if(j<0||j>=fl.steps.length)return;[fl.steps[i],fl.steps[j]]=[fl.steps[j],fl.steps[i]];draw()};
  document.querySelectorAll('[data-up]').forEach(b=>b.onclick=()=>mv(+b.dataset.up,-1));document.querySelectorAll('[data-dn]').forEach(b=>b.onclick=()=>mv(+b.dataset.dn,1));
  document.querySelectorAll('[data-dup]').forEach(b=>b.onclick=()=>{sync();const i=+b.dataset.dup;fl.steps.splice(i+1,0,Object.assign({},fl.steps[i]));draw()});
  document.querySelectorAll('[data-del]').forEach(b=>b.onclick=()=>{sync();fl.steps.splice(+b.dataset.del,1);draw()});sync()};
 $('#fn').oninput=sync;$('#ba').onclick=()=>{sync();fl.steps.push({name:'Step',mode:'Rest',sp:0,volt:0,cut:'Time >= 60 Next'});draw()};
 $('#bn').onclick=()=>{fl={name:'new-flow',steps:[{name:'Rest',mode:'Rest',sp:0,volt:0,cut:'Time >= 60 Stop'}]};$('#fn').value=fl.name;$('#fr').textContent='—';draw()};
 $('#bs').onclick=async()=>{sync();try{const r=await post('/api/flow?name='+encodeURIComponent(fl.name),flowJsonChecked());say(t('saved')+': '+r.name);await names2()}catch(e){say(t('err')+': '+e.message,1)}};
 $('#bl').onclick=async()=>{const n=$('#fsel').value;if(!n)return;try{flowFrom(await api('/api/flow?name='+encodeURIComponent(n)));fl.name=n;$('#fn').value=n;draw();say('')}catch(e){say(t('err')+': '+e.message,1)}};
 $('#bd').onclick=async()=>{const n=$('#fsel').value;if(!n||!confirm(t('confirmFlowDel')+' "'+n+'"?'))return;try{await post('/api/flow/delete?name='+encodeURIComponent(n),'{}');await names2();say('')}catch(e){say(t('err')+': '+e.message,1)}};
 $('#bv').onclick=async()=>{sync();try{const r=await post('/api/validate',flowJsonChecked());$('#fr').textContent='state = '+r.state+'\n'+(r.transitions||[]).map(x=>`t=${x.t}s  SOC ${x.soc}%  ${tn(x.note)}`).join('\n')+'\n→ '+tn(r.note)}catch(e){$('#fr').textContent=t('err')+': '+e.message}};
 draw()}

/* ── Lịch sử ── */
let hisSel=null,hisQ='',hisR='';
async function pHis(){if(hisSel&&hisSel.startsWith('pn:'))return pPn(hisSel.slice(3));if(hisSel)return pRun(hisSel);$('#main').innerHTML=head('his')+`<div class=row><input id=hq value="${esc(hisQ)}" placeholder="${t('filter')}" style="flex:1;min-width:200px;max-width:420px">
  <select id=hr><option value="">${t('all')}</option>${['Pass','Fail','Stopped','Running'].map(k=>`<option value="${k}" ${k===hisR?'selected':''}>${t('s_'+k)}</option>`).join('')}</select><button id=hp>${t('pnrep')}</button><span id=hc class=mut></span></div><div class=tw><table id=ht></table></div>`;
 try{const all=await api('/api/runs');const draw=()=>{hisQ=$('#hq').value;hisR=$('#hr').value;const q=hisQ.toLowerCase(),r=all.filter(x=>(!hisR||String(x.Result||'').toLowerCase()===hisR.toLowerCase())&&(!q||[x.Model,x.Flow,x.BarCode,x.Id].join(' ').toLowerCase().includes(q)));
  $('#hc').textContent=all.length?`${r.length}/${all.length} ${t('shown')}`:'';
  $('#ht').innerHTML=all.length?`<tr><th>${t('time')}<th>${t('ch')}<th>${t('model')}<th>${t('flow')}<th>${t('barcode')}<th>${t('res')}<th class=num>${t('samples')}</tr>`+
  r.map(x=>`<tr class=click data-id="${esc(x.Id)}"><td>${esc((x.StartIso||'').replace('T',' ').slice(0,19))}<td>${chn(x.Channel)}<td>${esc(x.Model)}<td>${esc(x.Flow)}<td>${x.BarCode?`<a class=lnk data-pn="${esc(x.BarCode)}">${esc(x.BarCode)}</a>`:'—'}<td>${resTag(x.Result)}<td class=num>${x.samples}</tr>`).join(''):`<tr><td class=mut>${t('none')}</td></tr>`;
  document.querySelectorAll('#ht tr.click').forEach(tr=>tr.onclick=()=>{hisSel=tr.dataset.id;history.replaceState(null,'','#his:'+hisSel);render()});
  document.querySelectorAll('[data-pn]').forEach(a=>a.onclick=ev=>{ev.stopPropagation();hisSel='pn:'+a.dataset.pn;render()})};
  $('#hp').onclick=()=>{const v=$('#hq').value.trim();if(!v){$('#hq').focus();return}const hit=all.find(x=>String(x.BarCode||'').toLowerCase()===v.toLowerCase());hisSel='pn:'+(hit?hit.BarCode:v);render()};
  $('#hq').oninput=draw;$('#hr').onchange=draw;draw()}catch(e){$('#ht').innerHTML=`<tr><td class=bad>${t('err')}: ${esc(e.message)}</td></tr>`}}
function chart(pts){if(!pts||pts.length<2)return'';const w=760,h=220,pad=8,X=i=>pad+i/(pts.length-1)*(w-2*pad),ser=(k,c)=>{const a=pts.map(p=>p[k]),mn=Math.min(...a),mx=Math.max(...a),rg=mx-mn||1;
  return `<polyline fill=none stroke="${c}" stroke-width=1.6 points="${a.map((v,i)=>`${X(i).toFixed(1)},${(h-pad-(v-mn)/rg*(h-2*pad)).toFixed(1)}`).join(' ')}"/>`},
  rng=k=>{const a=pts.map(p=>p[k]);return Math.min(...a).toFixed(1)+' … '+Math.max(...a).toFixed(1)};
 let marks='';for(let i=1;i<pts.length;i++)if(pts[i].step!==pts[i-1].step)marks+=`<line x1="${X(i).toFixed(1)}" x2="${X(i).toFixed(1)}" y1=${pad} y2=${h-pad} stroke="#8aa0b4" stroke-dasharray="3 4" stroke-width=1 /><text x="${(X(i)+4).toFixed(1)}" y="${pad+11}" fill="#8aa0b4" font-size=11>${esc(pts[i].step)}</text>`;
 return `<svg viewBox="0 0 ${w} ${h}" width=100% style="background:var(--panel);border:1px solid var(--line);border-radius:8px">${marks}${ser('v','#3fbf7f')}${ser('soc','#7fb0ff')}${ser('i','#e0a84a')}</svg>
  <div class=row style="margin-top:6px"><span class="tag ok">V: ${rng('v')}</span><span class="tag run">SOC %: ${rng('soc')}</span><span class="tag warn">A: ${rng('i')}</span><span class=mut>${t('legend')}</span></div>`}
/* ── số đo mở rộng của lần chạy: đồ thị, từng cell, đầu dò nhiệt, nội trở, sự kiện ── */
const PAL=['#3fbf7f','#e0a84a','#7fb0ff','#e0776a','#c58af9','#5ad1d1','#f2c94c','#9aa5b1','#ff8fb1','#8bd17c','#6f9cf5','#d9a05b','#b6e36b','#f08a5d'];
let TC=[];
function tchart(title,xs,series,o){o=o||{};series=series.filter(s=>s&&s.d&&s.d.some(v=>v!=null));if(!xs||xs.length<2||!series.length)return'';
 const w=760,h=o.h||190,L=52,R=10,T=8,B=20,x0=xs[0],x1=xs[xs.length-1];
 let mn=Infinity,mx=-Infinity;series.forEach(s=>s.d.forEach(v=>{if(v!=null){if(v<mn)mn=v;if(v>mx)mx=v}}));
 if(mn===mx){mn-=1;mx+=1} const pd=(mx-mn)*.06;mn-=pd;mx+=pd;
 const X=x=>L+(x-x0)/((x1-x0)||1)*(w-L-R),Y=v=>T+(mx-v)/(mx-mn)*(h-T-B),dg=(mx-mn)<2?3:(mx-mn)<20?2:1;
 let g='';for(let k=0;k<=4;k++){const v=mn+(mx-mn)*k/4,y=Y(v);g+=`<line x1=${L} x2=${w-R} y1=${y.toFixed(1)} y2=${y.toFixed(1)} stroke="#263243" stroke-width=1 /><text x=${L-5} y=${(y+4).toFixed(1)} fill="#8aa0b4" font-size=11 text-anchor=end>${v.toFixed(dg)}</text>`}
 for(let k=0;k<=6;k++){const x=x0+(x1-x0)*k/6;g+=`<text x=${X(x).toFixed(1)} y=${h-5} fill="#8aa0b4" font-size=11 text-anchor=middle>${hms(x)}</text>`}
 (o.marks||[]).forEach(m=>{g+=`<line x1=${X(m.x).toFixed(1)} x2=${X(m.x).toFixed(1)} y1=${T} y2=${h-B} stroke="#8aa0b4" stroke-dasharray="3 4" stroke-width=1 />`+(m.t?`<text x=${(X(m.x)+3).toFixed(1)} y=${T+10} fill="#8aa0b4" font-size=10>${esc(m.t)}</text>`:'')});
 const ln=s=>{let p='',pen=false;s.d.forEach((v,i)=>{if(v==null){pen=false;return}p+=(pen?'L':'M')+X(xs[i]).toFixed(1)+' '+Y(v).toFixed(1);pen=true});return `<path d="${p}" fill=none stroke="${s.c}" stroke-width="${s.w||1.5}" opacity="${s.o||1}"/>`};
 const id=TC.length;TC.push({xs,series,L,R,w,dg});
 const lg=o.noLegend?'':series.map(s=>{const a=s.d.filter(v=>v!=null);return `<span class=mut><i style="display:inline-block;width:10px;height:10px;border-radius:2px;background:${s.c};margin-right:4px"></i>${esc(s.n)}: <b style="color:var(--txt)">${a[a.length-1].toFixed(dg)}</b> (${Math.min(...a).toFixed(dg)} … ${Math.max(...a).toFixed(dg)})</span>`}).join(' ');
 return `<div class=card style="margin-top:10px"><div style="display:flex;justify-content:space-between;gap:10px;flex-wrap:wrap"><b>${esc(title)}</b><span id=tr${id} class=mut style="font-family:monospace;font-size:12px"></span></div>
  <svg data-tc=${id} viewBox="0 0 ${w} ${h}" width=100% style="display:block;margin-top:4px">${g}${series.map(ln).join('')}<line id=tx${id} y1=${T} y2=${h-B} stroke="#dce3ea" stroke-width=1 visibility=hidden /></svg>
  <div style="display:flex;gap:4px 14px;flex-wrap:wrap;font-size:12px;margin-top:4px">${lg}</div></div>`}
function tcHover(){document.querySelectorAll('svg[data-tc]').forEach(sv=>{const id=sv.dataset.tc,c=TC[+id];if(!c)return;const xa=c.xs[0],xb=c.xs[c.xs.length-1];
 sv.onmousemove=e=>{const r=sv.getBoundingClientRect(),px=(e.clientX-r.left)/r.width*c.w,fx=Math.min(1,Math.max(0,(px-c.L)/(c.w-c.L-c.R))),x=xa+fx*(xb-xa);
  let i=0,bd=Infinity;c.xs.forEach((v,k)=>{const d=Math.abs(v-x);if(d<bd){bd=d;i=k}});const lx=c.L+(c.xs[i]-xa)/((xb-xa)||1)*(c.w-c.L-c.R),l=$('#tx'+id);
  l.setAttribute('x1',lx);l.setAttribute('x2',lx);l.setAttribute('visibility','visible');
  const vs=c.series.map(s=>s.d[i]).filter(v=>v!=null);
  $('#tr'+id).textContent=hms(c.xs[i])+' · '+(c.series.length>6?(vs.length?`min ${Math.min(...vs).toFixed(c.dg)} · max ${Math.max(...vs).toFixed(c.dg)}`:'—'):c.series.map(s=>s.n+' '+(s.d[i]==null?'—':s.d[i].toFixed(c.dg))).join(' · '))};
 sv.onmouseleave=()=>{$('#tx'+id).setAttribute('visibility','hidden');$('#tr'+id).textContent=''}})}
function teleHtml(T,id){TC=[];const en=lang==='en',c=T.cols,x=c.t,S=(k,n,col,ex)=>Object.assign({n,c:col,d:c[k]||[]},ex||{});
 const marks=[];for(let i=1;i<x.length;i++)if(c.step&&c.step[i]&&c.step[i]!==c.step[i-1])marks.push({x:x[i],t:(en?'step ':'bước ')+c.step[i]});
 const o={marks},last=k=>{const a=(c[k]||[]).filter(v=>v!=null);return a.length?a[a.length-1]:null},fx=(v,d,u)=>v==null?'—':(+v).toFixed(d)+(u||''),card=(k,v)=>`<div class=card><small>${k}</small><div class=big>${v}</div></div>`;
 const dV=last('V')!=null&&last('cabV')!=null?last('V')-last('cabV'):null,dI=last('I')!=null&&last('cabI')!=null?last('I')-last('cabI'):null;
 let h=`<h3 class=sec>${en?'Extended measurements (BMS over CAN)':'Số đo mở rộng (BMS qua CAN)'}</h3><div class=kpis>${card(en?'Charged':'Đã sạc',fx(last('AhChg'),3,' Ah'))}${card(en?'Discharged':'Đã xả',fx(last('AhDis'),3,' Ah'))}${card(en?'Energy (net)':'Năng lượng (sạc − xả)',fx(last('Wh'),0,' Wh'))}${card('SOH',fx(last('soh'),1,' %'))}${card(en?'Insulation':'Cách điện',fx(last('ins_kOhm'),0,' kΩ'))}${card(en?'BMS − cabinet':'BMS − tủ',fx(dV,2,' V')+' · '+fx(dI,2,' A'))}</div>
  <div class="row noprint">${['tele','temps','cells','events'].concat(T.bms?['bms']:[]).concat(T.canLog?['can']:[]).map(f=>`<button data-tf=${f}>${f}.csv</button>`).join('')}<span class=mut>${T.rows} ${en?'rows, one every 2 s':'dòng, 2 s một dòng'}</span></div>`;
 h+=tchart(en?'Voltage U (V)':'Điện áp U (V)',x,[S('V','BMS','#3fbf7f'),S('cabV',en?'cabinet':'tủ','#9aa5b1',{w:1})],o);
 h+=tchart(en?'Current I (A) — positive = charge':'Dòng I (A) — dương = sạc',x,[S('I','BMS','#e0a84a'),S('cabI',en?'cabinet':'tủ','#9aa5b1',{w:1})],o);
 h+=tchart(en?'Power P (kW)':'Công suất P (kW)',x,[S('P_kW','P','#c58af9')],o);
 h+=tchart('SOC (%)',x,[S('SOC','SOC (BMS)','#7fb0ff'),S('socDisp',en?'displayed SOC':'SOC hiển thị','#5ad1d1',{w:1})],o);
 h+=tchart(en?'Charge counted from BMS current (Ah, charge − discharge)':'Dung lượng đếm theo dòng BMS (Ah, sạc − xả)',x,[S('Ah','Ah','#f2c94c')],o);
 if(T.temps)h+=tchart(en?`Temperature — each probe (${T.temps.names.length}) (°C)`:`Nhiệt độ — từng đầu dò (${T.temps.names.length}) (°C)`,T.temps.t,T.temps.series.map((d,i)=>({n:T.temps.names[i],c:PAL[i%PAL.length],d,w:1.2})),o);
 h+=tchart(en?'Temperature summary (°C)':'Nhiệt độ tổng hợp (°C)',x,[S('Tmax',en?'cell max':'cell cao nhất','#e0776a'),S('Tmin',en?'cell min':'cell thấp nhất','#7fb0ff'),S('Tpack','pack','#9aa5b1',{w:1}),S('coolIn',en?'coolant in':'nước vào','#5ad1d1',{w:1}),S('coolOut',en?'coolant out':'nước ra','#f2c94c',{w:1})],o);
 h+=tchart(en?'Cell voltage max / min (V)':'Áp cell cao nhất / thấp nhất (V)',x,[S('cellVmax','max','#e0776a'),S('cellVmin','min','#7fb0ff')],o);
 h+=tchart(en?'Cell voltage spread max − min (V)':'Chênh áp cell max − min (V)',x,[S('cellVdiff','Δ','#e0a84a')],o);
 h+=tchart(en?'Insulation resistance reported by BMS (kΩ)':'Điện trở cách điện do BMS báo (kΩ)',x,[S('ins_kOhm','R','#8bd17c')],o);
 h+=tchart(en?'Current limits reported by BMS (A)':'Dòng BMS cho phép (A)',x,[S('allowChg',en?'charge':'sạc','#3fbf7f'),S('allowDis',en?'discharge':'xả','#e0776a')],o);
 if(T.cells&&T.cells.rows.length>1)h+=tchart(en?`All cells over time (${T.cells.n})`:`Toàn bộ cell theo thời gian (${T.cells.n})`,T.cells.t,Array.from({length:T.cells.n},(_,k)=>({n:'C'+(k+1),c:PAL[k%PAL.length],d:T.cells.rows.map(r=>r[k]),w:.8,o:.7})),{noLegend:true,h:230});
 const tiles=(v,d,lo,hi,ttl)=>{const ok=v.filter(a=>a!=null),mn=Math.min(...ok),mx=Math.max(...ok),rg=(mx-mn)||1;
  return `<div style="display:grid;grid-template-columns:repeat(auto-fill,minmax(56px,1fr));gap:3px">`+v.map((a,i)=>a==null?`<div class=cellx style="opacity:.35">${ttl}${i+1}<b>—</b></div>`:`<div class=cellx style="border-color:${a===mn?lo:a===mx?hi:'var(--line)'}">${ttl}${i+1}<b>${a.toFixed(d)}</b><i style="width:${(6+(a-mn)/rg*94).toFixed(0)}%"></i></div>`).join('')+`</div>`};
 if(T.cells){const C=T.cells,v=C.last,ok=v.filter(a=>a!=null);if(ok.length){const mn=Math.min(...ok),mx=Math.max(...ok),av=ok.reduce((a,b)=>a+b,0)/ok.length,mv=av>100,k=mv?.001:1,u=mv?' mV':' V',d=mv?0:3,sum=av*ok.length*k,pv=last('V');
  h+=`<h3 class=sec>${en?'Each cell':'Từng cell'} — ${ok.length} ${en?'values sent by the BMS':'giá trị BMS gửi'}</h3><div class=kpis>${card(en?'Lowest':'Thấp nhất',`C${v.indexOf(mn)+1} · ${mn.toFixed(d)}${u}`)}${card(en?'Highest':'Cao nhất',`C${v.indexOf(mx)+1} · ${mx.toFixed(d)}${u}`)}${card(en?'Spread':'Chênh lệch',(mx-mn).toFixed(d)+u)}${card(en?'Average':'Trung bình',av.toFixed(mv?1:4)+u)}${card(en?'Sum of cells / pack':'Tổng cell / áp pack',sum.toFixed(1)+' / '+fx(pv,1,' V'))}</div>
   <p class=mut>${en?'Latest value of each cell. Blue border = lowest, red = highest; the bar shows the position between lowest and highest.':'Giá trị mới nhất của từng cell. Viền xanh = thấp nhất, viền đỏ = cao nhất; vạch dưới cho biết vị trí giữa thấp nhất và cao nhất.'}</p>`+tiles(v,d,'#7fb0ff','#e0776a','C');
  const dr=v.map((a,i)=>a==null||C.first[i]==null?null:a-C.first[i]),dok=dr.filter(a=>a!=null);
  if(C.rows.length>1&&dok.length)h+=`<p class=mut style="margin-top:10px">${en?'Change of each cell from the first to the last record':'Mức thay đổi của từng cell từ bản ghi đầu tới bản ghi cuối'} (${u.trim()})</p>`+tiles(dr,d,'#7fb0ff','#e0776a','C')}}
 if(T.temps){const lt=T.temps.series.map(s=>{const a=s.filter(v=>v!=null);return a.length?a[a.length-1]:null});if(lt.some(v=>v!=null))h+=`<h3 class=sec>${en?'Each temperature probe':'Từng đầu dò nhiệt'} (°C)</h3>`+tiles(lt,0,'#7fb0ff','#e0776a','T')}
 h+=`<h3 class=sec>${en?'Internal resistance (DCIR from current steps)':'Nội trở (DCIR từ bước dòng)'}</h3><p class=mut>${en?'R = ΔV / ΔI, taken 10 s after the current changes by 3 A or more and holds. Pack value from the BMS pack voltage; cell values from each cell voltage.':'R = ΔV / ΔI, lấy sau 10 s kể từ lúc dòng đổi từ 3 A trở lên và giữ ổn định. Số của pack tính từ áp pack do BMS đo; số của cell tính từ áp từng cell.'}</p>`;
 if(T.dcir&&T.dcir.length){const st=e=>{const a=(e.CellMohm||[]).filter(v=>v!=null);return a.length?{n:a.length,mn:Math.min(...a),mx:Math.max(...a),av:a.reduce((p,q)=>p+q,0)/a.length}:null};
  h+=`<div class=tw><table><tr><th>t<th class=num>I (A)<th class=num>V pack<th class=num>pack (mΩ)<th class=num>cell min<th class=num>${en?'cell avg':'cell TB'}<th class=num>cell max (mΩ)<th class=num>cell</tr>`+T.dcir.map(e=>{const s=st(e);return `<tr><td>${hms(e.T)}<td class=num>${e.I0.toFixed(1)} → ${e.I1.toFixed(1)}<td class=num>${e.V0.toFixed(1)} → ${e.V1.toFixed(1)}<td class=num><b>${e.PackMohm.toFixed(1)}</b><td class=num>${s?s.mn.toFixed(2):'—'}<td class=num>${s?s.av.toFixed(2):'—'}<td class=num>${s?s.mx.toFixed(2):'—'}<td class=num>${s?s.n:0}</tr>`}).join('')+`</table></div>`;
  const le=[...T.dcir].reverse().find(e=>(e.CellMohm||[]).some(v=>v!=null));if(le)h+=`<p class=mut style="margin-top:10px">${en?'Each cell, step at':'Từng cell, bước dòng lúc'} ${hms(le.T)} (${le.I0.toFixed(1)} → ${le.I1.toFixed(1)} A) — mΩ</p>`+tiles(le.CellMohm,2,'#7fb0ff','#e0776a','C')}
 else h+=`<p class=mut>${en?'No current step of 3 A or more that held for 10 s in this run.':'Lần chạy này chưa có bước dòng nào từ 3 A trở lên giữ ổn định đủ 10 s.'}</p>`;
 h+=`<h3 class=sec>${en?'Events':'Sự kiện'} (${T.events.length})</h3>`+(T.events.length?`<div class=tw style="max-height:320px;overflow:auto"><table><tr><th>${en?'Clock':'Giờ'}<th>t<th>${en?'Kind':'Loại'}<th>${en?'Detail':'Nội dung'}</tr>${T.events.map(e=>`<tr><td>${esc(e.time)}<td>${e.t==null?'':hms(e.t)}<td>${esc(e.kind)}<td>${esc(e.text)}</tr>`).join('')}</table></div>`:`<p class=mut>—</p>`);
 if(T.bms){const B=T.bms,g={};B.names.forEach((nm,i)=>{const p=nm.indexOf('.'),m=p>0?nm.slice(0,p):'',s=p>0?nm.slice(p+1):nm;(g[m]=g[m]||[]).push({i,s})});
  const f=v=>v==null?'—':(Math.round(v*1e4)/1e4).toString(),vary=B.names.map((nm,i)=>i).filter(i=>B.series[i]);if(BSEL==null||!B.series[BSEL])BSEL=vary.length?vary[0]:null;
  h+=`<h3 class=sec>${en?'All BMS signals':'Toàn bộ tín hiệu BMS'} (${B.names.length})</h3><p class=mut>${en?'Every signal the BMS sends, decoded with the DBC loaded at run time and saved in bms.csv. Rows in bold changed during the run; click one to plot it.':'Mọi tín hiệu BMS gửi, giải mã theo DBC nạp lúc chạy và lưu trong bms.csv. Dòng in đậm là tín hiệu có đổi giá trị trong lần chạy; bấm vào để vẽ đồ thị.'}</p>`;
  if(BSEL!=null)h+=tchart(B.names[BSEL]+(B.units[BSEL]?' ('+B.units[BSEL]+')':''),B.t,[{n:B.names[BSEL].split('.').pop(),c:'#7fb0ff',d:B.series[BSEL]}],o);
  h+=`<div class=tw style="max-height:520px;overflow:auto"><table><tr><th>${en?'Signal':'Tín hiệu'}<th class=num>${en?'Latest':'Mới nhất'}<th>${en?'Unit':'Đơn vị'}<th class=num>min<th class=num>max<th class=num>${en?'Changes':'Số lần đổi'}</tr>`+Object.keys(g).map(m=>`<tr><td colspan=6 class=mut style="background:var(--bg2,rgba(127,127,127,.08))"><b>${esc(m)}</b></tr>`+g[m].map(r=>{const i=r.i,v=B.chg[i]>0;return `<tr ${v?`data-bs=${i} style="cursor:pointer;font-weight:600"`:''}><td>${esc(r.s)}<td class=num>${f(B.last[i])}<td>${esc(B.units[i]||'')}<td class=num>${f(B.min[i])}<td class=num>${f(B.max[i])}<td class=num>${B.chg[i]}</tr>`}).join('')).join('')+`</table></div>`}
 return h}
let BSEL=null;
async function teleLoad(id){const el=$('#tele');if(!el)return;try{const T=(await api('/api/run/tele?id='+encodeURIComponent(id))).tele;if(!T){el.innerHTML='';return}const y=scrollY;el.innerHTML=teleHtml(T,id);tcHover();scrollTo(0,y);el.querySelectorAll('[data-bs]').forEach(r=>r.onclick=()=>{BSEL=+r.dataset.bs;teleLoad(id)});
 el.querySelectorAll('[data-tf]').forEach(b=>b.onclick=async()=>{const f=b.dataset.tf,r=await raw('/api/run.csv?id='+encodeURIComponent(id)+'&f='+f);if(!r.ok)return;const u=URL.createObjectURL(await r.blob()),a=document.createElement('a');a.href=u;a.download=f+'-'+id+'.csv';a.click();setTimeout(()=>URL.revokeObjectURL(u),2000)})}catch(e){}}
async function pRun(id){$('#main').innerHTML=`<div class="row noprint"><button id=bk>${t('back')}</button><button id=dl>${t('dl')}</button><button id=rp>${t('fullrep')}</button><button id=pr>${t('print')}</button><span id=rm class=bad></span></div><div id=rd class=mut>…</div>`;
 $('#bk').onclick=()=>{hisSel=null;history.replaceState(null,'','#his');render()};$('#pr').onclick=()=>print();
 $('#dl').onclick=async()=>{try{const r=await raw('/api/run.csv?id='+encodeURIComponent(id));if(!r.ok)throw new Error(em((await r.json()).error));const u=URL.createObjectURL(await r.blob()),a=document.createElement('a');a.href=u;a.download='run-'+id+'.csv';a.click();setTimeout(()=>URL.revokeObjectURL(u),2000)}catch(e){$('#rm').textContent=e.message}};
 $('#rp').onclick=async()=>{$('#rm').textContent='';$('#rp').disabled=true;try{const r=await raw('/api/run.report?id='+encodeURIComponent(id));if(!r.ok)throw new Error(em((await r.json()).error));const u=URL.createObjectURL(await r.blob());const w=window.open(u,'_blank');if(!w)location.href=u;setTimeout(()=>URL.revokeObjectURL(u),60000)}catch(e){$('#rm').textContent=e.message}$('#rp').disabled=false};
 try{await setGet();const d=await api('/api/run?id='+encodeURIComponent(id)),r=d.run,k=d.kpi,f=(x,n=1)=>Number(x).toFixed(n),ts=x=>esc((x||'—').replace('T',' ').slice(0,19));$('#rd').className='';$('#rd').innerHTML=rhead()+`<h1>${t('run_t')} — ${esc(r.Model)} · ${chn(r.Channel)} ${resTag(r.Result)}</h1>
  <p class=sub>${t('prodno')}: <b>${esc(r.BarCode||'—')}</b> · ${esc(r.Flow)} · ${ts(r.StartIso)} · ${d.count} ${t('samples').toLowerCase()}${r.Source?' · '+t('src_'+r.Source):''}</p>
  ${k?`<div class=kpis><div class=card><small>SOC</small><div class=big>${f(k.socFrom)} → ${f(k.socTo)} %</div></div><div class=card><small>V</small><div class=big>${f(k.vMin)} … ${f(k.vMax)}</div></div>
   <div class=card><small>A</small><div class=big>${f(k.iMin)} … ${f(k.iMax)}</div></div><div class=card><small>${t('cap')}</small><div class=big>${(r.Source==='live'||r.Model==='tủ thật')?'—':f(k.ah,2)}</div></div><div class=card><small>${t('tmax')}</small><div class=big>${f(k.tMax)}</div></div></div>`:''}
  ${d.criteria&&d.criteria.length?`<h3 class=sec>${t('crit_t')}</h3><div class=tw><table><tr><th>${t('crit')}<th>${t('cm_lim')}<th class=num>${t('cm_meas')}<th>${t('cm_res')}</tr>${d.criteria.map(c=>`<tr><td>${esc(t('cl_'+c.Key)||c.Key)}<td>${esc(c.Limit)}<td class=num>${c.Measured?esc(c.Measured):'—'}<td>${c.Status==='pass'?`<span class="tag ok">${t('st_pass')}</span>`:c.Status==='fail'?`<span class="tag bad">${t('st_fail')}</span>`:`<span class="tag">${t('st_skip')}</span>`}</tr>`).join('')}</table></div>`:(d.run.Model&&d.run.Model!=='tủ thật'?`<p class=mut>${t('crit_none')}</p>`:'')}
  ${chart(d.points)}<div id=tele></div>
  <h3 class=sec>${t('steps')}</h3><div class=tw><table><tr><th>#<th>${t('step')}<th class=num>${t('samples')}<th class=num>SOC %<th class=num>V<th class=num>${t('avgI')}<th class=num>${t('cap')}<th class=num>${t('tmax')}</tr>
   ${d.steps.map(x=>`<tr><td>${x.index}<td>${esc(x.name)}<td class=num>${x.samples}<td class=num>${f(x.socFrom)} → ${f(x.socTo)}<td class=num>${f(x.vFrom)} → ${f(x.vTo)}<td class=num>${f(x.iAvg)}<td class=num>${f(x.ah,2)}<td class=num>${f(x.tMax)}</tr>`).join('')}</table></div>
  <h3 class=sec>${t('anom')}</h3>${d.anomalies.length?'<ul>'+d.anomalies.map(a=>`<li class=bad>${esc(tn(a))}</li>`).join('')+'</ul>':`<p class=mut>${t('noanom')}</p>`}
  <h3 class=sec>${t('info')}</h3><div class=card><div class=kv><span>${t('runid')}</span><span>${esc(r.Id)}</span><span>${t('model')}</span><span>${esc(r.Model)}</span><span>${t('ch')}</span><span>${chn(r.Channel)}</span><span>${t('barcode')}</span><span>${esc(r.BarCode||'—')}</span>
   <span>${t('flow')}</span><span>${esc(r.Flow)}</span><span>${t('started')}</span><span>${ts(r.StartIso)}</span><span>${t('ended')}</span><span>${ts(r.EndIso)}</span><span>${t('res')}</span><span>${resTag(r.Result)}</span><span>${t('why')}</span><span>${esc(r.Reasons||'—')}</span><span>${t('csv')}</span><span>${esc(d.csv)}</span></div></div>
  ${r.Source==='live'||r.Model==='tủ thật'?'':`<p class=mut>${t('simBanner')}</p>`}${signs()}`;await teleLoad(id);if(String(r.Result||'').toLowerCase()==='running')timer=setInterval(()=>{if(!document.querySelector('svg[data-tc]:hover'))teleLoad(id)},4000)}catch(e){$('#rd').textContent=t('err')+': '+e.message}}

/* ── Thiết bị ── */
const dnote=x=>(t('dn_'+x.nk)||'').replace('{a}',x.arg||'');
async function pDev(){const op=can('Operator');$('#main').innerHTML=head('dev')+`<div class=row><button id=rf class=pri ${op?'':'disabled'}>${t('probe')}</button><span id=at class=mut></span></div><p class=mut>${t('devHint')}</p><div class=tw><table id=dt></table></div><div id=cab></div>`;
 await liveGet();if(LIVE.live){const f=(x,n=0)=>Number(x).toFixed(n),ws=w=>t(w===0?'ws_0':w===15?'ws_15':w===-2?'ws_m2':'')||w;
  $('#cab').innerHTML=`<h1 style="margin-top:26px">${t('cab_t')}</h1><div class=row><button id=cr class=pri ${op?'':'disabled'}>${t('cab_read')}</button><span id=cat class=mut>${t('cab_hint')}</span></div>
   <h3 class=sec>${t('fw')}</h3><pre>${esc((LIVE.state.Version||'—').replace(/\) /g,')\n'))}</pre><div id=cbd></div>`;
  const cshow=d=>{if(d.error){$('#cat').textContent=t('err')+': '+d.error;return}if(!d.at)return;$('#cat').textContent=t('checked')+' '+d.at;
   $('#cbd').innerHTML=`<h3 class=sec>${t('dcmod')}</h3><div class=tw><table><tr><th>#<th>${t('comm')}<th>${t('work')}<th class=num>${t('vbus')}<th class=num>${t('vbat')}<th class=num>${t('vport')}<th class=num>${t('curA')}<th class=num>${t('temp')}<th>${t('alarm')}</tr>
    ${d.dc.map(m=>`<tr><td>${m.module}<td><span class="tag ${m.comm===0?'ok':'bad'}">${m.comm===0?t('c_ok'):t('c_bad')+' '+m.comm}</span><td>${esc(ws(m.work))} <span class=mut>(${m.work})</span><td class=num>${f(m.vbus)}<td class=num>${f(m.vbat,1)}<td class=num>${f(m.port,1)}<td class=num>${f(m.cur,1)}<td class=num>${f(m.temp)}<td class="${m.alarms.length?'bad':'mut'}">${m.alarms.length?esc(m.alarms.join(', ')):'—'} <span class=mut>${esc(m.alarm)}</span></tr>`).join('')}</table></div>
    <h3 class=sec>${t('acmod')}</h3><div class=tw><table><tr><th>#<th>${t('comm')}<th class=num>V DC<th class=num>A DC</tr>${d.ac.map(m=>`<tr><td>${m.module}<td><span class="tag ${m.comm===0?'ok':'bad'}">${m.comm===0?t('c_ok'):t('c_bad')+' '+m.comm}</span><td class=num>${f(m.vdc)}<td class=num>${f(m.idc,1)}</tr>`).join('')}</table></div>
    <h3 class=sec>${t('hist')}</h3><p class=mut>${t('clockNote')}</p><div class=tw><table><tr><th>#<th>${t('h_who')}<th>${t('h_code')}<th>${t('h_from')}<th>${t('h_to')}</tr>${d.history.map(h=>`<tr><td>${h.index}<td>${esc(h.who||'—')}<td class=mut>${esc(h.a)} / ${esc(h.b)}${h.name?' · ≈ '+esc(h.name):''}<td>${esc(h.start)}<td>${h.end?esc(h.end):`<span class="tag warn">${t('h_open')}</span>`}</tr>`).join('')}</table></div>`};
  $('#cr').onclick=async()=>{$('#cr').disabled=true;$('#cat').textContent='…';try{cshow(await post('/api/live/cabinet','{}'))}catch(e){$('#cat').textContent=t('err')+': '+e.message}$('#cr').disabled=false};
  try{cshow(await api('/api/live/cabinet'))}catch(e){}}
 const show=d=>{$('#at').textContent=d.at?t('checked')+' '+d.at:t('never');
  $('#dt').innerHTML=`<tr><th>${t('dname')}<th>${t('addr')}<th>${t('role')}<th>${t('state')}<th></tr>`+d.devices.map(x=>`<tr><td>${esc(x.name)}<td>${esc(x.addr)}<td class=mut>${esc(t('dr_'+x.rk))}
   <td><span class="tag ${x.check==='none'?'':x.ok?'ok':'bad'}">${x.check==='none'?t('nocheck'):x.ok?t('reach'):t('unreach')}</span><td class=mut>${esc(dnote(x))}</tr>`).join('')};
 const fail=e=>{$('#dt').innerHTML=`<tr><td class=bad>${t('err')}: ${esc(e.message)}</td></tr>`};
 $('#rf').onclick=async()=>{if(!confirm(t('probeWarn')))return;$('#rf').disabled=true;$('#at').textContent='…';try{show(await post('/api/devices/probe','{}'))}catch(e){fail(e)}$('#rf').disabled=false};
 try{show(await api('/api/devices'))}catch(e){fail(e)}}

/* ── Nghiệm thu ── */
let wz={};
async function pWiz(){$('#main').innerHTML=head('wiz')+`<div id=ws></div><div class=row><button id=wsv class=pri ${can('Operator')?'':'disabled'}>${t('saveprog')}</button><button id=wld>${t('loadprog')}</button><span id=wm class=mut></span></div>`;
 const draw=()=>{$('#ws').innerHTML=[1,2,3,4,5,6].map(i=>{const s=wz[i]||{};return `<div class="card step ${s.done?'done':''}"><h3>${i}. ${t('w'+i)}</h3><p class=mut style="margin:0 0 8px">${t('w'+i+'d')}</p>
  <div class=row><label><input type=checkbox data-w=${i} ${s.done?'checked':''}> ${t('done')}</label><input data-n=${i} value="${esc(s.note||'')}" placeholder="${t('note')}" style="flex:1;min-width:160px">${i===1?`<button id=st ${can('Operator')?'':'disabled'}>${t('selftest')}</button>`:''}</div>${i===1?'<pre id=sto hidden></pre>':''}</div>`}).join('');
  document.querySelectorAll('[data-w]').forEach(c=>c.onchange=()=>{(wz[c.dataset.w]??={}).done=c.checked;draw()});document.querySelectorAll('[data-n]').forEach(c=>c.oninput=()=>{(wz[c.dataset.n]??={}).note=c.value});
  $('#st').onclick=async()=>{const o=$('#sto');o.hidden=false;o.textContent='…';try{const r=await post('/api/selftest','{}');o.textContent=(r.allOk?'✔ OK':'✘ FAIL')+'\n'+r.checks.map(c=>`${c.ok?'✔':'✘'} ${c.device}: ${tn(c.note)}`).join('\n');(wz[1]??={}).lastSelfTest=r.allOk}catch(e){o.textContent=t('err')+': '+e.message}}};
 $('#wsv').onclick=async()=>{try{await post('/api/wizard-save?name=default',wz);$('#wm').textContent=t('saved')}catch(e){$('#wm').textContent=t('err')+': '+e.message}};
 $('#wld').onclick=async()=>{try{wz=await api('/api/wizard-load?name=default')||{};draw()}catch(e){$('#wm').textContent=t('err')+': '+e.message}};
 try{wz=await api('/api/wizard-load?name=default')||{}}catch(e){}draw()}

/* ── Trạng thái phần mềm ── */
async function pStat(){$('#main').innerHTML=head('stat')+`<div class=card id=upd><h3>${t('up_t')}</h3><div id=upb class=mut>${t('up_wait')}</div></div><div class=row id=lg></div><div class=tw><table id=stt></table></div>`;const cls={hw:'ok',sim:'run',wait:'warn',todo:'bad'};
 const adm=can('Admin');
 async function loadVer(){const box=$('#upb');box.innerHTML=t('up_wait');try{const v=await api('/api/version');
   if(!v.repo){box.innerHTML=`<div>${t('up_cur')}: <b>${esc(v.current)}</b></div><div class=mut style="margin-top:4px">${t('up_norepo')}</div>`;return}
   let h=`<div class=kv><span>${t('up_cur')}</span><span>${esc(v.current)} · ${esc(v.localHead)}</span><span>${t('up_branch')}</span><span>${esc(v.branch)}</span></div>`;
   if(v.behind>0){h+=`<div class=banner style="margin-top:8px;background:#2a2410;border-color:#8a6d1f;color:#e8e2c8"><b>${t('up_new')}</b> · ${v.behind} ${t('up_commit')} · ${esc(v.latestHash)} “${esc(v.latestSubject)}” (${esc(v.latestDate)})</div>
     <div class=row style="margin-top:8px">${adm?`<button id=upgo class=pri ${v.clean&&!v.busy?'':'disabled'}>${t('up_apply')}</button>`:''}<button id=uprf>${t('up_check')}</button></div>`;
     if(!v.clean)h+=`<div class=mut>${t('up_dirtyNote')}</div>`;if(v.busy)h+=`<div class=mut>${t('up_busyNote')}</div>`;}
   else h+=`<div class=mut style="margin-top:8px">${t('up_none')}</div><div class=row style="margin-top:6px"><button id=uprf>${t('up_check')}</button></div>`;
   box.innerHTML=h;
   if($('#uprf'))$('#uprf').onclick=loadVer;
   if($('#upgo'))$('#upgo').onclick=async()=>{if(!confirm(t('up_apply')+'?'))return;$('#upgo').disabled=true;box.insertAdjacentHTML('beforeend',`<div id=upm class=mut>…</div>`);try{const r=await post('/api/update','{}');$('#upm').innerHTML=`<b class="${r.ok?'ok':'bad'}">${r.ok?t('up_done'):t('up_fail')}</b><pre style="white-space:pre-wrap">${esc(r.log||'')}</pre>`}catch(e){$('#upm').innerHTML=`<b class=bad>${esc(e.message)}</b>`;$('#upgo').disabled=false}};
  }catch(e){box.innerHTML=`<span class=bad>${t('err')}: ${esc(e.message)}</span>`}}
 loadVer();
 try{const s=await api('/api/status');$('#lg').innerHTML=Object.keys(cls).map(k=>`<span class="tag ${cls[k]}">${t('lv_'+k)}: ${s.filter(x=>x.Level===k).length}</span>`).join('');
  $('#stt').innerHTML=`<tr><th>${t('area')}<th>${t('item')}<th>${t('level')}<th></tr>`+s.map(x=>{const e=lang==='en';return `<tr><td class=mut>${esc(e?x.AreaEn:x.Area)}<td>${esc(e?x.NameEn:x.Name)}<td><span class="tag ${cls[x.Level]}">${t('lv_'+x.Level)}</span><td class=mut>${esc(e?x.NoteEn:x.Note)}</tr>`}).join('')}catch(e){$('#stt').innerHTML=`<tr><td class=bad>${t('err')}: ${esc(e.message)}</td></tr>`}}

/* ── Tài khoản · người dùng · nhật ký ── */
const csvRow=l=>{const o=[];let c='',q=false;for(let i=0;i<l.length;i++){const ch=l[i];if(q){if(ch==='"'){if(l[i+1]==='"'){c+='"';i++}else q=false}else c+=ch}else if(ch==='"')q=true;else if(ch===','){o.push(c);c=''}else c+=ch}o.push(c);return o};
async function pAcc(){const adm=can('Admin');$('#main').innerHTML=head('acc')+(me.auth?'':`<div class=banner>${t('authOff')}</div>`)+`<div class=two><div class=card><h3>${esc(me.user)} <span class=tag>${t('r_'+me.role)}</span></h3><p class=mut>${t('roleNote')}</p>
  ${me.auth?`<form id=pf><div class=row><input id=po type=password placeholder="${t('oldpass')}" autocomplete=current-password required><input id=pn type=password placeholder="${t('newpass')}" autocomplete=new-password required><button>${t('change')}</button></div><div id=pm class=mut></div></form>`:''}</div>
  ${adm?`<div class=card><h3>${t('adduser')}</h3><form id=uf><div class=row><input id=un placeholder="${t('user')}" autocomplete=off required size=14><select id=ur>${['Viewer','Operator','Admin'].map(r=>`<option value="${r}">${t('r_'+r)}</option>`).join('')}</select></div>
   <div class=row><input id=up type=password placeholder="${t('passOpt')}" autocomplete=new-password style="flex:1"><button class=pri>${t('apply')}</button></div><div id=um class=mut></div></form></div>`:''}</div>
  ${adm?`<h3 class=sec>${t('users')}</h3><div class=tw><table id=ut></table></div><h3 class=sec>${t('audit')}</h3><div class=tw><table id=at2></table></div>`:''}`;
 if(me.auth)$('#pf').onsubmit=async ev=>{ev.preventDefault();try{await post('/api/password',{old:$('#po').value,pass:$('#pn').value});$('#pm').className='ok';$('#pm').textContent=t('changed');$('#pf').reset()}catch(e){$('#pm').className='bad';$('#pm').textContent=e.message}};
 if(!adm)return;
 const load=async()=>{try{const u=await api('/api/users');$('#ut').innerHTML=u.length?`<tr><th>${t('user')}<th>${t('role')}<th></tr>`+u.map(x=>`<tr><td>${esc(x.name)}<td>${t('r_'+x.role)}<td><button class=danger data-du="${esc(x.name)}" ${x.name===me.user?'disabled':''}>${t('del')}</button></tr>`).join(''):`<tr><td class=mut>—</td></tr>`;
   document.querySelectorAll('[data-du]').forEach(b=>b.onclick=async()=>{if(!confirm(t('confirmDel')+' "'+b.dataset.du+'"?'))return;try{await post('/api/users/delete',{user:b.dataset.du})}catch(e){alert(e.message)}load()});
   const a=await api('/api/audit');$('#at2').innerHTML=`<tr><th>${t('when')}<th>${t('who')}<th>${t('action')}<th>${t('detail')}</tr>`+a.map(l=>{const c=csvRow(l);return `<tr><td>${esc((c[0]||'').replace('T',' ').slice(0,19))}<td>${esc(c[1])}<td>${esc(c[2])}<td class=mut>${esc(c[3]||'')}</tr>`}).join('')}catch(e){$('#ut').innerHTML=`<tr><td class=bad>${t('err')}: ${esc(e.message)}</td></tr>`}};
 $('#uf').onsubmit=async ev=>{ev.preventDefault();try{await post('/api/users',{user:$('#un').value.trim(),role:$('#ur').value,pass:$('#up').value});$('#um').className='ok';$('#um').textContent=t('saved');$('#uf').reset();load()}catch(e){$('#um').className='bad';$('#um').textContent=e.message}};
 load()}
addEventListener('hashchange',()=>{const p=location.hash.slice(1);if(!authed)return;if(p.startsWith('his:')&&p.length>4){page='his';hisSel=p.slice(4);nav();render()}else if(PAGES.includes(p)&&p!==page){page=p;hisSel=null;nav();render()}});
{const h=location.hash.slice(1).split(':');if(h[0]==='his'&&h[1]){page='his';hisSel=h[1]}}
document.documentElement.lang=lang;boot();
</script></body></html>
""";
}
