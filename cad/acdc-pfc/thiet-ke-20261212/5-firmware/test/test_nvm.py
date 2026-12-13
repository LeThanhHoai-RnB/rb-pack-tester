"""test_nvm.py - bang tham so qua CAN, hieu chuan, dong goi / nap ban luu, hai o A/B (afe_nvm.c).
Flash duoc mo phong bang 2 mang byte o phia Python; ham ghi flash that (hal_flash.c) CHUA duoc chay."""
import ctypes, struct, sys, zlib
from afe_host import Bench, ST
import gen_dbc
from tkit import Suite

KEY = gen_dbc.PAR_UNLOCK_KEY
F = lambda x: struct.unpack("<I", struct.pack("<f", x))[0]
U2F = lambda r: struct.unpack("<f", struct.pack("<I", int(r) & 0xFFFFFFFF))[0]

def req(b, op, pid=0, val=0, wait=3):
    """Gui 1 ParReq, tra ParRsp (dict) hoac None."""
    b.rx.pop("ParRsp", None)
    b.fw.can_rx(gen_dbc.msg_id("ParReq", b.addr), gen_dbc.encode("ParReq", Op=op, ParId=pid, Value=val))
    b.step_ms(wait)
    return b.rx.get("ParRsp")

def pack(b):
    """Vai tro cua vong chinh + hal_flash_store: lay ban luu neu core dang yeu cau."""
    buf = (ctypes.c_uint8 * 1024)()
    n = b.fw.L.h_nvm_save_begin(buf, 1024)
    return bytes(buf[:n])

def load(b, blob):
    buf = (ctypes.c_uint8 * max(len(blob), 1))(*blob)
    return b.fw.L.h_nvm_load(buf, len(blob))

def pick(a, bb):
    A = (ctypes.c_uint8 * max(len(a), 1))(*a); B = (ctypes.c_uint8 * max(len(bb), 1))(*bb)
    return b_pick(A, len(a), B, len(bb))

def make_blob(entries, seq=1):
    """Tu dung ban luu o phia Python (doc lap voi ma C): entries = [(id, kieu, raw)]."""
    hdr = struct.pack("<IHHI", 0x31504252, 1, len(entries), seq)
    pay = b"".join(struct.pack("<HBBI", i, t, 0, r) for i, t, r in entries)
    crc = zlib.crc32(pay) ^ ((zlib.crc32(hdr) * 0x9E3779B1) & 0xFFFFFFFF)
    return hdr + struct.pack("<I", crc) + pay

def unlock_write_save(b, writes):
    r = req(b, 5, 0, KEY); assert r and r["Result"] == 0, "UNLOCK: %s" % r
    for pid, raw in writes:
        r = req(b, 2, pid, raw); assert r and r["Result"] == 0, "WRITE 0x%04X: %s" % (pid, r)
    r = req(b, 3)
    assert r is None, "SAVE phai tra loi SAU khi ghi flash: %s" % r
    blob = pack(b); assert len(blob) > 16, "khong co ban luu"
    return blob

def main():
    global b_pick
    S = Suite("test_nvm")
    b0 = Bench(); L = b0.fw.L
    L.h_nvm_load.argtypes = [ctypes.POINTER(ctypes.c_uint8), ctypes.c_uint32]; L.h_nvm_load.restype = ctypes.c_uint32
    L.h_nvm_pick.argtypes = [ctypes.POINTER(ctypes.c_uint8), ctypes.c_uint32, ctypes.POINTER(ctypes.c_uint8), ctypes.c_uint32]; L.h_nvm_pick.restype = ctypes.c_int
    L.h_nvm_save_begin.argtypes = [ctypes.POINTER(ctypes.c_uint8), ctypes.c_uint32]; L.h_nvm_save_begin.restype = ctypes.c_uint32
    L.h_nvm_save_end.argtypes = [ctypes.c_int]
    L.h_par_count.restype = ctypes.c_uint32
    L.h_par_desc.argtypes = [ctypes.c_uint32, ctypes.POINTER(ctypes.c_uint32), ctypes.POINTER(ctypes.c_uint32), ctypes.POINTER(ctypes.c_float), ctypes.POINTER(ctypes.c_float)]
    b_pick = L.h_nvm_pick

    def table():
        n = L.h_par_count()
        S.check(n == len(gen_dbc.PARAMS), "so tham so: C %d, bang %d" % (n, len(gen_dbc.PARAMS)))
        i_ = ctypes.c_uint32(); t_ = ctypes.c_uint32(); lo = ctypes.c_float(); hi = ctypes.c_float()
        b = Bench(); b.boot()
        for k, (pid, name, typ, mn, mx, unit, note) in enumerate(gen_dbc.PARAMS):
            L.h_par_desc(k, ctypes.byref(i_), ctypes.byref(t_), ctypes.byref(lo), ctypes.byref(hi))
            S.check(i_.value == pid and t_.value == (0 if typ == "f" else 1), "dong %d: ma 0x%04X kieu %d, bang 0x%04X %s" % (k, i_.value, t_.value, pid, typ))
            S.check(abs(lo.value - mn) <= 1e-6 * max(1, abs(mn)) and abs(hi.value - mx) <= 1e-6 * max(1, abs(mx)), "0x%04X gioi han C %g..%g, bang %g..%g" % (pid, lo.value, hi.value, mn, mx))
            nm = ("scale." + name) if name.startswith("cal[") else ("par." + name)
            v = b.fw.get(nm)
            S.check(mn <= v <= mx, "mac dinh cua %s = %g nam ngoai gioi han %g..%g" % (name, v, mn, mx))
        S.check(len(set(p[0] for p in gen_dbc.PARAMS)) == n, "ma tham so bi trung")
        return "%d tham so: ma, kieu, gioi han khop bang-ban-tin.md; moi gia tri mac dinh nam trong gioi han" % n

    def read_ops():
        b = Bench(); b.boot()
        r = req(b, 1, 0x0102); S.check(r and r["Result"] == 0 and abs(U2F(r["Value"]) - 50.0) < 1e-6, "READ f_nom: %s" % r)
        r = req(b, 1, 0x0405); S.check(r and r["Result"] == 0 and r["Value"] == 500, "READ can_timeout_ms: %s" % r)
        r = req(b, 1, 0x7777); S.check(r and r["Result"] == 1, "ma la phai tra E_ID: %s" % r)
        seen = []
        for k in range(len(gen_dbc.PARAMS)):
            r = req(b, 6, k); S.check(r and r["Result"] == 0, "READ_IDX %d: %s" % (k, r)); seen.append((int(r["ParId"]), int(r["Type"])))
        S.check(seen == [(p[0], 0 if p[2] == "f" else 1) for p in gen_dbc.PARAMS], "READ_IDX khong khop bang")
        r = req(b, 6, len(gen_dbc.PARAMS)); S.check(r and r["Result"] == 1, "READ_IDX vuot bang: %s" % r)
        r = req(b, 7); S.check(r and r["ParId"] == len(gen_dbc.PARAMS) and (int(r["Value"]) & 1) == 0, "INFO: %s" % r)
        r = req(b, 99); S.check(r and r["Result"] == 6, "lenh la: %s" % r)
        w = int(b.fw.get("prot.warn")); st = b.rx["Status"]
        S.check((w & (1 << 9)) and st["NvmValid"] == 0, "chua co ban luu phai canh bao NVM_DEFAULT (warn 0x%X, NvmValid %s)" % (w, st["NvmValid"]))
        return "READ, READ_IDX (liet ke %d tham so), INFO; chua co ban luu -> canh bao NVM_DEFAULT" % len(seen)

    def write_guard():
        b = Bench(); b.boot()
        r = req(b, 2, 0x0205, F(11.0)); S.check(r["Result"] == 4 and abs(b.fw.get("par.droop_v") - 17.6) < 1e-4, "ghi khi chua mo khoa: %s" % r)
        r = req(b, 5, 0, 0x12345678); S.check(r["Result"] == 4, "khoa sai: %s" % r)
        r = req(b, 2, 0x0205, F(11.0)); S.check(r["Result"] == 4, "khoa sai roi van ghi duoc")
        r = req(b, 5, 0, KEY); S.check(r["Result"] == 0, "UNLOCK: %s" % r)
        r = req(b, 2, 0x0205, F(11.0)); S.check(r["Result"] == 0 and abs(b.fw.get("par.droop_v") - 11.0) < 1e-6, "ghi hop le: %s" % r)
        r = req(b, 2, 0x0205, F(60.0)); S.check(r["Result"] == 2 and abs(b.fw.get("par.droop_v") - 11.0) < 1e-6, "ngoai gioi han: %s" % r)
        r = req(b, 2, 0x0205, 0x7FC00000); S.check(r["Result"] == 2, "NaN phai bi tu choi: %s" % r)
        r = req(b, 2, 0x0208, F(200.0)); S.check(r["Result"] == 2 and abs(b.fw.get("par.i_max") - 135.0) < 1e-6, "i_max 200 A phai bi tu choi: %s" % r)
        r = req(b, 2, 0x0405, 100); S.check(r["Result"] == 2, "uint ngoai gioi han: %s" % r)
        r = req(b, 2, 0x0408, 0); S.check(r["Result"] == 2 and int(b.fw.get("par.discharge_try_max")) == 3, "so lan thu xa = 0 (khong gioi han) phai bi tu choi: %s" % r)
        r = req(b, 2, 0x7777, 1); S.check(r["Result"] == 1, "ma la: %s" % r)
        b.step_ms(60100)
        r = req(b, 2, 0x0205, F(15.0)); S.check(r["Result"] == 4, "khoa phai tu dong lai sau 60 s: %s" % r)
        return "chua mo khoa / khoa sai / het 60 s -> E_LOCKED; ngoai gioi han, NaN -> E_RANGE; ma la -> E_ID"

    def busy_when_running():
        b = Bench(); b.boot(); S.check(req(b, 5, 0, KEY)["Result"] == 0, "UNLOCK")
        b.start(); S.check(b.state() == "RUN", "khong vao RUN: %s" % b.state())
        r = req(b, 2, 0x0205, F(11.0)); S.check(r["Result"] == 3 and abs(b.fw.get("par.droop_v") - 17.6) < 1e-4, "ghi khi dang chay: %s" % r)
        r = req(b, 3); S.check(r and r["Result"] == 3 and int(b.fw.get("nvm.save_req")) == 0, "luu khi dang chay: %s" % r)
        r = req(b, 4); S.check(r["Result"] == 3, "ve mac dinh khi dang chay: %s" % r)
        r = req(b, 1, 0x0205); S.check(r["Result"] == 0, "doc khi dang chay phai duoc: %s" % r)
        return "dang RUN: WRITE / SAVE / DEFAULTS -> E_BUSY, READ van duoc"

    def save_reload():
        b = Bench(); b.boot()
        blob = unlock_write_save(b, [(0x0205, F(11.0)), (0x0405, 800), (0x1006, F(1.0030)), (0x1007, F(0.9975)), (0x0110, 1), (0x0408, 2), (0x0409, 120000)])
        L.h_nvm_save_end(1); b.step_ms(3)
        r = b.rx.get("ParRsp"); S.check(r and r["Op"] == 3 and r["Result"] == 0 and r["Value"] == 1, "tra loi SAVE: %s" % r)
        S.check(int(b.fw.get("nvm.valid")) == 1 and int(b.fw.get("nvm.dirty")) == 0, "co sau khi luu")
        # "tat nguon": khoi tao lai tu dau roi nap ban luu
        b2 = Bench(fw=b.fw)
        S.check(abs(b2.fw.get("par.droop_v") - 17.6) < 1e-4 and int(b2.fw.get("par.app_mode")) == 0, "khoi tao lai phai ve mac dinh")
        n = load(b2, blob); b2.boot()
        S.check(n == len(gen_dbc.PARAMS), "so muc nap %d" % n)
        S.check(abs(b2.fw.get("par.droop_v") - 11.0) < 1e-6 and int(b2.fw.get("par.can_timeout_ms")) == 800 and int(b2.fw.get("par.app_mode")) == 1, "tham so khong duoc khoi phuc")
        S.check(int(b2.fw.get("par.discharge_try_max")) == 2 and int(b2.fw.get("par.discharge_cool_ms")) == 120000, "tham so xa khong duoc khoi phuc: %d, %d" % (int(b2.fw.get("par.discharge_try_max")), int(b2.fw.get("par.discharge_cool_ms"))))
        S.check(abs(b2.fw.get("scale.cal[6]") - 1.0030) < 1e-6 and abs(b2.fw.get("scale.cal[7]") - 0.9975) < 1e-6, "hieu chuan khong duoc khoi phuc")
        w = int(b2.fw.get("prot.warn")); st = b2.rx["Status"]
        S.check(not (w & (1 << 9)) and st["NvmValid"] == 1 and int(b2.fw.get("nvm.seq")) == 1, "sau khi nap: warn 0x%X, NvmValid %s" % (w, st["NvmValid"]))
        return "ban luu %d byte; sau khoi dong lai: droop 11 V, timeout 800 ms, app_mode 1, so lan thu xa 2, thoi gian nguoi 120 s, cal 1.0030 / 0.9975 duoc khoi phuc" % len(blob)

    def corrupt():
        b = Bench(); b.boot()
        blob = unlock_write_save(b, [(0x0205, F(11.0))]); L.h_nvm_save_end(1)
        bad = 0
        for pos in (0, 5, 9, 13, 20, len(blob) - 1):
            x = bytearray(blob); x[pos] ^= 0x04
            b2 = Bench(fw=b.fw); n = load(b2, bytes(x)); b2.boot()
            S.check(n == 0 and int(b2.fw.get("nvm.valid")) == 0 and abs(b2.fw.get("par.droop_v") - 17.6) < 1e-4, "ban hong (byte %d) van duoc nap" % pos)
            S.check(int(b2.fw.get("prot.warn")) & (1 << 9), "ban hong phai canh bao NVM_DEFAULT")
            bad += 1
        b2 = Bench(fw=b.fw); S.check(load(b2, blob[:40]) == 0, "ban cut ngan van duoc nap")
        b2 = Bench(fw=b.fw); S.check(load(b2, b"\xFF" * 1024) == 0 and load(b2, b"") == 0, "flash trang / rong van duoc nap")
        return "lat 1 bit o %d vi tri, cat ngan, flash trang -> tu choi, chay mac dinh + canh bao" % bad

    def slots():
        b = Bench(); b.boot()
        e = [(0x0205, 0, F(11.0))]
        A = make_blob(e, 5); B = make_blob(e, 6)
        S.check(load(b, A) == 1, "ban luu tu dung o phia Python khong duoc C chap nhan (dinh dang / CRC lech)")
        S.check(pick(A, B) == 1 and pick(B, A) == 0, "phai chon o co so thu tu lon hon")
        x = bytearray(B); x[20] ^= 1
        S.check(pick(A, bytes(x)) == 0 and pick(bytes(x), A) == 1, "o hong phai bi loai")
        S.check(pick(bytes(x), b"\xFF" * 64) == -1, "ca hai o hong phai tra -1")
        S.check(pick(make_blob(e, 0xFFFFFFFF), make_blob(e, 0)) == 1, "tran so thu tu: 0 moi hon 0xFFFFFFFF")
        return "o A/B: chon so thu tu lon hon, loai o hong, chiu duoc tran so thu tu; dinh dang khop ban tu dung doc lap"

    def compat():
        b = Bench(); b.boot()
        blob = make_blob([(0x0205, 0, F(11.0)), (0x7777, 0, F(1.0)), (0x0208, 0, F(500.0)), (0x0405, 0, 800), (0x0405, 1, 900)], 3)
        b2 = Bench(fw=b.fw); n = load(b2, blob)
        S.check(n == 2 and int(b2.fw.get("nvm.n_rejected")) == 3, "nhan %d, bo %d" % (n, int(b2.fw.get("nvm.n_rejected"))))
        S.check(abs(b2.fw.get("par.droop_v") - 11.0) < 1e-6 and abs(b2.fw.get("par.i_max") - 135.0) < 1e-6 and int(b2.fw.get("par.can_timeout_ms")) == 900, "gia tri sau khi nap")
        return "ban luu co ma la, gia tri ngoai gioi han (i_max 500 A), sai kieu: bo 3 muc, nhan 2 muc con lai"

    def save_fail():
        b = Bench(); b.boot()
        unlock_write_save(b, [(0x0205, F(11.0))]); L.h_nvm_save_end(0); b.step_ms(3)
        r = b.rx.get("ParRsp"); S.check(r and r["Op"] == 3 and r["Result"] == 5, "tra loi khi ghi loi: %s" % r)
        S.check(int(b.fw.get("prot.warn")) & (1 << 10) and int(b.fw.get("nvm.seq")) == 0 and int(b.fw.get("nvm.dirty")) == 1, "co sau khi ghi loi")
        S.check(req(b, 3) is None and len(pack(b)) > 16, "khong luu lai duoc sau khi loi")
        L.h_nvm_save_end(1); b.step_ms(3)
        S.check(not (int(b.fw.get("prot.warn")) & (1 << 10)) and int(b.fw.get("nvm.seq")) == 1, "luu lai thanh cong phai xoa canh bao")
        return "ghi flash loi -> E_FAIL + canh bao NVM_FAIL, so thu tu khong tang; luu lai duoc"

    def calibration():
        b = Bench(); b.boot(); b.v_force = 800.0; b.step_ms(50)
        v0 = b.fw.get("m.v1") + b.fw.get("m.v2")
        S.check(req(b, 5, 0, KEY)["Result"] == 0, "UNLOCK")
        req(b, 2, 0x1006, F(1.003)); req(b, 2, 0x1007, F(1.003)); b.step_ms(20)
        v1 = b.fw.get("m.v1") + b.fw.get("m.v2")
        S.check(abs(v1 / v0 - 1.003) < 2e-4, "hieu chuan +0.3 %%: %.2f -> %.2f V" % (v0, v1))
        r = req(b, 4); S.check(r["Result"] == 0, "DEFAULTS: %s" % r); b.step_ms(20)
        v2 = b.fw.get("m.v1") + b.fw.get("m.v2")
        S.check(abs(v2 - v0) < 0.2 and abs(b.fw.get("scale.cal[6]") - 1.0) < 1e-6, "ve mac dinh: %.2f V" % v2)
        return "he so 1.003 tren 2 kenh ap bus: so do %.1f -> %.1f V (+0.30 %%); DEFAULTS tra ve %.1f V" % (v0, v1, v2)

    def grid_60hz():
        b = Bench(vll=480.0, f=60.0); b.boot(); b.step_ms(1500)
        S.check(int(b.fw.get("prot.grid_ok")) == 0, "luoi 480 V 60 Hz voi dinh muc 400 V 50 Hz phai KHONG dat")
        S.check(req(b, 5, 0, KEY)["Result"] == 0, "UNLOCK")
        for pid, v in ((0x0100, 480.0), (0x0101, 480.0), (0x0102, 60.0)):
            r = req(b, 2, pid, F(v)); S.check(r["Result"] == 0, "WRITE 0x%04X: %s" % (pid, r))
        b.step_ms(2500)
        S.check(int(b.fw.get("nvm.reinit_req")) == 0, "PLL chua duoc khoi dong lai")
        S.check(int(b.fw.get("prot.grid_ok")) == 1 and abs(b.fw.get("pll.f_hz") - 60.0) < 0.05, "sau khi doi dinh muc: grid_ok %d, f %.2f" % (int(b.fw.get("prot.grid_ok")), b.fw.get("pll.f_hz")))
        b.start()
        S.check(b.state() == "RUN", "khong khoi dong duoc o 480 V 60 Hz: %s %s" % (b.state(), b.fw.fault_names()))
        return "doi dinh muc sang 480 V / 60 Hz qua CAN: PLL khoa lai %.2f Hz, trinh tu khoi dong toi RUN (mo hinh hanh vi, KHONG co mach luc)" % b.fw.get("pll.f_hz")

    S.run("bang tham so khop bang-ban-tin.md", table)
    S.run("doc tham so qua CAN", read_ops)
    S.run("khoa ghi, gioi han, ma la", write_guard)
    S.run("cam ghi / luu khi dang chay", busy_when_running)
    S.run("luu -> khoi dong lai -> nap", save_reload)
    S.run("ban luu hong bi tu choi", corrupt)
    S.run("hai o A/B", slots)
    S.run("ban luu cua phien ban khac", compat)
    S.run("ghi flash that bai", save_fail)
    S.run("hieu chuan kenh do ap bus", calibration)
    S.run("doi dinh muc luoi 480 V / 60 Hz", grid_60hz)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
