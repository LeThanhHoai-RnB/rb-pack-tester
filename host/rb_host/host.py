"""
host.py — App host: nạp profile + start lên controller, nhận telemetry, log DB, in live.
CLEAN-ROOM (Red-Blue).

Dùng 1 kết nối TCP cổng PORT_CMD: host gửi lệnh, controller stream khung HT_TELEMETRY.

  python -m rb_host.host --controller 192.168.1.30 --barcode PACK001
  python -m rb_host.host --demo            # không cần controller: sinh telemetry giả
"""
import argparse, socket, time, math, struct
from . import proto
from .db import DB

# profile demo: CC 10A tới 750V, rest 5s
DEMO_PROFILE = [
    {"type": proto.STEP_CC,   "target": 10.0, "v_cutoff": 750.0, "i_cutoff": 1.0},
    {"type": proto.STEP_REST, "duration_ms": 5000},
    {"type": proto.STEP_END},
]

def recv_frames(sock, buf):
    """yield (type, payload) từ stream TCP; buf là bytearray tích luỹ."""
    while True:
        h = proto.parse_header(buf)
        if not h: return
        t, ln, hsize = h
        if len(buf) < hsize + ln: return
        payload = bytes(buf[hsize:hsize+ln])
        del buf[:hsize+ln]
        yield t, payload

def run_real(args, db):
    s = socket.create_connection((args.controller, proto.PORT_CMD), timeout=5)
    print(f"Đã nối controller {args.controller}:{proto.PORT_CMD}")
    s.sendall(proto.pack_profile(args.ch, DEMO_PROFILE))
    s.sendall(proto.cmd_start(args.ch))
    runs = {}   # ch -> run_id
    buf = bytearray()
    t0 = time.time()
    try:
        while True:
            data = s.recv(4096)
            if not data: break
            buf.extend(data)
            for t, payload in recv_frames(s, buf):
                if t == proto.HT_TELEMETRY:
                    for rec in proto.parse_telemetry(payload):
                        handle_rec(db, runs, rec, int((time.time()-t0)*1000), args.barcode)
    except KeyboardInterrupt:
        s.sendall(proto.cmd_stop(args.ch))
    finally:
        db.close(); s.close()

def handle_rec(db, runs, rec, t_ms, barcode):
    ch = rec["ch"]; st = rec["state"]
    if ch not in runs and st != 0:         # bắt đầu log khi rời IDLE
        runs[ch] = db.start_run(ch, barcode, "demo")
    if ch in runs:
        db.add_sample(runs[ch], t_ms, rec)
        if st in (8, 9):                   # DONE / ERROR
            db.end_run(runs[ch], proto.STATE_NAME[st], rec["err"]); db.commit()
            print(f"ch{ch} KẾT THÚC: {proto.STATE_NAME[st]} err={proto.ERR_NAME.get(rec['err'],rec['err'])}")
            del runs[ch]
        else:
            print(f"ch{ch} {proto.STATE_NAME.get(st,st):10} step{rec['step_idx']} "
                  f"V={rec['meas_v']:.1f} I={rec['meas_i']:.1f} SOC={rec['soc']:.0f} "
                  f"online={rec['online']} valid={rec['valid']} hv={rec['hv']}")

def run_demo(db, args):
    """Sinh telemetry giả để test host+DB+dashboard mà không cần controller."""
    print("DEMO: sinh telemetry giả, log vào", args.db)
    runs = {0: db.start_run(0, args.barcode, "demo")}
    t0 = time.time()
    try:
        # mô phỏng: WAKE->WAIT->PRECHARGE->CLOSE->RUN... tới DONE
        seq = [1,2,3,4] + [5]*40 + [6,8]
        for i, st in enumerate(seq):
            t = time.time() - t0
            v = 700 + i*1.3
            rec = dict(ch=0, state=st, err=0, pack_v=700+2*math.sin(t),
                       pack_i=10.0, soc=50+i*0.5, max_temp=25+math.sin(t),
                       meas_v=v, meas_i=10.0, online=1, valid=1, hv=1, step_idx=0)
            handle_rec(db, runs, rec, int(t*1000), args.barcode)
            time.sleep(0.1)
    finally:
        db.close()

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--controller", default=None, help="IP controller")
    ap.add_argument("--ch", type=int, default=0)
    ap.add_argument("--barcode", default="PACK001")
    ap.add_argument("--db", default="rb_tester.db")
    ap.add_argument("--demo", action="store_true")
    args = ap.parse_args()
    db = DB(args.db)
    if args.demo or not args.controller:
        run_demo(db, args)
    else:
        run_real(args, db)

if __name__ == "__main__":
    main()
