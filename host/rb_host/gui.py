"""
gui.py — GUI web soạn step + điều khiển + theo dõi (chỉ stdlib). CLEAN-ROOM (Red-Blue).
  python -m rb_host.gui                         # demo (không cần controller)
  python -m rb_host.gui --controller <IP>       # nối controller thật
rồi mở http://localhost:8090

Tính năng: soạn profile (CC/CV/CP/REST/LOOP), lưu/nạp (JSON trong profiles/),
gửi+start/stop theo kênh, live telemetry.
"""
import argparse, json, os, socket, threading, time, queue, math
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import urlparse, parse_qs
from . import proto
from .db import DB

PROF_DIR = "profiles"

class ControllerLink:
    """Giữ kết nối controller ở thread nền: gửi lệnh, nhận telemetry -> cache + DB."""
    def __init__(self, host, port, demo, db):
        self.host, self.port, self.demo, self.db = host, port, demo, db
        self.tele = {}                 # ch -> rec
        self.lock = threading.Lock()
        self.sendq = queue.Queue()
        self.runs = {}                 # ch -> run_id
        self.connected = False
        threading.Thread(target=self._run, daemon=True).start()

    def send_profile_start(self, ch, steps, barcode="GUI"):
        self.sendq.put(("start", ch, steps, barcode))

    def send_stop(self, ch):
        self.sendq.put(("stop", ch, None, None))

    def snapshot(self):
        with self.lock:
            return {str(k): v for k, v in self.tele.items()}, self.connected

    def _log(self, rec):
        if not self.db: return
        ch = rec["ch"]; st = rec["state"]
        if ch not in self.runs and st != 0:
            self.runs[ch] = self.db.start_run(ch, "GUI", "gui")
        if ch in self.runs:
            self.db.add_sample(self.runs[ch], int(time.time()*1000)%2_000_000_000, rec)
            if st in (8, 9):
                self.db.end_run(self.runs[ch], proto.STATE_NAME.get(st, str(st)), rec["err"]); self.db.commit()
                del self.runs[ch]

    # ---- demo: sinh telemetry giả, phản ứng với start/stop ----
    def _demo_run(self):
        self.connected = True
        active = {}  # ch -> step index time
        t0 = time.time()
        while True:
            # nhận lệnh
            try:
                while True:
                    cmd = self.sendq.get_nowait()
                    if cmd[0] == "start": active[cmd[1]] = time.time()
                    elif cmd[0] == "stop": active.pop(cmd[1], None)
            except queue.Empty:
                pass
            now = time.time()
            for ch in range(3):
                if ch in active:
                    el = now - active[ch]
                    st = 1 if el < 0.5 else 2 if el < 1 else 3 if el < 1.5 else 4 if el < 2 else 5 if el < 12 else 8
                    v = 650 + min(el, 12) * 8
                    rec = dict(ch=ch, state=st, err=0, pack_v=700 + 2*math.sin(now),
                               pack_i=10.0, soc=50 + el, max_temp=25 + math.sin(now),
                               meas_v=v, meas_i=10.0 if st == 5 else 0.0,
                               online=1, valid=1, hv=1, step_idx=0)
                    with self.lock: self.tele[ch] = rec
                    self._log(rec)
                    if st == 8: active.pop(ch, None)
            time.sleep(0.2)

    def _run(self):
        if self.demo:
            self._demo_run(); return
        buf = bytearray()
        while True:
            try:
                s = socket.create_connection((self.host, self.port), timeout=5)
                s.settimeout(0.1); self.connected = True; buf.clear()
                while True:
                    # gửi lệnh đang chờ
                    try:
                        while True:
                            cmd = self.sendq.get_nowait()
                            if cmd[0] == "start":
                                s.sendall(proto.pack_profile(cmd[1], cmd[2]))
                                s.sendall(proto.cmd_start(cmd[1]))
                            elif cmd[0] == "stop":
                                s.sendall(proto.cmd_stop(cmd[1]))
                    except queue.Empty:
                        pass
                    # nhận telemetry
                    try:
                        data = s.recv(4096)
                        if not data: break
                        buf.extend(data)
                        while True:
                            h = proto.parse_header(buf)
                            if not h: break
                            t, ln, hs = h
                            if len(buf) < hs + ln: break
                            payload = bytes(buf[hs:hs+ln]); del buf[:hs+ln]
                            if t == proto.HT_TELEMETRY:
                                for rec in proto.parse_telemetry(payload):
                                    with self.lock: self.tele[rec["ch"]] = rec
                                    self._log(rec)
                    except socket.timeout:
                        pass
            except Exception:
                self.connected = False; time.sleep(2)

# ---------------- HTTP ----------------
LINK = None

def list_profiles():
    os.makedirs(PROF_DIR, exist_ok=True)
    return sorted(f[:-5] for f in os.listdir(PROF_DIR) if f.endswith(".json"))

def load_profile(name):
    with open(os.path.join(PROF_DIR, name + ".json"), encoding="utf-8") as f:
        return json.load(f)

def save_profile(name, steps):
    os.makedirs(PROF_DIR, exist_ok=True)
    with open(os.path.join(PROF_DIR, name + ".json"), "w", encoding="utf-8") as f:
        json.dump(steps, f, ensure_ascii=False, indent=2)

class H(BaseHTTPRequestHandler):
    def _send(self, code, body, ctype="application/json"):
        b = body.encode() if isinstance(body, str) else body
        self.send_response(code); self.send_header("Content-Type", ctype)
        self.send_header("Content-Length", str(len(b))); self.end_headers(); self.wfile.write(b)
    def _json(self):
        n = int(self.headers.get("Content-Length", 0))
        return json.loads(self.rfile.read(n) or b"{}")
    def log_message(self, *a): pass

    def do_GET(self):
        u = urlparse(self.path)
        if u.path == "/": return self._send(200, PAGE, "text/html; charset=utf-8")
        if u.path == "/api/profiles": return self._send(200, json.dumps(list_profiles()))
        if u.path == "/api/profile":
            name = parse_qs(u.query).get("name", [""])[0]
            try: return self._send(200, json.dumps(load_profile(name)))
            except Exception: return self._send(404, "[]")
        if u.path == "/api/telemetry":
            tele, conn = LINK.snapshot()
            return self._send(200, json.dumps({"connected": conn, "tele": tele,
                                               "state_name": proto.STATE_NAME, "err_name": proto.ERR_NAME}))
        self._send(404, "{}")

    def do_POST(self):
        u = urlparse(self.path); body = self._json()
        if u.path == "/api/save":
            save_profile(body["name"], body["steps"]); return self._send(200, '{"ok":true}')
        if u.path == "/api/send":
            LINK.send_profile_start(int(body["ch"]), body["steps"]); return self._send(200, '{"ok":true}')
        if u.path == "/api/stop":
            LINK.send_stop(int(body["ch"])); return self._send(200, '{"ok":true}')
        self._send(404, "{}")

PAGE = r"""<!doctype html><html><head><meta charset="utf-8"><title>RB Tester — soạn step</title>
<style>
 body{font-family:system-ui,Arial;margin:14px;background:#0f1115;color:#e6e6e6}
 h1{font-size:17px} h2{font-size:14px;margin:14px 0 6px}
 table{border-collapse:collapse;font-size:13px} th,td{border:1px solid #333;padding:3px 6px}
 input,select,button{background:#1b1f27;color:#e6e6e6;border:1px solid #444;border-radius:4px;padding:3px 6px}
 button{cursor:pointer} button:hover{background:#262c36}
 .bar{display:flex;gap:8px;align-items:center;flex-wrap:wrap;margin:8px 0}
 .pill{padding:2px 8px;border-radius:10px;font-size:12px} .on{background:#1b5e20} .off{background:#5a1a1a}
 .tele td{font-variant-numeric:tabular-nums}
</style></head><body>
<h1>RB Pack Tester — soạn &amp; chạy step</h1>
<div class="bar">
  Profile: <select id="pl" onchange="loadSel()"></select>
  <input id="pname" placeholder="tên profile" size="14">
  <button onclick="save()">Lưu</button>
  <span id="conn" class="pill off">controller: ?</span>
</div>

<h2>Các bước</h2>
<table id="steps"><thead><tr><th>#</th><th>Loại</th><th>Target</th><th>V cutoff</th><th>I cutoff</th>
<th>Thời lượng(ms)</th><th>loop_to</th><th>loop_cnt</th><th></th></tr></thead><tbody></tbody></table>
<div class="bar"><button onclick="addRow()">+ Thêm bước</button></div>

<div class="bar">
  Kênh: <select id="ch"><option>0</option><option>1</option><option>2</option></select>
  <button onclick="send()">Gửi + Start</button>
  <button onclick="stop()">Stop</button>
</div>

<h2>Theo dõi</h2>
<table class="tele"><thead><tr><th>CH</th><th>Trạng thái</th><th>Err</th><th>V (đo)</th><th>I (đo)</th>
<th>SOC</th><th>Pack V</th><th>online</th></tr></thead><tbody id="tb"></tbody></table>

<script>
const TYPES=["CC","CV","CP","REST","LOOP","END"];
function addRow(s){ s=s||{type:0,target:0,v_cutoff:0,i_cutoff:0,duration_ms:0,loop_to:0,loop_count:0};
 const tb=document.querySelector("#steps tbody"), tr=document.createElement("tr");
 const opt=TYPES.map((t,i)=>`<option value="${i}" ${i==s.type?"selected":""}>${t}</option>`).join("");
 tr.innerHTML=`<td class="idx"></td>
  <td><select>${opt}</select></td>
  <td><input size=6 value="${s.target}"></td><td><input size=6 value="${s.v_cutoff}"></td>
  <td><input size=6 value="${s.i_cutoff}"></td><td><input size=7 value="${s.duration_ms}"></td>
  <td><input size=4 value="${s.loop_to}"></td><td><input size=4 value="${s.loop_count}"></td>
  <td><button onclick="this.closest('tr').remove();renum()">x</button></td>`;
 tb.appendChild(tr); renum();
}
function renum(){ document.querySelectorAll("#steps tbody tr").forEach((tr,i)=>tr.querySelector(".idx").textContent=i); }
function readSteps(){ return [...document.querySelectorAll("#steps tbody tr")].map(tr=>{
  const sel=tr.querySelector("select"), inp=tr.querySelectorAll("input");
  return {type:+sel.value, target:+inp[0].value, v_cutoff:+inp[1].value, i_cutoff:+inp[2].value,
          duration_ms:+inp[3].value, loop_to:+inp[4].value, loop_count:+inp[5].value}; });
}
async function refreshProfiles(){ const r=await (await fetch("/api/profiles")).json();
  document.getElementById("pl").innerHTML="<option value=''>— chọn —</option>"+r.map(n=>`<option>${n}</option>`).join(""); }
async function loadSel(){ const n=document.getElementById("pl").value; if(!n)return;
  const s=await (await fetch("/api/profile?name="+encodeURIComponent(n))).json();
  document.querySelector("#steps tbody").innerHTML=""; s.forEach(addRow); document.getElementById("pname").value=n; }
async function save(){ const n=document.getElementById("pname").value||"profile";
  await fetch("/api/save",{method:"POST",body:JSON.stringify({name:n,steps:readSteps()})}); refreshProfiles(); }
async function send(){ await fetch("/api/send",{method:"POST",body:JSON.stringify({ch:+document.getElementById("ch").value,steps:readSteps()})}); }
async function stop(){ await fetch("/api/stop",{method:"POST",body:JSON.stringify({ch:+document.getElementById("ch").value})}); }
async function poll(){ try{ const d=await (await fetch("/api/telemetry")).json();
  const c=document.getElementById("conn"); c.textContent="controller: "+(d.connected?"nối":"mất"); c.className="pill "+(d.connected?"on":"off");
  const tb=document.getElementById("tb"); tb.innerHTML="";
  Object.values(d.tele).forEach(r=>{ const tr=document.createElement("tr");
   tr.innerHTML=`<td>${r.ch}</td><td>${d.state_name[r.state]||r.state}</td><td>${d.err_name[r.err]||r.err}</td>
   <td>${r.meas_v.toFixed(1)}</td><td>${r.meas_i.toFixed(1)}</td><td>${r.soc.toFixed(0)}</td>
   <td>${r.pack_v.toFixed(1)}</td><td>${r.online}</td>`; tb.appendChild(tr); });
 }catch(e){} }
addRow({type:0,target:10,v_cutoff:750,i_cutoff:1,duration_ms:0,loop_to:0,loop_count:0});
addRow({type:3,target:0,v_cutoff:0,i_cutoff:0,duration_ms:5000,loop_to:0,loop_count:0});
addRow({type:5,target:0,v_cutoff:0,i_cutoff:0,duration_ms:0,loop_to:0,loop_count:0});
refreshProfiles(); setInterval(poll,500);
</script></body></html>"""

def main():
    global LINK
    ap = argparse.ArgumentParser()
    ap.add_argument("--controller", default=None)
    ap.add_argument("--port", type=int, default=8090)
    ap.add_argument("--db", default="rb_tester.db")
    ap.add_argument("--demo", action="store_true")
    args = ap.parse_args()
    db = DB(args.db)
    demo = args.demo or not args.controller
    LINK = ControllerLink(args.controller or "127.0.0.1", proto.PORT_CMD, demo, db)
    print(f"GUI: http://localhost:{args.port}  ({'DEMO' if demo else 'controller '+args.controller})")
    ThreadingHTTPServer(("0.0.0.0", args.port), H).serve_forever()

if __name__ == "__main__":
    main()
